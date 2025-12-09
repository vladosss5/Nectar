using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ClosedXML.Excel;
using Nectar.Core.Enums;
using Nectar.Core.Models;
using Nectar.Services.Interfaces;

namespace Nectar.Services.Implementations;

public class SalesReportService : ISalesReportService
{
   public byte[] GenerateSalesReport(IEnumerable<Order> orders, DateTime fromDate, DateTime toDate)
   {
       var filteredOrders = orders
           .Where(o => o.CreationDate >= fromDate && o.CreationDate <= toDate)
           .OrderByDescending(o => o.CreationDate)
           .ToList();

       using (var workbook = new XLWorkbook())
       {
           // Лист с основным отчетом по заказам
           var ordersSheet = workbook.Worksheets.Add("Отчет по заказам");
           
           // Заголовок отчета
           ordersSheet.Cell("A1").Value = "Отчет по продажам";
           ordersSheet.Cell("A2").Value = $"Период: {fromDate:dd.MM.yyyy} - {toDate:dd.MM.yyyy}";
           ordersSheet.Cell("A3").Value = $"Всего заказов: {filteredOrders.Count}";
           ordersSheet.Cell("A4").Value = $"Общая сумма: {filteredOrders.Sum(o => o.Price):C}";
           ordersSheet.Cell("A5").Value = $"Средний чек: {(filteredOrders.Any() ? filteredOrders.Average(o => o.Price) : 0):C}";

           // Стили для заголовка
           var titleRange = ordersSheet.Range("A1:E1");
           titleRange.Merge();
           titleRange.Style.Font.Bold = true;
           titleRange.Style.Font.FontSize = 16;
           titleRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

           // Заголовки таблицы заказов
           var headers = new[] 
           {
               "№", "ID заказа", "Дата создания", "Место", "Статус",
               "Тип оплаты", "Клиентов", "Сумма", "Официант", "Повар"
           };
           
           for (int i = 0; i < headers.Length; i++)
           {
               ordersSheet.Cell(7, i + 1).Value = headers[i];
           }
           
           // Стили для заголовков таблицы
           var headerRange = ordersSheet.Range(7, 1, 7, headers.Length);
           headerRange.Style.Font.Bold = true;
           headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
           headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

           // Данные заказов
           int row = 8;
           int orderNumber = 1;
           
           foreach (var order in filteredOrders)
           {
               ordersSheet.Cell(row, 1).Value = orderNumber++;
               ordersSheet.Cell(row, 2).Value = order.Id;
               ordersSheet.Cell(row, 3).Value = order.CreationDate;
               ordersSheet.Cell(row, 4).Value = order.Place;
               ordersSheet.Cell(row, 5).Value = GetStatusName(order.Status);
               ordersSheet.Cell(row, 6).Value = order.PaymentType.HasValue 
                   ? GetPaymentTypeName(order.PaymentType.Value) 
                   : "Не указан";
               ordersSheet.Cell(row, 7).Value = order.CountClient;
               ordersSheet.Cell(row, 8).Value = order.Price;
               ordersSheet.Cell(row, 9).Value = order.Garcon?.FullName ?? "Не назначен";
               ordersSheet.Cell(row, 10).Value = order.Cook?.FullName ?? "Не назначен";
               
               // Форматирование суммы
               ordersSheet.Cell(row, 8).Style.NumberFormat.Format = "#,##0.00 ₽";
               
               row++;
           }

           // Автоподбор ширины колонок
           ordersSheet.Columns().AdjustToContents();

           // Добавляем лист со статистикой
           AddStatisticsSheet(workbook, filteredOrders);

           // Добавляем лист с детализацией по товарам
           AddProductDetailsSheet(workbook, filteredOrders);

           // Конвертируем в byte array
           using (var stream = new MemoryStream())
           {
               workbook.SaveAs(stream);
               return stream.ToArray();
           }
       }
   }

   public byte[] GenerateProductSalesReport(IEnumerable<Order> orders, DateTime fromDate, DateTime toDate)
   {
       var filteredOrders = orders
           .Where(o => o.CreationDate >= fromDate && o.CreationDate <= toDate)
           .ToList();

       var productSales = filteredOrders
           .SelectMany(o => o.OrderProducts)
           .GroupBy(op => new { op.Product!.Id, op.Product!.Name })
           .Select(g => new
           {
               ProductName = g.Key.Name,
               TotalSold = g.Sum(x => x.Count),
               TotalRevenue = g.Sum(x => x.Count * x.Product!.Price),
               AveragePrice = g.Average(x => x.Product!.Price)
           })
           .OrderByDescending(x => x.TotalRevenue)
           .ToList();

       using (var workbook = new XLWorkbook())
       {
           var sheet = workbook.Worksheets.Add("Продажи по товарам");
           
           // Заголовок
           sheet.Cell("A1").Value = "Отчет по продажам товаров";
           sheet.Cell("A2").Value = $"Период: {fromDate:dd.MM.yyyy} - {toDate:dd.MM.yyyy}";
           sheet.Range("A1:D1").Merge().Style.Font.Bold = true;

           // Заголовки таблицы
           var headers = new[] { "Товар", "Продано (шт.)", "Выручка", "Средняя цена" };
           for (int i = 0; i < headers.Length; i++)
           {
               sheet.Cell(4, i + 1).Value = headers[i];
               sheet.Cell(4, i + 1).Style.Font.Bold = true;
               sheet.Cell(4, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
           }

           // Данные
           int row = 5;
           foreach (var product in productSales)
           {
               sheet.Cell(row, 1).Value = product.ProductName;
               sheet.Cell(row, 2).Value = product.TotalSold;
               sheet.Cell(row, 3).Value = product.TotalRevenue;
               sheet.Cell(row, 4).Value = product.AveragePrice;
               
               sheet.Cell(row, 3).Style.NumberFormat.Format = "#,##0.00 ₽";
               sheet.Cell(row, 4).Style.NumberFormat.Format = "#,##0.00 ₽";
               
               row++;
           }

           // Итоги
           if (productSales.Any())
           {
               sheet.Cell(row + 1, 1).Value = "Итого:";
               sheet.Cell(row + 1, 1).Style.Font.Bold = true;
               sheet.Cell(row + 1, 2).Value = productSales.Sum(p => p.TotalSold);
               sheet.Cell(row + 1, 3).Value = productSales.Sum(p => p.TotalRevenue);
               sheet.Cell(row + 1, 3).Style.NumberFormat.Format = "#,##0.00 ₽";
               sheet.Cell(row + 1, 3).Style.Font.Bold = true;
           }

           sheet.Columns().AdjustToContents();

           using (var stream = new MemoryStream())
           {
               workbook.SaveAs(stream);
               return stream.ToArray();
           }
       }
   }

   public byte[] GenerateEmployeeSalesReport(IEnumerable<Order> orders, DateTime fromDate, DateTime toDate)
   {
       var filteredOrders = orders
           .Where(o => o.CreationDate >= fromDate && o.CreationDate <= toDate)
           .ToList();

       var garconSales = filteredOrders
           .Where(o => o.Garcon != null)
           .GroupBy(o => o.Garcon)
           .Select(g => new
           {
               Employee = g.Key,
               OrderCount = g.Count(),
               TotalRevenue = g.Sum(o => o.Price),
               AverageOrderValue = g.Average(o => o.Price)
           })
           .OrderByDescending(x => x.TotalRevenue)
           .ToList();

       var cookSales = filteredOrders
           .Where(o => o.Cook != null)
           .GroupBy(o => o.Cook)
           .Select(g => new
           {
               Employee = g.Key,
               OrderCount = g.Count(),
               TotalRevenue = g.Sum(o => o.Price)
           })
           .OrderByDescending(x => x.TotalRevenue)
           .ToList();

       using (var workbook = new XLWorkbook())
       {
           // Лист для официантов
           if (garconSales.Any())
           {
               var garconSheet = workbook.Worksheets.Add("Официанты");
               GenerateEmployeeSheet(garconSheet, "Официанты", garconSales, fromDate, toDate);
           }

           // Лист для поваров
           if (cookSales.Any())
           {
               var cookSheet = workbook.Worksheets.Add("Повара");
               GenerateEmployeeSheet(cookSheet, "Повара", cookSales, fromDate, toDate);
           }

           using (var stream = new MemoryStream())
           {
               workbook.SaveAs(stream);
               return stream.ToArray();
           }
       }
   }

   private void GenerateEmployeeSheet<T>(IXLWorksheet sheet, string title, 
       IEnumerable<T> employeeSales, DateTime fromDate, DateTime toDate) where T : class
   {
       sheet.Cell("A1").Value = $"Отчет по {title.ToLower()}";
       sheet.Cell("A2").Value = $"Период: {fromDate:dd.MM.yyyy} - {toDate:dd.MM.yyyy}";
       sheet.Range("A1:D1").Merge().Style.Font.Bold = true;

       var headers = new[] { "Сотрудник", "Количество заказов", "Общая выручка", "Средний чек" };
       for (int i = 0; i < headers.Length; i++)
       {
           sheet.Cell(4, i + 1).Value = headers[i];
           sheet.Cell(4, i + 1).Style.Font.Bold = true;
           sheet.Cell(4, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
       }

       int row = 5;
       var properties = typeof(T).GetProperties();
       
       foreach (var sales in employeeSales)
       {
           var employee = properties.First(p => p.Name == "Employee").GetValue(sales) as Employee;
           sheet.Cell(row, 1).Value = employee?.FullName ?? "Неизвестно";
           sheet.Cell(row, 2).Value = (int)properties.First(p => p.Name == "OrderCount").GetValue(sales)!;
           sheet.Cell(row, 3).Value = (decimal)properties.First(p => p.Name == "TotalRevenue").GetValue(sales)!;
           
           if (properties.Any(p => p.Name == "AverageOrderValue"))
           {
               sheet.Cell(row, 4).Value = (decimal)properties.First(p => p.Name == "AverageOrderValue").GetValue(sales)!;
           }
           
           sheet.Cell(row, 3).Style.NumberFormat.Format = "#,##0.00 ₽";
           sheet.Cell(row, 4).Style.NumberFormat.Format = "#,##0.00 ₽";
           
           row++;
       }

       sheet.Columns().AdjustToContents();
   }

   private void AddStatisticsSheet(XLWorkbook workbook, List<Order> orders)
   {
       var statsSheet = workbook.Worksheets.Add("Статистика");

       // Общая статистика
       statsSheet.Cell("A1").Value = "Общая статистика";
       statsSheet.Range("A1:B1").Merge().Style.Font.Bold = true;

       statsSheet.Cell("A2").Value = "Общая выручка:";
       statsSheet.Cell("B2").Value = orders.Sum(o => o.Price);
       statsSheet.Cell("B2").Style.NumberFormat.Format = "#,##0.00 ₽";

       statsSheet.Cell("A3").Value = "Количество заказов:";
       statsSheet.Cell("B3").Value = orders.Count;

       statsSheet.Cell("A4").Value = "Средний чек:";
       statsSheet.Cell("B4").Value = orders.Any() ? orders.Average(o => o.Price) : 0;
       statsSheet.Cell("B4").Style.NumberFormat.Format = "#,##0.00 ₽";

       statsSheet.Cell("A5").Value = "Общее количество клиентов:";
       statsSheet.Cell("B5").Value = orders.Sum(o => o.CountClient);

       // Статистика по статусам
       statsSheet.Cell("A7").Value = "Статистика по статусам заказов";
       statsSheet.Range("A7:B7").Merge().Style.Font.Bold = true;

       var statusStats = orders
           .GroupBy(o => o.Status)
           .Select(g => new { Status = g.Key, Count = g.Count() })
           .ToList();

       int row = 8;
       foreach (var stat in statusStats)
       {
           statsSheet.Cell(row, 1).Value = GetStatusName(stat.Status);
           statsSheet.Cell(row, 2).Value = stat.Count;
           row++;
       }

       // Статистика по типам оплаты
       statsSheet.Cell("A12").Value = "Статистика по типам оплаты";
       statsSheet.Range("A12:B12").Merge().Style.Font.Bold = true;

       var paymentStats = orders
           .Where(o => o.PaymentType.HasValue)
           .GroupBy(o => o.PaymentType.Value)
           .Select(g => new { Type = g.Key, Count = g.Count() })
           .ToList();

       row = 13;
       foreach (var stat in paymentStats)
       {
           statsSheet.Cell(row, 1).Value = GetPaymentTypeName(stat.Type);
           statsSheet.Cell(row, 2).Value = stat.Count;
           row++;
       }

       statsSheet.Columns().AdjustToContents();
   }

   private void AddProductDetailsSheet(XLWorkbook workbook, List<Order> orders)
   {
       var detailsSheet = workbook.Worksheets.Add("Детализация товаров");

       detailsSheet.Cell("A1").Value = "Детализация по товарам в заказах";
       detailsSheet.Range("A1:G1").Merge().Style.Font.Bold = true;

       var headers = new[] 
       { 
           "ID заказа", "Дата", "Товар", "Количество", 
           "Цена за шт.", "Сумма", "Официант" 
       };
       
       for (int i = 0; i < headers.Length; i++)
       {
           detailsSheet.Cell(3, i + 1).Value = headers[i];
           detailsSheet.Cell(3, i + 1).Style.Font.Bold = true;
           detailsSheet.Cell(3, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
       }

       int row = 4;
       foreach (var order in orders)
       {
           foreach (var orderProduct in order.OrderProducts)
           {
               if (orderProduct.Product == null) continue;

               detailsSheet.Cell(row, 1).Value = order.Id;
               detailsSheet.Cell(row, 2).Value = order.CreationDate;
               detailsSheet.Cell(row, 3).Value = orderProduct.Product.Name;
               detailsSheet.Cell(row, 4).Value = orderProduct.Count;
               detailsSheet.Cell(row, 5).Value = orderProduct.Product.Price;
               detailsSheet.Cell(row, 6).Value = orderProduct.Count * orderProduct.Product.Price;
               detailsSheet.Cell(row, 7).Value = order.Garcon?.FullName ?? "Не назначен";

               // Форматирование
               detailsSheet.Cell(row, 5).Style.NumberFormat.Format = "#,##0.00 ₽";
               detailsSheet.Cell(row, 6).Style.NumberFormat.Format = "#,##0.00 ₽";
               
               row++;
           }
       }

       // Итоговая сумма по товарам
       if (row > 4)
       {
           detailsSheet.Cell(row + 1, 5).Value = "Итого:";
           detailsSheet.Cell(row + 1, 5).Style.Font.Bold = true;
           detailsSheet.Cell(row + 1, 6).FormulaA1 = $"SUM(F4:F{row})";
           detailsSheet.Cell(row + 1, 6).Style.NumberFormat.Format = "#,##0.00 ₽";
           detailsSheet.Cell(row + 1, 6).Style.Font.Bold = true;
       }

       detailsSheet.Columns().AdjustToContents();
   }

   private string GetStatusName(OrderStatuses status)
   {
       return status switch
       {
           OrderStatuses.Accepted => "Принят",
           OrderStatuses.Preparing => "Готовится",
           OrderStatuses.Ready => "Готов",
           OrderStatuses.Paid => "Оплачен",
           _ => status.ToString()
       };
   }

   private string GetPaymentTypeName(PaymentTypes type)
   {
       return type switch
       {
           PaymentTypes.Cash => "Наличные",
           PaymentTypes.NonCash => "Безналичные",
           _ => type.ToString()
       };
   }
}