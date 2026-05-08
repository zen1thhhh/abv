using System;
using System.Windows;
using LurieNikitaMoneyManager.ViewModels;

namespace LurieNikitaMoneyManager.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow(int userId, string username)
        {
            InitializeComponent();
            try
            {
                // Назначаем главное окно ДО открытия
                Application.Current.MainWindow = this;
                DataContext = new MainViewModel(userId, username);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось загрузить главное окно:\n{ex.Message}",
                    "Ошибка инициализации", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}