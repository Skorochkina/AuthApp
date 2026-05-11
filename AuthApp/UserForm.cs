using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace AuthApp
{
    public class UserForm : Form
    {
        private string currentUser;
        private string dbPath = "users.db";

        // Элементы управления
        private Label lblWelcome;
        private Label lblDateTime;
        private TabControl tabControl1;
        private TabPage tabPageRecipes;
        private TabPage tabPageRawMaterials;
        private TabPage tabPageBreadTypes;
        private TabPage tabPageProfile;
        private Button btnLogout;
        private System.Windows.Forms.Timer timer;

        // Для вкладки рецептов
        private ListBox lstRecipes;
        private TextBox txtRecipeDetails;
        private Button btnRefreshRecipes;

        // Для вкладки сырья
        private DataGridView dgvRawMaterials;
        private Button btnAddMaterial;
        private Button btnEditMaterial;
        private Button btnDeleteMaterial;
        private Button btnRefreshMaterials;

        // Для вкладки видов хлеба
        private DataGridView dgvBreadTypes;
        private DataGridView dgvBreadComposition;
        private Button btnAddBread;
        private Button btnEditBread;
        private Button btnDeleteBread;
        private Button btnRefreshBread;
        private Button btnCalculateCost;
        private Label lblTotalCost;

        // Для вкладки профиля
        private Button btnViewEditProfile;
        private Label lblProfileInfo;
        private DataGridView dgvUserData;
        private Button btnChangeOwnPassword;

        public UserForm(string username)
        {
            InitializeComponent();
            currentUser = username;
            lblWelcome.Text = $"Добро пожаловать, {username}!";
            UpdateDateTime();
            StartTimer();
            LoadRecipes();
            LoadRawMaterials();
            LoadBreadTypes();
            LoadUserProfileInfo();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(900, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Пекарня безглютенового хлеба";
            this.MinimumSize = new Size(900, 650);

            // Панель заголовка
            Panel headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 80;
            headerPanel.BackColor = Color.FromArgb(139, 195, 74);

            lblWelcome = new Label();
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.DarkGreen;
            lblWelcome.Location = new Point(20, 15);

            lblDateTime = new Label();
            lblDateTime.AutoSize = true;
            lblDateTime.Font = new Font("Segoe UI", 10F);
            lblDateTime.ForeColor = Color.DarkSlateGray;
            lblDateTime.Location = new Point(20, 45);

            headerPanel.Controls.Add(lblWelcome);
            headerPanel.Controls.Add(lblDateTime);

            // TabControl
            tabControl1 = new TabControl();
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Padding = new Point(15, 10);

            tabPageRecipes = new TabPage();
            tabPageRecipes.Text = "Рецепты хлеба";
            tabPageRecipes.Padding = new Padding(10);

            tabPageRawMaterials = new TabPage();
            tabPageRawMaterials.Text = "Сырье и цены";
            tabPageRawMaterials.Padding = new Padding(10);

            tabPageBreadTypes = new TabPage();
            tabPageBreadTypes.Text = "Виды хлеба";
            tabPageBreadTypes.Padding = new Padding(10);

            tabPageProfile = new TabPage();
            tabPageProfile.Text = "Мой профиль";
            tabPageProfile.Padding = new Padding(10);

            tabControl1.TabPages.Add(tabPageRecipes);
            tabControl1.TabPages.Add(tabPageRawMaterials);
            tabControl1.TabPages.Add(tabPageBreadTypes);
            tabControl1.TabPages.Add(tabPageProfile);

            // Инициализация вкладок
            InitializeRecipesTab();
            InitializeRawMaterialsTab();
            InitializeBreadTypesTab();
            InitializeProfileTab();

            // Панель с кнопкой выхода
            Panel bottomPanel = new Panel();
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.Height = 60;
            bottomPanel.BackColor = Color.LightGray;
            bottomPanel.Padding = new Padding(10);

            btnLogout = new Button();
            btnLogout.Text = "Выйти";
            btnLogout.Size = new Size(100, 35);
            btnLogout.Location = new Point(780, 10);
            btnLogout.Font = new Font("Segoe UI", 10F);
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;

            bottomPanel.Controls.Add(btnLogout);

            // Добавляем все на форму
            this.Controls.Add(tabControl1);
            this.Controls.Add(bottomPanel);
            this.Controls.Add(headerPanel);
        }

        private void InitializeRecipesTab()
        {
            Panel leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Width = 250;
            leftPanel.Padding = new Padding(5);

            Label lblRecipes = new Label();
            lblRecipes.Text = "Рецепты хлеба:";
            lblRecipes.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRecipes.Location = new Point(5, 10);
            lblRecipes.Size = new Size(200, 25);

            lstRecipes = new ListBox();
            lstRecipes.Location = new Point(5, 40);
            lstRecipes.Size = new Size(235, 300);
            lstRecipes.Font = new Font("Segoe UI", 10F);
            lstRecipes.SelectedIndexChanged += lstRecipes_SelectedIndexChanged;

            btnRefreshRecipes = new Button();
            btnRefreshRecipes.Text = "Обновить";
            btnRefreshRecipes.Location = new Point(5, 350);
            btnRefreshRecipes.Size = new Size(100, 30);
            btnRefreshRecipes.UseVisualStyleBackColor = true;
            btnRefreshRecipes.Click += btnRefreshRecipes_Click;

            leftPanel.Controls.Add(lblRecipes);
            leftPanel.Controls.Add(lstRecipes);
            leftPanel.Controls.Add(btnRefreshRecipes);

            Panel rightPanel = new Panel();
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Padding = new Padding(10);

            Label lblRecipeDetails = new Label();
            lblRecipeDetails.Text = "Детали рецепта:";
            lblRecipeDetails.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRecipeDetails.Location = new Point(10, 10);
            lblRecipeDetails.Size = new Size(200, 25);

            txtRecipeDetails = new TextBox();
            txtRecipeDetails.Multiline = true;
            txtRecipeDetails.ScrollBars = ScrollBars.Vertical;
            txtRecipeDetails.Location = new Point(10, 40);
            txtRecipeDetails.Size = new Size(580, 400);
            txtRecipeDetails.Font = new Font("Segoe UI", 10F);
            txtRecipeDetails.ReadOnly = true;
            txtRecipeDetails.BackColor = Color.White;

            rightPanel.Controls.Add(lblRecipeDetails);
            rightPanel.Controls.Add(txtRecipeDetails);

            tabPageRecipes.Controls.Add(rightPanel);
            tabPageRecipes.Controls.Add(leftPanel);
        }

        private void InitializeRawMaterialsTab()
        {
            dgvRawMaterials = new DataGridView();
            dgvRawMaterials.Dock = DockStyle.Top;
            dgvRawMaterials.Height = 400;
            dgvRawMaterials.AllowUserToAddRows = false;
            dgvRawMaterials.ReadOnly = true;
            dgvRawMaterials.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRawMaterials.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRawMaterials.BackgroundColor = Color.White;

            Panel buttonPanel = new Panel();
            buttonPanel.Dock = DockStyle.Bottom;
            buttonPanel.Height = 50;
            buttonPanel.Padding = new Padding(10);

            btnAddMaterial = new Button();
            btnAddMaterial.Text = "Добавить";
            btnAddMaterial.Size = new Size(100, 30);
            btnAddMaterial.Location = new Point(10, 10);
            btnAddMaterial.UseVisualStyleBackColor = true;
            btnAddMaterial.Click += btnAddMaterial_Click;

            btnEditMaterial = new Button();
            btnEditMaterial.Text = "Изменить";
            btnEditMaterial.Size = new Size(100, 30);
            btnEditMaterial.Location = new Point(120, 10);
            btnEditMaterial.UseVisualStyleBackColor = true;
            btnEditMaterial.Click += btnEditMaterial_Click;

            btnDeleteMaterial = new Button();
            btnDeleteMaterial.Text = "Удалить";
            btnDeleteMaterial.Size = new Size(100, 30);
            btnDeleteMaterial.Location = new Point(230, 10);
            btnDeleteMaterial.UseVisualStyleBackColor = true;
            btnDeleteMaterial.Click += btnDeleteMaterial_Click;

            btnRefreshMaterials = new Button();
            btnRefreshMaterials.Text = "Обновить";
            btnRefreshMaterials.Size = new Size(100, 30);
            btnRefreshMaterials.Location = new Point(340, 10);
            btnRefreshMaterials.UseVisualStyleBackColor = true;
            btnRefreshMaterials.Click += btnRefreshMaterials_Click;

            buttonPanel.Controls.Add(btnAddMaterial);
            buttonPanel.Controls.Add(btnEditMaterial);
            buttonPanel.Controls.Add(btnDeleteMaterial);
            buttonPanel.Controls.Add(btnRefreshMaterials);

            tabPageRawMaterials.Controls.Add(buttonPanel);
            tabPageRawMaterials.Controls.Add(dgvRawMaterials);
        }

        private void InitializeBreadTypesTab()
        {
            Panel topPanel = new Panel();
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 250;
            topPanel.Padding = new Padding(5);

            Label lblBreadTypes = new Label();
            lblBreadTypes.Text = "Виды хлеба:";
            lblBreadTypes.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblBreadTypes.Location = new Point(5, 10);
            lblBreadTypes.Size = new Size(150, 25);

            dgvBreadTypes = new DataGridView();
            dgvBreadTypes.Location = new Point(5, 40);
            dgvBreadTypes.Size = new Size(850, 150);
            dgvBreadTypes.AllowUserToAddRows = false;
            dgvBreadTypes.ReadOnly = true;
            dgvBreadTypes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBreadTypes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBreadTypes.BackgroundColor = Color.White;
            dgvBreadTypes.SelectionChanged += dgvBreadTypes_SelectionChanged;

            topPanel.Controls.Add(lblBreadTypes);
            topPanel.Controls.Add(dgvBreadTypes);

            Panel middlePanel = new Panel();
            middlePanel.Dock = DockStyle.Top;
            middlePanel.Height = 200;
            middlePanel.Padding = new Padding(5);

            Label lblComposition = new Label();
            lblComposition.Text = "Состав выбранного хлеба:";
            lblComposition.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblComposition.Location = new Point(5, 10);
            lblComposition.Size = new Size(200, 25);

            dgvBreadComposition = new DataGridView();
            dgvBreadComposition.Location = new Point(5, 40);
            dgvBreadComposition.Size = new Size(850, 120);
            dgvBreadComposition.AllowUserToAddRows = false;
            dgvBreadComposition.ReadOnly = true;
            dgvBreadComposition.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBreadComposition.BackgroundColor = Color.White;

            middlePanel.Controls.Add(lblComposition);
            middlePanel.Controls.Add(dgvBreadComposition);

            Panel bottomPanel = new Panel();
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.Height = 120;
            bottomPanel.Padding = new Padding(10);
            bottomPanel.BackColor = Color.FromArgb(240, 240, 240);

            btnAddBread = new Button();
            btnAddBread.Text = "Добавить хлеб";
            btnAddBread.Size = new Size(120, 35);
            btnAddBread.Location = new Point(10, 10);
            btnAddBread.UseVisualStyleBackColor = true;
            btnAddBread.Click += btnAddBread_Click;

            btnEditBread = new Button();
            btnEditBread.Text = "Изменить хлеб";
            btnEditBread.Size = new Size(120, 35);
            btnEditBread.Location = new Point(140, 10);
            btnEditBread.UseVisualStyleBackColor = true;
            btnEditBread.Click += btnEditBread_Click;

            btnDeleteBread = new Button();
            btnDeleteBread.Text = "Удалить хлеб";
            btnDeleteBread.Size = new Size(120, 35);
            btnDeleteBread.Location = new Point(270, 10);
            btnDeleteBread.UseVisualStyleBackColor = true;
            btnDeleteBread.Click += btnDeleteBread_Click;

            btnRefreshBread = new Button();
            btnRefreshBread.Text = "Обновить";
            btnRefreshBread.Size = new Size(100, 35);
            btnRefreshBread.Location = new Point(400, 10);
            btnRefreshBread.UseVisualStyleBackColor = true;
            btnRefreshBread.Click += btnRefreshBread_Click;

            btnCalculateCost = new Button();
            btnCalculateCost.Text = "Рассчитать себестоимость";
            btnCalculateCost.Size = new Size(180, 35);
            btnCalculateCost.Location = new Point(10, 55);
            btnCalculateCost.UseVisualStyleBackColor = true;
            btnCalculateCost.Click += btnCalculateCost_Click;

            lblTotalCost = new Label();
            lblTotalCost.Text = "Себестоимость: 0.00 руб.";
            lblTotalCost.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTotalCost.ForeColor = Color.DarkRed;
            lblTotalCost.Location = new Point(200, 60);
            lblTotalCost.Size = new Size(300, 30);

            bottomPanel.Controls.Add(btnAddBread);
            bottomPanel.Controls.Add(btnEditBread);
            bottomPanel.Controls.Add(btnDeleteBread);
            bottomPanel.Controls.Add(btnRefreshBread);
            bottomPanel.Controls.Add(btnCalculateCost);
            bottomPanel.Controls.Add(lblTotalCost);

            tabPageBreadTypes.Controls.Add(bottomPanel);
            tabPageBreadTypes.Controls.Add(middlePanel);
            tabPageBreadTypes.Controls.Add(topPanel);
        }

        private void InitializeProfileTab()
        {
            Panel profilePanel = new Panel();
            profilePanel.Dock = DockStyle.Top;
            profilePanel.Height = 100;
            profilePanel.Padding = new Padding(10);
            profilePanel.BackColor = Color.FromArgb(240, 248, 255);

            lblProfileInfo = new Label();
            lblProfileInfo.Text = "Информация о вашем профиле:";
            lblProfileInfo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblProfileInfo.Location = new Point(10, 10);
            lblProfileInfo.Size = new Size(400, 30);

            btnViewEditProfile = new Button();
            btnViewEditProfile.Text = "Просмотреть/Редактировать профиль";
            btnViewEditProfile.Size = new Size(250, 35);
            btnViewEditProfile.Location = new Point(10, 50);
            btnViewEditProfile.Font = new Font("Segoe UI", 10F);
            btnViewEditProfile.UseVisualStyleBackColor = true;
            btnViewEditProfile.Click += btnViewEditProfile_Click;

            btnChangeOwnPassword = new Button();
            btnChangeOwnPassword.Text = "Сменить мой пароль";
            btnChangeOwnPassword.Size = new Size(180, 35);
            btnChangeOwnPassword.Location = new Point(270, 50);
            btnChangeOwnPassword.Font = new Font("Segoe UI", 10F);
            btnChangeOwnPassword.UseVisualStyleBackColor = true;
            btnChangeOwnPassword.Click += btnChangeOwnPassword_Click;

            profilePanel.Controls.Add(lblProfileInfo);
            profilePanel.Controls.Add(btnViewEditProfile);
            profilePanel.Controls.Add(btnChangeOwnPassword);

            dgvUserData = new DataGridView();
            dgvUserData.Dock = DockStyle.Fill;
            dgvUserData.AllowUserToAddRows = false;
            dgvUserData.AllowUserToDeleteRows = false;
            dgvUserData.ReadOnly = true;
            dgvUserData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUserData.BackgroundColor = Color.White;
            dgvUserData.RowHeadersVisible = false;

            Panel infoPanel = new Panel();
            infoPanel.Dock = DockStyle.Bottom;
            infoPanel.Height = 80;
            infoPanel.Padding = new Padding(10);
            infoPanel.BackColor = Color.FromArgb(255, 250, 240);

            Label lblInfo = new Label();
            lblInfo.Text = "Здесь вы можете просмотреть и отредактировать информацию о своем профиле.\n" +
                          "Для изменения роли или других важных данных обратитесь к администратору.";
            lblInfo.Font = new Font("Segoe UI", 9F);
            lblInfo.Location = new Point(10, 10);
            lblInfo.Size = new Size(800, 60);

            infoPanel.Controls.Add(lblInfo);

            tabPageProfile.Controls.Add(dgvUserData);
            tabPageProfile.Controls.Add(infoPanel);
            tabPageProfile.Controls.Add(profilePanel);
        }

        private void UpdateDateTime()
        {
            lblDateTime.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy HH:mm:ss");
        }

        private void StartTimer()
        {
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000;
            timer.Tick += (sender, e) => UpdateDateTime();
            timer.Start();
        }

        private void LoadRecipes()
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                {
                    conn.Open();

                    string query = "SELECT Id, BreadName, Description FROM BreadRecipes ORDER BY BreadName";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            lstRecipes.Items.Clear();
                            while (reader.Read())
                            {
                                string breadName = reader["BreadName"].ToString();
                                string description = reader["Description"].ToString();
                                string displayText = $"{breadName} ({(string.IsNullOrEmpty(description) ? "без описания" : description)})";

                                lstRecipes.Items.Add(new RecipeItem
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    DisplayText = displayText
                                });
                            }
                        }
                    }

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке рецептов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRawMaterials()
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                {
                    conn.Open();

                    string query = "SELECT Id, Name, Unit, PricePerUnit, Supplier FROM RawMaterials ORDER BY Name";

                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvRawMaterials.DataSource = dt;
                    }

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке сырья: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBreadTypes()
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                {
                    conn.Open();

                    string query = @"
                        SELECT br.Id, br.BreadName, br.Description, 
                               br.PreparationTime, br.BakingTemperature,
                               COUNT(rc.Id) as IngredientsCount
                        FROM BreadRecipes br
                        LEFT JOIN RecipeComposition rc ON br.Id = rc.BreadId
                        GROUP BY br.Id, br.BreadName, br.Description, 
                                 br.PreparationTime, br.BakingTemperature
                        ORDER BY br.BreadName";

                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvBreadTypes.DataSource = dt;
                    }

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке видов хлеба: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBreadComposition(int breadId)
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                {
                    conn.Open();

                    string query = @"
                        SELECT rm.Name as 'Сырье', 
                               rc.Quantity as 'Количество',
                               rm.Unit as 'Единица измерения',
                               rm.PricePerUnit as 'Цена за единицу',
                               (rc.Quantity * rm.PricePerUnit) as 'Стоимость'
                        FROM RecipeComposition rc
                        JOIN RawMaterials rm ON rc.MaterialId = rm.Id
                        WHERE rc.BreadId = @breadId
                        ORDER BY rm.Name";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@breadId", breadId);

                        using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvBreadComposition.DataSource = dt;
                        }
                    }

                    CalculateTotalCost(breadId);

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке состава: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadUserProfileInfo()
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                {
                    conn.Open();

                    string query = @"SELECT Login, Role, 
                                    datetime(CreatedDate, 'localtime') as 'Дата регистрации',
                                    datetime(LastLogin, 'localtime') as 'Последний вход'
                                    FROM Users WHERE Login = @login";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", currentUser);

                        using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvUserData.DataSource = dt;
                        }
                    }

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных профиля: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CalculateTotalCost(int breadId)
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                {
                    conn.Open();

                    string query = @"
                        SELECT SUM(rc.Quantity * rm.PricePerUnit) as TotalCost
                        FROM RecipeComposition rc
                        JOIN RawMaterials rm ON rc.MaterialId = rm.Id
                        WHERE rc.BreadId = @breadId";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@breadId", breadId);

                        object result = cmd.ExecuteScalar();
                        decimal totalCost = result != DBNull.Value ? Convert.ToDecimal(result) : 0;

                        lblTotalCost.Text = $"Себестоимость: {totalCost:F2} руб.";
                    }

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при расчете стоимости: {ex.Message}");
            }
        }

        // Обработчики событий
        private void lstRecipes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstRecipes.SelectedItem is RecipeItem selectedRecipe)
            {
                try
                {
                    using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                    {
                        conn.Open();

                        string query = "SELECT RecipeText, PreparationTime, BakingTemperature FROM BreadRecipes WHERE Id = @id";

                        using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedRecipe.Id);

                            using (SQLiteDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    string recipeText = reader["RecipeText"].ToString();
                                    int prepTime = Convert.ToInt32(reader["PreparationTime"]);
                                    int temp = Convert.ToInt32(reader["BakingTemperature"]);

                                    string fullRecipe = $"РЕЦЕПТ: {((RecipeItem)lstRecipes.SelectedItem).DisplayText.Split('(')[0].Trim()}\n\n";
                                    fullRecipe += $"Время приготовления: {prepTime} минут\n";
                                    fullRecipe += $"Температура выпечки: {temp}°C\n\n";
                                    fullRecipe += $"ПОШАГОВЫЙ РЕЦЕПТ:\n{recipeText.Replace("||", "\n")}";

                                    txtRecipeDetails.Text = fullRecipe;
                                }
                            }
                        }

                        conn.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке рецепта: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRefreshRecipes_Click(object sender, EventArgs e)
        {
            LoadRecipes();
        }

        private void btnAddMaterial_Click(object sender, EventArgs e)
        {
            using (MaterialForm form = new MaterialForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                        {
                            conn.Open();

                            string query = "INSERT INTO RawMaterials (Name, Unit, PricePerUnit, Supplier) VALUES (@name, @unit, @price, @supplier)";

                            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                            {
                                cmd.Parameters.AddWithValue("@name", form.MaterialName);
                                cmd.Parameters.AddWithValue("@unit", form.Unit);
                                cmd.Parameters.AddWithValue("@price", form.Price);
                                cmd.Parameters.AddWithValue("@supplier", form.Supplier);

                                cmd.ExecuteNonQuery();
                            }

                            conn.Close();

                            LoadRawMaterials();
                            MessageBox.Show("Сырье успешно добавлено!", "Успех",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (SQLiteException ex)
                    {
                        if (ex.Message.Contains("UNIQUE"))
                        {
                            MessageBox.Show("Сырье с таким названием уже существует!", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            MessageBox.Show($"Ошибка при добавлении сырья: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void btnEditMaterial_Click(object sender, EventArgs e)
        {
            if (dgvRawMaterials.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите сырье для редактирования", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int materialId = Convert.ToInt32(dgvRawMaterials.SelectedRows[0].Cells["Id"].Value);
            string materialName = dgvRawMaterials.SelectedRows[0].Cells["Name"].Value.ToString();
            string unit = dgvRawMaterials.SelectedRows[0].Cells["Unit"].Value.ToString();
            decimal price = Convert.ToDecimal(dgvRawMaterials.SelectedRows[0].Cells["PricePerUnit"].Value);
            string supplier = dgvRawMaterials.SelectedRows[0].Cells["Supplier"].Value.ToString();

            using (MaterialForm form = new MaterialForm(materialName, unit, price, supplier))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                        {
                            conn.Open();

                            string query = "UPDATE RawMaterials SET Name = @name, Unit = @unit, PricePerUnit = @price, Supplier = @supplier WHERE Id = @id";

                            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                            {
                                cmd.Parameters.AddWithValue("@id", materialId);
                                cmd.Parameters.AddWithValue("@name", form.MaterialName);
                                cmd.Parameters.AddWithValue("@unit", form.Unit);
                                cmd.Parameters.AddWithValue("@price", form.Price);
                                cmd.Parameters.AddWithValue("@supplier", form.Supplier);

                                cmd.ExecuteNonQuery();
                            }

                            conn.Close();

                            LoadRawMaterials();
                            MessageBox.Show("Сырье успешно обновлено!", "Успех",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (SQLiteException ex)
                    {
                        if (ex.Message.Contains("UNIQUE"))
                        {
                            MessageBox.Show("Сырье с таким названием уже существует!", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            MessageBox.Show($"Ошибка при обновлении сырья: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void btnDeleteMaterial_Click(object sender, EventArgs e)
        {
            if (dgvRawMaterials.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите сырье для удаления", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int materialId = Convert.ToInt32(dgvRawMaterials.SelectedRows[0].Cells["Id"].Value);
            string materialName = dgvRawMaterials.SelectedRows[0].Cells["Name"].Value.ToString();

            DialogResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить сырье '{materialName}'?\n" +
                "Это также удалит его из всех рецептов!",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                    {
                        conn.Open();

                        string query = "DELETE FROM RawMaterials WHERE Id = @id";

                        using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", materialId);
                            cmd.ExecuteNonQuery();
                        }

                        conn.Close();

                        LoadRawMaterials();
                        MessageBox.Show("Сырье успешно удалено!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении сырья: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRefreshMaterials_Click(object sender, EventArgs e)
        {
            LoadRawMaterials();
        }

        private void dgvBreadTypes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBreadTypes.SelectedRows.Count > 0)
            {
                int breadId = Convert.ToInt32(dgvBreadTypes.SelectedRows[0].Cells["Id"].Value);
                LoadBreadComposition(breadId);
            }
        }

        private void btnAddBread_Click(object sender, EventArgs e)
        {
            using (BreadForm form = new BreadForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                        {
                            conn.Open();

                            string query = @"INSERT INTO BreadRecipes (BreadName, Description, RecipeText, PreparationTime, BakingTemperature) 
                                           VALUES (@name, @desc, @recipe, @time, @temp)";

                            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                            {
                                cmd.Parameters.AddWithValue("@name", form.BreadName);
                                cmd.Parameters.AddWithValue("@desc", form.Description);
                                cmd.Parameters.AddWithValue("@recipe", form.RecipeText);
                                cmd.Parameters.AddWithValue("@time", form.PreparationTime);
                                cmd.Parameters.AddWithValue("@temp", form.BakingTemperature);

                                cmd.ExecuteNonQuery();
                            }

                            conn.Close();

                            LoadBreadTypes();
                            LoadRecipes();
                            MessageBox.Show("Хлеб успешно добавлен!", "Успех",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (SQLiteException ex)
                    {
                        if (ex.Message.Contains("UNIQUE"))
                        {
                            MessageBox.Show("Хлеб с таким названием уже существует!", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            MessageBox.Show($"Ошибка при добавлении хлеба: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void btnEditBread_Click(object sender, EventArgs e)
        {
            if (dgvBreadTypes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите хлеб для редактирования", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int breadId = Convert.ToInt32(dgvBreadTypes.SelectedRows[0].Cells["Id"].Value);
            string breadName = dgvBreadTypes.SelectedRows[0].Cells["BreadName"].Value.ToString();
            string description = dgvBreadTypes.SelectedRows[0].Cells["Description"].Value.ToString();

            // Загружаем остальные данные
            string recipeText = "";
            int prepTime = 0;
            int temp = 0;

            try
            {
                using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                {
                    conn.Open();

                    string query = "SELECT RecipeText, PreparationTime, BakingTemperature FROM BreadRecipes WHERE Id = @id";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", breadId);

                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                recipeText = reader["RecipeText"].ToString();
                                prepTime = Convert.ToInt32(reader["PreparationTime"]);
                                temp = Convert.ToInt32(reader["BakingTemperature"]);
                            }
                        }
                    }

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных хлеба: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (BreadForm form = new BreadForm(breadName, description, recipeText, prepTime, temp))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                        {
                            conn.Open();

                            string query = @"UPDATE BreadRecipes SET 
                                           BreadName = @name, 
                                           Description = @desc, 
                                           RecipeText = @recipe, 
                                           PreparationTime = @time, 
                                           BakingTemperature = @temp 
                                           WHERE Id = @id";

                            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                            {
                                cmd.Parameters.AddWithValue("@id", breadId);
                                cmd.Parameters.AddWithValue("@name", form.BreadName);
                                cmd.Parameters.AddWithValue("@desc", form.Description);
                                cmd.Parameters.AddWithValue("@recipe", form.RecipeText);
                                cmd.Parameters.AddWithValue("@time", form.PreparationTime);
                                cmd.Parameters.AddWithValue("@temp", form.BakingTemperature);

                                cmd.ExecuteNonQuery();
                            }

                            conn.Close();

                            LoadBreadTypes();
                            LoadRecipes();
                            MessageBox.Show("Хлеб успешно обновлен!", "Успех",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (SQLiteException ex)
                    {
                        if (ex.Message.Contains("UNIQUE"))
                        {
                            MessageBox.Show("Хлеб с таким названием уже существует!", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            MessageBox.Show($"Ошибка при обновлении хлеба: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void btnDeleteBread_Click(object sender, EventArgs e)
        {
            if (dgvBreadTypes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите хлеб для удаления", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int breadId = Convert.ToInt32(dgvBreadTypes.SelectedRows[0].Cells["Id"].Value);
            string breadName = dgvBreadTypes.SelectedRows[0].Cells["BreadName"].Value.ToString();

            DialogResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить хлеб '{breadName}'?\n" +
                "Это также удалит все связанные записи о составе!",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                    {
                        conn.Open();

                        string query = "DELETE FROM BreadRecipes WHERE Id = @id";

                        using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", breadId);
                            cmd.ExecuteNonQuery();
                        }

                        conn.Close();

                        LoadBreadTypes();
                        LoadRecipes();
                        dgvBreadComposition.DataSource = null;
                        lblTotalCost.Text = "Себестоимость: 0.00 руб.";

                        MessageBox.Show("Хлеб успешно удален!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении хлеба: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRefreshBread_Click(object sender, EventArgs e)
        {
            LoadBreadTypes();
        }

        private void btnCalculateCost_Click(object sender, EventArgs e)
        {
            if (dgvBreadTypes.SelectedRows.Count > 0)
            {
                int breadId = Convert.ToInt32(dgvBreadTypes.SelectedRows[0].Cells["Id"].Value);
                CalculateTotalCost(breadId);
            }
            else
            {
                MessageBox.Show("Выберите хлеб для расчета себестоимости", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnViewEditProfile_Click(object sender, EventArgs e)
        {
            string currentRole = "";
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                {
                    conn.Open();

                    string query = "SELECT Role FROM Users WHERE Login = @login";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", currentUser);
                        currentRole = cmd.ExecuteScalar()?.ToString() ?? "Пользователь";
                    }

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при получении роли: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (EditUserForm editForm = new EditUserForm(currentUser, currentRole, true))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show("Профиль успешно обновлен!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadUserProfileInfo();
                    lblWelcome.Text = $"Добро пожаловать, {currentUser}!";
                }
            }
        }

        private void btnChangeOwnPassword_Click(object sender, EventArgs e)
        {
            using (ChangePasswordForm changeForm = new ChangePasswordForm(currentUser))
            {
                if (changeForm.ShowDialog() == DialogResult.OK)
                {
                    string newPassword = changeForm.NewPassword;

                    try
                    {
                        using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                        {
                            conn.Open();

                            string newSalt = PasswordHelper.GenerateSalt();
                            string newHashedPassword = PasswordHelper.HashPassword(newPassword, newSalt);

                            string query = "UPDATE Users SET Password = @password, Salt = @salt WHERE Login = @login";

                            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                            {
                                cmd.Parameters.AddWithValue("@password", newHashedPassword);
                                cmd.Parameters.AddWithValue("@salt", newSalt);
                                cmd.Parameters.AddWithValue("@login", currentUser);

                                int rowsAffected = cmd.ExecuteNonQuery();

                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Пароль успешно изменен!", "Успех",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                            }

                            conn.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при смене пароля: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (timer != null)
            {
                timer.Stop();
                timer.Dispose();
            }

            this.Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            if (timer != null)
            {
                timer.Stop();
                timer.Dispose();
            }
        }

        private class RecipeItem
        {
            public int Id { get; set; }
            public string DisplayText { get; set; }

            public override string ToString()
            {
                return DisplayText;
            }
        }
    }
}