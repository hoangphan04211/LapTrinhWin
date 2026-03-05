namespace UI
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblUsername;
        private Label lblPassword;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private CheckBox ckRemember;
        private Button btnLogin;
        private Button btnExit;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            lblUsername = new Label();
            lblPassword = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            ckRemember = new CheckBox();
            btnLogin = new Button();
            btnExit = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(30, 30);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(88, 15);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Tên đăng nhập:";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(30, 70);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(60, 15);
            lblPassword.TabIndex = 1;
            lblPassword.Text = "Mật khẩu:";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(130, 27);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(200, 23);
            txtUsername.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(130, 67);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(200, 23);
            txtPassword.TabIndex = 3;
            // 
            // ckRemember
            // 
            ckRemember.AutoSize = true;
            ckRemember.Location = new Point(130, 100);
            ckRemember.Name = "ckRemember";
            ckRemember.Size = new Size(128, 19);
            ckRemember.TabIndex = 4;
            ckRemember.Text = "Ghi nhớ đăng nhập";
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(130, 130);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(90, 23);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Đăng nhập";
            btnLogin.Click += btnLogin_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(240, 130);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(90, 23);
            btnExit.TabIndex = 6;
            btnExit.Text = "Thoát";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(-3, 156);
            label1.Name = "label1";
            label1.Size = new Size(186, 15);
            label1.TabIndex = 7;
            label1.Text = "admin: nguyenvana1 pass: 123456";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(-3, 171);
            label2.Name = "label2";
            label2.Size = new Size(204, 15);
            label2.TabIndex = 7;
            label2.Text = "employee: nguyenvana2 pass: 123456";
            // 
            // LoginForm
            // 
            ClientSize = new Size(688, 264);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblUsername);
            Controls.Add(lblPassword);
            Controls.Add(txtUsername);
            Controls.Add(txtPassword);
            Controls.Add(ckRemember);
            Controls.Add(btnLogin);
            Controls.Add(btnExit);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập";
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private Label label1;
        private Label label2;
    }
}
