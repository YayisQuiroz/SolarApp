using System;
using System.Collections.Generic;
using System.Text;
using SolarApp.Helpers;
using SolarApp.Services;
using System.Windows.Input;

namespace SolarApp.ViewModels
{
    public class RegisterViewModel : BaseViewModel
    {
        private readonly IAuthService _authService;

        // ── Campos del formulario ─────────────────────────────────────────────────
        private string _fullName = string.Empty;
        public string FullName
        {
            get => _fullName;
            set => SetProperty(ref _fullName, value);
        }

        private string _email = string.Empty;
        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        private string _password = string.Empty;
        public string Password
        {
            get => _password;
            set
            {
                SetProperty(ref _password, value);
                EvaluatePasswordRules(value);
                OnPropertyChanged(nameof(IsFormValid));
            }
        }

        private string _confirmPassword = string.Empty;
        public string ConfirmPassword
        {
            get => _confirmPassword;
            set
            {
                SetProperty(ref _confirmPassword, value);
                OnPropertyChanged(nameof(IsFormValid));
            }
        }

        // ── Reglas de contraseña (texto + color) ──────────────────────────────────
        public string Rule_Length { get; private set; } = "○  8–16 caracteres, sin espacios";
        public string Rule_Upper { get; private set; } = "○  Al menos una mayúscula";
        public string Rule_Lower { get; private set; } = "○  Al menos una minúscula";
        public string Rule_Number { get; private set; } = "○  Al menos un número";
        public string Rule_Special { get; private set; } = "○  Al menos un carácter especial (!@#$%)";

        public Color Rule_LengthColor { get; private set; } = Colors.Gray;
        public Color Rule_UpperColor { get; private set; } = Colors.Gray;
        public Color Rule_LowerColor { get; private set; } = Colors.Gray;
        public Color Rule_NumberColor { get; private set; } = Colors.Gray;
        public Color Rule_SpecialColor { get; private set; } = Colors.Gray;

        private static readonly Color _ok = Color.FromArgb("#2E7D32");
        private static readonly Color _fail = Colors.Gray;

        // ── Formulario válido cuando pasa todas las reglas y confirma contraseña ──
        public bool IsFormValid =>
            !string.IsNullOrWhiteSpace(FullName) &&
            !string.IsNullOrWhiteSpace(Email) &&
            PasswordValidator.Validate(Password).IsValid &&
            Password == ConfirmPassword;

        // ── Comandos ──────────────────────────────────────────────────────────────
        public ICommand RegisterCommand { get; }
        public ICommand GoToLoginCommand { get; }
        public ICommand GoBackCommand { get; }

        public RegisterViewModel(IAuthService authService)
        {
            _authService = authService;
            Title = "Crear Cuenta";

            RegisterCommand = CreateCommand(RegisterAsync);
            GoToLoginCommand = CreateCommand(() => GoToAsync("//LoginPage"));
            GoBackCommand = CreateCommand(GoBackAsync);
        }

        private void EvaluatePasswordRules(string pwd)
        {
            bool len = pwd.Length >= 8 && pwd.Length <= 16 && !pwd.Contains(' ');
            bool up = pwd.Any(char.IsUpper);
            bool low = pwd.Any(char.IsLower);
            bool num = pwd.Any(char.IsDigit);
            bool spec = pwd.Any(c => !char.IsLetterOrDigit(c));

            Rule_LengthColor = len ? _ok : _fail;
            Rule_UpperColor = up ? _ok : _fail;
            Rule_LowerColor = low ? _ok : _fail;
            Rule_NumberColor = num ? _ok : _fail;
            Rule_SpecialColor = spec ? _ok : _fail;

            Rule_Length = $"{(len ? "✓" : "○")}  8–16 caracteres, sin espacios";
            Rule_Upper = $"{(up ? "✓" : "○")}  Al menos una mayúscula";
            Rule_Lower = $"{(low ? "✓" : "○")}  Al menos una minúscula";
            Rule_Number = $"{(num ? "✓" : "○")}  Al menos un número";
            Rule_Special = $"{(spec ? "✓" : "○")}  Al menos un carácter especial (!@#$%)";

            OnPropertyChanged(nameof(Rule_Length));
            OnPropertyChanged(nameof(Rule_Upper));
            OnPropertyChanged(nameof(Rule_Lower));
            OnPropertyChanged(nameof(Rule_Number));
            OnPropertyChanged(nameof(Rule_Special));
            OnPropertyChanged(nameof(Rule_LengthColor));
            OnPropertyChanged(nameof(Rule_UpperColor));
            OnPropertyChanged(nameof(Rule_LowerColor));
            OnPropertyChanged(nameof(Rule_NumberColor));
            OnPropertyChanged(nameof(Rule_SpecialColor));
        }

        private async Task RegisterAsync()
        {
            if (!IsFormValid) return;
            IsBusy = true;
            ClearError();
            try
            {
                var parts = FullName.Trim().Split(' ', 2);
                string nombre = parts[0];
                string apellido = parts.Length > 1 ? parts[1] : string.Empty;

                await _authService.RegistrarAsync(nombre, apellido, Email, Password);
                await GoToAsync("//CatalogPage");
            }
            catch (Exception ex)
            {
                SetError($"Error al registrar: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
