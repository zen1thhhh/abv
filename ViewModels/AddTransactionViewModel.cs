using ArturAyrapetyanMoneyManager.Services;
using ArturAyrapetyanMoneyManager.Views;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace ArturAyrapetyanMoneyManager.ViewModels
{
    public class AddTransactionViewModel : BaseViewModel
    {
        private readonly int _userId;
        private readonly Action _onTransactionAdded;
        private readonly Action _closeWindow;

        private string _categoryName = string.Empty;
        public string CategoryName
        {
            get => _categoryName;
            set => SetProperty(ref _categoryName, value);
        }

        private string _amount = string.Empty;
        public string Amount
        {
            get => _amount;
            set => SetProperty(ref _amount, value);
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public AddTransactionViewModel(int userId, Action onTransactionAdded, Action closeWindow)
        {
            _userId = userId;
            _onTransactionAdded = onTransactionAdded;
            _closeWindow = closeWindow;

            SaveCommand = new RelayCommand(_ => ExecuteSave(), _ => CanSave());
            CancelCommand = new RelayCommand(_ => _closeWindow?.Invoke());
        }

        private bool CanSave()
        {
            return !string.IsNullOrWhiteSpace(CategoryName) &&
                   decimal.TryParse(Amount, out decimal res) && res > 0;
        }

        private async void ExecuteSave()
        {
            try
            {
                var window = Application.Current.Windows
                    .OfType<AddTransactionWindow>()
                    .FirstOrDefault();

                System.Diagnostics.Debug.WriteLine($"[DEBUG] Window type: {window?.GetType().Name}");

                if (window != null)
                {
                    int typeIndex = window.TypeCombo.SelectedIndex;
                    int currencyIndex = window.CurrencyCombo.SelectedIndex;

                    System.Diagnostics.Debug.WriteLine($"[DEBUG] TypeCombo.SelectedIndex = {typeIndex}");
                    System.Diagnostics.Debug.WriteLine($"[DEBUG] CurrencyCombo.SelectedIndex = {currencyIndex}");

                    var typeForDb = typeIndex == 1 ? "Income" : "Expense";
                    System.Diagnostics.Debug.WriteLine($"[DEBUG] Type for DB: {typeForDb}");

                    var currency = currencyIndex == 1 ? "USD" : currencyIndex == 2 ? "EUR" : "RUB";
                    System.Diagnostics.Debug.WriteLine($"[DEBUG] Currency: {currency}");

                    var service = new TransactionService();
                    bool success = await service.AddTransactionAsync(
                        _userId,
                        CategoryName,
                        Amount,
                        typeForDb,
                        DateTime.Now,
                        null,
                        currency);

                    System.Diagnostics.Debug.WriteLine($"[DEBUG] Save result: {success}");

                    if (success)
                    {
                        _onTransactionAdded?.Invoke();
                        _closeWindow?.Invoke();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при сохранении!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Не удалось найти окно AddTransactionWindow!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[DEBUG] Exception: {ex.Message}");
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}