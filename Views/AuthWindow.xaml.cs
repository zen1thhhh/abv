using System.Windows;
using ArturAyrapetyanMoneyManager.Services;
using ArturAyrapetyanMoneyManager.ViewModels;

namespace ArturAyrapetyanMoneyManager.Views
{
    public partial class AuthWindow : Window
    {
        public AuthWindow()
        {
            InitializeComponent();


            var authService = new AuthService();
            DataContext = new AuthViewModel(authService);


            PasswordBox.PasswordChanged += (s, e) =>
            {
                if (DataContext is AuthViewModel vm)
                    vm.Password = PasswordBox.Password;
            };
        }
    }
}