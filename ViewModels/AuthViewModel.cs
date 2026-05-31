using ArturAyrapetyanMoneyManager.Services;
using ArturAyrapetyanMoneyManager.Views;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace ArturAyrapetyanMoneyManager.ViewModels
{
    public class AuthViewModel : BaseViewModel
    {
        private readonly IAuthService _authService;

        private string _username = string.Empty;
        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(); UpdateCanExecute(); }
        }

        private string _password = string.Empty;
        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); UpdateCanExecute(); }
        }

        private string _email = string.Empty;
        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        private bool _isLoginMode = true;
        public bool IsLoginMode
        {
            get => _isLoginMode;
            set { _isLoginMode = value; OnPropertyChanged(); UpdateCanExecute(); }
        }

        private string _statusMessage = string.Empty;
        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(); }
        }

        private bool _canExecute = false;
        public bool CanExecute
        {
            get => _canExecute;
            set
            {
                if (_canExecute != value)
                {
                    _canExecute = value;
                    OnPropertyChanged();
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public ICommand MainAuthCommand { get; }
        public ICommand ToggleModeCommand { get; }

        public AuthViewModel(IAuthService authService)
        {
            _authService = authService;
            MainAuthCommand = new RelayCommand(_ => ExecuteAuth(), _ => CanExecute);
            ToggleModeCommand = new RelayCommand(_ => ToggleMode());
            UpdateCanExecute();
        }

        private void UpdateCanExecute()
        {
            bool isValid = !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password);
            CanExecute = isValid;
        }
        private async void ExecuteLogin()
        {
            System.Diagnostics.Debug.WriteLine($"[AuthViewModel] Username: {Username}");
            System.Diagnostics.Debug.WriteLine($"[AuthViewModel] Password: {Password}");
            System.Diagnostics.Debug.WriteLine($"[AuthViewModel] Password is null: {Password == null}");
            System.Diagnostics.Debug.WriteLine($"[AuthViewModel] Password is empty: {string.IsNullOrEmpty(Password)}");

        }

        private async void ExecuteAuth()
        {
            StatusMessage = "Обработка...";
            try
            {
                if (IsLoginMode)
                {
                    int userId = await _authService.LoginAsync(Username, Password);
                    if (userId > 0)
                    {
                        var mainWindow = new Views.MainWindow(userId, Username);

                        Application.Current.MainWindow = mainWindow;
                        mainWindow.Show();

                        var authWindow = Application.Current.Windows.OfType<AuthWindow>().FirstOrDefault();
                        authWindow?.Close();
                    }
                    else
                    {
                        StatusMessage = "Неверный логин или пароль";
                    }
                }
                else
                {
                    bool success = await _authService.RegisterAsync(Username, Email, Password);
                    if (success)
                    {
                        MessageBox.Show("Регистрация завершена! Войдите в систему.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        IsLoginMode = true;
                        Username = Password = Email = string.Empty;
                    }
                    else
                    {
                        StatusMessage = "Пользователь уже существует";
                    }
                }
            }
            catch (Exception ex)
            {
                StatusMessage = "Ошибка: " + ex.Message;
                MessageBox.Show(ex.Message, "Ошибка подключения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                if (StatusMessage == "Обработка...") StatusMessage = string.Empty;
            }
        }

        private void ToggleMode()
        {
            IsLoginMode = !IsLoginMode;
            Password = string.Empty;
            StatusMessage = string.Empty;
            if (IsLoginMode) Email = string.Empty;
            UpdateCanExecute();
        }
    }
}