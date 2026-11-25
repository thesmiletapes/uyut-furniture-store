using System.Windows;
using UyutFurnitureStore.Bedin.WPF.Helpers;
using UyutFurnitureStore.Bedin.WPF.Models;

namespace UyutFurnitureStore.Bedin.WPF.Views;

public partial class CartWindowBedin : Window
{
    public CartWindowBedin()
    {
        InitializeComponent();
        UiHelper.ApplyWindowDefaults(this);
        CartItemsControl.ItemsSource = AppSession.Cart;
        RefreshSummary();
    }

    private void RefreshSummary()
    {
        var isEmpty = AppSession.Cart.Count == 0;
        EmptyCartText.Visibility = isEmpty ? Visibility.Visible : Visibility.Collapsed;
        CheckoutButton.IsEnabled = !isEmpty;
        TotalText.Text = AppSession.CartTotalDisplay;
    }

    private void OnIncreaseClick(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is not CartItem item) return;
        if (item.Quantity < Math.Max(1, item.Product.StockQty))
            item.Quantity++;
        RefreshSummary();
    }

    private void OnDecreaseClick(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is not CartItem item) return;
        if (item.Quantity > 1)
            item.Quantity--;
        else
            AppSession.Cart.Remove(item);
        RefreshSummary();
    }

    private void OnRemoveItemClick(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is CartItem item)
            AppSession.Cart.Remove(item);
        RefreshSummary();
    }

    private void OnClearClick(object sender, RoutedEventArgs e)
    {
        if (AppSession.Cart.Count == 0) return;
        if (UiHelper.Confirm("Очистить все товары в корзине?"))
        {
            AppSession.ClearCart();
            RefreshSummary();
        }
    }

    private void OnCheckoutClick(object sender, RoutedEventArgs e)
    {
        if (AppSession.CurrentUser is null)
        {
            UiHelper.ShowError("Необходимо выполнить вход в систему.");
            return;
        }

        if (string.IsNullOrWhiteSpace(AddressBox.Text))
        {
            UiHelper.ShowWarning("Укажите адрес доставки.");
            AddressBox.Focus();
            return;
        }

        UiHelper.RunSafely(() =>
        {
            var orderId = AppSession.OrderService.CreateOrder(
                AppSession.CurrentUser.Id,
                AddressBox.Text,
                CommentBox.Text,
                AppSession.Cart.ToList());

            AppSession.ClearCart();
            RefreshSummary();
            UiHelper.ShowInfo($"Заказ №{orderId} успешно оформлен! Вы можете отслеживать его в разделе «Мои заказы».");
            Close();
        }, "Ошибка оформления заказа");
    }
}
