using System;
using System.Windows;
using System.Windows.Controls;

namespace kursovay
{
    public partial class BowlingPage : Page
    {
        public BowlingPage()
        {
            InitializeComponent();
        }

        private void btnBookBowling_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(MainWindow.CurrentUser))
            {
                MessageBox.Show("Для бронирования необходимо войти в систему!",
                    "Требуется авторизация",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                NavigationService.Navigate(new LoginPage());
                return;
            }

            string date = BookingDatePicker.SelectedDate?.ToString("dd.MM.yyyy") ?? "не выбрана";
            string time = (TimeComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "не выбрано";
            string players = (PlayersComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "не выбрано";

            MessageBox.Show($"Бронь подтверждена!\n\nДата: {date}\nВремя: {time}\nИгроков: {players}\n\nС вами свяжется администратор для подтверждения.",
                "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
