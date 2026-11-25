using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using UyutFurnitureStore.Bedin.WPF.Helpers;

namespace UyutFurnitureStore.Bedin.WPF.Views.Controls;

public partial class BrandLogoControl : UserControl
{
    public bool LightText
    {
        get => (bool)GetValue(LightTextProperty);
        set => SetValue(LightTextProperty, value);
    }

    public static readonly DependencyProperty LightTextProperty =
        DependencyProperty.Register(nameof(LightText), typeof(bool), typeof(BrandLogoControl),
            new PropertyMetadata(false, OnLightTextChanged));

    public BrandLogoControl()
    {
        InitializeComponent();
        var logo = ImageHelper.LoadLogoPng();
        if (logo is not null)
        {
            LogoImage.Source = logo;
            LogoImage.Visibility = Visibility.Visible;
            LogoFallback.Visibility = Visibility.Collapsed;
        }
    }

    private static void OnLightTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not BrandLogoControl ctrl) return;
        var isLight = e.NewValue is true;
        ctrl.TitleText.Foreground = isLight
            ? Brushes.White
            : (Brush)ctrl.FindResource("PrimaryBrush");
        ctrl.SubtitleText.Foreground = isLight
            ? (Brush)ctrl.FindResource("SecondaryBrush")
            : (Brush)ctrl.FindResource("TextMutedBrush");
    }
}
