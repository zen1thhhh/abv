using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using ArturAyrapetyanMoneyManager.Services;
using ArturAyrapetyanMoneyManager.Models;

namespace ArturAyrapetyanMoneyManager.ViewModels
{
    public class TransactionsViewModel : BaseViewModel
    {
        private readonly TransactionService _transactionService;
        private readonly int _currentUserId;
        private readonly string _currency;
        private ObservableCollection<TransactionDisplay> _transactions;

        public ObservableCollection<TransactionDisplay> Transactions
        {
            get => _transactions;
            set => SetProperty(ref _transactions, value);
        }

        public ICommand DeleteCommand { get; }

        public TransactionsViewModel(int userId, string currency = "RUB")
        {
            _currentUserId = userId;
            _currency = currency;
            _transactionService = new TransactionService();
            Transactions = new ObservableCollection<TransactionDisplay>();
            DeleteCommand = new RelayCommand(ExecuteDelete);
            LoadData();
        }

        public void LoadData()
        {
            _ = LoadTransactionsAsync();
        }

        private async Task LoadTransactionsAsync()
        {
            try
            {
                Debug.WriteLine($"[🔍 Transactions] Начало загрузки. UserId: {_currentUserId}");

                var data = await _transactionService.GetTransactionsAsync(_currentUserId);
                Debug.WriteLine($"[🔍 Transactions] Получено записей из БД: {data?.Count ?? 0}");

                var displayList = new ObservableCollection<TransactionDisplay>();
                if (data != null)
                {
                    foreach (var t in data)
                    {
                        displayList.Add(new TransactionDisplay
                        {
                            Id = t.Id,
                            Date = t.Date,
                            CategoryName = t.CategoryName ?? "Без категории",
                            Type = t.Type == "Income" ? "Доход" : "Расход",
                            Amount = t.Amount,
                            Currency = t.Currency, 
                            TypeColor = t.Type == "Income" ? Brushes.Green : Brushes.Red
                        });
                    }
                }

                Transactions = displayList;
                Debug.WriteLine($"[✅ Transactions] Коллекция обновлена. Элементов: {Transactions.Count}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[❌ Transactions] ОШИБКА: {ex.Message}");
                MessageBox.Show($"Не удалось загрузить транзакции:\n{ex.Message}",
                    "Ошибка подключения", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void ExecuteDelete(object parameter)
        {
            if (parameter is TransactionDisplay transaction)
            {
                string currencySymbol = GetCurrencySymbol(transaction.Currency);

                var result = MessageBox.Show(
                    $"Удалить транзакцию?\n\n{transaction.Date:dd.MM.yyyy} | {transaction.CategoryName} | {transaction.Amount} {currencySymbol}",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    bool success = await _transactionService.DeleteTransactionAsync(transaction.Id);

                    if (success)
                    {
                        await LoadTransactionsAsync();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось удалить транзакцию.", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }
        }

        private string GetCurrencySymbol(string currency)
        {
            if (currency == "USD") return "$";
            if (currency == "EUR") return "€";
            return "₽"; 
        }
    }

    public class TransactionDisplay
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string CategoryName { get; set; }
        public string Type { get; set; }
        public double Amount { get; set; }
        public string Currency { get; set; } = "RUB"; 
        public Brush TypeColor { get; set; }
    }
}