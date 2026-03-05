using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Core;
using Service;

namespace UI
{
    public partial class F_SearchNXBCategory : Form
    {
        private CategoryService categoryService = new CategoryService();
        private PublisherService publisherService = new PublisherService();
        private BookService bookService = new BookService();

        public F_SearchNXBCategory()
        {
            InitializeComponent();
        }

        private void F_SearchNXBCategory_Load(object sender, EventArgs e)
        {
            cbCategory.DataSource = categoryService.GetAll();
            cbCategory.DisplayMember = "CateName";
            cbCategory.ValueMember = "Id";

            cbPublisher.DataSource = publisherService.GetAll();
            cbPublisher.DisplayMember = "Name";
            cbPublisher.ValueMember = "Id";

            LoadData();
        }

        private void LoadData(int? cateId = null, int? pubId = null)
        {
            var books = bookService.GetAll();
            if (cateId != null) books = books.FindAll(b => b.CategoryId == cateId);
            if (pubId != null) books = books.FindAll(b => b.PublisherId == pubId);

            gv.DataSource = books;
            gv.Columns["Id"].HeaderText = "Mã";
            gv.Columns["Title"].HeaderText = "Tên sách";
            gv.Columns["CategoryId"].HeaderText = "Loại sách";
            gv.Columns["PublisherId"].HeaderText = "NXB";
            gv.Columns["Price"].HeaderText = "Giá";
            gv.Columns["FileImg"].HeaderText = "Hình";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int? cateId = cbCategory.SelectedItem != null ? (int?)((Core.Category)cbCategory.SelectedItem).Id : null;
            int? pubId = cbPublisher.SelectedItem != null ? (int?)((Core.Publisher)cbPublisher.SelectedItem).Id : null;
            LoadData(cateId, pubId);
        }
    }
}
