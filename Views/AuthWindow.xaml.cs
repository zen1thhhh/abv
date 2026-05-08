using System.Windows;
using LurieNikitaMoneyManager.Services;
using LurieNikitaMoneyManager.ViewModels;

namespace LurieNikitaMoneyManager.Views
{
    public partial class AuthWindow : Window
    {
        public AuthWindow()
        {
            InitializeComponent();

            // ✅ Создаём сервисы и ViewModel
            var authService = new AuthService();
            DataContext = new AuthViewModel(authService);

            // ✅ Синхронизация пароля: UI -> ViewModel
            PasswordBox.PasswordChanged += (s, e) =>
            {
                if (DataContext is AuthViewModel vm)
                    vm.Password = PasswordBox.Password;
            };
        }
    }
}