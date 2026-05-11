using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace AuthApp
{
    public class Form1 : Form
    {
        private string dbPath = "users.db";

        // Объявляем элементы управления
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtLogin;
        private TextBox txtPassword;
        private ComboBox cmbRole;
        private PictureBox pictureBox1;
        private Label label4;
        private Button btnLogin;

        public Form1()
        {
            InitializeComponent();
            InitializeDatabase();
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Script MT Bold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Maroon;
            this.label1.Location = new System.Drawing.Point(95, 107);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Логин:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Script MT Bold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Maroon;
            this.label2.Location = new System.Drawing.Point(95, 147);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "Пароль:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Script MT Bold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Maroon;
            this.label3.Location = new System.Drawing.Point(95, 185);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 18);
            this.label3.TabIndex = 2;
            this.label3.Text = "Роль:";
            // 
            // txtLogin
            // 
            this.txtLogin.Location = new System.Drawing.Point(175, 103);
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new System.Drawing.Size(231, 22);
            this.txtLogin.TabIndex = 3;
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(175, 143);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(231, 22);
            this.txtPassword.TabIndex = 4;
            // 
            // cmbRole
            // 
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.FormattingEnabled = true;
            this.cmbRole.Items.AddRange(new object[] {
            "Администратор",
            "Пользователь"});
            this.cmbRole.Location = new System.Drawing.Point(175, 183);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(231, 24);
            this.cmbRole.TabIndex = 5;
            // 
            // btnLogin
            // 
            this.btnLogin.Location = new System.Drawing.Point(175, 226);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(139, 30);
            this.btnLogin.TabIndex = 6;
            this.btnLogin.Text = "Войти";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::AuthApp.Properties.Resources.icon;
            this.pictureBox1.Location = new System.Drawing.Point(-3, 1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(157, 90);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label4.Font = new System.Drawing.Font("Script MT Bold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(150, 30);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(276, 30);
            this.label4.TabIndex = 8;
            this.label4.Text = "GlutenFree Bakery Manager";
            // 
            // Form1
            // 
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(427, 282);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtLogin);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.cmbRole);
            this.Controls.Add(this.btnLogin);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.Text = "Авторизация";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void InitializeDatabase()
        {
            // Удаляем старую базу данных, если она есть
            if (File.Exists(dbPath))
            {
                try
                {
                    File.Delete(dbPath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось удалить старую БД: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            // Создаем новую базу данных с правильной структурой
            using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                conn.Open();

                // Создаем таблицу с полной структурой
                string createTableQuery = @"
            CREATE TABLE Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Login TEXT NOT NULL UNIQUE,
                Password TEXT NOT NULL,
                Salt TEXT NOT NULL,
                Role TEXT NOT NULL,
                CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
                LastLogin DATETIME
            )";

                using (SQLiteCommand cmd = new SQLiteCommand(createTableQuery, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                // Добавляем тестовых пользователей
                AddTestUsers(conn);

                conn.Close();
            }
            // Создаем таблицу сырья
            string createRawMaterialsTable = @"
        CREATE TABLE IF NOT EXISTS RawMaterials (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT NOT NULL UNIQUE,
            Unit TEXT NOT NULL,
            PricePerUnit DECIMAL(10,2) NOT NULL,
            Supplier TEXT,
            LastUpdated DATETIME DEFAULT CURRENT_TIMESTAMP
        )";

            // Создаем таблицу рецептов хлеба
            string createBreadRecipesTable = @"
        CREATE TABLE IF NOT EXISTS BreadRecipes (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            BreadName TEXT NOT NULL UNIQUE,
            Description TEXT,
            RecipeText TEXT NOT NULL,
            PreparationTime INTEGER, -- в минутах
            BakingTemperature INTEGER, -- в градусах
            CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP
        )";

            // Создаем таблицу состава рецептов (связь между хлебом и сырьем)
            string createRecipeCompositionTable = @"
        CREATE TABLE IF NOT EXISTS RecipeComposition (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            BreadId INTEGER NOT NULL,
            MaterialId INTEGER NOT NULL,
            Quantity DECIMAL(10,3) NOT NULL,
            FOREIGN KEY (BreadId) REFERENCES BreadRecipes(Id) ON DELETE CASCADE,
            FOREIGN KEY (MaterialId) REFERENCES RawMaterials(Id) ON DELETE CASCADE,
            UNIQUE(BreadId, MaterialId)
        )";

            using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                conn.Open();

                using (SQLiteCommand cmd = new SQLiteCommand(createRawMaterialsTable, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                using (SQLiteCommand cmd = new SQLiteCommand(createBreadRecipesTable, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                using (SQLiteCommand cmd = new SQLiteCommand(createRecipeCompositionTable, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                // Добавляем тестовые данные, если таблицы пустые
                AddTestDataIfEmpty(conn);

                conn.Close();
            }
        }

        private void AddTestDataIfEmpty(SQLiteConnection conn)
        {
            // Проверяем и добавляем тестовое сырье
            string checkMaterials = "SELECT COUNT(*) FROM RawMaterials";
            using (SQLiteCommand cmd = new SQLiteCommand(checkMaterials, conn))
            {
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                if (count == 0)
                {
                    string[] materials = {
                "INSERT INTO RawMaterials (Name, Unit, PricePerUnit, Supplier) VALUES ('Безглютеновая мука', 'кг', 250.00, 'ООО \"Здоровое питание\"')",
                "INSERT INTO RawMaterials (Name, Unit, PricePerUnit, Supplier) VALUES ('Кукурузный крахмал', 'кг', 180.00, 'ООО \"Здоровое питание\"')",
                "INSERT INTO RawMaterials (Name, Unit, PricePerUnit, Supplier) VALUES ('Рисовая мука', 'кг', 220.00, 'ООО \"Здоровое питание\"')",
                "INSERT INTO RawMaterials (Name, Unit, PricePerUnit, Supplier) VALUES ('Ксантановая камедь', 'кг', 1500.00, 'ИП \"ХимСнаб\"')",
                "INSERT INTO RawMaterials (Name, Unit, PricePerUnit, Supplier) VALUES ('Дрожжи сухие', 'кг', 400.00, 'ОАО \"Хлебопродукт\"')",
                "INSERT INTO RawMaterials (Name, Unit, PricePerUnit, Supplier) VALUES ('Соль', 'кг', 50.00, 'ОАО \"Хлебопродукт\"')",
                "INSERT INTO RawMaterials (Name, Unit, PricePerUnit, Supplier) VALUES ('Сахар', 'кг', 80.00, 'ОАО \"Хлебопродукт\"')",
                "INSERT INTO RawMaterials (Name, Unit, PricePerUnit, Supplier) VALUES ('Масло подсолнечное', 'л', 120.00, 'ООО \"Маслозавод\"')",
                "INSERT INTO RawMaterials (Name, Unit, PricePerUnit, Supplier) VALUES ('Вода', 'л', 0.50, 'Водоканал')"
            };

                    foreach (string query in materials)
                    {
                        using (SQLiteCommand insertCmd = new SQLiteCommand(query, conn))
                        {
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }
            }

            // Проверяем и добавляем тестовые рецепты
            string checkRecipes = "SELECT COUNT(*) FROM BreadRecipes";
            using (SQLiteCommand cmd = new SQLiteCommand(checkRecipes, conn))
            {
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                if (count == 0)
                {
                    // Добавляем базовый рецепт безглютенового хлеба
                    string recipeQuery = @"
                INSERT INTO BreadRecipes (BreadName, Description, RecipeText, PreparationTime, BakingTemperature) 
                VALUES ('Классический безглютеновый хлеб', 
                       'Базовый рецепт безглютенового хлеба с мягкой текстурой',
                       'Шаг 1: Смешайте все сухие ингредиенты в большой миске.\n' ||
                       'Шаг 2: В отдельной миске смешайте теплую воду, дрожжи и сахар.\n' ||
                       'Шаг 3: Добавьте масло в дрожжевую смесь.\n' ||
                       'Шаг 4: Постепенно соединяйте сухие и жидкие ингредиенты, перемешивая до однородности.\n' ||
                       'Шаг 5: Накройте тесто и оставьте в теплом месте на 60 минут.\n' ||
                       'Шаг 6: Переложите тесто в форму для выпечки.\n' ||
                       'Шаг 7: Выпекайте при 180°C 40-45 минут до золотистой корочки.',
                       90, 180)";

                    using (SQLiteCommand insertCmd = new SQLiteCommand(recipeQuery, conn))
                    {
                        insertCmd.ExecuteNonQuery();
                    }
                }
            }
        }

        private void AddTestUsers(SQLiteConnection conn)
        {
            // Добавляем тестовых пользователей с зашифрованными паролями
            string[] logins = { "admin", "ivan", "maria", "alex", "user" };
            string[] passwords = { "admin123", "ivan123", "maria123", "alex123", "user123" };
            string[] roles = { "Администратор", "Пользователь", "Пользователь", "Администратор", "Пользователь" };

            for (int i = 0; i < logins.Length; i++)
            {
                string salt = PasswordHelper.GenerateSalt();
                string hashedPassword = PasswordHelper.HashPassword(passwords[i], salt);

                string query = "INSERT INTO Users (Login, Password, Salt, Role) VALUES (@login, @password, @salt, @role)";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@login", logins[i]);
                    cmd.Parameters.AddWithValue("@password", hashedPassword);
                    cmd.Parameters.AddWithValue("@salt", salt);
                    cmd.Parameters.AddWithValue("@role", roles[i]);

                    try
                    {
                        cmd.ExecuteNonQuery();
                    }
                    catch (SQLiteException)
                    {
                        // Игнорируем ошибки при добавлении существующих пользователей
                    }
                }
            }

            MessageBox.Show("База данных пересоздана с новой структурой.\n" +
                           "Доступные пользователи:\n" +
                           "- admin / admin123 (Администратор)\n" +
                           "- alex / alex123 (Администратор)\n" +
                           "- ivan / ivan123 (Пользователь)\n" +
                           "- maria / maria123 (Пользователь)\n" +
                           "- user / user123 (Пользователь)",
                           "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;
            string role = cmbRole.SelectedItem.ToString();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, заполните все поля", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Закрываем все возможные предыдущие соединения
            System.Threading.Thread.Sleep(100); // Небольшая пауза

            // Проверяем учетные данные в базе данных
            using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT Password, Salt FROM Users WHERE Login = @login AND Role = @role";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@role", role);

                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Проверяем, есть ли значения
                                if (reader.IsDBNull(0) || reader.IsDBNull(1))
                                {
                                    ShowLoginError();
                                    return;
                                }

                                string storedPassword = reader["Password"].ToString();
                                string salt = reader["Salt"].ToString();

                                // Проверяем пароль с хешированием
                                if (PasswordHelper.VerifyPassword(password, salt, storedPassword))
                                {
                                    // Обновляем время последнего входа
                                    UpdateLastLogin(conn, login);

                                    MessageBox.Show("Вход выполнен", "Успешно",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    // Закрываем соединение перед открытием новой формы
                                    conn.Close();

                                    // Небольшая пауза для гарантированного освобождения БД
                                    System.Threading.Thread.Sleep(50);

                                    // Определяем какую форму открывать
                                    if (role == "Администратор")
                                    {
                                        AdminForm adminForm = new AdminForm();
                                        adminForm.Show();
                                        this.Hide();

                                        adminForm.FormClosed += (s, args) => this.Show();
                                    }
                                    else
                                    {
                                        UserForm userForm = new UserForm(login);
                                        userForm.Show();
                                        this.Hide();

                                        userForm.FormClosed += (s, args) => this.Show();
                                    }
                                }
                                else
                                {
                                    ShowLoginError();
                                }
                            }
                            else
                            {
                                ShowLoginError();
                            }
                        }
                    }
                }
                catch (SQLiteException ex)
                {
                    if (ex.Message.Contains("locked"))
                    {
                        // Пытаемся снова через некоторое время
                        System.Threading.Thread.Sleep(200);
                        btnLogin_Click(sender, e); // Рекурсивный вызов
                    }
                    else
                    {
                        MessageBox.Show($"Ошибка базы данных: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                finally
                {
                    if (conn.State == ConnectionState.Open)
                    {
                        conn.Close();
                    }
                }
            }
        }


        private void UpdateLastLogin(SQLiteConnection conn, string login)
{
    string query = "UPDATE Users SET LastLogin = datetime('now') WHERE Login = @login";
    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
    {
        cmd.Parameters.AddWithValue("@login", login);
        cmd.ExecuteNonQuery();
    }
}

private void ShowLoginError()
{
    MessageBox.Show("Вы ввели неправильный логин/пароль", "Ошибка авторизации",
        MessageBoxButtons.OK, MessageBoxIcon.Error);

    txtPassword.Clear();
    txtPassword.Focus();
}
}
}