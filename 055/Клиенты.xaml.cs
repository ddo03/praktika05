using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace _055
{
    public partial class Клиенты : Window
    {
        private Учебная05Entities dbContext;
        private string currentUsername;
        private int currentUserId;
        private string currentRole;

        public Клиенты(string username, int userId, string role)
        {
            InitializeComponent();
            currentUsername = username;
            currentUserId = userId;
            currentRole = role;

            InitializeWindow();
            LoadData();
        }

        private void InitializeWindow()
        {
            Title = $"Каталог товаров - {currentRole}: {currentUsername}";
            txtWelcome.Text = $"Каталог товаров | Добро пожаловать, {currentUsername}!";

            // Настройка доступности функций в зависимости от роли
            if (currentRole == "Гость")
            {
                btnExport.IsEnabled = false;
                txtWelcome.Text += " (Гостевой доступ)";
            }
        }

        private void LoadData()
        {
            try
            {
                dbContext = new Учебная05Entities();
                var товары = dbContext.Товары.ToList();
                DGridКлиенты.ItemsSource = товары;

                UpdateStatistics(товары);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateStatistics(List<Товары> товары)
        {
            txtItemCount.Text = $"Товаров: {товары.Count}";

            decimal totalValue = товары.Sum(t => t.стоимость * t.кол_во_на_складе);
            txtTotalValue.Text = $" | Общая стоимость: {totalValue:N0} руб.";
        }

        // Обработчики событий
        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void BtnApplyFilter_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        private void BtnClearFilter_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = "";
            cmbCategory.SelectedIndex = 0;
            LoadData();
        }

        private void ApplyFilters()
        {
            try
            {
                var товары = dbContext.Товары.AsQueryable();

                // Фильтр по поиску
                if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    товары = товары.Where(t => t.наименование.Contains(txtSearch.Text));
                }

                // Фильтр по категории
                if (cmbCategory.SelectedIndex > 0)
                {
                    string category = (cmbCategory.SelectedItem as ComboBoxItem)?.Content.ToString();
                    if (!string.IsNullOrEmpty(category))
                    {
                        товары = товары.Where(t => t.категория == category);
                    }
                }

                var filteredList = товары.ToList();
                DGridКлиенты.ItemsSource = filteredList;
                UpdateStatistics(filteredList);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnViewDetails_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = DGridКлиенты.SelectedItem as Товары;
            if (selectedItem != null)
            {
                string details = $"Артикул: {selectedItem.артикул}\n" +
                                $"Наименование: {selectedItem.наименование}\n" +
                                $"Стоимость: {selectedItem.стоимость:C}\n" +
                                $"Категория: {selectedItem.категория}\n" +
                                $"Производитель: {selectedItem.производитель}\n" +
                                $"На складе: {selectedItem.кол_во_на_складе} шт.\n" +
                                $"Описание: {selectedItem.описание}";

                MessageBox.Show(details, "Информация о товаре",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Выберите товар для просмотра", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Экспорт данных...", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
            // Здесь можно добавить логику экспорта в Excel или CSV
        }

        private void DGridКлиенты_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            txtSelectedInfo.Text = $" | Выбрано: {DGridКлиенты.SelectedItems.Count}";
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ApplyFilters();
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            dbContext?.Dispose();
        }
    }
}