using proj2.Classes;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace proj2
{
    public partial class Reg : Page
    {
        public Reg()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string login = loginTextBox.Text.Trim();
            string password = passwordBox.Password;
            string confirmPassword = confirmPasswordBox.Password;
            string fullName = fullNameTextBox.Text.Trim();
            string cabinet = cabinetTextBox.Text.Trim();
            string phone = phoneTextBox.Text.Trim();

            // Проверка заполнения всех полей
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(confirmPassword) || string.IsNullOrEmpty(fullName) ||
                string.IsNullOrEmpty(cabinet) || string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            // Проверка совпадения паролей
            if (password != confirmPassword)
            {
                MessageBox.Show("Пароли не совпадают");
                confirmPasswordBox.Password = "";
                confirmPasswordBox.Focus();
                return;
            }

            // Проверка минимальной длины пароля
            if (password.Length < 4)
            {
                MessageBox.Show("Пароль должен содержать минимум 4 символа");
                passwordBox.Password = "";
                confirmPasswordBox.Password = "";
                passwordBox.Focus();
                return;
            }

            // Проверка уникальности логина
            var existingUser = DB.db.Employees.FirstOrDefault(u => u.Login == login);
            if (existingUser != null)
            {
                MessageBox.Show("Пользователь с таким логином уже существует");
                return;
            }

            try
            {
                // Автоматически назначаем роль "Стажер" (ID = 4)
                var internPosition = DB.db.Positions.FirstOrDefault(p => p.Id == 4);

                // Если роли "Стажер" нет, берем первую доступную
                if (internPosition == null)
                {
                    internPosition = DB.db.Positions.FirstOrDefault();
                    if (internPosition == null)
                    {
                        MessageBox.Show("В системе нет доступных должностей");
                        return;
                    }
                }

                // Создание нового сотрудника с автоматической ролью "Стажер"
                var newEmployee = new Employees
                {
                    Login = login,
                    Password = password,
                    FullName = fullName,
                    PositionId = internPosition.Id, // Автоматически назначаем роль "Стажер"
                    Cabinet = cabinet,
                    Phone = phone
                };

                // Сохранение в базу данных
                DB.db.Employees.Add(newEmployee);
                DB.db.SaveChanges();

                MessageBox.Show("Сотрудник успешно зарегистрирован!");

                // Возврат на главную страницу
                ReturnToLogin();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка при регистрации: {ex.Message}");
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            // Возврат на главную страницу
            ReturnToLogin();
        }

        private void ReturnToLogin()
        {
            // Получаем главное окно и вызываем метод возврата
            var mainWindow = Window.GetWindow(this) as MainWindow;
            if (mainWindow != null)
            {
                mainWindow.ShowLoginPage();
            }
        }
    }
}