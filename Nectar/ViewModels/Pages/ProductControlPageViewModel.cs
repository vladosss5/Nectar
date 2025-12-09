using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using Nectar.Core.Enums;
using Nectar.Core.Models;
using Nectar.Data.Context;
using Nectar.DTOs;
using Nectar.Services.Interfaces;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace Nectar.ViewModels.Pages;

public partial class ProductControlPageViewModel : AccountViewModelBase
{
    private readonly IPhotoService _photoService;
    private readonly DataContext _context;
    
    
    [Reactive] public ObservableCollection<Product> Products { get; set; }
    
    public bool HasPhoto => CurrentPhoto != null;
    
    [Reactive] public string? Name { get; set; }
    [Reactive] public decimal? Price { get; set; }
    [Reactive] public UploadedPhoto? CurrentPhoto { get; set; }
    
    public ReactiveCommand<Unit, Unit> CreateProduct { get; }
    public ReactiveCommand<Unit, Unit> SelectImageCommand { get; }
    public ReactiveCommand<UploadedPhoto?, Unit> RemovePhotoCommand { get; }
    
    public ProductControlPageViewModel(
        IAccountingService accountingService, 
        IPhotoService photoService, 
        DataContext context) 
        : base(accountingService)
    {
        _photoService = photoService;
        _context = context;

        Task.WhenAll(LoadData());

        CreateProduct = ReactiveCommand.CreateFromTask(CreateProductAsync);
        SelectImageCommand = ReactiveCommand.CreateFromTask(SelectImageAsync);
        RemovePhotoCommand = ReactiveCommand.Create<UploadedPhoto?>(RemovePhoto);
    }

    private async Task LoadData()
    {
        try
        {
            Products = new ObservableCollection<Product>(_context.Products.Include(x => x.Photo).ToArray());
        }
        catch (System.Exception ex)
        {
            await MessageBoxManager
                .GetMessageBoxStandard("Ошибка", $"Не удалось загрузить список сотрудников: {ex.Message}")
                .ShowAsync();
        }
    }

    private async Task CreateProductAsync()
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        
        var newProduct = new Product
        {
            Name = Name,
            Price = Price.Value
        };

        _context.Add(newProduct);
        await _context.SaveChangesAsync();
        
        if (CurrentPhoto != null)
        {
            var photoIds = await _photoService.SavePhotosToDatabaseAsync(
                new List<UploadedPhoto> { CurrentPhoto }, 
                newProduct.Id, 
                EntityTypeForPhoto.Product);

            newProduct.PhotoId = photoIds![0];
        }

        _context.Attach(newProduct);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        await MessageBoxManager
            .GetMessageBoxStandard("Успех", "Блюдо добавлено")
            .ShowAsync();
        
        ClearForm();
        await LoadData();
    }

    private void ClearForm()
    {
        CurrentPhoto = null;
        Name = null;
        Price = null;
    }

    private async Task SelectImageAsync()
    {
        var newPhotos = await _photoService.SelectImagesAsync();
        if (newPhotos.Any())
        {
            CurrentPhoto = newPhotos.First();
            this.RaisePropertyChanged(nameof(HasPhoto));
        }
    }
    
    private void RemovePhoto(UploadedPhoto? photo)
    {
        if (photo != null)
        {
            _photoService.DisposeImagePreview(photo);
        }
        CurrentPhoto = null;
        this.RaisePropertyChanged(nameof(HasPhoto));
    }

    public async Task DeleteProductAsync(Product product)
    {
        var removingProduct = await _context.Products.FindAsync(product.Id);

        _context.Remove(removingProduct);
        await _context.SaveChangesAsync();

        Products.Remove(product);
    }
}