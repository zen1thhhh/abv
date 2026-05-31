using System.Windows;
using System.Windows.Input;
using ArturAyrapetyanMoneyManager.Views;
using ArturAyrapetyanMoneyManager.ViewModels;
using Microsoft.Data.SqlClient;
using ArturAyrapetyanMoneyManager.Helpers;

namespace ArturAyrapetyanMoneyManager.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly int _currentUserId;
        private readonly string _userCurrency;
        private object _currentPage;

        public object CurrentPage
        {
            get => _currentPage;
            set => SetProperty(ref _currentPage, value);
        }

        public ICommand NavigateOverviewCommand { get; }
        public ICommand NavigateTransactionsCommand { get; }
        public ICommand NavigateCategoriesCommand { get; }
        public ICommand NavigateRemindersCommand { get; }
        public ICommand NavigateReportsCommand { get; }
        public ICommand NavigateSettingsCommand { get; }
        public ICommand AddTransactionCommand { get; }
        public ICommand LogoutCommand { get; }

        public MainViewModel(int userId, string username, string currency = "RUB")
        {
            _currentUserId = userId;
            _userCurrency = currency;

            NavigateOverviewCommand = new RelayCommand(_ => LoadOverview());
            NavigateTransactionsCommand = new RelayCommand(_ => LoadTransactions());
            NavigateCategoriesCommand = new RelayCommand(_ => LoadCategories());
            NavigateRemindersCommand = new RelayCommand(_ => LoadReminders());
            NavigateReportsCommand = new RelayCommand(_ => LoadReports());
            NavigateSettingsCommand = new RelayCommand(_ => LoadSettings());
            AddTransactionCommand = new RelayCommand(_ => OpenAddTransactionWindow());
            LogoutCommand = new RelayCommand(_ => Logout());

            LoadOverview();
        }

        private void LoadOverview() => CurrentPage = new OverviewViewModel(_currentUserId, _userCurrency);
        private void LoadTransactions() => CurrentPage = new TransactionsViewModel(_currentUserId, _userCurrency);
        private void LoadCategories() => CurrentPage = new CategoriesViewModel(_currentUserId);
        private void LoadReminders() => CurrentPage = new RemindersViewModel(_currentUserId);
        private void LoadReports() => CurrentPage = new ReportsViewModel(_currentUserId, _userCurrency);
        private void LoadSettings() => CurrentPage = new SettingsViewModel(_currentUserId);

        private void OpenAddTransactionWindow()
        {
            var addWindow = new AddTransactionWindow
            {
                Owner = Application.Current.MainWindow
            };

            var viewModel = new AddTransactionViewModel(_currentUserId, () =>
            {
                if (CurrentPage is OverviewViewModel) LoadOverview();
                else if (CurrentPage is TransactionsViewModel) LoadTransactions();
                else if (CurrentPage is ReportsViewModel) LoadReports();
            }, addWindow.Close); 

            addWindow.DataContext = viewModel;
            addWindow.ShowDialog();
        }

        private void Logout()
        {
            if (MessageBox.Show("Вы уверены, что хотите выйти?", "Выход",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
        }
    }
}