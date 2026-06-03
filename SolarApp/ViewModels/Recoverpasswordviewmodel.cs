using System;
using System.Collections.Generic;
using System.Text;
using SolarApp.Services;
using System.Windows.Input;

namespace SolarApp.ViewModels
{
    public class RecoverPasswordViewModel : BaseViewModel
    {
        private readonly IAuthService _authService;

        private string _email = string.Empty;
        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        private bool _emailSent;
        public bool EmailSent
        {
            get => _emailSent;
            set => SetProperty(ref _emailSent, value);
        }

        public ICommand SendLinkCommand { get; }
        public ICommand GoBackCommand { get; }

        public RecoverPasswordViewModel(IAuthService authService)
        {
            _authService = authService;
            Title = "Recuperar Contraseña";

            SendLinkCommand = CreateCommand(SendLinkAsync);
            GoBackCommand = CreateCommand(GoBackAsync);
        }

        private async Task SendLinkAsync()
        {
            if (string.IsNullOrWhiteSpace(Email))
            {
                SetError("Ingresa tu correo electrónico.");
                return;
            }

            IsBusy = true;
            ClearError();
            try
            {
                await _authService.EnviarRecuperacionAsync(Email);
                EmailSent = true;
            }
            catch (Exception ex)
            {
                SetError($"Error: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
