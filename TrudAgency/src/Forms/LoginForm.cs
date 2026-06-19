using System;
using System.Drawing;
using System.Windows.Forms;
using TrudAgency.Services;

namespace TrudAgency.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtLogin;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegister;
        private Button btnCancel;
        private readonly UserService userService;

        public string CurrentUserLogin { get; private set; }

        public LoginForm()
        {
            userService = new UserService();

            Text = "Авторизация";
            Width = 420;
            Height = 250;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;

            var title = new Label
            {
                Text = "Вход в систему \"Агентство по трудоустройству\"",
                Dock = DockStyle.Top,
                Height = 42,
                Font = new Font(Font.FontFamily, 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            Controls.Add(title);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 92,
                ColumnCount = 2,
                Padding = new Padding(18, 8, 18, 5)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));

            txtLogin = new TextBox { Dock = DockStyle.Fill };
            txtPassword = new TextBox { Dock = DockStyle.Fill, UseSystemPasswordChar = true };

            AddRow(layout, 0, "Логин:", txtLogin);
            AddRow(layout, 1, "Пароль:", txtPassword);
            Controls.Add(layout);

            

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 55,
                Padding = new Padding(8),
                FlowDirection = FlowDirection.RightToLeft
            };
            btnCancel = new Button { Text = "Отмена", Width = 90, Height = 30, DialogResult = DialogResult.Cancel };
            btnRegister = new Button { Text = "Регистрация", Width = 110, Height = 30 };
            btnLogin = new Button { Text = "Войти", Width = 90, Height = 30 };
            btnLogin.Click += BtnLogin_Click;
            btnRegister.Click += BtnRegister_Click;
            buttons.Controls.Add(btnCancel);
            buttons.Controls.Add(btnRegister);
            buttons.Controls.Add(btnLogin);
            Controls.Add(buttons);

            AcceptButton = btnLogin;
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

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (userService.ValidateUser(txtLogin.Text, txtPassword.Text))
                {
                    CurrentUserLogin = txtLogin.Text.Trim();
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль.", "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка авторизации: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            using (var form = new RegisterForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    txtLogin.Text = form.RegisteredLogin;
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
        }
    }
}
