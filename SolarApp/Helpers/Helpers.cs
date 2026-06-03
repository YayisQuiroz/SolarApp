using System.Text.RegularExpressions;
using SolarApp.Models;

namespace SolarApp.Helpers
{
    // ─── Password Validator ──────────────────────────────────────────────────────
    public static class PasswordValidator
    {
        public static (bool IsValid, string Message) Validate(string password)
        {
            if (string.IsNullOrEmpty(password))
                return (false, "La contraseña no puede estar vacía.");
            if (password.Length < 8)
                return (false, "Mínimo 8 caracteres.");
            if (password.Length > 16)
                return (false, "Máximo 16 caracteres.");
            if (password.Contains(' '))
                return (false, "No se permiten espacios.");
            if (!Regex.IsMatch(password, @"[A-Z]"))
                return (false, "Debe tener al menos una mayúscula.");
            if (!Regex.IsMatch(password, @"[a-z]"))
                return (false, "Debe tener al menos una minúscula.");
            if (!Regex.IsMatch(password, @"[0-9]"))
                return (false, "Debe tener al menos un número.");
            if (!Regex.IsMatch(password, @"[^a-zA-Z0-9]"))
                return (false, "Debe tener al menos un carácter especial (ej: @, #, $).");

            return (true, "Contraseña válida.");
        }

        public static PasswordStrength GetStrength(string password)
        {
            int score = 0;
            if (password.Length >= 8) score++;
            if (password.Length >= 12) score++;
            if (Regex.IsMatch(password, @"[A-Z]")) score++;
            if (Regex.IsMatch(password, @"[0-9]")) score++;
            if (Regex.IsMatch(password, @"[^a-zA-Z0-9]")) score++;

            return score switch
            {
                <= 2 => PasswordStrength.Weak,
                <= 3 => PasswordStrength.Medium,
                <= 4 => PasswordStrength.Strong,
                _    => PasswordStrength.VeryStrong
            };
        }
    }

    public enum PasswordStrength { Weak, Medium, Strong, VeryStrong }

    // ─── Discount Calculator ─────────────────────────────────────────────────────
    public static class DiscountCalculator
    {
        public static decimal CalculateProductDiscount(Producto producto)
        {
            if (producto.EsElectronica) return producto.Precio * 0.05m;
            if (producto.Precio >= 10_000m) return producto.Precio * 0.10m;
            if (producto.PrecioOriginal.HasValue && producto.PrecioOriginal > producto.Precio)
            return producto.PrecioOriginal.Value - producto.Precio;
            return 0m;
        }

    public static string FormatDiscount(decimal percentage) =>
            percentage > 0 ? $"-{percentage:0}%" : string.Empty;

        public static string FormatPrice(decimal price) =>
            price.ToString("C0", System.Globalization.CultureInfo.CreateSpecificCulture("es-MX"));
    }

    // ─── Credit Interest Calculator ──────────────────────────────────────────────
    public static class CreditInterestCalc
    {
        /// <summary>
        /// Calculates total payment with compound interest.
        /// </summary>
        public static decimal TotalWithInterest(decimal principal, int months, double annualRate)
        {
            double r = annualRate / 12;
            double total = (double)principal * (r / (1 - Math.Pow(1 + r, -months))) * months;
            return (decimal)total;
        }

        public static decimal MonthlyPayment(decimal principal, int months, double annualRate)
        {
            double r = annualRate / 12;
            return (decimal)((double)principal * r / (1 - Math.Pow(1 + r, -months)));
        }

        public static string RateLabel(bool goodHistory) =>
            goodHistory ? "10% anual (buen historial)" : "12% anual";
    }
}
