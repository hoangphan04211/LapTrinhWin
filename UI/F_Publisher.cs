using Core;
using Service;

namespace UI
{
    public partial class F_Publisher : Form
    {
        PublisherService pubService = new PublisherService();

        public F_Publisher()
        {
            InitializeComponent();
        }

        private void F_Publisher_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            gv.DataSource = null;
            gv.DataSource = pubService.GetAll();

            gv.Columns["Id"].HeaderText = "Mã";
            gv.Columns["Name"].HeaderText = "Tên";
            gv.Columns["Description"].HeaderText = "Mô tả";
            gv.Columns["FileImg"].Visible = false;

            ClearFields();
        }

        private void ClearFields()
        {
            txtId.Clear();
            txtName.Clear();
            txtDescription.Clear();
            txtId.Focus();
            BtnSave.Visible = true;
        }

        private void Gv_DoubleClick(object sender, EventArgs e)
        {
            if (gv.CurrentRow?.DataBoundItem is Publisher p)
            {
                txtId.Text = p.Id.ToString();
                txtName.Text = p.Name;
                txtDescription.Text = p.Description;
                BtnSave.Visible = false;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            Publisher p = new Publisher()
            {
                Id = int.Parse(txtId.Text),
                Name = txtName.Text,
                Description = txtDescription.Text
            };

            if (pubService.Add(p, out string error))
            {
                MessageBox.Show("Thêm thành công!");
                LoadData();
            }
            else
            {
                MessageBox.Show($"Thêm thất bại: {error}");
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            Publisher p = new Publisher()
            {
                Id = int.Parse(txtId.Text),
                Name = txtName.Text,
                Description = txtDescription.Text
            };

            if (pubService.Update(p, out string error))
            {
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
            }
            else
            {
                MessageBox.Show($"Cập nhật thất bại: {error}");
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text)) return;

            if (pubService.Delete(int.Parse(txtId.Text), out string error))
            {
                MessageBox.Show("Xóa thành công!");
                LoadData();
            }
            else
            {
                MessageBox.Show($"Xóa thất bại: {error}");
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
