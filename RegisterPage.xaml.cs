using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace kursovay
{
    public partial class RegisterPage : Page
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            // Устанавливаем дату по умолчанию
            dpBirthDate.SelectedDate = DateTime.Now.AddYears(-18); // 18 лет назад
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверка заполнения полей
                if (string.IsNullOrEmpty(txtName.Text) ||
                    string.IsNullOrEmpty(txtEmail.Text) ||
                    string.IsNullOrEmpty(txtPhone.Text) ||
                    string.IsNullOrEmpty(txtPassword.Password) ||
                    string.IsNullOrEmpty(txtConfirmPassword.Password))
                {
                    MessageBox.Show("Заполните все поля!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Проверка пароля
                if (txtPassword.Password != txtConfirmPassword.Password)
                {
                    MessageBox.Show("Пароли не совпадают!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Проверка длины пароля
                if (txtPassword.Password.Length < 3)
                {
                    MessageBox.Show("Пароль должен быть не менее 3 символов!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Проверка email
                if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
                {
                    MessageBox.Show("Введите корректный email!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Проверка телефона (простая)
                if (txtPhone.Text.Length < 10)
                {
                    MessageBox.Show("Введите корректный телефон!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Для теста - просто показываем сообщение об успехе
                MessageBox.Show($"Регистрация прошла успешно!\n\nИмя: {txtName.Text}\nEmail: {txtEmail.Text}\nТелефон: {txtPhone.Text}",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                // Переходим на страницу входа
                NavigationService.Navigate(new LoginPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoginLink_MouseDown(object sender, MouseButtonEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }
    }
}