using System.Windows;
using System.Windows.Controls;
using UyutFurnitureStore.Bedin.WPF.Helpers;
using UyutFurnitureStore.Bedin.WPF.Models;

namespace UyutFurnitureStore.Bedin.WPF.Views;

public partial class HistoryWindowBedin : Window
{
    public HistoryWindowBedin()
    {
        InitializeComponent();
        UiHelper.ApplyWindowDefaults(this);
        LoadOrders();
    }

    private void LoadOrders()
    {
        if (AppSession.CurrentUser is null) return;

        UiHelper.RunSafely(() =>
        {
            var orders = AppSession.OrderService.GetByUser(AppSession.CurrentUser.Id);
            OrdersGrid.ItemsSource = orders;
            EmptyHistoryText.Visibility = orders.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            if (orders.Count > 0)
                OrdersGrid.SelectedIndex = 0;
        }, "Ошибка загрузки истории заказов");
    }

    private void OnOrderSelected(object sender, SelectionChangedEventArgs e)
    {
        if (OrdersGrid.SelectedItem is not OrderRecord order)
        {
            DetailsCard.Visibility = Visibility.Collapsed;
            return;
        }

        DetailsCard.Visibility = Visibility.Visible;
        SelectedOrderHeader.Text = $"Заказ №{order.Id} · {order.Status} · {order.TotalDisplay}";
        SelectedOrderItems.Text = string.Join(Environment.NewLine, order.Items.Select(i => $"• {i.SummaryLine}"));
        SelectedOrderComment.Text = string.IsNullOrWhiteSpace(order.Comment)
            ? $"Адрес: {order.DeliveryAddress}"
            : $"Адрес: {order.DeliveryAddress} · Комментарий: {order.Comment}";
    }
}
