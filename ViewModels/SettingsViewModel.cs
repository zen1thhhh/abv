using System.Windows;
using System.Windows.Input;
using LurieNikitaMoneyManager.Services;

namespace LurieNikitaMoneyManager.ViewModels
{
    public class SettingsViewModel : BaseViewModel
    {
        private readonly SettingsService _service;
        private readonly int _currentUserId;

        public ICommand DeleteAccountCommand { get; }

        public SettingsViewModel(int userId)
        {
            _currentUserId = userId;
            _service = new SettingsService();
            DeleteAccountCommand = new RelayCommand(_ => ExecuteDeleteAccount());
        }

        private async void ExecuteDeleteAccount()
        {
            if (MessageBox.Show("Вы уверены? Это действие удалит ВСЕ ваши данные навсегда.",
                                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                bool success = await _service.DeleteAccountAsync(_currentUserId);
                if (success)
                {
                    MessageBox.Show("Аккаунт успешно удален. Приложение будет закрыто.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    Application.Current.Shutdown();
                }
                else
                {
                    MessageBox.Show("Не удалось удалить аккаунт. Проверьте подключение к базе данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}