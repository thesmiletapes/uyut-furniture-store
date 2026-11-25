using System.Windows;
using UyutFurnitureStore.Bedin.WPF.Helpers;

namespace UyutFurnitureStore.Bedin.WPF.Views;

public partial class LoginWindowBedin : Window
{
    public LoginWindowBedin()
    {
        InitializeComponent();
        UiHelper.ApplyWindowDefaults(this);
        LoginBox.Focus();
    }

    private void OnLoginClick(object sender, RoutedEventArgs e)
    {
        var login = LoginBox.Text.Trim();
        var password = PasswordBox.Password;

        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
        {
            UiHelper.ShowWarning("Введите логин и пароль.");
            return;
        }

        UiHelper.RunSafely(() =>
        {
            var user = AppSession.AuthService.Authenticate(login, password);
            if (user is null)
            {
                UiHelper.ShowError("Неверный логин или пароль.");
                PasswordBox.Clear();
                PasswordBox.Focus();
                return;
            }

            AppSession.CurrentUser = user;
            AppSession.SeedStarterCartIfEmpty();
            var main = new MainWindowBedin();
            main.Show();
            Close();
        }, "Ошибка авторизации");
    }

    private void OnRegisterClick(object sender, RoutedEventArgs e)
    {
        var reg = new RegisterWindowBedin { Owner = this };
        if (reg.ShowDialog() == true && AppSession.CurrentUser is not null)
        {
            var main = new MainWindowBedin();
            main.Show();
            Close();
        }
    }
}
