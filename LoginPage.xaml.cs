using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace kursovay
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string email = txtEmail.Text.Trim();
                string password = txtPassword.Password;

                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Заполните все поля!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Для теста без базы данных
                if (email == "test@test.com" && password == "123")
                {
                    MainWindow.CurrentUser = "Тестовый пользователь";
                    MessageBox.Show("Добро пожаловать, Тестовый пользователь!", "Успешный вход",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    NavigationService.Navigate(new HomePage());
                }
                else
                {
                    MessageBox.Show("Неверный email или пароль!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RegisterLink_MouseDown(object sender, MouseButtonEventArgs e)
        {
            NavigationService.Navigate(new RegisterPage());
        }
    }
}