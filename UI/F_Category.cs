using Core;
using Service;

namespace UI
{
    public partial class F_Category : Form
    {
        CategoryService catService = new CategoryService();

        public F_Category()
        {
            InitializeComponent();
        }

        private void F_Category_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            gv.DataSource = null;
            gv.DataSource = catService.GetAll();

            gv.Columns["Id"].HeaderText = "Mã";
            gv.Columns["CateName"].HeaderText = "Tên loại";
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
            if (gv.CurrentRow?.DataBoundItem is Category c)
            {
                txtId.Text = c.Id.ToString();
                txtName.Text = c.CateName;
                txtDescription.Text = c.Description;
                BtnSave.Visible = false;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            Category c = new Category()
            {
                Id = int.Parse(txtId.Text),
                CateName = txtName.Text,
                Description = txtDescription.Text
            };

            if (catService.Add(c, out string error))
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
            Category c = new Category()
            {
                Id = int.Parse(txtId.Text),
                CateName = txtName.Text,
                Description = txtDescription.Text
            };

            if (catService.Update(c, out string error))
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

            if (catService.Delete(int.Parse(txtId.Text), out string error))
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
