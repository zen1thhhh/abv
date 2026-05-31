using System.Windows;
using System.Windows.Input;
using ArturAyrapetyanMoneyManager.Services;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using ArturAyrapetyanMoneyManager.Helpers;

namespace ArturAyrapetyanMoneyManager.ViewModels
{
    public class SettingsViewModel : BaseViewModel
    {
        private readonly SettingsService _service;
        private readonly int _currentUserId;

        private int _selectedCurrencyIndex;
        public int SelectedCurrencyIndex
        {
            get => _selectedCurrencyIndex;
            set
            {
                if (SetProperty(ref _selectedCurrencyIndex, value))
                {
                    _ = SaveCurrencyAsync(); 
                }
            }
        }

        public ICommand DeleteAccountCommand { get; }

        public SettingsViewModel(int userId)
        {
            _currentUserId = userId;
            _service = new SettingsService();
            DeleteAccountCommand = new RelayCommand(_ => ExecuteDeleteAccount());

            _ = LoadCurrencyAsync();
        }

        private async Task LoadCurrencyAsync()
        {
            try
            {
                using (var conn = DatabaseConnection.GetSqlConnection())
                {
                    await conn.OpenAsync();
                    string query = "SELECT Currency FROM Users WHERE Id = @Id";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", _currentUserId);
                        object result = await cmd.ExecuteScalarAsync();

                        if (result != null)
                        {
                            string currency = result.ToString();
                            if (currency == "USD") SelectedCurrencyIndex = 1;
                            else if (currency == "EUR") SelectedCurrencyIndex = 2;
                            else SelectedCurrencyIndex = 0;
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки валюты: {ex.Message}");
            }
        }

        private async Task SaveCurrencyAsync()
        {
            try
            {
                string currency = _selectedCurrencyIndex == 1 ? "USD" : _selectedCurrencyIndex == 2 ? "EUR" : "RUB";

                using (var conn = DatabaseConnection.GetSqlConnection())
                {
                    await conn.OpenAsync();
                    string query = "UPDATE Users SET Currency = @Currency WHERE Id = @Id";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Currency", currency);
                        cmd.Parameters.AddWithValue("@Id", _currentUserId);
                        await cmd.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения валюты: {ex.Message}");
            }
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
                    MessageBox.Show("Не удалось удалить аккаунт.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}