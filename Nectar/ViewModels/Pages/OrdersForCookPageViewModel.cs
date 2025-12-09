using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using Nectar.Core.Enums;
using Nectar.Core.Models;
using Nectar.Data.Context;
using ReactiveUI.Fody.Helpers;

namespace Nectar.ViewModels.Pages;

public class OrdersForCookPageViewModel : PageViewModelBase
{
    private readonly DataContext _context;
    
    [Reactive] public ObservableCollection<Order> AcceptedOrders { get; set; }
    [Reactive] public ObservableCollection<Order> PreparingOrderPerShift { get; set; }

    public OrdersForCookPageViewModel(DataContext context)
    {
        _context = context;
        
        Task.WhenAll(LoadData());
    }

    public async Task StatusPush(Order order, OrderStatuses status)
    {
        var editingOrder = await _context.Orders.FindAsync(order.Id);
        var message = "";

        switch (status)
        {
            case OrderStatuses.Preparing:
                message = $"Заказ №{editingOrder.Number} взят в работу";
                editingOrder.Status = OrderStatuses.Preparing;
                break;
            
            case OrderStatuses.Ready:
                message = $"Заказ №{editingOrder.Number} выдан";
                editingOrder.Status = OrderStatuses.Ready;
                break;
            
            default:
            {
                await MessageBoxManager
                    .GetMessageBoxStandard("Ошибка", "Неверный статус", ButtonEnum.Ok, Icon.Success)
                    .ShowAsync();
                return;
            }
        }
        
        _context.Entry(editingOrder).Property(x => x.Status).IsModified = true;
        await _context.SaveChangesAsync();
        
        switch (status)
        {
            case OrderStatuses.Preparing:
            {
                var removingOrder = AcceptedOrders.First(x => x.Id == order.Id);
                AcceptedOrders.Remove(removingOrder);
                PreparingOrderPerShift.Add(order);
                break;
            }

            case OrderStatuses.Ready:
            {
                var removingOrder = PreparingOrderPerShift.First(x => x.Id == order.Id);
                PreparingOrderPerShift.Remove(removingOrder);
                break;
            }
        }
        
        await MessageBoxManager
            .GetMessageBoxStandard("Ошибка", message, ButtonEnum.Ok, Icon.Success)
            .ShowAsync();
    }
    
    private async Task LoadData()
    {
        var readyOrders = await _context.Orders
            .Include(x => x.OrderProducts)
            .ThenInclude(x => x.Product)
            .Where(x => x.Status == OrderStatuses.Accepted)
            .ToListAsync();
        AcceptedOrders = new ObservableCollection<Order>(readyOrders);

        var paidOrderPerShift = await _context.Orders
            .Include(x => x.OrderProducts)
            .ThenInclude(x => x.Product)
            .Where(x => 
                x.Status == OrderStatuses.Preparing &&
                x.CreationDate.Day == DateTime.Now.Day)
            .ToListAsync();
        PreparingOrderPerShift = new ObservableCollection<Order>(paidOrderPerShift);
    }
}