using LurieNikitaMoneyManager.Services;
using LurieNikitaMoneyManager.Views;
using System;
using System.Windows;
using System.Windows.Input;

namespace LurieNikitaMoneyManager.ViewModels
{
    public class AddTransactionViewModel : BaseViewModel
    {
        private readonly int _userId;
        private readonly Action _onTransactionAdded;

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

        public AddTransactionViewModel(int userId, Action onTransactionAdded)
        {
            _userId = userId;
            _onTransactionAdded = onTransactionAdded;

            SaveCommand = new RelayCommand(_ => ExecuteSave(), _ => CanSave());
            CancelCommand = new RelayCommand(_ => ExecuteCancel());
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
                // Определяем тип (Доход/Расход)
                var window = Application.Current.Windows[Application.Current.Windows.Count - 1];
                var type = "Expense";
                if (window is AddTransactionWindow win && win.TypeCombo.SelectedIndex == 1)
                {
                    type = "Income";
                }

                // Вызываем сервис сохранения (передаем null вместо описания)
                var service = new TransactionService();
                bool success = await service.AddTransactionAsync(
                    _userId,
                    CategoryName,
                    Amount,
                    type,
                    DateTime.Now,
                    null); // Описание не передаем

                if (success)
                {
                    _onTransactionAdded?.Invoke(); // Обновляем график
                    ExecuteCancel();
                }
                else
                {
                    MessageBox.Show("Ошибка при сохранении!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExecuteCancel()
        {
            var window = Application.Current.Windows[Application.Current.Windows.Count - 1];
            window?.Close();
        }
    }
}