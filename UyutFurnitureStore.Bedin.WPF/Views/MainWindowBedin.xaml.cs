using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using UyutFurnitureStore.Bedin.WPF.Helpers;
using UyutFurnitureStore.Bedin.WPF.Models;

namespace UyutFurnitureStore.Bedin.WPF.Views;

public partial class MainWindowBedin : Window
{
    private bool _isInitialized;

    public MainWindowBedin()
    {
        InitializeComponent();
        UiHelper.ApplyWindowDefaults(this);
        UiHelper.AttachDigitsOnly(MaxWidthBox, MaxDepthBox, MaxPriceBox);
        BindHeaderUser();
        LoadCategories();
        _isInitialized = true;
        LoadProducts();
        UpdateCartBadge();
    }

    private void BindHeaderUser()
    {
        var user = AppSession.CurrentUser;
        UserNameText.Text = user?.FullName ?? "Гость";
        UserRoleText.Text = user?.RoleDisplay ?? "Клиент";
        AdminButton.Visibility = user?.IsAdmin == true ? Visibility.Visible : Visibility.Collapsed;
    }

    private void LoadCategories()
    {
        UiHelper.RunSafely(() =>
        {
            var categories = new List<Category>
            {
                new() { Id = 0, Name = "Все категории" }
            };
            categories.AddRange(AppSession.CategoryService.GetAll());
            CategoryBox.ItemsSource = categories;
            CategoryBox.SelectedIndex = 0;
        }, "Ошибка загрузки категорий");
    }

    private void LoadProducts()
    {
        if (!_isInitialized) return;

        UiHelper.RunSafely(() =>
        {
            var category = CategoryBox.SelectedItem as Category;
            int? categoryId = category is { Id: > 0 } ? category.Id : null;
            var maxW = ParseOptionalInt(MaxWidthBox.Text);
            var maxD = ParseOptionalInt(MaxDepthBox.Text);
            var maxPrice = ParseOptionalDecimal(MaxPriceBox.Text);
            var onlyStock = InStockCheck.IsChecked == true;

            var products = AppSession.ProductService.GetFiltered(
                SearchBox.Text, categoryId, maxW, maxD, maxPrice, onlyStock);

            ProductsItems.ItemsSource = products;
            CountText.Text = $"Найдено моделей: {products.Count}";
            EmptyStateText.Visibility = products.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }, "Ошибка загрузки каталога");
    }

    private void UpdateCartBadge()
        => CartButton.Content = $"Корзина ({AppSession.CartCount})";

    private static int? ParseOptionalInt(string text)
        => int.TryParse(text.Trim(), out var v) && v > 0 ? v : null;

    private static decimal? ParseOptionalDecimal(string text)
        => decimal.TryParse(text.Trim(), out var v) && v > 0 ? v : null;

    private void OnFilterChanged(object sender, RoutedEventArgs e) => LoadProducts();

    private void OnFilterChanged(object sender, TextChangedEventArgs e) => LoadProducts();

    private void OnFilterChanged(object sender, SelectionChangedEventArgs e) => LoadProducts();

    private void OnRoomFitToggleChanged(object sender, RoutedEventArgs e)
    {
        RoomFitPanel.Visibility = RoomFitToggle.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        if (RoomFitToggle.IsChecked != true)
        {
            MaxWidthBox.Clear();
            MaxDepthBox.Clear();
            MaxPriceBox.Clear();
            InStockCheck.IsChecked = false;
            LoadProducts();
        }
    }

    private void OnResetFiltersClick(object sender, RoutedEventArgs e)
    {
        _isInitialized = false;
        SearchBox.Clear();
        CategoryBox.SelectedIndex = 0;
        MaxWidthBox.Clear();
        MaxDepthBox.Clear();
        MaxPriceBox.Clear();
        InStockCheck.IsChecked = false;
        _isInitialized = true;
        LoadProducts();
    }

    private void OnCardImageClick(object sender, MouseButtonEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is Product product)
            OpenDetails(product);
    }

    private void OnDetailsClick(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is Product product)
            OpenDetails(product);
    }

    private void OpenDetails(Product product)
    {
        var details = new ProductDetailsWindowBedin(product) { Owner = this };
        details.ShowDialog();
        UpdateCartBadge();
    }

    private void OnAddToCartClick(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is not Product product) return;

        if (!product.IsInStock)
        {
            UiHelper.ShowWarning("Этого товара сейчас нет в наличии на складе.");
            return;
        }

        AppSession.AddToCart(product, 1);
        UpdateCartBadge();
        UiHelper.ShowInfo($"«{product.Name}» добавлен в корзину.");
    }

    private void OnCartClick(object sender, RoutedEventArgs e)
    {
        var cart = new CartWindowBedin { Owner = this };
        cart.ShowDialog();
        UpdateCartBadge();
        LoadProducts();
    }

    private void OnHistoryClick(object sender, RoutedEventArgs e)
    {
        var history = new HistoryWindowBedin { Owner = this };
        history.ShowDialog();
    }

    private void OnProfileClick(object sender, RoutedEventArgs e)
    {
        var profile = new ProfileWindowBedin { Owner = this };
        profile.ShowDialog();
        BindHeaderUser();
    }

    private void OnAdminClick(object sender, RoutedEventArgs e)
    {
        var admin = new AdminWindowBedin { Owner = this };
        admin.ShowDialog();
        LoadProducts();
    }

    private void OnLogoutClick(object sender, RoutedEventArgs e)
    {
        AppSession.SignOut();
        var login = new LoginWindowBedin();
        login.Show();
        Close();
    }
}
