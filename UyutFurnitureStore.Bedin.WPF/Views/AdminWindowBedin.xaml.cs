using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using UyutFurnitureStore.Bedin.WPF.Helpers;
using UyutFurnitureStore.Bedin.WPF.Models;
using UyutFurnitureStore.Bedin.WPF.Services;

namespace UyutFurnitureStore.Bedin.WPF.Views;

public partial class AdminWindowBedin : Window
{
    public AdminWindowBedin()
    {
        InitializeComponent();
        UiHelper.ApplyWindowDefaults(this);

        if (AppSession.CurrentUser?.IsAdmin != true)
        {
            UiHelper.ShowError("Доступ разрешен только администратору.");
            Close();
            return;
        }

        StatusCombo.ItemsSource = OrderService.AllowedStatuses;
        StatusCombo.SelectedIndex = 0;

        LoadProducts();
        LoadOrders();
    }

    private void LoadProducts()
    {
        UiHelper.RunSafely(() =>
        {
            ProductsGrid.ItemsSource = AppSession.ProductService.GetFiltered(
                AdminSearchBox.Text, null, null, null, null, false);
        }, "Ошибка загрузки товаров");
    }

    private void LoadOrders()
    {
        UiHelper.RunSafely(() =>
        {
            OrdersGrid.ItemsSource = AppSession.OrderService.GetAllForAdmin();
        }, "Ошибка загрузки заказов");
    }

    private void OnSearchChanged(object sender, TextChangedEventArgs e) => LoadProducts();

    private void OnRefreshProductsClick(object sender, RoutedEventArgs e) => LoadProducts();

    private void OnAddProductClick(object sender, RoutedEventArgs e)
    {
        var edit = new ProductEditWindowBedin { Owner = this };
        if (edit.ShowDialog() == true)
            LoadProducts();
    }

    private void OnEditProductClick(object sender, RoutedEventArgs e) => EditSelectedProduct();

    private void OnProductsDoubleClick(object sender, MouseButtonEventArgs e) => EditSelectedProduct();

    private void EditSelectedProduct()
    {
        if (ProductsGrid.SelectedItem is not Product selected)
        {
            UiHelper.ShowWarning("Выберите товар в таблице.");
            return;
        }

        var edit = new ProductEditWindowBedin(selected) { Owner = this };
        if (edit.ShowDialog() == true)
            LoadProducts();
    }

    private void OnDeleteProductClick(object sender, RoutedEventArgs e)
    {
        if (ProductsGrid.SelectedItem is not Product selected)
        {
            UiHelper.ShowWarning("Выберите товар для удаления.");
            return;
        }

        if (!UiHelper.Confirm($"Удалить «{selected.Name}» из каталога?"))
            return;

        UiHelper.RunSafely(() =>
        {
            AppSession.ProductService.Delete(selected.Id);
            LoadProducts();
            UiHelper.ShowInfo("Товар удален.");
        }, "Не удалось удалить товар");
    }

    private void OnUpdateOrderStatusClick(object sender, RoutedEventArgs e)
    {
        if (OrdersGrid.SelectedItem is not OrderRecord order)
        {
            UiHelper.ShowWarning("Выберите заказ в таблице.");
            return;
        }

        if (StatusCombo.SelectedItem is not string status) return;

        UiHelper.RunSafely(() =>
        {
            AppSession.OrderService.UpdateStatus(order.Id, status);
            LoadOrders();
            UiHelper.ShowInfo($"Статус заказа №{order.Id} изменен на «{status}».");
        }, "Ошибка смены статуса");
    }
}
