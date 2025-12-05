using System;
using System.Linq;
using System.Windows;

namespace _055
{
    public partial class Window1 : Window
    {
        private Учебная05Entities dbContext;
        private string currentUsername;
        private int currentUserId;

        public Window1(string username, int userId)
        {
            InitializeComponent();
            currentUsername = username;
            currentUserId = userId;

            InitializeWindow();
            LoadData();
            LoadStatistics();
        }

        private void InitializeWindow()
        {
            Title = $"Административная панель - {currentUsername} (ID: {currentUserId})";
            txtAdminTitle.Text = $"Административная панель";
            txtAdminSubtitle.Text = $"Добро пожаловать, {currentUsername}!";
            txtUserInfo.Text = $"👤 {currentUsername} | ID: {currentUserId}";
        }

        private void LoadData()
        {
            try
            {
                dbContext = new Учебная05Entities();
                var товары = dbContext.Товары.ToList();
                DGridКлиенты.ItemsSource = товары;

                UpdateItemCount(товары.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadStatistics()
        {
            try
            {
                var userCount = dbContext.Пользователи.Count();
                var productCount = dbContext.Товары.Count();

                txtStatsUsers.Text = $"👥 Пользователей: {userCount}";
                txtStatsProducts.Text = $"📦 Товаров: {productCount}";
                txtStatsOrders.Text = $"📋 Заказов: 0"; // Добавьте таблицу заказов если нужно

                txtLastUpdate.Text = $" | Последнее обновление: {DateTime.Now:HH:mm:ss}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статистики: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateItemCount(int count)
        {
            txtItemCount.Text = $"Записей: {count}";
        }

        // Обработчики событий для кнопок навигации
        private void BtnUsers_Click(object sender, RoutedEventArgs e)
        {
            txtCurrentSection.Text = "Пользователи";
            // Загрузка данных пользователей
            try
            {
                var пользователи = dbContext.Пользователи.ToList();
                DGridКлиенты.ItemsSource = пользователи;
                UpdateItemCount(пользователи.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnProducts_Click(object sender, RoutedEventArgs e)
        {
            txtCurrentSection.Text = "Товары";
            LoadData();
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            txtCurrentSection.Text = "Заказы";
            MessageBox.Show("Функция управления заказами в разработке", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnReports_Click(object sender, RoutedEventArgs e)
        {
            txtCurrentSection.Text = "Отчеты";
            MessageBox.Show("Функция отчетов в разработке", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnSystem_Click(object sender, RoutedEventArgs e)
        {
            txtCurrentSection.Text = "Системные настройки";
            MessageBox.Show("Функция системных настроек в разработке", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnLogs_Click(object sender, RoutedEventArgs e)
        {
            txtCurrentSection.Text = "Журнал событий";
            MessageBox.Show("Функция журнала событий в разработке", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Обработчики событий для кнопок действий
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Добавление новой записи", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = DGridКлиенты.SelectedItem;
            if (selectedItem != null)
            {
                MessageBox.Show("Редактирование выбранной записи", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Выберите запись для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = DGridКлиенты.SelectedItem;
            if (selectedItem != null)
            {
                var result = MessageBox.Show("Вы уверены, что хотите удалить выбранную запись?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    MessageBox.Show("Запись удалена", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Выберите запись для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
            LoadStatistics();
            MessageBox.Show("Данные обновлены", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnExportExcel_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Экспорт данных в Excel", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnSettings_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Настройки системы", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void DGridКлиенты_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            txtSelectedInfo.Text = $" | Выбрано: {DGridКлиенты.SelectedItems.Count}";
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            dbContext?.Dispose();
        }
    }
}