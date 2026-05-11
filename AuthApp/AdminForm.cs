using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace AuthApp
{
    public class AdminForm : Form
    {
        private string dbPath = "users.db";

        // Элементы управления
        private DataGridView dataGridViewUsers;
        private Button btnAddUser;
        private Button btnEditUser;
        private Button btnDeleteUser;
        private Button btnRefresh;
        private Button btnExport;
        private Button btnChangePassword;
        private Button btnLogout;
        private GroupBox groupBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtNewLogin;
        private TextBox txtNewPassword;
        private ComboBox cmbNewRole;
        private TextBox txtSearch;
        private Button btnSearch;
        private Label lblWelcome;
        private TabControl tabControl1;
        private TabPage tabPageUsers;
        private TabPage tabPageLogs;
        private DataGridView dataGridViewLogs;
        private Button btnClearLogs;
        private Button btnExportLogs;

        public AdminForm()
        {
            InitializeComponent();
            LoadUsers();

            // Загружаем логи через небольшой промежуток времени, чтобы избежать блокировки
            Timer timer = new Timer();
            timer.Interval = 300;
            timer.Tick += (s, args) =>
            {
                timer.Stop();
                timer.Dispose();
                LoadLogs();
            };
            timer.Start();
        }

        private void InitializeComponent()
        {
            // Увеличиваем размер формы
            this.Size = new System.Drawing.Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new System.Drawing.Size(900, 600);

            // TabControl для переключения между пользователями и логами
            this.tabControl1 = new TabControl();
            this.tabPageUsers = new TabPage();
            this.tabPageLogs = new TabPage();

            // Панель поиска
            Panel searchPanel = new Panel();
            this.txtSearch = new TextBox();
            this.btnSearch = new Button();

            // DataGridView для пользователей
            this.dataGridViewUsers = new DataGridView();

            // Панель кнопок
            Panel buttonPanel = new Panel();
            this.btnAddUser = new Button();
            this.btnEditUser = new Button();
            this.btnDeleteUser = new Button();
            this.btnRefresh = new Button();
            this.btnExport = new Button();
            this.btnChangePassword = new Button();
            this.btnLogout = new Button();

            // Группа для добавления пользователя
            this.groupBox1 = new GroupBox();
            this.label1 = new Label();
            this.label2 = new Label();
            this.label3 = new Label();
            this.txtNewLogin = new TextBox();
            this.txtNewPassword = new TextBox();
            this.cmbNewRole = new ComboBox();

            // Заголовок
            this.lblWelcome = new Label();

            // Вкладка логов
            this.dataGridViewLogs = new DataGridView();
            this.btnClearLogs = new Button();
            this.btnExportLogs = new Button();

            // Настройка TabControl
            this.tabControl1.Location = new System.Drawing.Point(10, 50);
            this.tabControl1.Size = new System.Drawing.Size(860, 450);
            this.tabControl1.TabPages.Add(this.tabPageUsers);
            this.tabControl1.TabPages.Add(this.tabPageLogs);
            this.tabControl1.SelectedIndex = 0;

            // Настройка вкладки пользователей
            this.tabPageUsers.Text = "Пользователи";
            this.tabPageUsers.Padding = new Padding(3);

            // Панель поиска
            searchPanel.Location = new System.Drawing.Point(10, 10);
            searchPanel.Size = new System.Drawing.Size(400, 30);

            this.txtSearch.Location = new System.Drawing.Point(0, 0);
            this.txtSearch.Size = new System.Drawing.Size(300, 20);

            this.btnSearch.Location = new System.Drawing.Point(310, 0);
            this.btnSearch.Size = new System.Drawing.Size(80, 23);
            this.btnSearch.Text = "Найти";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new EventHandler(btnSearch_Click);

            searchPanel.Controls.Add(txtSearch);
            searchPanel.Controls.Add(btnSearch);

            // DataGridView для пользователей
            this.dataGridViewUsers.Location = new System.Drawing.Point(10, 50);
            this.dataGridViewUsers.Size = new System.Drawing.Size(520, 300);
            this.dataGridViewUsers.AllowUserToAddRows = false;
            this.dataGridViewUsers.AllowUserToDeleteRows = false;
            this.dataGridViewUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewUsers.ReadOnly = true;
            this.dataGridViewUsers.MultiSelect = false;
            this.dataGridViewUsers.RowHeadersVisible = false;

            // Панель кнопок
            buttonPanel.Location = new System.Drawing.Point(10, 360);
            buttonPanel.Size = new System.Drawing.Size(520, 40);

            this.btnAddUser.Text = "Добавить";
            this.btnAddUser.Size = new System.Drawing.Size(80, 30);
            this.btnAddUser.UseVisualStyleBackColor = true;
            this.btnAddUser.Click += new EventHandler(btnAddUser_Click);

            this.btnEditUser.Text = "Изменить";
            this.btnEditUser.Size = new System.Drawing.Size(80, 30);
            this.btnEditUser.UseVisualStyleBackColor = true;
            this.btnEditUser.Click += new EventHandler(btnEditUser_Click);

            this.btnDeleteUser.Text = "Удалить";
            this.btnDeleteUser.Size = new System.Drawing.Size(80, 30);
            this.btnDeleteUser.UseVisualStyleBackColor = true;
            this.btnDeleteUser.Click += new EventHandler(btnDeleteUser_Click);

            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.Size = new System.Drawing.Size(80, 30);
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new EventHandler(btnRefresh_Click);

            this.btnExport.Text = "Экспорт";
            this.btnExport.Size = new System.Drawing.Size(80, 30);
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new EventHandler(btnExport_Click);

            this.btnChangePassword.Text = "Сменить пароль";
            this.btnChangePassword.Size = new System.Drawing.Size(120, 30);
            this.btnChangePassword.UseVisualStyleBackColor = true;
            this.btnChangePassword.Click += new EventHandler(btnChangePassword_Click);

            // Расположение кнопок на панели
            int xPos = 0;
            btnAddUser.Location = new System.Drawing.Point(xPos, 5); xPos += 85;
            btnEditUser.Location = new System.Drawing.Point(xPos, 5); xPos += 85;
            btnDeleteUser.Location = new System.Drawing.Point(xPos, 5); xPos += 85;
            btnRefresh.Location = new System.Drawing.Point(xPos, 5); xPos += 85;
            btnExport.Location = new System.Drawing.Point(xPos, 5); xPos += 85;
            btnChangePassword.Location = new System.Drawing.Point(xPos, 5);

            buttonPanel.Controls.AddRange(new Control[] { btnAddUser, btnEditUser, btnDeleteUser, btnRefresh, btnExport, btnChangePassword });

            // Группа для добавления/редактирования пользователя
            this.groupBox1.Location = new System.Drawing.Point(540, 10);
            this.groupBox1.Size = new System.Drawing.Size(300, 350);
            this.groupBox1.Text = "Данные пользователя";

            this.label1.Text = "Логин:";
            this.label1.Location = new System.Drawing.Point(20, 30);
            this.label1.Size = new System.Drawing.Size(100, 20);

            this.txtNewLogin.Location = new System.Drawing.Point(130, 30);
            this.txtNewLogin.Size = new System.Drawing.Size(150, 20);

            this.label2.Text = "Пароль:";
            this.label2.Location = new System.Drawing.Point(20, 70);
            this.label2.Size = new System.Drawing.Size(100, 20);

            this.txtNewPassword.Location = new System.Drawing.Point(130, 70);
            this.txtNewPassword.Size = new System.Drawing.Size(150, 20);
            this.txtNewPassword.PasswordChar = '*';

            this.label3.Text = "Роль:";
            this.label3.Location = new System.Drawing.Point(20, 110);
            this.label3.Size = new System.Drawing.Size(100, 20);

            this.cmbNewRole.Items.AddRange(new object[] { "Администратор", "Пользователь" });
            this.cmbNewRole.Location = new System.Drawing.Point(130, 110);
            this.cmbNewRole.Size = new System.Drawing.Size(150, 21);
            this.cmbNewRole.SelectedIndex = 1;

            this.groupBox1.Controls.AddRange(new Control[] { label1, txtNewLogin, label2, txtNewPassword, label3, cmbNewRole });

            // Добавляем элементы на вкладку пользователей
            this.tabPageUsers.Controls.AddRange(new Control[] { searchPanel, dataGridViewUsers, buttonPanel, groupBox1 });

            // Настройка вкладки логов
            this.tabPageLogs.Text = "Логи действий";

            this.dataGridViewLogs.Location = new System.Drawing.Point(10, 10);
            this.dataGridViewLogs.Size = new System.Drawing.Size(820, 350);
            this.dataGridViewLogs.AllowUserToAddRows = false;
            this.dataGridViewLogs.ReadOnly = true;
            this.dataGridViewLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewLogs.RowHeadersVisible = false;

            this.btnClearLogs.Text = "Очистить логи";
            this.btnClearLogs.Location = new System.Drawing.Point(10, 370);
            this.btnClearLogs.Size = new System.Drawing.Size(100, 30);
            this.btnClearLogs.UseVisualStyleBackColor = true;
            this.btnClearLogs.Click += new EventHandler(btnClearLogs_Click);

            this.btnExportLogs.Text = "Экспорт логов";
            this.btnExportLogs.Location = new System.Drawing.Point(120, 370);
            this.btnExportLogs.Size = new System.Drawing.Size(100, 30);
            this.btnExportLogs.UseVisualStyleBackColor = true;
            this.btnExportLogs.Click += new EventHandler(btnExportLogs_Click);

            this.tabPageLogs.Controls.AddRange(new Control[] { dataGridViewLogs, btnClearLogs, btnExportLogs });

            // Кнопка выхода
            this.btnLogout.Text = "Выйти";
            this.btnLogout.Location = new System.Drawing.Point(750, 510);
            this.btnLogout.Size = new System.Drawing.Size(100, 30);
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new EventHandler(btnLogout_Click);

            // Заголовок
            this.lblWelcome.Text = "Панель администратора";
            this.lblWelcome.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.Location = new System.Drawing.Point(10, 10);
            this.lblWelcome.Size = new System.Drawing.Size(300, 30);

            // Добавляем все на форму
            this.Controls.AddRange(new Control[] { lblWelcome, tabControl1, btnLogout });

            this.Text = "Администратор - Управление пользователями";
            this.FormClosing += new FormClosingEventHandler(AdminForm_FormClosing);
        }

        private void LoadUsers()
        {
            int retryCount = 0;
            const int maxRetries = 3;

            while (retryCount < maxRetries)
            {
                try
                {
                    using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                    {
                        conn.Open();

                        string query = @"SELECT Id, Login, Role, 
                                        datetime(CreatedDate, 'localtime') as 'Дата создания',
                                        datetime(LastLogin, 'localtime') as 'Последний вход' 
                                        FROM Users ORDER BY Id";

                        using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                        {
                            using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd))
                            {
                                DataTable dt = new DataTable();
                                adapter.Fill(dt);
                                dataGridViewUsers.DataSource = dt;
                            }
                        }

                        conn.Close();
                    }

                    return; // Успешно загрузили, выходим
                }
                catch (SQLiteException ex)
                {
                    retryCount++;

                    if (ex.Message.Contains("locked") && retryCount < maxRetries)
                    {
                        // Ждем перед повторной попыткой
                        System.Threading.Thread.Sleep(100 * retryCount);
                        continue;
                    }
                    else
                    {
                        MessageBox.Show($"Ошибка при загрузке пользователей: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке пользователей: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }

        private void LoadLogs()
        {
            int retryCount = 0;
            const int maxRetries = 3;

            while (retryCount < maxRetries)
            {
                try
                {
                    // Создаем таблицу логов, если ее нет
                    CreateLogsTable();

                    using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                    {
                        conn.Open();

                        string query = @"SELECT 
                                        datetime(Timestamp, 'localtime') as 'Время',
                                        Action as 'Действие',
                                        Details as 'Детали'
                                        FROM AdminLogs ORDER BY Timestamp DESC LIMIT 100";

                        using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                        {
                            using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd))
                            {
                                DataTable dt = new DataTable();
                                adapter.Fill(dt);
                                dataGridViewLogs.DataSource = dt;
                            }
                        }

                        conn.Close();
                    }

                    return; // Успешно загрузили, выходим
                }
                catch (SQLiteException ex)
                {
                    retryCount++;

                    if (ex.Message.Contains("locked") && retryCount < maxRetries)
                    {
                        // Ждем перед повторной попыткой
                        System.Threading.Thread.Sleep(100 * retryCount);
                        continue;
                    }
                    else if (ex.Message.Contains("no such table"))
                    {
                        // Таблица еще не создана, это нормально при первом запуске
                        Console.WriteLine("Таблица логов еще не создана");
                        return;
                    }
                    else
                    {
                        Console.WriteLine($"Ошибка при загрузке логов: {ex.Message}");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при загрузке логов: {ex.Message}");
                    return;
                }
            }
        }

        private void CreateLogsTable()
        {
            int retryCount = 0;
            const int maxRetries = 3;

            while (retryCount < maxRetries)
            {
                try
                {
                    using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                    {
                        conn.Open();

                        string query = @"
                            CREATE TABLE IF NOT EXISTS AdminLogs (
                                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                Timestamp DATETIME DEFAULT CURRENT_TIMESTAMP,
                                Action TEXT NOT NULL,
                                Details TEXT,
                                AdminUser TEXT
                            )";

                        using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                        {
                            cmd.ExecuteNonQuery();
                        }

                        conn.Close();
                    }

                    return; // Успешно создали, выходим
                }
                catch (SQLiteException ex)
                {
                    retryCount++;

                    if (ex.Message.Contains("locked") && retryCount < maxRetries)
                    {
                        // Ждем перед повторной попыткой
                        System.Threading.Thread.Sleep(100 * retryCount);
                        continue;
                    }
                    else
                    {
                        // Просто логируем, не показываем пользователю
                        Console.WriteLine($"Ошибка при создании таблицы логов: {ex.Message}");
                        return;
                    }
                }
            }
        }

        private void AddLog(string action, string details)
        {
            int retryCount = 0;
            const int maxRetries = 3;

            while (retryCount < maxRetries)
            {
                try
                {
                    using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                    {
                        conn.Open();

                        string query = "INSERT INTO AdminLogs (Action, Details) VALUES (@action, @details)";

                        using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@action", action);
                            cmd.Parameters.AddWithValue("@details", details);
                            cmd.ExecuteNonQuery();
                        }

                        conn.Close();
                    }

                    return; // Успешно добавили, выходим
                }
                catch (SQLiteException ex)
                {
                    retryCount++;

                    if (ex.Message.Contains("locked") && retryCount < maxRetries)
                    {
                        // Ждем перед повторной попыткой
                        System.Threading.Thread.Sleep(100 * retryCount);
                        continue;
                    }
                    else
                    {
                        // Просто логируем, не показываем пользователю
                        Console.WriteLine($"Ошибка при добавлении лога: {ex.Message}");
                        return;
                    }
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                LoadUsers();
                return;
            }

            int retryCount = 0;
            const int maxRetries = 3;

            while (retryCount < maxRetries)
            {
                try
                {
                    using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                    {
                        conn.Open();

                        string query = @"SELECT Id, Login, Role, 
                                        datetime(CreatedDate, 'localtime') as 'Дата создания',
                                        datetime(LastLogin, 'localtime') as 'Последний вход' 
                                        FROM Users 
                                        WHERE Login LIKE @search OR Role LIKE @search
                                        ORDER BY Id";

                        using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@search", $"%{searchText}%");

                            using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd))
                            {
                                DataTable dt = new DataTable();
                                adapter.Fill(dt);
                                dataGridViewUsers.DataSource = dt;
                            }
                        }

                        conn.Close();
                    }

                    return; // Успешно нашли, выходим
                }
                catch (SQLiteException ex)
                {
                    retryCount++;

                    if (ex.Message.Contains("locked") && retryCount < maxRetries)
                    {
                        // Ждем перед повторной попыткой
                        System.Threading.Thread.Sleep(100 * retryCount);
                        continue;
                    }
                    else
                    {
                        MessageBox.Show($"Ошибка при поиске: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при поиске: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            string login = txtNewLogin.Text.Trim();
            string password = txtNewPassword.Text;
            string role = cmbNewRole.SelectedItem.ToString();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, заполните все поля", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверка сложности пароля
            if (password.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать минимум 6 символов", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int retryCount = 0;
            const int maxRetries = 3;

            while (retryCount < maxRetries)
            {
                try
                {
                    using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                    {
                        conn.Open();

                        // Генерируем соль и хешируем пароль
                        string salt = PasswordHelper.GenerateSalt();
                        string hashedPassword = PasswordHelper.HashPassword(password, salt);

                        string query = "INSERT INTO Users (Login, Password, Salt, Role) VALUES (@login, @password, @salt, @role)";

                        using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@login", login);
                            cmd.Parameters.AddWithValue("@password", hashedPassword);
                            cmd.Parameters.AddWithValue("@salt", salt);
                            cmd.Parameters.AddWithValue("@role", role);

                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Пользователь успешно добавлен", "Успех",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                                AddLog("Добавление пользователя", $"Добавлен пользователь: {login} ({role})");

                                // Очищаем поля
                                txtNewLogin.Clear();
                                txtNewPassword.Clear();
                                cmbNewRole.SelectedIndex = 1;

                                // Обновляем таблицу
                                LoadUsers();
                                LoadLogs();
                            }
                        }

                        conn.Close();
                    }

                    return; // Успешно добавили, выходим
                }
                catch (SQLiteException ex)
                {
                    retryCount++;

                    if (ex.Message.Contains("locked") && retryCount < maxRetries)
                    {
                        // Ждем перед повторной попыткой
                        System.Threading.Thread.Sleep(100 * retryCount);
                        continue;
                    }
                    else if (ex.Message.Contains("UNIQUE constraint failed"))
                    {
                        MessageBox.Show("Пользователь с таким логином уже существует", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    else
                    {
                        MessageBox.Show($"Ошибка при добавлении пользователя: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }
        }

        private void btnEditUser_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите пользователя для редактирования", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Получаем данные выбранного пользователя
            int selectedRowIndex = dataGridViewUsers.SelectedRows[0].Index;
            int userId = Convert.ToInt32(dataGridViewUsers.Rows[selectedRowIndex].Cells["Id"].Value);
            string currentLogin = dataGridViewUsers.Rows[selectedRowIndex].Cells["Login"].Value.ToString();
            string currentRole = dataGridViewUsers.Rows[selectedRowIndex].Cells["Role"].Value.ToString();

            // Создаем форму для редактирования
            using (EditUserForm editForm = new EditUserForm(currentLogin, currentRole))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    string newRole = editForm.SelectedRole;

                    int retryCount = 0;
                    const int maxRetries = 3;

                    while (retryCount < maxRetries)
                    {
                        try
                        {
                            using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                            {
                                conn.Open();

                                string query = "UPDATE Users SET Role = @role WHERE Id = @id";

                                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                                {
                                    cmd.Parameters.AddWithValue("@role", newRole);
                                    cmd.Parameters.AddWithValue("@id", userId);

                                    int rowsAffected = cmd.ExecuteNonQuery();

                                    if (rowsAffected > 0)
                                    {
                                        MessageBox.Show("Данные пользователя обновлены", "Успех",
                                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                                        AddLog("Изменение пользователя", $"Изменен пользователь: {currentLogin} (новая роль: {newRole})");

                                        LoadUsers();
                                        LoadLogs();
                                    }
                                }

                                conn.Close();
                            }

                            return; // Успешно обновили, выходим
                        }
                        catch (SQLiteException ex)
                        {
                            retryCount++;

                            if (ex.Message.Contains("locked") && retryCount < maxRetries)
                            {
                                // Ждем перед повторной попыткой
                                System.Threading.Thread.Sleep(100 * retryCount);
                                continue;
                            }
                            else
                            {
                                MessageBox.Show($"Ошибка при обновлении пользователя: {ex.Message}", "Ошибка",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Ошибка при обновлении пользователя: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите пользователя для удаления", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Получаем ID выбранного пользователя
            int selectedRowIndex = dataGridViewUsers.SelectedRows[0].Index;
            int userId = Convert.ToInt32(dataGridViewUsers.Rows[selectedRowIndex].Cells["Id"].Value);
            string userLogin = dataGridViewUsers.Rows[selectedRowIndex].Cells["Login"].Value.ToString();

            // Спрашиваем подтверждение
            DialogResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить пользователя '{userLogin}'?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int retryCount = 0;
                const int maxRetries = 3;

                while (retryCount < maxRetries)
                {
                    try
                    {
                        using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                        {
                            conn.Open();

                            string query = "DELETE FROM Users WHERE Id = @id";

                            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                            {
                                cmd.Parameters.AddWithValue("@id", userId);

                                int rowsAffected = cmd.ExecuteNonQuery();

                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Пользователь успешно удален", "Успех",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    AddLog("Удаление пользователя", $"Удален пользователь: {userLogin}");

                                    // Обновляем таблицу
                                    LoadUsers();
                                    LoadLogs();
                                }
                            }

                            conn.Close();
                        }

                        return; // Успешно удалили, выходим
                    }
                    catch (SQLiteException ex)
                    {
                        retryCount++;

                        if (ex.Message.Contains("locked") && retryCount < maxRetries)
                        {
                            // Ждем перед повторной попыткой
                            System.Threading.Thread.Sleep(100 * retryCount);
                            continue;
                        }
                        else
                        {
                            MessageBox.Show($"Ошибка при удалении пользователя: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении пользователя: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите пользователя для смены пароля", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Получаем данные выбранного пользователя
            int selectedRowIndex = dataGridViewUsers.SelectedRows[0].Index;
            string userLogin = dataGridViewUsers.Rows[selectedRowIndex].Cells["Login"].Value.ToString();

            // Создаем форму для смены пароля
            using (ChangePasswordForm changeForm = new ChangePasswordForm(userLogin))
            {
                if (changeForm.ShowDialog() == DialogResult.OK)
                {
                    string newPassword = changeForm.NewPassword;

                    int retryCount = 0;
                    const int maxRetries = 3;

                    while (retryCount < maxRetries)
                    {
                        try
                        {
                            using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                            {
                                conn.Open();

                                // Генерируем новую соль и хешируем новый пароль
                                string newSalt = PasswordHelper.GenerateSalt();
                                string newHashedPassword = PasswordHelper.HashPassword(newPassword, newSalt);

                                string query = "UPDATE Users SET Password = @password, Salt = @salt WHERE Login = @login";

                                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                                {
                                    cmd.Parameters.AddWithValue("@password", newHashedPassword);
                                    cmd.Parameters.AddWithValue("@salt", newSalt);
                                    cmd.Parameters.AddWithValue("@login", userLogin);

                                    int rowsAffected = cmd.ExecuteNonQuery();

                                    if (rowsAffected > 0)
                                    {
                                        MessageBox.Show("Пароль успешно изменен", "Успех",
                                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                                        AddLog("Смена пароля", $"Сменен пароль пользователя: {userLogin}");

                                        LoadLogs();
                                    }
                                }

                                conn.Close();
                            }

                            return; // Успешно сменили пароль, выходим
                        }
                        catch (SQLiteException ex)
                        {
                            retryCount++;

                            if (ex.Message.Contains("locked") && retryCount < maxRetries)
                            {
                                // Ждем перед повторной попыткой
                                System.Threading.Thread.Sleep(100 * retryCount);
                                continue;
                            }
                            else
                            {
                                MessageBox.Show($"Ошибка при смене пароля: {ex.Message}", "Ошибка",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Ошибка при смене пароля: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
                saveDialog.FilterIndex = 1;
                saveDialog.RestoreDirectory = true;
                saveDialog.FileName = $"users_export_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        DataTable dt = (DataTable)dataGridViewUsers.DataSource;

                        using (StreamWriter writer = new StreamWriter(saveDialog.FileName, false, System.Text.Encoding.UTF8))
                        {
                            // Записываем заголовки
                            for (int i = 0; i < dt.Columns.Count; i++)
                            {
                                writer.Write(dt.Columns[i].ColumnName);
                                if (i < dt.Columns.Count - 1) writer.Write(",");
                            }
                            writer.WriteLine();

                            // Записываем данные
                            foreach (DataRow row in dt.Rows)
                            {
                                for (int i = 0; i < dt.Columns.Count; i++)
                                {
                                    string value = row[i].ToString();
                                    // Экранируем запятые и кавычки
                                    if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
                                    {
                                        value = $"\"{value.Replace("\"", "\"\"")}\"";
                                    }
                                    writer.Write(value);
                                    if (i < dt.Columns.Count - 1) writer.Write(",");
                                }
                                writer.WriteLine();
                            }
                        }

                        MessageBox.Show($"Данные успешно экспортированы в файл:\n{saveDialog.FileName}",
                            "Экспорт завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        AddLog("Экспорт данных", $"Экспортированы данные пользователей в файл: {Path.GetFileName(saveDialog.FileName)}");
                        LoadLogs();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadUsers();
            LoadLogs();
        }

        private void btnClearLogs_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Вы уверены, что хотите очистить все логи?",
                "Подтверждение очистки",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int retryCount = 0;
                const int maxRetries = 3;

                while (retryCount < maxRetries)
                {
                    try
                    {
                        using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                        {
                            conn.Open();

                            string query = "DELETE FROM AdminLogs";

                            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                            {
                                cmd.ExecuteNonQuery();
                            }

                            conn.Close();
                        }

                        LoadLogs();
                        MessageBox.Show("Логи успешно очищены", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return; // Успешно очистили, выходим
                    }
                    catch (SQLiteException ex)
                    {
                        retryCount++;

                        if (ex.Message.Contains("locked") && retryCount < maxRetries)
                        {
                            // Ждем перед повторной попыткой
                            System.Threading.Thread.Sleep(100 * retryCount);
                            continue;
                        }
                        else if (ex.Message.Contains("no such table"))
                        {
                            // Таблица не существует, это нормально
                            MessageBox.Show("Таблица логов не существует", "Информация",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                        else
                        {
                            MessageBox.Show($"Ошибка при очистке логов: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }
            }
        }

        private void btnExportLogs_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
                saveDialog.FilterIndex = 1;
                saveDialog.RestoreDirectory = true;
                saveDialog.FileName = $"logs_export_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        DataTable dt = (DataTable)dataGridViewLogs.DataSource;

                        using (StreamWriter writer = new StreamWriter(saveDialog.FileName, false, System.Text.Encoding.UTF8))
                        {
                            // Записываем заголовки
                            for (int i = 0; i < dt.Columns.Count; i++)
                            {
                                writer.Write(dt.Columns[i].ColumnName);
                                if (i < dt.Columns.Count - 1) writer.Write(",");
                            }
                            writer.WriteLine();

                            // Записываем данные
                            foreach (DataRow row in dt.Rows)
                            {
                                for (int i = 0; i < dt.Columns.Count; i++)
                                {
                                    string value = row[i].ToString();
                                    // Экранируем запятые и кавычки
                                    if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
                                    {
                                        value = $"\"{value.Replace("\"", "\"\"")}\"";
                                    }
                                    writer.Write(value);
                                    if (i < dt.Columns.Count - 1) writer.Write(",");
                                }
                                writer.WriteLine();
                            }
                        }

                        MessageBox.Show($"Логи успешно экспортированы в файл:\n{saveDialog.FileName}",
                            "Экспорт завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        AddLog("Экспорт логов", $"Экспортированы логи в файл: {Path.GetFileName(saveDialog.FileName)}");
                        LoadLogs();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при экспорте логов: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AdminForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // При закрытии формы администратора показываем форму авторизации
            // Обработка уже есть в Form1
        }
    }
}