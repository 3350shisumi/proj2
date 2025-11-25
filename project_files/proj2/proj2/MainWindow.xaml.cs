using proj2.Classes;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace proj2
{
    public partial class MainWindow : Window
    {
        public static Employees CurrentUser { get; private set; }

        public MainWindow()
        {
            InitializeComponent();
        }

        // Добавьте этот метод для обновления CurrentUser
        public static void SetCurrentUser(Employees user)
        {
            CurrentUser = user;
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = loginTextBox.Text.Trim();
            string password = passwordBox.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль");
                return;
            }

            var user = DB.db.Employees
                .Include("Positions")
                .FirstOrDefault(u => u.Login == login && u.Password == password);

            if (user != null)
            {
                CurrentUser = user;
                MessageBox.Show($"Добро пожаловать, {user.FullName}!");

                // Переход на страницу users после успешной авторизации
                users usersPage = new users();
                this.Content = usersPage;
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль");
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            // Переход на страницу регистрации через Frame
            MainFrame.Navigate(new Reg());
            loginGrid.Visibility = Visibility.Collapsed;
        }

        // Метод для возврата на страницу авторизации
        public void ShowLoginPage()
        {
            CurrentUser = null;
            MainFrame.Navigate(null);
            loginGrid.Visibility = Visibility.Visible;
            loginTextBox.Text = "";
            passwordBox.Password = "";
        }
    }
}