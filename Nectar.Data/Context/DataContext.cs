using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Nectar.Core.Enums;
using Nectar.Core.Models;

namespace Nectar.Data.Context;

public class DataContext : DbContext
{
    public DataContext()
    { }
    
    public DataContext(DbContextOptions<DataContext> options) 
        : base(options)
    {
    }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseNpgsql("Server=localhost;port=5418;user id=postgres;password=1234;database=TheBistro;");
    
    public DbSet<Order> Orders { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<OrderProducts> OrderProducts { get; set; }
    public DbSet<Photo> Photos { get; set; }
    
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Конвертеры для enum в читаемые строки
            var orderStatusConverter = new ValueConverter<OrderStatuses, string>(
                v => v.ToString(),
                v => (OrderStatuses)Enum.Parse(typeof(OrderStatuses), v));
            
            var paymentTypeConverter = new ValueConverter<PaymentTypes?, string>(
                v => v.HasValue ? v.ToString() : null,
                v => string.IsNullOrEmpty(v) ? null : (PaymentTypes?)Enum.Parse(typeof(PaymentTypes), v));
            
            var employeeRoleConverter = new ValueConverter<EmployeeRoles?, string>(
                v => v.HasValue ? v.ToString() : null,
                v => string.IsNullOrEmpty(v) ? null : (EmployeeRoles?)Enum.Parse(typeof(EmployeeRoles), v));
            
            var entityTypePhotoConverter = new ValueConverter<EntityTypeForPhoto, string>(
                v => v.ToString(),
                v => (EntityTypeForPhoto)Enum.Parse(typeof(EntityTypeForPhoto), v));

            // Конфигурация Employee
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                // Индексы
                entity.HasIndex(e => e.Login).IsUnique();
                entity.HasIndex(e => new { e.LastName, e.FirstName });
                
                // Связи с Photo
                entity.HasOne(e => e.Photo)
                    .WithMany()
                    .HasForeignKey(e => e.PhotoId)
                    .OnDelete(DeleteBehavior.SetNull);
                
                entity.HasOne(e => e.Contract)
                    .WithMany()
                    .HasForeignKey(e => e.ContractId)
                    .OnDelete(DeleteBehavior.SetNull);
                
                // Конфигурация Role (хранится как строка)
                entity.Property(e => e.Role)
                    .HasConversion(employeeRoleConverter)
                    .HasMaxLength(20);
            });

            // Конфигурация Order
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                // Индексы
                entity.HasIndex(e => e.CreationDate);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.IdGarcon);
                entity.HasIndex(e => e.IdCook);
                
                // Связи с Employee
                entity.HasOne(o => o.Garcon)
                    .WithMany()
                    .HasForeignKey(o => o.IdGarcon)
                    .OnDelete(DeleteBehavior.SetNull);
                
                entity.HasOne(o => o.Cook)
                    .WithMany()
                    .HasForeignKey(o => o.IdCook)
                    .OnDelete(DeleteBehavior.SetNull);
                
                // Связь с OrderProducts
                entity.HasMany(o => o.OrderProducts)
                    .WithOne(op => op.Order)
                    .HasForeignKey(op => op.IdOrder)
                    .OnDelete(DeleteBehavior.Cascade);
                
                // Конфигурация enum свойств как строк
                entity.Property(o => o.Status)
                    .HasConversion(orderStatusConverter)
                    .HasMaxLength(20)
                    .IsRequired();
                
                entity.Property(o => o.PaymentType)
                    .HasConversion(paymentTypeConverter)
                    .HasMaxLength(20);
            });

            // Конфигурация Product
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                entity.HasIndex(e => e.Name);
                
                // Связь с Photo
                entity.HasOne(p => p.Photo)
                    .WithMany()
                    .HasForeignKey(p => p.PhotoId)
                    .OnDelete(DeleteBehavior.SetNull);
                
                // Связь с OrderProducts
                entity.HasMany(p => p.OrderProducts)
                    .WithOne(op => op.Product)
                    .HasForeignKey(op => op.IdProduct)
                    .OnDelete(DeleteBehavior.Cascade);
                
                // Игнорируем NotMapped свойства
                entity.Ignore(p => p.Count);
            });

            // Конфигурация OrderProducts (связующая таблица)
            modelBuilder.Entity<OrderProducts>(entity =>
            {
                // Составной первичный ключ
                entity.HasKey(op => new { op.IdOrder, op.IdProduct });
                
                // Индексы
                entity.HasIndex(op => op.IdOrder);
                entity.HasIndex(op => op.IdProduct);
                
                // Настройка связей
                entity.HasOne(op => op.Order)
                    .WithMany(o => o.OrderProducts)
                    .HasForeignKey(op => op.IdOrder);
                
                entity.HasOne(op => op.Product)
                    .WithMany(p => p.OrderProducts)
                    .HasForeignKey(op => op.IdProduct);
            });

            // Конфигурация Photo
            modelBuilder.Entity<Photo>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                // Индексы
                entity.HasIndex(p => new { p.EntityType, p.EntityId });
                entity.HasIndex(p => p.EntityId);
                entity.HasIndex(p => p.IsDeleted);
                entity.HasIndex(p => p.IsMain);
                
                // Конфигурация enum как строки
                entity.Property(p => p.EntityType)
                    .HasConversion(entityTypePhotoConverter)
                    .HasMaxLength(20)
                    .IsRequired();
                
                // Настройка размера для FileData
                entity.Property(p => p.FileData)
                    .HasColumnType("bytea");
                
                // Настройка строковых полей
                entity.Property(p => p.FileName)
                    .HasMaxLength(255)
                    .IsRequired();
                
                entity.Property(p => p.ContentType)
                    .HasMaxLength(100)
                    .IsRequired();
                
                entity.Property(p => p.EntityId)
                    .HasMaxLength(36) // GUID length
                    .IsRequired();
            });

            // Для PostgreSQL рекомендуется явно указывать схемы и регистр
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                entity.SetTableName(entity.GetTableName()?.ToLower());
                
                foreach (var property in entity.GetProperties())
                {
                    var columnName = property.GetColumnName();
                    if (!string.IsNullOrEmpty(columnName))
                    {
                        property.SetColumnName(columnName.ToLower());
                    }
                }
            }
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            base.ConfigureConventions(configurationBuilder);
            
            // Глобальная настройка для всех enum свойств
            configurationBuilder.Properties<Enum>()
                .HaveConversion<string>()
                .HaveMaxLength(20);
        }
}