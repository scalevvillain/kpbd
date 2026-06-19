using System;
using System.Drawing;
using System.Windows.Forms;
using TrudAgency.Services;

namespace TrudAgency.Forms
{
    public class RegisterForm : Form
    {
        private TextBox txtLogin;
        private TextBox txtPassword;
        private TextBox txtPasswordRepeat;
        private Button btnRegister;
        private Button btnCancel;
        private readonly UserService userService;

        public string RegisteredLogin { get; private set; }

        public RegisterForm()
        {
            userService = new UserService();

            Text = "Регистрация пользователя";
            Width = 420;
            Height = 260;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;

            var title = new Label
            {
                Text = "Создание нового пользователя",
                Dock = DockStyle.Top,
                Height = 38,
                Font = new Font(Font.FontFamily, 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            Controls.Add(title);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 120,
                ColumnCount = 2,
                Padding = new Padding(18, 8, 18, 5)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));

            txtLogin = new TextBox { Dock = DockStyle.Fill };
            txtPassword = new TextBox { Dock = DockStyle.Fill, UseSystemPasswordChar = true };
            txtPasswordRepeat = new TextBox { Dock = DockStyle.Fill, UseSystemPasswordChar = true };

            AddRow(layout, 0, "Логин:", txtLogin);
            AddRow(layout, 1, "Пароль:", txtPassword);
            AddRow(layout, 2, "Повтор пароля:", txtPasswordRepeat);
            Controls.Add(layout);

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 55,
                Padding = new Padding(8),
                FlowDirection = FlowDirection.RightToLeft
            };
            btnCancel = new Button { Text = "Отмена", Width = 90, Height = 30, DialogResult = DialogResult.Cancel };
            btnRegister = new Button { Text = "Зарегистрировать", Width = 140, Height = 30 };
            btnRegister.Click += BtnRegister_Click;
            buttons.Controls.Add(btnCancel);
            buttons.Controls.Add(btnRegister);
            Controls.Add(buttons);

            AcceptButton = btnRegister;
            CancelButton = btnCancel;
        }

        private void AddRow(TableLayoutPanel layout, int row, string labelText, Control control)
        {
            layout.RowCount = row + 1;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));

            var label = new Label
            {
                Text = labelText,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 8, 0)
            };
            control.Margin = new Padding(3, 5, 3, 5);

            layout.Controls.Add(label, 0, row);
            layout.Controls.Add(control, 1, row);
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text != txtPasswordRepeat.Text)
            {
                MessageBox.Show("Пароли не совпадают.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string message;
                if (userService.RegisterUser(txtLogin.Text, txtPassword.Text, out message))
                {
                    RegisteredLogin = txtLogin.Text.Trim();
                    MessageBox.Show(message, "Регистрация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show(message, "Регистрация", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка регистрации: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
