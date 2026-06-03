using SolarApp.Models;
using System.Globalization;

namespace SolarApp.Converters
{
    // ── NullToBoolConverter ──────────────────────────────────────────────────────
    // Uso: IsVisible="{Binding Product.OriginalPrice, Converter={StaticResource NullToBool}}"
    // true  si el valor NO es null
    public class NullToBoolConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is not null;

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    // ── IntToBoolConverter ───────────────────────────────────────────────────────
    // Uso: IsVisible="{Binding Product.MsiOptions.Count, Converter={StaticResource IntToBool}}"
    // true si el entero es > 0
    public class IntToBoolConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is int i && i > 0;

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    // ── StringToBoolConverter ────────────────────────────────────────────────────
    // Uso: IsVisible="{Binding PasswordStrengthLabel, Converter={StaticResource StringToBool}}"
    // true si el string no es nulo/vacío
    public class StringToBoolConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => !string.IsNullOrEmpty(value as string);

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    // ── DecimalToBoolConverter ───────────────────────────────────────────────────
    // Uso: IsVisible="{Binding MonthlyPayment, Converter={StaticResource DecimalToBool}}"
    // true si el decimal es > 0
    public class DecimalToBoolConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is decimal d && d > 0m;

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    // ── StepToColorConverter ─────────────────────────────────────────────────────
    // Uso: BackgroundColor="{Binding CurrentStep, Converter={StaticResource StepToColor}, ConverterParameter=1}"
    // Pinta el círculo del paso activo en PrimaryColor, completados en SuccessColor, pendientes en gris
    public class StepToColorConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not int currentStep) return Color.FromArgb("#E0D8CC");
            if (!int.TryParse(parameter?.ToString(), out int step)) return Color.FromArgb("#E0D8CC");

            if (currentStep == step) return Color.FromArgb("#D4A017");   // activo  → dorado
            if (currentStep > step)  return Color.FromArgb("#2E7D32");   // completo → verde
            return Color.FromArgb("#E0D8CC");                             // pendiente → gris
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    // ── StepToVisibleConverter ───────────────────────────────────────────────────
    // Uso: IsVisible="{Binding CurrentStep, Converter={StaticResource StepToVisible}, ConverterParameter=2}"
    // true solo si CurrentStep == el parámetro (muestra el panel del paso correcto)
    public class StepToVisibleConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not int currentStep) return false;
            if (!int.TryParse(parameter?.ToString(), out int step)) return false;
            return currentStep == step;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    // ── StepGt1Converter ────────────────────────────────────────────────────────
    // Uso: IsVisible="{Binding CurrentStep, Converter={StaticResource StepGt1}}"
    // Muestra el botón "Anterior" solo cuando CurrentStep > 1
    public class StepGt1Converter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is int step && step > 1;

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    // ── StepToButtonTextConverter ────────────────────────────────────────────────
    // Uso: Text="{Binding CurrentStep, Converter={StaticResource StepToButtonText}}"
    // Cambia el texto del botón principal según el paso actual
    public class StepToButtonTextConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is int step ? step switch
            {
                1 => "Continuar al pago",
                2 => "Revisar pedido",
                3 => "Confirmar y pagar",
                _ => "Siguiente"
            } : "Siguiente";

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    // ── StatusIndexToColorConverter ──────────────────────────────────────────────
    // Uso: BackgroundColor="{Binding CurrentStatusIndex, Converter={StaticResource StatusIndexToColor}, ConverterParameter=0}"
    // Colorea cada círculo del timeline de rastreo
    public class StatusIndexToColorConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not int currentIndex) return Color.FromArgb("#E0D8CC");
            if (!int.TryParse(parameter?.ToString(), out int stepIndex)) return Color.FromArgb("#E0D8CC");

            if (currentIndex >= stepIndex) return Color.FromArgb("#D4A017");  // alcanzado → dorado
            return Color.FromArgb("#E0D8CC");                                  // no alcanzado → gris
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    // ── StatusToColorConverter ───────────────────────────────────────────────────
    // Uso en PurchaseHistoryPage: BackgroundColor="{Binding Status, Converter={StaticResource StatusToColor}}"
    // Colorea el badge de estado de cada pedido en el historial

    public class StatusToColorConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is EstadoEnvio status ? status switch
            {
                EstadoEnvio.Preparando => Color.FromArgb("#1A2B5A"),
                EstadoEnvio.EnTransito => Color.FromArgb("#D4A017"),
                EstadoEnvio.IntentoEntrega => Color.FromArgb("#E87A2A"),
                EstadoEnvio.Reprogramado => Color.FromArgb("#C62828"),
                EstadoEnvio.Entregado => Color.FromArgb("#2E7D32"),
                _ => Color.FromArgb("#9E9E9E")
            } : Color.FromArgb("#9E9E9E");

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    // ── BoolToEyeIconConverter ───────────────────────────────────────────────────
    // Uso: Source="{Binding IsPasswordVisible, Converter={StaticResource BoolToEye}}"
    // Alterna el ícono del ojo en campos de contraseña
    public class BoolToEyeIconConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is bool visible && visible ? "eye_off_icon.png" : "eye_icon.png";

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
