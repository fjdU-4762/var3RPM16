using ShoeStoryRPM16.Models;
using System;
using System.Linq;
using System.Windows;

namespace ShoeStoryRPM16
{
    public partial class EditWindow : Window
    {
        private ShoeStoreDbContext _context;
        private Shoe _currentShoe;

        public EditWindow(Shoe shoe, ShoeStoreDbContext context)
        {
            InitializeComponent();
            _context = context;

            if (shoe == null)
            {
                _currentShoe = new Shoe();
                _context.Shoes.Add(_currentShoe);
                Title = "Добавление обуви";
            }
            else
            {
                _currentShoe = _context.Shoes.Find(shoe.Id);
                Title = "Редактирование обуви";
            }
            LoadDataToForm();
        }

        private void LoadDataToForm()
        {
            ArticleTextBox.Text = _currentShoe.Article;
            NameTextBox.Text = _currentShoe.Name;
            QuantityTextBox.Text = _currentShoe.Quantity.ToString();
            PriceTextBox.Text = _currentShoe.Price.ToString("F2");
            SizesTextBox.Text = _currentShoe.Sizes;
            FactoryTextBox.Text = _currentShoe.Factory;
            // Преобразуем DateOnly -> DateTime для отображения в DatePicker
            DeliveryDatePicker.SelectedDate = _currentShoe.DeliveryDate == DateOnly.MinValue
                ? DateTime.Today
                : _currentShoe.DeliveryDate.ToDateTime(TimeOnly.MinValue);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Валидация полей
            if (string.IsNullOrWhiteSpace(ArticleTextBox.Text) ||
                string.IsNullOrWhiteSpace(NameTextBox.Text) ||
                !int.TryParse(QuantityTextBox.Text, out int quantity) || quantity < 0 ||
                !decimal.TryParse(PriceTextBox.Text, out decimal price) || price < 0 ||
                string.IsNullOrWhiteSpace(SizesTextBox.Text) ||
                string.IsNullOrWhiteSpace(FactoryTextBox.Text) ||
                DeliveryDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Заполните все поля корректно (количество и цена – числа ≥ 0).",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка уникальности артикула
            var existing = _context.Shoes.FirstOrDefault(s => s.Article == ArticleTextBox.Text.Trim());
            if (existing != null && existing.Id != _currentShoe.Id)
            {
                MessageBox.Show("Обувь с таким артикулом уже существует.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Заполнение свойств
            _currentShoe.Article = ArticleTextBox.Text.Trim();
            _currentShoe.Name = NameTextBox.Text.Trim();
            _currentShoe.Quantity = quantity;
            _currentShoe.Price = price;
            _currentShoe.Sizes = SizesTextBox.Text.Trim();
            _currentShoe.Factory = FactoryTextBox.Text.Trim();
            // Преобразуем DateTime -> DateOnly
            _currentShoe.DeliveryDate = DateOnly.FromDateTime(DeliveryDatePicker.SelectedDate.Value);

            try
            {
                _context.SaveChanges(); // Сохраняем изменения в БД
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                _context.ChangeTracker.Clear();
                MessageBox.Show($"Ошибка сохранения: {ex.InnerException?.Message ?? ex.Message}",
                    "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}