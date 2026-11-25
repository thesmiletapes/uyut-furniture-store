using System.Windows;
using UyutFurnitureStore.Bedin.WPF.Helpers;

namespace UyutFurnitureStore.Bedin.WPF.Views;

public partial class ProfileWindowBedin : Window
{
    public ProfileWindowBedin()
    {
        InitializeComponent();
        UiHelper.ApplyWindowDefaults(this);

        var user = AppSession.CurrentUser;
        if (user is null) return;

        LoginBox.Text = user.Login;
        FullNameBox.Text = user.FullName;
        PhoneBox.Text = user.Phone;
        RoleBadgeText.Text = user.RoleDisplay;

        UiHelper.RunSafely(() =>
        {
            var orders = AppSession.OrderService.GetByUser(user.Id);
            var sum = orders.Sum(o => o.TotalAmount);
            StatsText.Text = $"Оформлено заказов: {orders.Count} · На сумму: {sum:N0} ₽";
        });
    }

    private void OnSaveClick(object sender, RoutedEventArgs e)
    {
        if (AppSession.CurrentUser is null) return;

        UiHelper.RunSafely(() =>
        {
            var updated = AppSession.AuthService.UpdateProfile(
                AppSession.CurrentUser.Id,
                FullNameBox.Text,
                PhoneBox.Text,
                NewPasswordBox.Password);

            AppSession.CurrentUser = updated;
            UiHelper.ShowInfo("Данные профиля сохранены.");
            Close();
        }, "Ошибка обновления профиля");
    }
}
