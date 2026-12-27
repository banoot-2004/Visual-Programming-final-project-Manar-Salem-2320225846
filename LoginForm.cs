using System;
using System.Windows.Forms;

namespace Gym
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUser.Text != "admin" || txtPassword.Text != "2468")
            {
                MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة");
                txtPassword.Clear();
                txtUser.Focus();
                return;
            }

            DatabaseHelper.open_DB();
            Hide();
            MainForm frm = new MainForm();
            frm.ShowDialog();
            DatabaseHelper.Close_DB();
            txtUser.Clear();
            txtPassword.Clear();
            Show();
            txtUser.Focus();
        }
    }
}
