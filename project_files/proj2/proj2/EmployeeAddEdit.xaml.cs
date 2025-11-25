using proj2.Classes;
using System;
using System.Linq;
using System.Windows;

namespace proj2
{
    public partial class EmployeeAddEdit : Window
    {
        private bool isAdd = false;
        private Employees employee;
        private Employees currentUser;

        public EmployeeAddEdit(Employees employee = null)
        {
            InitializeComponent();
            currentUser = MainWindow.CurrentUser;
            LoadPositions();

            if (employee == null)
            {
                txtTitle.Text = "Добавление сотрудника";
                employee = new Employees();
                isAdd = true;
            }
            else
            {
                txtTitle.Text = "Редактирование сотрудника";
                txtLogin.Text = employee.Login;
                txtFullName.Text = employee.FullName;
                txtCabinet.Text = employee.Cabinet;
                txtPhone.Text = employee.Phone;
                cmbPosition.SelectedValue = employee.PositionId;
            }

            // Проверка прав доступа для изменения ролей
            if (!IsDirector())
            {
                cmbPosition.IsEnabled = false; // Запрещаем изменять должность не-директорам
                cmbPosition.Visibility = Visibility.Collapsed; // Скрываем комбобокс
                txtPositionTitle.Visibility = Visibility.Visible; // Показываем текстовое поле
                txtPositionTitle.Text = employee?.Positions?.Title ?? "Стажер";
            }
            else
            {
                cmbPosition.Visibility = Visibility.Visible;
                txtPositionTitle.Visibility = Visibility.Collapsed;
            }

            // Если пользователь редактирует не себя и не директор - ограничиваем доступ
            if (!isAdd && !IsDirector() && employee.Id != currentUser.Id)
            {
                MessageBox.Show("У вас нет прав для редактирования других пользователей");
                this.Close();
                return;
            }

            this.employee = employee;
        }

        private bool IsDirector()
        {
            return currentUser?.Positions?.Title == "Директор";
        }

        private void LoadPositions()
        {
            var positions = DB.db.Positions.ToList();
            cmbPosition.ItemsSource = positions;
            cmbPosition.SelectedValuePath = "Id";

            if (positions.Any())
                cmbPosition.SelectedIndex = 0;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация
                if (string.IsNullOrEmpty(txtLogin.Text) || string.IsNullOrEmpty(txtFullName.Text) ||
                    string.IsNullOrEmpty(txtCabinet.Text) || string.IsNullOrEmpty(txtPhone.Text))
                {
                    MessageBox.Show("Заполните все обязательные поля");
                    return;
                }

                // Проверка уникальности логина при добавлении
                if (isAdd)
                {
                    var existingUser = DB.db.Employees.FirstOrDefault(u => u.Login == txtLogin.Text);
                    if (existingUser != null)
                    {
                        MessageBox.Show("Пользователь с таким логином уже существует");
                        return;
                    }
                }

                employee.Login = txtLogin.Text;

                // Пароль меняем только если введен новый
                if (!string.IsNullOrEmpty(txtPass.Password))
                {
                    employee.Password = txtPass.Password;
                }

                employee.FullName = txtFullName.Text;

                // Только директор может менять должности
                if (IsDirector())
                {
                    employee.PositionId = (int)cmbPosition.SelectedValue;
                }
                else if (isAdd)
                {
                    // При добавлении назначаем роль "Стажер" по умолчанию
                    var internPosition = DB.db.Positions.FirstOrDefault(p => p.Id == 4);
                    employee.PositionId = internPosition?.Id ?? 1;
                }
                // Для не-директоров при редактировании сохраняем текущую должность
                else if (!isAdd && !IsDirector())
                {
                    // Сохраняем текущую должность пользователя без изменений
                    employee.PositionId = currentUser.PositionId;
                }

                employee.Cabinet = txtCabinet.Text;
                employee.Phone = txtPhone.Text;

                if (isAdd)
                    DB.db.Employees.Add(employee);

                DB.db.SaveChanges();
                MessageBox.Show("Данные сохранены", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}