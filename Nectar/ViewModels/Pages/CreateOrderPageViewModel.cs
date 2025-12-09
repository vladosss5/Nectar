using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using Nectar.Core.Enums;
using Nectar.Core.Models;
using Nectar.Data.Context;
using Nectar.Services.Interfaces;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace Nectar.ViewModels.Pages;

public class CreateOrderPageViewModel : AccountViewModelBase, IReactiveObject
{
    private readonly DataContext _context;
    
    private Product _selectedProduct;
    
    [Reactive] public ObservableCollection<Product> Products { get; set; }
    [Reactive] public ObservableCollection<Product> ProductsInCart { get; set; } = new();
    [Reactive] public decimal PrePrice { get; set; }
    [Reactive] public string? Place { get; set; }
    [Reactive] public int? CountClient { get; set; }
    

    public Product SelectedProduct
    {
        get => _selectedProduct;
        set
        {
            this.RaiseAndSetIfChanged(ref _selectedProduct, value);
            
            if (SelectedProduct != null)
            {
                if (SelectedProduct.Count >= 1)
                {
                    var edentity = ProductsInCart.SingleOrDefault(x => x.Name == SelectedProduct.Name);
                
                    if (edentity == null)
                    {
                        ProductsInCart.Add(SelectedProduct);
                    }
                    else
                    {
                        ProductsInCart.Remove(edentity);
                        ProductsInCart.Add(SelectedProduct);
                    }
                
                    PrePrice = ProductsInCart.Sum(x => x.Price * x.Count);   
                }
            }
            
            _selectedProduct = null;
        }
    }
    
    public ReactiveCommand<Unit, Unit> CreateOrder { get; }
        
    public CreateOrderPageViewModel(
        IAccountingService accountingService, DataContext context) 
        : base(accountingService)
    {
        _context = context;

        Task.WhenAll(LoadDataAsync());

        CreateOrder = ReactiveCommand.CreateFromTask(CrateOrderAsync);
    }


    public void EditCountDishImpl(Product product, char f)
    {
        int i = 0;
        
        if (f == '+')
        {
            product.Count += 1;
        }
        else
        {
            if (product.Count > 0)
                product.Count -= 1;
        }

        foreach (var p in Products)
        {
            if (p == product)
                break;
            
            i++;
        }
        
        Products[i] = product;
    }

    public void DeleteDishInCartImpl(Product product)
    {
        var removingProduct = ProductsInCart.FirstOrDefault(x => x.Id == product.Id);

        if (removingProduct != null)
        {
            ProductsInCart.Remove(product);
            PrePrice = ProductsInCart.Sum(x => x.Price * x.Count);
        }
        else
        {
            MessageBoxManager.GetMessageBoxStandard("Ошибка", "Объект не найден", ButtonEnum.Ok, Icon.Error);
        }
    }
    
    private async Task CrateOrderAsync()
    {
        try
        {
            var newOrder = new Order
            {
                OrderProducts = ProductsInCart
                    .Select(product => new OrderProducts
                    {
                        Product = product,
                        Count = product.Count
                    }).ToList(),
                Price = PrePrice,
                Place = Place!,
                CountClient = CountClient!.Value,
                CreationDate = DateTime.UtcNow,
                Status = OrderStatuses.Accepted
            };

            _context.Add(newOrder);
            await _context.SaveChangesAsync();
            
            await MessageBoxManager.GetMessageBoxStandard("Успех", "Заказ создан", ButtonEnum.Ok, Icon.Success).ShowAsync();
        }
        catch (Exception e)
        {
            await MessageBoxManager.GetMessageBoxStandard("Ошибка", e.Message, ButtonEnum.Ok, Icon.Error).ShowAsync();
        }

        ClearForm();
    }

    private async Task LoadDataAsync()
    {
        var products = await _context.Products.Include(x => x.Photo).ToListAsync();
        Products = new ObservableCollection<Product>(products);
    }

    private void ClearForm()
    {
        ProductsInCart.Clear();
        CountClient = null;
        Place = null;

        foreach (var product in Products)
        {
            product.Count = 0;
        }
    }
}