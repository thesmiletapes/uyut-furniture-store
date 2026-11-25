using System.Windows;
using UyutFurnitureStore.Bedin.WPF.Helpers;

namespace UyutFurnitureStore.Bedin.WPF.Views;

public partial class RegisterWindowBedin : Window
{
    public RegisterWindowBedin()
    {
        InitializeComponent();
        UiHelper.ApplyWindowDefaults(this);
        FullNameBox.Focus();
    }

    private void OnRegisterSubmit(object sender, RoutedEventArgs e)
    {
        var fullName = FullNameBox.Text.Trim();
        var login = LoginBox.Text.Trim();
        var phone = PhoneBox.Text.Trim();
        var password = PasswordBox.Password;
        var confirm = ConfirmBox.Password;

        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
        {
            UiHelper.ShowWarning("Заполните обязательные поля: ФИО, логин и пароль.");
            return;
        }

        if (password != confirm)
        {
            UiHelper.ShowWarning("Пароли не совпадают.");
            return;
        }

        UiHelper.RunSafely(() =>
        {
            var created = AppSession.AuthService.Register(login, password, fullName, phone);
            AppSession.CurrentUser = created;
            UiHelper.ShowInfo($"Аккаунт «{created.Login}» успешно создан.");
            DialogResult = true;
            Close();
        }, "Ошибка регистрации");
    }
}
