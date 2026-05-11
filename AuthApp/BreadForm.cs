using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace AuthApp
{
    public class BreadForm : Form
    {
        private string dbPath = "users.db";

        public string BreadName { get; private set; }
        public string Description { get; private set; }
        public string RecipeText { get; private set; }
        public int PreparationTime { get; private set; }
        public int BakingTemperature { get; private set; }

        private TextBox txtName;
        private TextBox txtDescription;
        private TextBox txtRecipe;
        private TextBox txtPrepTime;
        private TextBox txtTemperature;
        private Button btnSave;
        private Button btnCancel;
        private Button btnCalculateCost;
        private Label lblTotalCost;
        private DataGridView dgvComposition;
        private Button btnAddIngredient;
        private Button btnRemoveIngredient;
        private Panel infoPanel;
        private Label lblName;
        private Label lblDescription;
        private Label lblRecipe;
        private Label lblPrepTime;
        private Label lblTemperature;
        private Panel compositionPanel;
        private Label lblComposition;
        private Label lblStatus; // Для отображения статуса операций
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private Panel addPanel;
        private Label lblSelectMaterial;
        private Label lblQuantity;
        private TextBox txtQuantity;
        private Panel costPanel;
        private Panel buttonPanel;
        private ComboBox cmbMaterials;

        public BreadForm()
        {
            InitializeComponent();
            this.Text = "Добавить хлеб";
            LoadMaterials();
        }

        public BreadForm(string name, string description, string recipe, int prepTime, int temp)
        {
            InitializeComponent();
            this.Text = "Редактировать хлеб";

            txtName.Text = name;
            txtDescription.Text = description;
            txtRecipe.Text = recipe.Replace("||", "\n");
            txtPrepTime.Text = prepTime.ToString();
            txtTemperature.Text = temp.ToString();

            LoadMaterials();
            LoadComposition();
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BreadForm));
            this.infoPanel = new System.Windows.Forms.Panel();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblRecipe = new System.Windows.Forms.Label();
            this.txtRecipe = new System.Windows.Forms.TextBox();
            this.lblPrepTime = new System.Windows.Forms.Label();
            this.txtPrepTime = new System.Windows.Forms.TextBox();
            this.lblTemperature = new System.Windows.Forms.Label();
            this.txtTemperature = new System.Windows.Forms.TextBox();
            this.compositionPanel = new System.Windows.Forms.Panel();
            this.lblComposition = new System.Windows.Forms.Label();
            this.dgvComposition = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.addPanel = new System.Windows.Forms.Panel();
            this.lblSelectMaterial = new System.Windows.Forms.Label();
            this.cmbMaterials = new System.Windows.Forms.ComboBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.btnAddIngredient = new System.Windows.Forms.Button();
            this.btnRemoveIngredient = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.costPanel = new System.Windows.Forms.Panel();
            this.btnCalculateCost = new System.Windows.Forms.Button();
            this.lblTotalCost = new System.Windows.Forms.Label();
            this.buttonPanel = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.infoPanel.SuspendLayout();
            this.compositionPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvComposition)).BeginInit();
            this.addPanel.SuspendLayout();
            this.costPanel.SuspendLayout();
            this.buttonPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // infoPanel
            // 
            this.infoPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.infoPanel.Controls.Add(this.lblName);
            this.infoPanel.Controls.Add(this.txtName);
            this.infoPanel.Controls.Add(this.lblDescription);
            this.infoPanel.Controls.Add(this.txtDescription);
            this.infoPanel.Controls.Add(this.lblRecipe);
            this.infoPanel.Controls.Add(this.txtRecipe);
            this.infoPanel.Controls.Add(this.lblPrepTime);
            this.infoPanel.Controls.Add(this.txtPrepTime);
            this.infoPanel.Controls.Add(this.lblTemperature);
            this.infoPanel.Controls.Add(this.txtTemperature);
            this.infoPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.infoPanel.Location = new System.Drawing.Point(0, 0);
            this.infoPanel.Name = "infoPanel";
            this.infoPanel.Padding = new System.Windows.Forms.Padding(10);
            this.infoPanel.Size = new System.Drawing.Size(682, 250);
            this.infoPanel.TabIndex = 2;
            // 
            // lblName
            // 
            this.lblName.Location = new System.Drawing.Point(10, 15);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(150, 20);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Название хлеба:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(170, 15);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(300, 22);
            this.txtName.TabIndex = 1;
            // 
            // lblDescription
            // 
            this.lblDescription.Location = new System.Drawing.Point(10, 45);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(150, 20);
            this.lblDescription.TabIndex = 2;
            this.lblDescription.Text = "Описание:";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(170, 45);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(300, 22);
            this.txtDescription.TabIndex = 3;
            // 
            // lblRecipe
            // 
            this.lblRecipe.Location = new System.Drawing.Point(10, 75);
            this.lblRecipe.Name = "lblRecipe";
            this.lblRecipe.Size = new System.Drawing.Size(150, 20);
            this.lblRecipe.TabIndex = 4;
            this.lblRecipe.Text = "Рецепт (по шагам):";
            // 
            // txtRecipe
            // 
            this.txtRecipe.Location = new System.Drawing.Point(170, 75);
            this.txtRecipe.Multiline = true;
            this.txtRecipe.Name = "txtRecipe";
            this.txtRecipe.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRecipe.Size = new System.Drawing.Size(300, 100);
            this.txtRecipe.TabIndex = 5;
            // 
            // lblPrepTime
            // 
            this.lblPrepTime.Location = new System.Drawing.Point(10, 185);
            this.lblPrepTime.Name = "lblPrepTime";
            this.lblPrepTime.Size = new System.Drawing.Size(150, 20);
            this.lblPrepTime.TabIndex = 6;
            this.lblPrepTime.Text = "Время приготовления (мин):";
            // 
            // txtPrepTime
            // 
            this.txtPrepTime.Location = new System.Drawing.Point(170, 185);
            this.txtPrepTime.Name = "txtPrepTime";
            this.txtPrepTime.Size = new System.Drawing.Size(100, 22);
            this.txtPrepTime.TabIndex = 7;
            // 
            // lblTemperature
            // 
            this.lblTemperature.Location = new System.Drawing.Point(280, 185);
            this.lblTemperature.Name = "lblTemperature";
            this.lblTemperature.Size = new System.Drawing.Size(150, 20);
            this.lblTemperature.TabIndex = 8;
            this.lblTemperature.Text = "Температура выпечки (°C):";
            // 
            // txtTemperature
            // 
            this.txtTemperature.Location = new System.Drawing.Point(440, 185);
            this.txtTemperature.Name = "txtTemperature";
            this.txtTemperature.Size = new System.Drawing.Size(100, 22);
            this.txtTemperature.TabIndex = 9;
            // 
            // compositionPanel
            // 
            this.compositionPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.compositionPanel.Controls.Add(this.lblComposition);
            this.compositionPanel.Controls.Add(this.dgvComposition);
            this.compositionPanel.Controls.Add(this.addPanel);
            this.compositionPanel.Controls.Add(this.costPanel);
            this.compositionPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.compositionPanel.Location = new System.Drawing.Point(0, 250);
            this.compositionPanel.Name = "compositionPanel";
            this.compositionPanel.Padding = new System.Windows.Forms.Padding(10);
            this.compositionPanel.Size = new System.Drawing.Size(682, 300);
            this.compositionPanel.TabIndex = 1;
            // 
            // lblComposition
            // 
            this.lblComposition.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblComposition.Location = new System.Drawing.Point(10, 10);
            this.lblComposition.Name = "lblComposition";
            this.lblComposition.Size = new System.Drawing.Size(300, 25);
            this.lblComposition.TabIndex = 0;
            this.lblComposition.Text = "Состав хлеба (сырье и количество):";
            // 
            // dgvComposition
            // 
            this.dgvComposition.AllowUserToAddRows = false;
            this.dgvComposition.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvComposition.ColumnHeadersHeight = 29;
            this.dgvComposition.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6});
            this.dgvComposition.Location = new System.Drawing.Point(10, 40);
            this.dgvComposition.Name = "dgvComposition";
            this.dgvComposition.RowHeadersWidth = 51;
            this.dgvComposition.Size = new System.Drawing.Size(550, 150);
            this.dgvComposition.TabIndex = 1;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "ID";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "Сырье";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.HeaderText = "Количество";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.HeaderText = "Ед. изм.";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.HeaderText = "Цена за ед.";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.HeaderText = "Стоимость";
            this.dataGridViewTextBoxColumn6.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            // 
            // addPanel
            // 
            this.addPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.addPanel.Controls.Add(this.lblSelectMaterial);
            this.addPanel.Controls.Add(this.cmbMaterials);
            this.addPanel.Controls.Add(this.lblQuantity);
            this.addPanel.Controls.Add(this.txtQuantity);
            this.addPanel.Controls.Add(this.btnAddIngredient);
            this.addPanel.Controls.Add(this.btnRemoveIngredient);
            this.addPanel.Controls.Add(this.lblStatus);
            this.addPanel.Location = new System.Drawing.Point(10, 200);
            this.addPanel.Name = "addPanel";
            this.addPanel.Size = new System.Drawing.Size(550, 80);
            this.addPanel.TabIndex = 2;
            // 
            // lblSelectMaterial
            // 
            this.lblSelectMaterial.Location = new System.Drawing.Point(10, 15);
            this.lblSelectMaterial.Name = "lblSelectMaterial";
            this.lblSelectMaterial.Size = new System.Drawing.Size(80, 20);
            this.lblSelectMaterial.TabIndex = 0;
            this.lblSelectMaterial.Text = "Сырье:";
            // 
            // cmbMaterials
            // 
            this.cmbMaterials.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMaterials.Location = new System.Drawing.Point(100, 15);
            this.cmbMaterials.Name = "cmbMaterials";
            this.cmbMaterials.Size = new System.Drawing.Size(250, 24);
            this.cmbMaterials.TabIndex = 1;
            // 
            // lblQuantity
            // 
            this.lblQuantity.Location = new System.Drawing.Point(10, 45);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(80, 20);
            this.lblQuantity.TabIndex = 2;
            this.lblQuantity.Text = "Количество:";
            // 
            // txtQuantity
            // 
            this.txtQuantity.Location = new System.Drawing.Point(100, 45);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(100, 22);
            this.txtQuantity.TabIndex = 3;
            this.txtQuantity.Text = "0.5";
            // 
            // btnAddIngredient
            // 
            this.btnAddIngredient.Location = new System.Drawing.Point(220, 45);
            this.btnAddIngredient.Name = "btnAddIngredient";
            this.btnAddIngredient.Size = new System.Drawing.Size(80, 25);
            this.btnAddIngredient.TabIndex = 4;
            this.btnAddIngredient.Text = "Добавить";
            this.btnAddIngredient.UseVisualStyleBackColor = true;
            this.btnAddIngredient.Click += new System.EventHandler(this.btnAddIngredient_Click);
            // 
            // btnRemoveIngredient
            // 
            this.btnRemoveIngredient.Location = new System.Drawing.Point(310, 45);
            this.btnRemoveIngredient.Name = "btnRemoveIngredient";
            this.btnRemoveIngredient.Size = new System.Drawing.Size(80, 25);
            this.btnRemoveIngredient.TabIndex = 5;
            this.btnRemoveIngredient.Text = "Удалить";
            this.btnRemoveIngredient.UseVisualStyleBackColor = true;
            // 
            // lblStatus
            // 
            this.lblStatus.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblStatus.Location = new System.Drawing.Point(400, 45);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(250, 20);
            this.lblStatus.TabIndex = 6;
            // 
            // costPanel
            // 
            this.costPanel.Controls.Add(this.btnCalculateCost);
            this.costPanel.Controls.Add(this.lblTotalCost);
            this.costPanel.Location = new System.Drawing.Point(10, 290);
            this.costPanel.Name = "costPanel";
            this.costPanel.Size = new System.Drawing.Size(550, 40);
            this.costPanel.TabIndex = 3;
            // 
            // btnCalculateCost
            // 
            this.btnCalculateCost.Location = new System.Drawing.Point(10, 5);
            this.btnCalculateCost.Name = "btnCalculateCost";
            this.btnCalculateCost.Size = new System.Drawing.Size(180, 30);
            this.btnCalculateCost.TabIndex = 0;
            this.btnCalculateCost.Text = "Рассчитать себестоимость";
            this.btnCalculateCost.UseVisualStyleBackColor = true;
            // 
            // lblTotalCost
            // 
            this.lblTotalCost.Location = new System.Drawing.Point(200, 10);
            this.lblTotalCost.Name = "lblTotalCost";
            this.lblTotalCost.Size = new System.Drawing.Size(300, 25);
            this.lblTotalCost.TabIndex = 1;
            this.lblTotalCost.Text = "Итого: 0.00 руб.";
            // 
            // buttonPanel
            // 
            this.buttonPanel.Controls.Add(this.btnSave);
            this.buttonPanel.Controls.Add(this.btnCancel);
            this.buttonPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.buttonPanel.Location = new System.Drawing.Point(0, 543);
            this.buttonPanel.Name = "buttonPanel";
            this.buttonPanel.Padding = new System.Windows.Forms.Padding(10);
            this.buttonPanel.Size = new System.Drawing.Size(682, 60);
            this.buttonPanel.TabIndex = 0;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(200, 10);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 35);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(310, 10);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 35);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // BreadForm
            // 
            this.ClientSize = new System.Drawing.Size(682, 603);
            this.Controls.Add(this.buttonPanel);
            this.Controls.Add(this.compositionPanel);
            this.Controls.Add(this.infoPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BreadForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Рецепты хлеба";
            this.infoPanel.ResumeLayout(false);
            this.infoPanel.PerformLayout();
            this.compositionPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvComposition)).EndInit();
            this.addPanel.ResumeLayout(false);
            this.addPanel.PerformLayout();
            this.costPanel.ResumeLayout(false);
            this.buttonPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        public DataGridView CompositionGrid
        {
            get { return dgvComposition; }
        }

        private void LoadMaterials()
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;Pooling=False;"))
                {
                    conn.Open();

                    string query = "SELECT Id, Name, Unit, PricePerUnit FROM RawMaterials ORDER BY Name";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            cmbMaterials.Items.Clear();
                            while (reader.Read())
                            {
                                int id = reader.GetInt32(0);
                                string name = reader.GetString(1);
                                string unit = reader.GetString(2);
                                decimal price = reader.GetDecimal(3);

                                cmbMaterials.Items.Add(new MaterialItem
                                {
                                    Id = id,
                                    Name = name,
                                    Unit = unit,
                                    Price = price,
                                    DisplayText = $"{name} ({unit} - {price:F2} руб.)"
                                });
                            }
                        }
                    }

                    conn.Close();

                    if (cmbMaterials.Items.Count > 0)
                        cmbMaterials.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке сырья: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComposition()
        {
            // Эта функция будет загружать состав, если мы редактируем существующий хлеб
            // Пока оставляем пустой, нужно будет доработать
        }

        private void AddIngredient(TextBox txtQuantity)
        {
            if (cmbMaterials.SelectedItem == null)
            {
                MessageBox.Show("Выберите сырье", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtQuantity.Text, out decimal quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите корректное количество", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MaterialItem material = (MaterialItem)cmbMaterials.SelectedItem;

            // Проверяем, не добавлено ли уже это сырье
            foreach (DataGridViewRow row in dgvComposition.Rows)
            {
                if (row.Cells["MaterialId"].Value != null &&
                    Convert.ToInt32(row.Cells["MaterialId"].Value) == material.Id)
                {
                    MessageBox.Show("Это сырье уже добавлено в состав", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // Рассчитываем стоимость
            decimal cost = quantity * material.Price;

            // Добавляем строку в DataGridView
            int rowIndex = dgvComposition.Rows.Add();
            dgvComposition.Rows[rowIndex].Cells["MaterialId"].Value = material.Id;
            dgvComposition.Rows[rowIndex].Cells["MaterialName"].Value = material.Name;
            dgvComposition.Rows[rowIndex].Cells["Quantity"].Value = quantity;
            dgvComposition.Rows[rowIndex].Cells["Unit"].Value = material.Unit;
            dgvComposition.Rows[rowIndex].Cells["Price"].Value = material.Price;
            dgvComposition.Rows[rowIndex].Cells["Cost"].Value = cost;

            // Обновляем общую стоимость
            CalculateTotalCost();

            // Очищаем поле количества
            txtQuantity.Text = "0.5";
        }

        private void btnRemoveIngredient_Click(object sender, EventArgs e)
        {
            if (dgvComposition.SelectedRows.Count > 0)
            {
                dgvComposition.Rows.RemoveAt(dgvComposition.SelectedRows[0].Index);
                CalculateTotalCost();
            }
            else
            {
                MessageBox.Show("Выберите ингредиент для удаления", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCalculateCost_Click(object sender, EventArgs e)
        {
            CalculateTotalCost();
        }

        private void CalculateTotalCost()
        {
            decimal totalCost = 0;

            try
            {
                // Суммируем стоимость всех ингредиентов
                foreach (DataGridViewRow row in dgvComposition.Rows)
                {
                    if (row.Cells["Cost"].Value != null && row.Cells["Cost"].Value.ToString() != "")
                    {
                        if (decimal.TryParse(row.Cells["Cost"].Value.ToString(), out decimal rowCost))
                        {
                            totalCost += rowCost;
                        }
                    }
                }

                // Отображаем общую стоимость
                lblTotalCost.Text = $"Итого: {totalCost:F2} руб.";

                // Меняем цвет в зависимости от стоимости
                if (totalCost > 500)
                {
                    lblTotalCost.ForeColor = Color.Red;
                    lblTotalCost.Font = new Font(lblTotalCost.Font, FontStyle.Bold);
                }
                else if (totalCost > 200)
                {
                    lblTotalCost.ForeColor = Color.Orange;
                }
                else
                {
                    lblTotalCost.ForeColor = Color.Green;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при расчете стоимости: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название хлеба", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtRecipe.Text))
            {
                MessageBox.Show("Введите рецепт", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtPrepTime.Text, out int prepTime) || prepTime <= 0)
            {
                MessageBox.Show("Введите корректное время приготовления", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtTemperature.Text, out int temp) || temp <= 0)
            {
                MessageBox.Show("Введите корректную температуру", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvComposition.Rows.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы один ингредиент в состав", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            BreadName = txtName.Text.Trim();
            Description = txtDescription.Text.Trim();
            RecipeText = txtRecipe.Text.Replace("\n", "||");
            PreparationTime = prepTime;
            BakingTemperature = temp;

            // Здесь нужно будет сохранить состав в базу данных
            // Пока просто закрываем форму
            this.DialogResult = DialogResult.OK;
        }

        // Вспомогательный класс для хранения информации о сырье
        private class MaterialItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Unit { get; set; }
            public decimal Price { get; set; }
            public string DisplayText { get; set; }

            public override string ToString()
            {
                return DisplayText;
            }
        }

        private void btnAddIngredient_Click(object sender, EventArgs e)
        {
            // Проверяем, выбрано ли сырье
            if (cmbMaterials.SelectedItem == null)
            {
                MessageBox.Show("Выберите сырье из списка", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверяем введенное количество
            string quantityText = txtQuantity.Text.Trim();
            if (string.IsNullOrEmpty(quantityText))
            {
                MessageBox.Show("Введите количество", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Парсим количество
            if (!decimal.TryParse(quantityText, out decimal quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите корректное количество (положительное число)", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Получаем выбранное сырье
            MaterialItem selectedMaterial = (MaterialItem)cmbMaterials.SelectedItem;

            // Проверяем, не добавлено ли уже это сырье
            foreach (DataGridViewRow row in dgvComposition.Rows)
            {
                if (row.Cells["MaterialId"].Value != null)
                {
                    int existingMaterialId = Convert.ToInt32(row.Cells["MaterialId"].Value);
                    if (existingMaterialId == selectedMaterial.Id)
                    {
                        MessageBox.Show("Это сырье уже добавлено в состав.\n" +
                                       "Если нужно изменить количество, удалите и добавьте заново.",
                                       "Ошибка",
                                       MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }

            try
            {
                // Рассчитываем стоимость этого ингредиента
                decimal cost = quantity * selectedMaterial.Price;

                // Добавляем новую строку в таблицу состава
                int rowIndex = dgvComposition.Rows.Add();
                DataGridViewRow newRow = dgvComposition.Rows[rowIndex];

                // Заполняем данные
                newRow.Cells["MaterialId"].Value = selectedMaterial.Id;
                newRow.Cells["MaterialName"].Value = selectedMaterial.Name;
                newRow.Cells["Quantity"].Value = quantity;
                newRow.Cells["Unit"].Value = selectedMaterial.Unit;
                newRow.Cells["Price"].Value = selectedMaterial.Price;
                newRow.Cells["Cost"].Value = cost;

                // Форматируем ячейки с числами
                newRow.Cells["Quantity"].Value = Math.Round(quantity, 3); // Округляем до 3 знаков
                newRow.Cells["Price"].Style.Format = "F2";
                newRow.Cells["Cost"].Style.Format = "F2";

                // Выделяем добавленную строку
                dgvComposition.ClearSelection();
                newRow.Selected = true;
                dgvComposition.FirstDisplayedScrollingRowIndex = rowIndex;

                // Обновляем общую стоимость
                CalculateTotalCost();

                // Очищаем поле количества и устанавливаем фокус
                txtQuantity.Text = "0.5";
                txtQuantity.Focus();
                txtQuantity.SelectAll();

                // Показываем информацию о добавлении
                lblStatus.Text = $"Добавлено: {selectedMaterial.Name} - {quantity} {selectedMaterial.Unit}";

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении ингредиента: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


    }
 }