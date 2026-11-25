using System.Windows;
using UyutFurnitureStore.Bedin.WPF.Helpers;
using UyutFurnitureStore.Bedin.WPF.Models;

namespace UyutFurnitureStore.Bedin.WPF.Views;

public partial class ProductDetailsWindowBedin : Window
{
    private readonly Product _product;
    private int _quantity = 1;

    public ProductDetailsWindowBedin(Product product)
    {
        _product = product;
        InitializeComponent();
        UiHelper.ApplyWindowDefaults(this);

        Title = $"{product.Name} - Магазин мебели «Уют»";
        ProductImage.Source = ImageHelper.LoadProductImage(product.ImagePath, product.CategoryName);
        CategoryText.Text = product.CategoryName;
        StockText.Text = product.StockDisplay;
        TitleText.Text = product.Name;
        PriceText.Text = product.PriceDisplay;
        MaterialText.Text = product.Material;
        DimensionsText.Text = $"{product.DimensionsDisplay} (Ш × Г × В)";
        DescriptionText.Text = string.IsNullOrWhiteSpace(product.Description)
            ? "Описание уточняется у менеджера."
            : product.Description;

        if (!product.IsInStock)
            AddToCartBtn.IsEnabled = false;
    }

    private void OnMinusClick(object sender, RoutedEventArgs e)
    {
        if (_quantity <= 1) return;
        _quantity--;
        QtyText.Text = _quantity.ToString();
    }

    private void OnPlusClick(object sender, RoutedEventArgs e)
    {
        if (_quantity >= Math.Max(1, _product.StockQty)) return;
        _quantity++;
        QtyText.Text = _quantity.ToString();
    }

    private void OnAddClick(object sender, RoutedEventArgs e)
    {
        AppSession.AddToCart(_product, _quantity);
        UiHelper.ShowInfo($"В корзину добавлено: «{_product.Name}» ({_quantity} шт.).");
        Close();
    }
}
