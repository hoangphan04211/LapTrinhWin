using Core;
using Service;
using System.IO;

namespace UI
{
    public partial class F_Book : Form
    {
        BookService bookService = new BookService();
        CategoryService categoryService = new CategoryService();
        PublisherService publisherService = new PublisherService();

        public F_Book() { InitializeComponent(); }

        private void F_Book_Load(object sender, EventArgs e)
        {
            cmbCategory.DataSource = categoryService.GetAll();
            cmbCategory.DisplayMember = "CateName";
            cmbCategory.ValueMember = "Id";

            cmbPublisher.DataSource = publisherService.GetAll();
            cmbPublisher.DisplayMember = "PublisherName";
            cmbPublisher.ValueMember = "Id";

            LoadData();
        }

        private void LoadData()
        {
            gv.DataSource = null;
            gv.DataSource = bookService.GetAll();
            gv.Columns["FileImg"].Visible = false;
        }

        private void Gv_DoubleClick(object sender, EventArgs e)
        {
            // Reset form trước khi gán dữ liệu
            txtFileImg.Clear();
            pbCover.Image = null;

            if (gv.CurrentRow?.DataBoundItem is Book b)
            {
                txtId.Text = b.Id.ToString();
                txtTitle.Text = b.Title;
                txtPrice.Text = b.Price.ToString();
                cmbCategory.SelectedValue = b.CategoryId;
                cmbPublisher.SelectedValue = b.PublisherId ?? 0;
                txtFileImg.Text = b.FileImg;

                if (!string.IsNullOrEmpty(b.FileImg) && File.Exists(b.FileImg))
                {
                    pbCover.Image = Image.FromFile(b.FileImg);
                }
            }
        }


        private void BtnLoadImg_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Image Files|*.jpg;*.png;*.bmp";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                txtFileImg.Text = dlg.FileName;
                pbCover.Image = Image.FromFile(dlg.FileName);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            Book b = new Book
            {
                Id = int.Parse(txtId.Text),
                Title = txtTitle.Text,
                Price = decimal.Parse(txtPrice.Text),
                CategoryId = (int)cmbCategory.SelectedValue,
                PublisherId = cmbPublisher.SelectedValue != null ? (int?)cmbPublisher.SelectedValue : null,
                FileImg = txtFileImg.Text
            };

            if (bookService.Add(b, out string error)) { LoadData(); ClearFields(); MessageBox.Show("Thêm sách thành công"); }
            else MessageBox.Show(error);
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            Book b = new Book
            {
                Id = int.Parse(txtId.Text),
                Title = txtTitle.Text,
                Price = decimal.Parse(txtPrice.Text),
                CategoryId = (int)cmbCategory.SelectedValue,
                PublisherId = cmbPublisher.SelectedValue != null ? (int?)cmbPublisher.SelectedValue : null,
                FileImg = txtFileImg.Text
            };

            if (bookService.Update(b, out string error)) { LoadData(); ClearFields(); MessageBox.Show("Cập nhật sách thành công"); }
            else MessageBox.Show(error);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (bookService.Delete(int.Parse(txtId.Text), out string error)) { LoadData(); ClearFields(); MessageBox.Show("Xóa sách thành công"); }
            else MessageBox.Show(error);
        }

        private void BtnCancel_Click(object sender, EventArgs e) { ClearFields(); }

        private void ClearFields()
        {
            txtId.Clear(); txtTitle.Clear(); txtPrice.Clear(); txtFileImg.Clear();
            cmbCategory.SelectedIndex = 0; cmbPublisher.SelectedIndex = 0; pbCover.Image = null;
        }

        private void Btn_refresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
