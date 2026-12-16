using System.Windows;

namespace SoundDiary
{
    // Общий базовый класс окон приложения.
    public class BaseWindow : Window
    {
        protected void ShowInfo(string message)
        {
            MessageBox.Show(message, "SoundDiary", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        protected void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        protected bool ConfirmAction(string message)
        {
            return MessageBox.Show(
                message,
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes;
        }
    }
}
