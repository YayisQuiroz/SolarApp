using Microsoft.Extensions.Logging;
using SolarApp.Services;
using SolarApp.ViewModels;
using SolarApp.Views;

namespace SolarApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf",   "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf",  "OpenSansSemibold");
                });

            // ── Servicios Mock ────────────────────────────────────────────────────
            // Singleton: un solo carrito / auth en toda la sesión de la app
            builder.Services.AddSingleton<IAuthService,     MockAuthService>();
            builder.Services.AddSingleton<ICarritoService,  MockCarritoService>();
            builder.Services.AddSingleton<ICatalogoService, MockCatalogoService>();
            builder.Services.AddSingleton<IClienteService,  MockClienteService>();
            builder.Services.AddSingleton<ICreditoService,  MockCreditoService>();
            builder.Services.AddSingleton<IEnvioService,    MockEnvioService>();
            builder.Services.AddSingleton<IOrdenService,    MockOrdenService>();
            builder.Services.AddSingleton<IPagoService,     MockPagoService>();

            // ── ViewModels ────────────────────────────────────────────────────────
            // Transient: nueva instancia cada vez que se navega a la página
            builder.Services.AddTransient<SplashViewModel>();
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<RegisterViewModel>();
            builder.Services.AddTransient<RecoverPasswordViewModel>();
            builder.Services.AddTransient<CatalogViewModel>();
            builder.Services.AddTransient<ProductDetailViewModel>();
            builder.Services.AddTransient<CartViewModel>();
            builder.Services.AddTransient<CheckoutViewModel>();
            builder.Services.AddTransient<PaymentViewModel>();
            builder.Services.AddTransient<PurchaseConfirmationViewModel>();
            builder.Services.AddTransient<PurchaseHistoryViewModel>();
            builder.Services.AddTransient<OrderTrackingViewModel>();
            builder.Services.AddTransient<ProfileViewModel>();
            builder.Services.AddTransient<PromotionsViewModel>();
            builder.Services.AddTransient<CreditViewModel>();


            // ── Views ─────────────────────────────────────────────────────────────
            builder.Services.AddTransient<SplashPage>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<RecoverPasswordPage>();
            builder.Services.AddTransient<CatalogPage>();
            builder.Services.AddTransient<ProductDetailPage>();
            builder.Services.AddTransient<CartPage>();
            builder.Services.AddTransient<CheckoutPage>();
            builder.Services.AddTransient<PaymentPage>();
            builder.Services.AddTransient<PurchaseConfirmationPage>();
            builder.Services.AddTransient<PurchaseHistoryPage>();
            builder.Services.AddTransient<OrderTrackingPage>();
            builder.Services.AddTransient<ProfilePage>();
            builder.Services.AddTransient<PromotionsPage>();
            builder.Services.AddTransient<CreditPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
