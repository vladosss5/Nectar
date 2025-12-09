using System;
using System.Collections.Generic;
using Nectar.Core.Models;

namespace Nectar.Services.Interfaces;

public interface ISalesReportService
{
    byte[] GenerateSalesReport(IEnumerable<Order> orders, DateTime fromDate, DateTime toDate);
    byte[] GenerateProductSalesReport(IEnumerable<Order> orders, DateTime fromDate, DateTime toDate);
    byte[] GenerateEmployeeSalesReport(IEnumerable<Order> orders, DateTime fromDate, DateTime toDate);
}