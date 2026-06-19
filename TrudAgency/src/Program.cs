using System;
using System.Windows.Forms;

namespace TrudAgency
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (var loginForm = new Forms.LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    Application.Run(new Forms.MainForm(loginForm.CurrentUserLogin));
                }
            }
        }
    }
}
