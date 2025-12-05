using _055;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace _05variant2
{
    public partial class MainWindow : Window
    {
        // Контекст базы данных
        private Учебная05Entities dbContext;

        public MainWindow()
        {
            InitializeComponent();

            // Инициализация контекста БД
            InitializeDatabase();

            // Устанавливаем фокус на поле логина при загрузке окна
            Loaded += (s, e) => txtLogin.Focus();
        }

        private void InitializeDatabase()
        {
            try
            {
                dbContext = new Учебная05Entities();

                // Проверка подключения к БД
                int userCount = dbContext.Пользователи.Count();
                Console.WriteLine($"В БД найдено {userCount} пользователей");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                // В случае ошибки БД, разрешаем только гостевой вход
                btnLogin.IsEnabled = false;
                txtLogin.IsEnabled = false;
                txtPassword.IsEnabled = false;
            }
        }

        // Обработчик события получения фокуса для TextBox
        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.BorderBrush = System.Windows.Media.Brushes.Blue;
                textBox.Background = System.Windows.Media.Brushes.AliceBlue;
            }
        }

        // Обработчик события потери фокуса для TextBox
        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.BorderBrush = System.Windows.Media.Brushes.LightGray;
                textBox.Background = System.Windows.Media.Brushes.White;
            }
        }

        // Обработчик события получения фокуса для PasswordBox
        private void PasswordBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (sender is PasswordBox passwordBox)
            {
                passwordBox.BorderBrush = System.Windows.Media.Brushes.Blue;
                passwordBox.Background = System.Windows.Media.Brushes.AliceBlue;
            }
        }

        // Обработчик события потери фокуса для PasswordBox
        private void PasswordBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is PasswordBox passwordBox)
            {
                passwordBox.BorderBrush = System.Windows.Media.Brushes.LightGray;
                passwordBox.Background = System.Windows.Media.Brushes.White;
            }
        }

        // Обработчик кнопки входа
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;

            // Проверка заполнения полей
            if (string.IsNullOrWhiteSpace(login))
            {
                MessageBox.Show("Введите логин", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtLogin.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите пароль", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPassword.Focus();
                return;
            }

            try
            {
                // Поиск пользователя в БД
                Пользователи user = dbContext.Пользователи
                    .FirstOrDefault(u => u.логин == login && u.пароль == password);

                if (user != null)
                {
                    // Успешная авторизация
                    MessageBox.Show($"Добро пожаловать, {user.фио}!\nВаша роль: {user.роль}",
                        "Успешный вход", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Открываем соответствующее окно в зависимости от роли
                    OpenRoleBasedWindow(user.роль, user.фио, user.id);
                }
                else
                {
                    // Неверные учетные данные
                    MessageBox.Show("Неверный логин или пароль", "Ошибка авторизации",
                        MessageBoxButton.OK, MessageBoxImage.Error);

                    // Очистка пароля и установка фокуса на логин
                    txtPassword.Password = "";
                    txtLogin.Focus();
                    txtLogin.SelectAll();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при проверке учетных данных: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик кнопки входа как гостя
        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы уверены, что хотите войти как гость?\nГостевой доступ предоставляет ограниченные возможности.",
                "Гостевой вход", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                MessageBox.Show("Добро пожаловать, Гость!\nВы вошли с ограниченными правами.",
                    "Гостевой доступ", MessageBoxButton.OK, MessageBoxImage.Information);

                // Открываем окно для гостя (форма Клиенты.xaml)
                OpenRoleBasedWindow("Гость", "Гость", 0);
            }
        }

        // Метод для открытия окна в зависимости от роли
        private void OpenRoleBasedWindow(string role, string username, int userId)
        {
            try
            {
                // Скрываем текущее окно авторизации вместо закрытия
                this.Hide();

                // В зависимости от роли открываем соответствующее окно
                switch (role)
                {
                    case "Администратор":
                        OpenWindow1(username, userId);
                        break;

                    case "Менеджер":
                    case "Клиент":
                    case "Гость":
                        OpenClientsWindow(username, userId, role);
                        break;

                    default:
                        MessageBox.Show($"Неизвестная роль: {role}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        // Если неизвестная роль, показываем окно обратно
                        this.Show();
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии окна: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                // Показываем окно авторизации обратно при ошибке
                this.Show();
            }
        }

        // Метод для открытия Window1.xaml (для администратора)
        private void OpenWindow1(string username, int userId)
        {
            try
            {
                // Создаем и открываем Window1
                Window1 adminWindow = new Window1(username, userId);

                // Подписываемся на событие закрытия окна администратора
                adminWindow.Closed += (s, args) =>
                {
                    // Когда окно администратора закрывается, показываем окно авторизации снова
                    this.Show();
                    // Очищаем поля
                    txtLogin.Text = "";
                    txtPassword.Password = "";
                    txtLogin.Focus();
                };

                adminWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии окна администратора: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                // Показываем окно авторизации обратно
                this.Show();
            }
        }

        // Метод для открытия Клиенты.xaml (для менеджера, клиента и гостя)
        private void OpenClientsWindow(string username, int userId, string role)
        {
            try
            {
                // Создаем и открываем Клиенты.xaml
                Клиенты clientsWindow = new Клиенты(username, userId, role);

                // Подписываемся на событие закрытия окна клиентов
                clientsWindow.Closed += (s, args) =>
                {
                    // Когда окно клиентов закрывается, показываем окно авторизации снова
                    this.Show();
                    // Очищаем поля
                    txtLogin.Text = "";
                    txtPassword.Password = "";
                    txtLogin.Focus();
                };

                clientsWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии окна клиентов: {ex.Message}\n\n" +
                    $"Попытка открытия для пользователя: {username}, роль: {role}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                // Показываем окно авторизации обратно
                this.Show();
            }
        }

        // Обработка закрытия окна
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);

            // Освобождение ресурсов БД
            dbContext?.Dispose();

            // Закрываем приложение при закрытии главного окна
            Application.Current.Shutdown();
        }

        // Обработка нажатия клавиш (Enter для входа)
        private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                if (txtLogin.IsFocused || txtPassword.IsFocused)
                {
                    BtnLogin_Click(sender, e);
                }
            }
            else if (e.Key == System.Windows.Input.Key.Escape)
            {
                BtnGuest_Click(sender, e);
            }
        }
    }
}