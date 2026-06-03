using SolarApp.Views;

namespace SolarApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Páginas de detalle — no están en el TabBar pero sí son navegables
            Routing.RegisterRoute("ProductDetailPage",        typeof(ProductDetailPage));
            Routing.RegisterRoute("CheckoutPage",             typeof(CheckoutPage));
            Routing.RegisterRoute("PaymentPage",              typeof(PaymentPage));
            Routing.RegisterRoute("OrderTrackingPage",        typeof(OrderTrackingPage));
            
        }
    }
}
