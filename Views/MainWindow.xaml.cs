using System;
using System.Windows;
using ArturAyrapetyanMoneyManager.ViewModels;

namespace ArturAyrapetyanMoneyManager.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow(int userId, string username)
        {
            InitializeComponent();
            try
            {
                Application.Current.MainWindow = this;
                DataContext = new MainViewModel(userId, username);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось загрузить главное окно:\n{ex.Message}",
                    "Ошибка инициализации", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Minimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}