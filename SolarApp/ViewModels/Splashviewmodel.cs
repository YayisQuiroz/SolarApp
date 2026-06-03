using System;
using System.Collections.Generic;
using System.Text;
using SolarApp.Services;
using System.Windows.Input;

namespace SolarApp.ViewModels
{
    public class SplashViewModel : BaseViewModel
    {
        private readonly IAuthService _authService;

        public ICommand GoToLoginCommand { get; }
        public ICommand GoToRegisterCommand { get; }
        public ICommand ContinueAsGuestCommand { get; }

        public SplashViewModel(IAuthService authService)
        {
            _authService = authService;

            GoToLoginCommand = CreateCommand(GoToLoginAsync);
            GoToRegisterCommand = CreateCommand(GoToRegisterAsync);
            ContinueAsGuestCommand = CreateCommand(ContinueAsGuestAsync);
        }

        private Task GoToLoginAsync() => GoToAsync("//LoginPage");
        private Task GoToRegisterAsync() => GoToAsync("//RegisterPage");
        private Task ContinueAsGuestAsync() => GoToAsync("//CatalogPage");
    }
}