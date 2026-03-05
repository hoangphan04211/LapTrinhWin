using Core;
using Service;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace UI
{
    public partial class F_Employee : Form
    {
        private EmployeerService empService = new EmployeerService();

        public F_Employee()
        {
            InitializeComponent();
        }

        private void F_Employee_Load(object sender, EventArgs e)
        {
            gv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gv.MultiSelect = false;
            gv.ReadOnly = true;
            gv.AllowUserToAddRows = false;
            gv.AllowUserToDeleteRows = false;

            // Thiết lập quyền
            ck_permit.DataSource = new[]
            {
                new { Value = 0, Text = "User" },
                new { Value = 1, Text = "Admin" }
            };
            ck_permit.DisplayMember = "Text";
            ck_permit.ValueMember = "Value";

            LoadData();
        }

        private void LoadData()
        {
            List<Employee> employees = empService.DGetAll();
            gv.DataSource = null;
            gv.DataSource = employees;

            gv.Columns["Id"].HeaderText = "Mã";
            gv.Columns["FullName"].HeaderText = "Họ tên";
            gv.Columns["BirthDay"].HeaderText = "Ngày sinh";
            gv.Columns["UserName"].HeaderText = "Tên đăng nhập";
            gv.Columns["ActiveLogin"].HeaderText = "Kích hoạt";
            gv.Columns["Permit"].HeaderText = "Quyền";

            gv.Columns["Password"].Visible = false;
        }

        private void gv_DoubleClick(object sender, EventArgs e)
        {
            if (gv.CurrentRow?.DataBoundItem is Employee emp)
            {
                txtId.Text = emp.Id;
                txt_fullname.Text = emp.FullName;
                dt_Birthday.Value = emp.Birthday;
                txt_username.Text = emp.UserName;
                txt_pass.Text = emp.Password;
                ck_active.Checked = emp.ActiveLogin;
                ck_permit.SelectedValue = emp.Permit;
                BtnSave.Visible = false;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            Employee emp = new Employee()
            {
                Id = txtId.Text,
                FullName = txt_fullname.Text,
                Birthday = dt_Birthday.Value,
                UserName = txt_username.Text,
                Password = txt_pass.Text,
                ActiveLogin = ck_active.Checked,
                Permit = Convert.ToInt32(ck_permit.SelectedValue)
            };

            if (empService.DInsert(emp, out string error))
            {
                MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearFields();
            }
            else
            {
                MessageBox.Show($"Thêm thất bại: {error}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            BtnSave.Visible = true;
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            Employee emp = new Employee()
            {
                Id = txtId.Text,
                FullName = txt_fullname.Text,
                Birthday = dt_Birthday.Value,
                UserName = txt_username.Text,
                Password = txt_pass.Text,
                ActiveLogin = ck_active.Checked,
                Permit = Convert.ToInt32(ck_permit.SelectedValue)
            };

            if (empService.DUpdate(emp, out string error))
            {
                MessageBox.Show("Cập nhật nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearFields();
            }
            else
            {
                MessageBox.Show($"Cập nhật thất bại: {error}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            BtnSave.Visible = true;
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (empService.DDelete(txtId.Text, out string error))
                {
                    MessageBox.Show("Xóa nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show($"Xóa thất bại: {error}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                BtnSave.Visible = true;
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            ClearFields();
            BtnSave.Visible = true;
        }

        private void ClearFields()
        {
            txtId.Clear();
            txt_fullname.Clear();
            txt_username.Clear();
            txt_pass.Clear();
            ck_active.Checked = false;
            ck_permit.SelectedIndex = 0;
            dt_Birthday.Value = DateTime.Now;
            txt_fullname.Focus();
        }
    }
}
