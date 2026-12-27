using System.Drawing;
using System.Windows.Forms;

namespace Gym
{
    partial class LoginForm
    {
        private Label lblUser;
        private TextBox txtUser;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnLogin;

        private void InitializeComponent()
        {
            SuspendLayout();
            Font = new Font("Segoe UI", 11);
            ForeColor = Color.MidnightBlue;
            BackColor = Color.WhiteSmoke;
            Text = "نادي المدى   |   تسجيل الدخول";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            ClientSize = new Size(462, 290);
            lblUser = new Label();
            lblUser.Name = "lblUser";
            lblUser.Location = new Point(25, 55);
            lblUser.Size = new Size(140, 36);
            lblUser.TabIndex = 0;
            lblUser.Text = "اسم المستخدم";
            lblUser.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(lblUser);
            txtUser = new TextBox();
            txtUser.Name = "txtUser";
            txtUser.Location = new Point(168, 58);
            txtUser.Size = new Size(260, 34);
            txtUser.TabIndex = 1;
            this.Controls.Add(txtUser);
            lblPassword = new Label();
            lblPassword.Name = "lblPassword";
            lblPassword.Location = new Point(25, 120);
            lblPassword.Size = new Size(140, 36);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "كلمة المرور";
            lblPassword.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(lblPassword);
            txtPassword = new TextBox();
            txtPassword.Name = "txtPassword";
            txtPassword.Location = new Point(168, 123);
            txtPassword.Size = new Size(260, 34);
            txtPassword.TabIndex = 3;
            txtPassword.PasswordChar = '*';
            this.Controls.Add(txtPassword);
            btnLogin = new Button();
            btnLogin.Name = "btnLogin";
            btnLogin.Location = new Point(168, 190);
            btnLogin.Size = new Size(260, 40);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "دخول";
            btnLogin.BackColor = Color.Teal;
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Click += btnLogin_Click;
            this.Controls.Add(btnLogin);
            AcceptButton = btnLogin;
            ResumeLayout(false);
        }
    }
}

