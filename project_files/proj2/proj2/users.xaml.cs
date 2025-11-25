using proj2.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace proj2
{
    public partial class users : Page
    {
        List<Employees> employees;
        List<string> fields;
        private Employees currentUser;

        public users()
        {
            InitializeComponent();
            currentUser = MainWindow.CurrentUser;
            CheckUserAccess();
            LoadFields();
            LoadEmployees();
            GetCountPositions();

            // Добавляем обработчик двойного клика
            dgEmployees.MouseDoubleClick += DgEmployees_MouseDoubleClick;
        }

        private void CheckUserAccess()
        {
            // Все пользователи могут редактировать свои данные через двойной клик
            // Кнопки управления показываем только директору
            if (currentUser?.Positions?.Title != "Директор")
            {
                // Скрываем кнопки управления для не-директоров
                var addButton = FindName("btnAdd") as Button;
                var editButton = FindName("btnEdit") as Button;
                var deleteButton = FindName("btnDelete") as Button;

                if (addButton != null) addButton.Visibility = Visibility.Collapsed;
                if (editButton != null) editButton.Visibility = Visibility.Collapsed;
                if (deleteButton != null) deleteButton.Visibility = Visibility.Collapsed;

                // Показываем подсказку для не-директоров
                statusText.Text = "Для редактирования своих данных дважды щелкните по своей записи";
            }
        }

        // Обработчик двойного клика для редактирования своих данных
        private void DgEmployees_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var selectedEmployee = dgEmployees.SelectedItem as Employees;
            if (selectedEmployee != null)
            {
                // Директор может редактировать любую запись, остальные - только свою
                if (IsDirector() || selectedEmployee.Id == currentUser.Id)
                {
                    var employeeAddEdit = new EmployeeAddEdit(selectedEmployee);
                    employeeAddEdit.Closed += (s, args) =>
                    {
                        LoadEmployees();
                        GetCountPositions();

                        // Обновляем текущего пользователя если он редактировал себя
                        if (selectedEmployee.Id == currentUser.Id)
                        {
                            // Создаем новый контекст для обновления данных
                            using (var newDb = new CompanyDBEntities())
                            {
                                var updatedUser = newDb.Employees
                                    .Include("Positions")
                                    .FirstOrDefault(u => u.Id == currentUser.Id);
                                if (updatedUser != null)
                                {
                                    // Обновляем статическое свойство через метод
                                    MainWindow.SetCurrentUser(updatedUser);
                                    currentUser = updatedUser;
                                }
                            }
                        }
                    };
                    employeeAddEdit.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Вы можете редактировать только свои данные");
                }
            }
        }

        // Обработчик для кнопки "Добавить"
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (!IsDirector())
            {
                MessageBox.Show("Только директор может добавлять новых пользователей");
                return;
            }

            var employeeAddEdit = new EmployeeAddEdit(null);
            employeeAddEdit.Closed += (s, args) =>
            {
                LoadEmployees();
                GetCountPositions();
            };
            employeeAddEdit.ShowDialog();
        }

        // Обработчик для кнопки "Редактировать"
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (!IsDirector())
            {
                MessageBox.Show("Только директор может редактировать других пользователей");
                return;
            }

            var selectedEmployee = dgEmployees.SelectedItem as Employees;
            if (selectedEmployee == null)
            {
                MessageBox.Show("Выберите сотрудника для редактирования");
                return;
            }

            var employeeAddEdit = new EmployeeAddEdit(selectedEmployee);
            employeeAddEdit.Closed += (s, args) =>
            {
                LoadEmployees();
                GetCountPositions();
            };
            employeeAddEdit.ShowDialog();
        }

        private bool IsDirector()
        {
            return currentUser?.Positions?.Title == "Директор";
        }

        private void LoadFields()
        {
            fields = new List<string> { "Логин", "ФИО", "Кабинет", "Должность" };
            cmbFields.ItemsSource = fields;
            cmbFields.SelectedIndex = 0;
        }

        private void LoadEmployees()
        {
            try
            {
                // Директор видит всех, остальные - только себя
                if (IsDirector())
                {
                    employees = DB.db.Employees
                        .Include("Positions")
                        .OrderBy(e => e.Cabinet)
                        .ToList();
                }
                else
                {
                    employees = DB.db.Employees
                        .Include("Positions")
                        .Where(e => e.Id == currentUser.Id)
                        .ToList();
                }

                dgEmployees.ItemsSource = employees;
                statusText.Text = $"Загружено записей: {employees.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        // Остальные методы остаются без изменений
        private void btnSort_Click(object sender, RoutedEventArgs e)
        {
            if (!IsDirector()) return;

            if (cmbFields.SelectedIndex == 0) // Логин
            {
                employees = rbUp.IsChecked == true ?
                    DB.db.Employees.Include("Positions").OrderBy(u => u.Login).ToList() :
                    DB.db.Employees.Include("Positions").OrderByDescending(u => u.Login).ToList();
            }
            else if (cmbFields.SelectedIndex == 1) // ФИО
            {
                employees = rbUp.IsChecked == true ?
                    DB.db.Employees.Include("Positions").OrderBy(u => u.FullName).ToList() :
                    DB.db.Employees.Include("Positions").OrderByDescending(u => u.FullName).ToList();
            }
            else if (cmbFields.SelectedIndex == 2) // Кабинет
            {
                employees = rbUp.IsChecked == true ?
                    DB.db.Employees.Include("Positions").OrderBy(u => u.Cabinet).ToList() :
                    DB.db.Employees.Include("Positions").OrderByDescending(u => u.Cabinet).ToList();
            }
            else if (cmbFields.SelectedIndex == 3) // Должность
            {
                employees = rbUp.IsChecked == true ?
                    DB.db.Employees.Include("Positions").OrderBy(u => u.Positions.Title).ToList() :
                    DB.db.Employees.Include("Positions").OrderByDescending(u => u.Positions.Title).ToList();
            }

            dgEmployees.ItemsSource = employees;
            statusText.Text = $"Отсортировано записей: {employees.Count}";
        }

        private void txtFilterWord_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!IsDirector()) return;

            if (string.IsNullOrEmpty(txtFilterWord.Text))
            {
                LoadEmployees();
                return;
            }

            employees = DB.db.Employees
                .Include("Positions")
                .Where(u => u.Login.StartsWith(txtFilterWord.Text))
                .ToList();

            dgEmployees.ItemsSource = employees;
            statusText.Text = $"Найдено записей: {employees.Count}";
        }

        private void cbFilter_Click(object sender, RoutedEventArgs e)
        {
            if (!IsDirector()) return;

            if (cbFilter.IsChecked == true)
                spFilter.Visibility = Visibility.Visible;
            else
            {
                spFilter.Visibility = Visibility.Collapsed;
                txtFilterWord.Text = "";
                LoadEmployees();
            }
        }

        private void GetCountPositions()
        {
            try
            {
                var counts = DB.db.Employees
                    .GroupBy(e => e.Positions.Title)
                    .Select(g => new { Position = g.Key, Count = g.Count() })
                    .ToList();

                string str = "Количество сотрудников\n";
                foreach (var item in counts)
                {
                    str += item.Position + " : " + item.Count + "\n";
                }
                lblCountOfUsers.Text = str;
            }
            catch (Exception ex)
            {
                lblCountOfUsers.Text = "Ошибка загрузки статистики" + ex.Message;
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (!IsDirector()) return;

            var selectedEmployee = dgEmployees.SelectedItem as Employees;
            if (selectedEmployee == null)
            {
                MessageBox.Show("Выберите сотрудника для удаления");
                return;
            }

            // Нельзя удалить самого себя
            if (selectedEmployee.Id == currentUser.Id)
            {
                MessageBox.Show("Нельзя удалить самого себя");
                return;
            }

            var result = MessageBox.Show($"Вы действительно хотите удалить сотрудника {selectedEmployee.FullName}?",
                "Подтвердите действие", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    DB.db.Employees.Remove(selectedEmployee);
                    DB.db.SaveChanges();
                    LoadEmployees();
                    GetCountPositions();
                    MessageBox.Show("Запись удалена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = searchTextBox.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(searchText))
            {
                LoadEmployees();
                return;
            }

            try
            {
                if (IsDirector())
                {
                    employees = DB.db.Employees
                        .Include("Positions")
                        .Where(emp => emp.FullName.ToLower().Contains(searchText))
                        .OrderBy(emp => emp.Cabinet)
                        .ToList();
                }
                else
                {
                    employees = DB.db.Employees
                        .Include("Positions")
                        .Where(emp => emp.Id == currentUser.Id && emp.FullName.ToLower().Contains(searchText))
                        .ToList();
                }

                dgEmployees.ItemsSource = employees;
                statusText.Text = $"Найдено записей: {employees.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}");
            }
        }

        private void ResetSearch_Click(object sender, RoutedEventArgs e)
        {
            searchTextBox.Text = "";
            LoadEmployees();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            Window.GetWindow(this).Close();
        }
    }
}