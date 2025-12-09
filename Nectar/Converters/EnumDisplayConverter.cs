using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Nectar.Core.Enums;

namespace Nectar.Converters;

public class EnumDisplayConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value == null)
            return string.Empty;

        return value switch
        {
            EmployeeRoles role => role switch
            {
                EmployeeRoles.Administrator => "Администратор",
                EmployeeRoles.Cook => "Повар",
                EmployeeRoles.Garcon => "Официант",
                _ => value.ToString()
            },
            OrderStatuses status => status switch
            {
                OrderStatuses.Accepted => "Принят",
                OrderStatuses.Preparing => "Готовится",
                OrderStatuses.Ready => "Готов",
                OrderStatuses.Paid => "Оплачен",
                _ => value.ToString()
            },
            PaymentTypes payment => payment switch
            {
                PaymentTypes.Cash => "Наличные",
                PaymentTypes.NonCash => "Безналичные",
                _ => value.ToString()
            },
            _ => value.ToString()
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}