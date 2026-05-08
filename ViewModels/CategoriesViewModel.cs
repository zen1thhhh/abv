using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using LurieNikitaMoneyManager.Models;
using LurieNikitaMoneyManager.Services;

namespace LurieNikitaMoneyManager.ViewModels
{
    public class CategoriesViewModel : BaseViewModel
    {
        private readonly CategoryService _categoryService;
        private readonly int _currentUserId;

        private ObservableCollection<CategoryModel> _categories;
        public ObservableCollection<CategoryModel> Categories
        {
            get => _categories;
            set => SetProperty(ref _categories, value);
        }

        private string _newCategoryName = string.Empty;
        public string NewCategoryName
        {
            get => _newCategoryName;
            set => SetProperty(ref _newCategoryName, value);
        }

        private string _newCategoryType = "Расход";
        public string NewCategoryType
        {
            get => _newCategoryType;
            set => SetProperty(ref _newCategoryType, value);
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        public CategoriesViewModel(int userId)
        {
            _currentUserId = userId;
            _categoryService = new CategoryService();
            Categories = new ObservableCollection<CategoryModel>();

            AddCommand = new RelayCommand(_ => ExecuteAdd(), _ => CanAdd());
            DeleteCommand = new RelayCommand(ExecuteDelete, CanDelete);

            LoadData();
        }

        public void LoadData() => _ = LoadCategoriesAsync();

        private async Task LoadCategoriesAsync()
        {
            var data = await _categoryService.GetCategoriesAsync(_currentUserId);
            Categories = new ObservableCollection<CategoryModel>(data);
        }

        private bool CanAdd() => !string.IsNullOrWhiteSpace(NewCategoryName);

        private async void ExecuteAdd()
        {
            string typeDb = NewCategoryType == "Доход" ? "Income" : "Expense";
            bool success = await _categoryService.AddCategoryAsync(_currentUserId, NewCategoryName, typeDb);

            if (success)
            {
                NewCategoryName = string.Empty;
                await LoadCategoriesAsync();
            }
            else
            {
                MessageBox.Show("Не удалось добавить категорию. Возможно, такое название уже существует.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private bool CanDelete(object parameter) => parameter is CategoryModel cat && !cat.IsDefault;

        private async void ExecuteDelete(object parameter)
        {
            if (parameter is CategoryModel cat)
            {
                // 1. Спрашиваем подтверждение
                var result = MessageBox.Show($"Удалить категорию «{cat.Name}»?\nЭто действие нельзя отменить.",
                                             "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        // 2. Пытаемся удалить
                        bool success = await _categoryService.DeleteCategoryAsync(cat.Id);

                        if (success)
                        {
                            await LoadCategoriesAsync(); // Обновляем список
                        }
                    }
                    catch (Microsoft.Data.SqlClient.SqlException ex)
                    {
                        // 3. Если ошибка связана с ограничениями (код 547 - FK violation)
                        if (ex.Number == 547)
                        {
                            MessageBox.Show($"Невозможно удалить категорию «{cat.Name}».\n\nОна используется в существующих транзакциях. Сначала удалите или измените транзакции, использующие эту категорию.",
                                            "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                        else
                        {
                            // Любая другая ошибка SQL
                            MessageBox.Show("Ошибка базы данных: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
        }
    }
}