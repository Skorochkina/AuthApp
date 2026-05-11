using System;
using System.Windows.Forms;

namespace AuthApp
{
    public class EditUserForm : Form
    {
        private string login;
        public string SelectedRole { get; private set; }
        private bool isUserMode; // true - режим пользователя, false - режим администратора

        private Label lblLogin;
        private Label lblRole;
        private ComboBox cmbRole;
        private Button btnSave;
        private Button btnCancel;
        private TextBox txtEmail; // Пример дополнительного поля
        private TextBox txtPhone; // Пример дополнительного поля

        public EditUserForm(string login, string currentRole, bool userMode = false)
        {
            this.login = login;
            this.isUserMode = userMode;
            InitializeComponent();

            lblLogin.Text = $"Пользователь: {login}";
            cmbRole.SelectedItem = currentRole;

            if (isUserMode)
            {
                this.Text = "Мой профиль";
                lblRole.Visible = false;
                cmbRole.Visible = false;
                LoadUserAdditionalInfo();
            }
        }

        private void InitializeComponent()
        {
            this.Size = new System.Drawing.Size(400, isUserMode ? 350 : 200);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            this.lblLogin = new Label();
            this.lblRole = new Label();
            this.cmbRole = new ComboBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();

            int yPos = 20;

            // lblLogin
            this.lblLogin.Location = new System.Drawing.Point(20, yPos);
            this.lblLogin.Size = new System.Drawing.Size(350, 20);
            this.lblLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            yPos += 30;

            if (!isUserMode)
            {
                // lblRole
                this.lblRole.Text = "Роль:";
                this.lblRole.Location = new System.Drawing.Point(20, yPos);
                this.lblRole.Size = new System.Drawing.Size(100, 20);

                // cmbRole
                this.cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
                this.cmbRole.Items.AddRange(new object[] { "Администратор", "Пользователь" });
                this.cmbRole.Location = new System.Drawing.Point(80, yPos);
                this.cmbRole.Size = new System.Drawing.Size(150, 21);
                yPos += 40;
            }

            if (isUserMode)
            {
                // Дополнительные поля для пользователя
                Label lblEmail = new Label();
                lblEmail.Text = "Email:";
                lblEmail.Location = new System.Drawing.Point(20, yPos);
                lblEmail.Size = new System.Drawing.Size(100, 20);

                this.txtEmail = new TextBox();
                this.txtEmail.Location = new System.Drawing.Point(80, yPos);
                this.txtEmail.Size = new System.Drawing.Size(250, 20);
                yPos += 30;

                Label lblPhone = new Label();
                lblPhone.Text = "Телефон:";
                lblPhone.Location = new System.Drawing.Point(20, yPos);
                lblPhone.Size = new System.Drawing.Size(100, 20);

                this.txtPhone = new TextBox();
                this.txtPhone.Location = new System.Drawing.Point(80, yPos);
                this.txtPhone.Size = new System.Drawing.Size(250, 20);
                yPos += 40;

                this.Controls.Add(lblEmail);
                this.Controls.Add(txtEmail);
                this.Controls.Add(lblPhone);
                this.Controls.Add(txtPhone);
            }

            // btnSave
            this.btnSave.Text = "Сохранить";
            this.btnSave.Location = new System.Drawing.Point(100, yPos);
            this.btnSave.Size = new System.Drawing.Size(80, 30);
            this.btnSave.DialogResult = DialogResult.OK;
            this.btnSave.Click += new EventHandler(btnSave_Click);

            // btnCancel
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Location = new System.Drawing.Point(200, yPos);
            this.btnCancel.Size = new System.Drawing.Size(80, 30);
            this.btnCancel.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[] { lblLogin, lblRole, cmbRole, btnSave, btnCancel });
        }

        private void LoadUserAdditionalInfo()
        {
            // Здесь можно загрузить дополнительные данные пользователя из базы
            // Например, email, телефон и т.д.
            // Пока оставляем пустым
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (isUserMode)
            {
                // В режиме пользователя сохраняем только дополнительные данные
                // Роль не меняем
                SelectedRole = "Пользователь"; // Или получаем текущую роль из БД

                // Здесь можно сохранить дополнительные данные (email, телефон)
                if (!IsValidEmail(txtEmail.Text) && !string.IsNullOrEmpty(txtEmail.Text))
                {
                    MessageBox.Show("Введите корректный email", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else
            {
                SelectedRole = cmbRole.SelectedItem.ToString();
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}