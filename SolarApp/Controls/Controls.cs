using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using SolarApp.Models;
using System.Collections.Generic;
using System.Windows.Input;

namespace SolarApp.Controls
{
    // ─── PriceLabel ──────────────────────────────────────────────────────────────
    public class PriceLabel : Label
    {
        public static readonly BindableProperty PriceProperty =
            BindableProperty.Create(nameof(Price), typeof(decimal), typeof(PriceLabel), 0m,
                propertyChanged: (b, o, n) => ((PriceLabel)b).UpdateText());

        public decimal Price
        {
            get => (decimal)GetValue(PriceProperty);
            set => SetValue(PriceProperty, value);
        }

        private void UpdateText() =>
            Text = Price.ToString("C0", System.Globalization.CultureInfo.CreateSpecificCulture("es-MX"));
    }

    // ─── BadgeIndicator ───────────────────────────────────────────────────────────
    // Frame eliminado — reemplazado por Border (Frame fue removido en .NET MAUI 10)
    public class BadgeIndicator : Border
    {
        public static readonly BindableProperty CountProperty =
            BindableProperty.Create(nameof(Count), typeof(int), typeof(BadgeIndicator), 0,
                propertyChanged: (b, o, n) => ((BadgeIndicator)b).UpdateBadge());

        public int Count
        {
            get => (int)GetValue(CountProperty);
            set => SetValue(CountProperty, value);
        }

        private readonly Label _label;

        public BadgeIndicator()
        {
            WidthRequest  = 20;
            HeightRequest = 20;
            Padding       = new Thickness(0);
            StrokeThickness = 0;
            BackgroundColor = Color.FromArgb("#C62828");
            StrokeShape   = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(10) };
            IsVisible     = false;

            _label = new Label
            {
                FontSize         = 10,
                TextColor        = Colors.White,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions   = LayoutOptions.Center,
                FontAttributes   = FontAttributes.Bold
            };
            Content = _label;
        }

        private void UpdateBadge()
        {
            IsVisible  = Count > 0;
            _label.Text = Count > 99 ? "99+" : Count.ToString();
        }
    }

    // ─── StatusTracker ────────────────────────────────────────────────────────────
    public class StatusTracker : ContentView
    {
        public static readonly BindableProperty CurrentStepProperty =
            BindableProperty.Create(nameof(CurrentStep), typeof(int), typeof(StatusTracker), 0,
                propertyChanged: (b, o, n) => ((StatusTracker)b).Build());

        public static readonly BindableProperty StepsProperty =
            BindableProperty.Create(nameof(Steps), typeof(IList<string>), typeof(StatusTracker), null,
                propertyChanged: (b, o, n) => ((StatusTracker)b).Build());

        public int CurrentStep
        {
            get => (int)GetValue(CurrentStepProperty);
            set => SetValue(CurrentStepProperty, value);
        }

        public IList<string>? Steps
        {
            get => (IList<string>?)GetValue(StepsProperty);
            set => SetValue(StepsProperty, value);
        }

        private void Build()
        {
            if (Steps is null) return;
            var layout = new HorizontalStackLayout { Spacing = 0 };

            for (int i = 0; i < Steps.Count; i++)
            {
                bool done   = i <= CurrentStep;
                bool active = i == CurrentStep;

                // Border reemplaza a Frame
                var circle = new Border
                {
                    WidthRequest    = 32,
                    HeightRequest   = 32,
                    StrokeThickness = 0,
                    Padding         = new Thickness(0),
                    BackgroundColor = done ? Color.FromArgb("#D4A017") : Color.FromArgb("#E0D8CC"),
                    StrokeShape     = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(16) },
                    Content         = new Label
                    {
                        Text              = done && !active ? "✓" : (i + 1).ToString(),
                        TextColor         = done ? Colors.White : Color.FromArgb("#9E9E9E"),
                        HorizontalOptions = LayoutOptions.Center,
                        VerticalOptions   = LayoutOptions.Center,
                        FontSize          = 12,
                        FontAttributes    = FontAttributes.Bold
                    }
                };

                layout.Add(circle);

                if (i < Steps.Count - 1)
                {
                    layout.Add(new BoxView
                    {
                        HeightRequest   = 2,
                        WidthRequest    = 40,
                        VerticalOptions = LayoutOptions.Center,
                        Color           = i < CurrentStep ? Color.FromArgb("#D4A017") : Color.FromArgb("#E0D8CC")
                    });
                }
            }
            Content = layout;
        }
    }

    // ─── DiscountBanner ───────────────────────────────────────────────────────────
    // Frame → Border
    public class DiscountBanner : Border
    {
        public static readonly BindableProperty MessageProperty =
            BindableProperty.Create(nameof(Message), typeof(string), typeof(DiscountBanner), string.Empty,
                propertyChanged: (b, o, n) => ((DiscountBanner)b).UpdateMessage());

        public string Message
        {
            get => (string)GetValue(MessageProperty);
            set => SetValue(MessageProperty, value);
        }

        private readonly Label _label;

        public DiscountBanner()
        {
            BackgroundColor = Color.FromArgb("#FFF8E1");
            Stroke          = new SolidColorBrush(Color.FromArgb("#D4A017"));
            StrokeThickness = 1;
            StrokeShape     = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(10) };
            Padding         = new Thickness(12, 8);

            _label = new Label
            {
                TextColor      = Color.FromArgb("#B8880F"),
                FontSize       = 13,
                FontAttributes = FontAttributes.Bold
            };
            Content = _label;
        }

        private void UpdateMessage() => _label.Text = Message;
    }
}
