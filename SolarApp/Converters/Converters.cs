using SolarApp.Models;
using System.Globalization;

namespace SolarApp.Converters
{
    // ─── Bool to Color ───────────────────────────────────────────────────────────
    public class BoolToColorConverter : IValueConverter
    {
        public object? TrueColor { get; set; }
        public object? FalseColor { get; set; }

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
            value is bool b && b ? TrueColor : FalseColor;

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
            throw new NotImplementedException();
    }

    // ─── Price Discount ──────────────────────────────────────────────────────────
    public class PriceDiscountConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is decimal price)
                return price.ToString("C0", CultureInfo.CreateSpecificCulture("es-MX"));
            return value?.ToString() ?? string.Empty;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
            throw new NotImplementedException();
    }

    // ─── Stock to Text ───────────────────────────────────────────────────────────
    public class StockToTextConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is int stock)
            {
                return stock switch
                {
                    0         => "Sin existencias",
                    <= 3      => $"¡Solo {stock} disponible{(stock > 1 ? "s" : "")}!",
                    <= 10     => $"{stock} disponibles",
                    _         => "En existencia"
                };
            }
            return string.Empty;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
            throw new NotImplementedException();
    }

    // ─── Stock to Color ──────────────────────────────────────────────────────────
    public class StockToColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is int stock)
            {
                return stock switch
                {
                    0    => Color.FromArgb("#C62828"),
                    <= 3 => Color.FromArgb("#E87A2A"),
                    _    => Color.FromArgb("#2E7D32")
                };
            }
            return Colors.Gray;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
            throw new NotImplementedException();
    }

    // ─── Order Status to Label ───────────────────────────────────────────────────
    //public class OrderStatusConverter : IValueConverter
    //{
    //    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    //    {
    //        return value is OrderStatus status ? status switch
    //        {
    //            OrderStatus.Preparing   => "Preparando",
    //            OrderStatus.Shipped     => "Enviado",
    //            OrderStatus.InTransit   => "En camino",
    //            OrderStatus.Delivered   => "Entregado",
    //            OrderStatus.Rescheduled => "Reprogramado",
    //            _                       => "Desconocido"
    //        } : string.Empty;
    //    }

    //    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
    //        throw new NotImplementedException();
    //}

    // ─── Bool to Visibility ──────────────────────────────────────────────────────
    public class InverseBoolConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
            value is bool b ? !b : value;

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
            value is bool b ? !b : value;
    }

    // ─── Discount Badge ──────────────────────────────────────────────────────────
    public class DiscountBadgeConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is decimal pct && pct > 0)
                return $"-{pct:0}%";
            return string.Empty;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
            throw new NotImplementedException();
    }
}
