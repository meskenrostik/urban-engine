using System;
using System.Windows;
using System.Windows.Controls;

namespace kursovay
{
    public partial class RestaurantPage : Page
    {
        public RestaurantPage()
        {
            InitializeComponent();
        }

        // Добавьте этот метод
        private void btnBookTable_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверяем, авторизован ли пользователь
                if (string.IsNullOrEmpty(MainWindow.CurrentUser))
                {
                    MessageBox.Show("Для бронирования столика необходимо войти в систему!",
                        "Требуется авторизация",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    // Переходим на страницу входа
                    NavigationService.Navigate(new LoginPage());
                    return;
                }

                // Если пользователь авторизован
                MessageBox.Show("Спасибо за бронирование!\n\nНаш администратор свяжется с вами в ближайшее время для подтверждения.",
                    "Заявка отправлена",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
