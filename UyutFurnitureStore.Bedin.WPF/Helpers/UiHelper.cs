using System.Windows;

namespace UyutFurnitureStore.Bedin.WPF.Helpers;

/// <summary>
/// Единые диалоги сообщений, безопасное выполнение и базовая настройка окон.
/// </summary>
public static class UiHelper
{
    public static void ShowError(string message, string title = "Ошибка")
        => MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);

    public static void ShowWarning(string message, string title = "Внимание")
        => MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Warning);

    public static void ShowInfo(string message, string title = "Магазин мебели «Уют»")
        => MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);

    public static bool Confirm(string message, string title = "Подтверждение")
        => MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;

    public static bool RunSafely(Action action, string? errorPrefix = null)
    {
        try
        {
            action();
            return true;
        }
        catch (Exception ex)
        {
            var msg = string.IsNullOrWhiteSpace(errorPrefix) ? ex.Message : $"{errorPrefix}: {ex.Message}";
            ShowError(msg);
            return false;
        }
    }

    public static void ApplyWindowDefaults(Window window)
    {
        var icon = ImageHelper.TryLoadWindowIcon();
        if (icon is not null)
            window.Icon = icon;
    }
}
