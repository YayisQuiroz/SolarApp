using System;
using System.Collections.Generic;
using System.Text;
using SolarApp.Services;
using System.Windows.Input;

namespace SolarApp.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly IAuthService _authService;

        // ── Propiedades bound al formulario ───────────────────────────────────────
        private string _email = string.Empty;
        public string Email
        {
            get => _email;
            set { SetProperty(ref _email, value); ClearError(); }
        }

        private string _password = string.Empty;
        public string Password
        {
            get => _password;
            set { SetProperty(ref _password, value); ClearError(); }
        }

        // ── Comandos ──────────────────────────────────────────────────────────────
        public ICommand LoginCommand { get; }
        public ICommand GoToRegisterCommand { get; }
        public ICommand GoToRecoverCommand { get; }
        public ICommand ContinueAsGuestCommand { get; }

        public LoginViewModel(IAuthService authService)
        {
            _authService = authService;
            Title = "Iniciar Sesión";

            LoginCommand = CreateCommand(LoginAsync);
            GoToRegisterCommand = CreateCommand(() => GoToAsync("//RegisterPage"));
            GoToRecoverCommand = CreateCommand(() => GoToAsync("//RecoverPasswordPage"));
            ContinueAsGuestCommand = CreateCommand(() => GoToAsync("//CatalogPage"));
        }

        private async Task LoginAsync()
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                SetError("Ingresa tu correo y contraseña.");
                return;
            }

            IsBusy = true;
            ClearError();
            try
            {
                var cliente = await _authService.IniciarSesionAsync(Email, Password);
                if (cliente is null)
                {
                    SetError("Correo o contraseña incorrectos.");
                    return;
                }
                await GoToAsync("//CatalogPage");
            }
            catch (Exception ex)
            {
                SetError($"Error al iniciar sesión: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
