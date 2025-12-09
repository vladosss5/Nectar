using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Nectar.Core.Enums;
using Nectar.Core.Models;
using Nectar.Data.Context;
using ReactiveUI.Fody.Helpers;

namespace Nectar.ViewModels.Pages;

public class OrdersForGarconPageViewModel : PageViewModelBase
{
    private readonly DataContext _context;
    
    [Reactive] public ObservableCollection<Order> ReadyOrders { get; set; }
    [Reactive] public ObservableCollection<Order> PaidOrderPerShift { get; set; }

    public OrdersForGarconPageViewModel(DataContext context)
    {
        _context = context;

        Task.WhenAll(LoadData());
    }

    private async Task LoadData()
    {
        var readyOrders = await _context.Orders
            .Include(x => x.OrderProducts)
            .ThenInclude(x => x.Product)
            .Where(x => x.Status == OrderStatuses.Ready)
            .ToListAsync();
        ReadyOrders = new ObservableCollection<Order>(readyOrders);

        var paidOrderPerShift = await _context.Orders
            .Include(x => x.OrderProducts)
            .ThenInclude(x => x.Product)
            .Where(x => 
                x.Status == OrderStatuses.Paid &&
                x.CreationDate.Day == DateTime.Now.Day)
            .ToListAsync();
        PaidOrderPerShift = new ObservableCollection<Order>(paidOrderPerShift);
    }

    public void OpenInfoImpl(Order order)
    {
        throw new NotImplementedException();
    }
}