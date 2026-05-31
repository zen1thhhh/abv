using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using ArturAyrapetyanMoneyManager.Models;
using ArturAyrapetyanMoneyManager.Services;
using Microsoft.Win32;

namespace ArturAyrapetyanMoneyManager.ViewModels
{
    public class ReportsViewModel : BaseViewModel
    {
        private readonly ReportsService _reportsService;
        private readonly int _currentUserId;
        private readonly string _currency;
        private ObservableCollection<ReportItemModel> _reportItems;

        public ObservableCollection<ReportItemModel> ReportItems
        {
            get => _reportItems;
            set => SetProperty(ref _reportItems, value);
        }

        private DateTime _startDate = DateTime.Now.AddMonths(-1);
        public DateTime StartDate
        {
            get => _startDate;
            set
            {
                if (SetProperty(ref _startDate, value))
                    LoadData();
            }
        }

        private DateTime _endDate = DateTime.Now;
        public DateTime EndDate
        {
            get => _endDate;
            set
            {
                if (SetProperty(ref _endDate, value))
                    LoadData();
            }
        }

        private double _totalIncome;
        public double TotalIncome
        {
            get => _totalIncome;
            set => SetProperty(ref _totalIncome, value);
        }

        private double _totalExpense;
        public double TotalExpense
        {
            get => _totalExpense;
            set => SetProperty(ref _totalExpense, value);
        }

        public ICommand ExportCommand { get; }

        public ReportsViewModel(int userId, string currency = "RUB")
        {
            _currentUserId = userId;
            _currency = currency;
            _reportsService = new ReportsService();
            ReportItems = new ObservableCollection<ReportItemModel>();
            ExportCommand = new RelayCommand(_ => ExecuteExport());
            LoadData();
        }

        public void LoadData()
        {
            _ = LoadReportAsync();
        }

        private async Task LoadReportAsync()
        {
            try
            {
                var data = await _reportsService.GetDetailedReportAsync(_currentUserId, StartDate, EndDate);
                ReportItems = new ObservableCollection<ReportItemModel>(data);

                TotalIncome = data.Where(x => x.Type == "Income").Sum(x => x.Amount);
                TotalExpense = data.Where(x => x.Type == "Expense").Sum(x => x.Amount);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки отчета: " + ex.Message);
            }
        }

        private void ExecuteExport()
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV Files|*.csv",
                FileName = $"Report_{DateTime.Now:yyyyMMdd}.csv"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    using (var writer = new StreamWriter(saveFileDialog.FileName, false, new System.Text.UTF8Encoding(true)))
                    {
                        writer.WriteLine("Дата;Тип;Категория;Сумма");
                        foreach (var item in ReportItems)
                        {
                            writer.WriteLine($"{item.Date:dd.MM.yyyy};{item.TypeLabel};{item.CategoryName};{item.Amount}");
                        }
                    }
                    MessageBox.Show("Отчет успешно сохранен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}