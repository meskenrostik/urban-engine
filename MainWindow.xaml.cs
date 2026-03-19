using System;
using System.Windows;
using System.Windows.Controls;

namespace kursovay
{
    public partial class MainWindow : Window
    {
        // Для хранения информации о текущем пользователе
        public static string CurrentUser { get; set; } = "";

        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new HomePage());
        }

        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button button = sender as Button;
                string pageName = button.Tag.ToString();

                switch (pageName)
                {
                    case "HomePage":
                        MainFrame.Navigate(new HomePage());
                        break;
                    case "AttractionsPage":
                        MainFrame.Navigate(new AttractionsPage());
                        break;
                    case "BowlingPage":
                        MainFrame.Navigate(new BowlingPage());
                        break;
                    case "KaraokePage":
                        MainFrame.Navigate(new KaraokePage());
                        break;
                    case "RestaurantPage":
                        MainFrame.Navigate(new RestaurantPage());
                        break;
                    case "KidsPage":
                        MainFrame.Navigate(new KidsPage());
                        break;
                    case "EventsPage":
                        MainFrame.Navigate(new EventsPage());
                        break;
                    case "ContactsPage":
                        MainFrame.Navigate(new ContactsPage());
                        break;
                    case "LoginPage":
                        MainFrame.Navigate(new LoginPage());
                        break;
                    case "RegisterPage":
                        MainFrame.Navigate(new RegisterPage());
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}