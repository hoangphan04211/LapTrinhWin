using System;
using System.IO;
using System.Windows.Forms;
using Core;
using Service;

namespace UI
{
    public partial class LoginForm : Form
    {
        private EmployeerService empService = new EmployeerService();
        private string fileLogin = "login.txt"; // lưu thông tin đăng nhập

        public LoginForm()
        {
            InitializeComponent();
            LoadRememberedLogin();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            Employee emp = empService.DGetAll().Find(x => x.UserName == username && x.Password == password);

            if (emp == null)
            {
                if (!empService.DGetAll().Exists(x => x.UserName == username))
                    MessageBox.Show("Tên đăng nhập không tồn tại!");
                else
                    MessageBox.Show("Mật khẩu không đúng!");
                return;
            }

            // Ghi nhớ đăng nhập
            if (ckRemember.Checked)
                File.WriteAllText(fileLogin, $"{emp.UserName}|{emp.Password}");
            else if (File.Exists(fileLogin))
                File.Delete(fileLogin);

            // Mở MainForm
            this.Hide();
            MainForm main = new MainForm(emp);
            main.WindowState = FormWindowState.Maximized;
            main.Show();
        }

        private void LoadRememberedLogin()
        {
            if (File.Exists(fileLogin))
            {
                string[] info = File.ReadAllText(fileLogin).Split('|');
                if (info.Length == 2)
                {
                    txtUsername.Text = info[0];
                    txtPassword.Text = info[1];
                    ckRemember.Checked = true;
                }
            }
        }
    }
}
