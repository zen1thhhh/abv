using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using ArturAyrapetyanMoneyManager.Models;
using ArturAyrapetyanMoneyManager.Services;

namespace ArturAyrapetyanMoneyManager.ViewModels
{
    public class RemindersViewModel : BaseViewModel
    {
        private readonly ReminderService _reminderService;
        private readonly int _currentUserId;

        private ObservableCollection<ReminderModel> _reminders;
        public ObservableCollection<ReminderModel> Reminders
        {
            get => _reminders;
            set => SetProperty(ref _reminders, value);
        }

        private string _newTitle = string.Empty;
        public string NewTitle
        {
            get => _newTitle;
            set => SetProperty(ref _newTitle, value);
        }

        private string _newMessage = string.Empty;
        public string NewMessage
        {
            get => _newMessage;
            set => SetProperty(ref _newMessage, value);
        }

        private DateTime _selectedDate = DateTime.Now.AddDays(1);
        public DateTime SelectedDate
        {
            get => _selectedDate;
            set => SetProperty(ref _selectedDate, value);
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand DismissCommand { get; }

        public RemindersViewModel(int userId)
        {
            _currentUserId = userId;
            _reminderService = new ReminderService();
            Reminders = new ObservableCollection<ReminderModel>();

            AddCommand = new RelayCommand(_ => ExecuteAdd(), _ => !string.IsNullOrWhiteSpace(NewTitle));
            DeleteCommand = new RelayCommand(ExecuteDelete);
            DismissCommand = new RelayCommand(ExecuteDismiss);

            LoadData();
        }

        public void LoadData() => _ = LoadRemindersAsync();

        private async Task LoadRemindersAsync()
        {
            var data = await _reminderService.GetRemindersAsync(_currentUserId);
            Reminders = new ObservableCollection<ReminderModel>(data);
        }
        public async Task DismissReminderAsync(int id)
        {
            bool success = await _reminderService.DismissReminderAsync(id);
            if (success)
                await LoadRemindersAsync();
        }
        private async void ExecuteAdd()
        {
            bool success = await _reminderService.AddReminderAsync(_currentUserId, NewTitle, NewMessage, SelectedDate);
            if (success)
            {
                NewTitle = string.Empty;
                NewMessage = string.Empty;
                await LoadRemindersAsync();
            }
        }

        private async void ExecuteDelete(object parameter)
        {
            if (parameter is ReminderModel r && MessageBox.Show("Удалить напоминание?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                bool success = await _reminderService.DeleteReminderAsync(r.Id);
                if (success) await LoadRemindersAsync();
            }
        }

        private async void ExecuteDismiss(object parameter)
        {
            if (parameter is ReminderModel r)
            {
                bool success = await _reminderService.DismissReminderAsync(r.Id);
                if (success) await LoadRemindersAsync();
            }
        }
    }
}