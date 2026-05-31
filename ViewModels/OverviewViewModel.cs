using System;
using System.Threading.Tasks;
using LiveCharts;
using LiveCharts.Wpf;
using ArturAyrapetyanMoneyManager.Services;

namespace ArturAyrapetyanMoneyManager.ViewModels
{
    public class OverviewViewModel : BaseViewModel
    {
        private readonly ReportsService _reportsService;
        private readonly int _currentUserId;
        private readonly string _currency; 

        private SeriesCollection _expenseSeries;
        public SeriesCollection ExpenseSeries { get => _expenseSeries; set => SetProperty(ref _expenseSeries, value); }

        private SeriesCollection _incomeSeries;
        public SeriesCollection IncomeSeries { get => _incomeSeries; set => SetProperty(ref _incomeSeries, value); }

        private double _totalIncome;
        public double TotalIncome { get => _totalIncome; set => SetProperty(ref _totalIncome, value); }

        private double _totalExpense;
        public double TotalExpense { get => _totalExpense; set => SetProperty(ref _totalExpense, value); }

        private double _balance;
        public double Balance { get => _balance; set => SetProperty(ref _balance, value); }

        public bool HasExpenses => ExpenseSeries?.Count > 0;
        public bool HasIncomes => IncomeSeries?.Count > 0;

        public OverviewViewModel(int userId, string currency = "RUB")
        {
            _currentUserId = userId;
            _currency = currency;
            _reportsService = new ReportsService();
            ExpenseSeries = new SeriesCollection();
            IncomeSeries = new SeriesCollection();
            LoadData();
        }

        public void LoadData() { _ = LoadOverviewAsync(); }

        private async Task LoadOverviewAsync()
        {
            try
            {
                DateTime endDate = DateTime.Now;
                DateTime startDate = endDate.AddMonths(-1);

                var expenses = await _reportsService.GetStatsByCategoryAsync(_currentUserId, "Expense", startDate, endDate);
                var incomes = await _reportsService.GetStatsByCategoryAsync(_currentUserId, "Income", startDate, endDate);

                TotalIncome = await _reportsService.GetTotalSumAsync(_currentUserId, "Income", startDate, endDate);
                TotalExpense = await _reportsService.GetTotalSumAsync(_currentUserId, "Expense", startDate, endDate);
                Balance = TotalIncome - TotalExpense;

                var expenseCollection = new SeriesCollection();
                foreach (var item in expenses)
                {
                    expenseCollection.Add(new PieSeries { Title = item.CategoryName, Values = new ChartValues<double> { item.TotalAmount }, DataLabels = true });
                }
                ExpenseSeries = expenseCollection;
                OnPropertyChanged(nameof(HasExpenses));

                var incomeCollection = new SeriesCollection();
                foreach (var item in incomes)
                {
                    incomeCollection.Add(new PieSeries { Title = item.CategoryName, Values = new ChartValues<double> { item.TotalAmount }, DataLabels = true });
                }
                IncomeSeries = incomeCollection;
                OnPropertyChanged(nameof(HasIncomes));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Overview] Error: {ex.Message}");
            }
        }
    }
}