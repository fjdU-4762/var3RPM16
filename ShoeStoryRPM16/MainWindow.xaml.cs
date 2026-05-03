using Microsoft.EntityFrameworkCore;
using ShoeStoryRPM16.Models;
using System;
using System.Linq;
using System.Windows;

namespace ShoeStoryRPM16
{
    public partial class MainWindow : Window
    {
        private ShoeStoreDbContext _context;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _context = new ShoeStoreDbContext();
                LoadShoes();
                LoadFactoriesForFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к БД: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                StatusText.Content = "Ошибка подключения";
            }
        }

        private void LoadShoes()
        {
            _context.Shoes.Load();
            ShoesDataGrid.ItemsSource = _context.Shoes.Local.ToObservableCollection();
        }

        private void LoadFactoriesForFilter()
        {
            var factories = _context.Shoes.Select(s => s.Factory).Distinct().ToList();
            factories.Insert(0, "Все");
            FilterComboBox.ItemsSource = factories;
            FilterComboBox.SelectedIndex = 0;
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            string searchTerm = SearchTextBox.Text.Trim();
            if (string.IsNullOrEmpty(searchTerm))
            {
                LoadShoes();
                return;
            }

            try
            {
                var query = _context.Shoes
                    .Where(s => s.Article.Contains(searchTerm) || s.Name.Contains(searchTerm))
                    .ToList();
                ShoesDataGrid.ItemsSource = query;
                StatusText.Content = $"Найдено: {query.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Filter_Click(object sender, RoutedEventArgs e)
        {
            string selectedFactory = FilterComboBox.SelectedItem as string;
            if (string.IsNullOrEmpty(selectedFactory) || selectedFactory == "Все")
            {
                LoadShoes();
                StatusText.Content = "Фильтр сброшен";
                return;
            }

            try
            {
                var filtered = _context.Shoes.Where(s => s.Factory == selectedFactory).ToList();
                ShoesDataGrid.ItemsSource = filtered;
                StatusText.Content = $"Фильтр: {selectedFactory} (записей: {filtered.Count})";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ResetFilter_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Clear();
            FilterComboBox.SelectedIndex = 0;
            LoadShoes();
            StatusText.Content = "Поиск и фильтр сброшены";
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new EditWindow(null, _context);
            if (editWindow.ShowDialog() == true)
            {
                try
                {
                    _context.SaveChanges();
                    LoadShoes();
                    LoadFactoriesForFilter();
                    StatusText.Content = "Запись добавлена";
                }
                catch (Exception ex)
                {
                    _context.ChangeTracker.Clear();
                    MessageBox.Show($"Ошибка добавления: {ex.InnerException?.Message ?? ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var selected = ShoesDataGrid.SelectedItem as Shoe;
            if (selected == null)
            {
                MessageBox.Show("Выберите запись для редактирования.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var editWindow = new EditWindow(selected, _context);
            if (editWindow.ShowDialog() == true)
            {
                try
                {
                    _context.SaveChanges();
                    LoadShoes();
                    LoadFactoriesForFilter();
                    StatusText.Content = "Запись обновлена";
                }
                catch (Exception ex)
                {
                    _context.ChangeTracker.Clear();
                    MessageBox.Show($"Ошибка редактирования: {ex.InnerException?.Message ?? ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var selected = ShoesDataGrid.SelectedItem as Shoe;
            if (selected == null)
            {
                MessageBox.Show("Выберите запись для удаления.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить '{selected.Name}' (арт. {selected.Article})?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    _context.Shoes.Remove(selected);
                    _context.SaveChanges();
                    LoadShoes();
                    LoadFactoriesForFilter();
                    StatusText.Content = "Запись удалена";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Exit_Click(object sender, RoutedEventArgs e) => Close();
        private void About_Click(object sender, RoutedEventArgs e) => MessageBox.Show("Ёк", "О программе");

        protected override void OnClosed(EventArgs e)
        {
            _context?.Dispose();
            base.OnClosed(e);
        }
    }
}