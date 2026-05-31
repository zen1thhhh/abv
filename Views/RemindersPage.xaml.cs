using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ArturAyrapetyanMoneyManager.Models;
using ArturAyrapetyanMoneyManager.ViewModels;

namespace ArturAyrapetyanMoneyManager.Views
{
    public partial class RemindersPage : UserControl
    {
        public RemindersPage()
        {
            InitializeComponent();
        }

        private async void Status_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is TextBlock textBlock && textBlock.DataContext is ReminderModel reminder)
            {
                if (DataContext is RemindersViewModel viewModel)
                {
                    await viewModel.DismissReminderAsync(reminder.Id);
                }
            }
        }
    }
}