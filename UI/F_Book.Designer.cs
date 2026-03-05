namespace UI
{
    partial class F_Book
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Designer
        private void InitializeComponent()
        {
            panel1 = new Panel();
            txtId = new TextBox();
            txtTitle = new TextBox();
            txtPrice = new TextBox();
            cmbCategory = new ComboBox();
            cmbPublisher = new ComboBox();
            pbCover = new PictureBox();
            txtFileImg = new TextBox();
            btnLoadImg = new Button();
            btnSave = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnCancel = new Button();
            gv = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            Btn_refresh = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbCover).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gv).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkOrange;
            panel1.Controls.Add(Btn_refresh);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtId);
            panel1.Controls.Add(txtTitle);
            panel1.Controls.Add(txtPrice);
            panel1.Controls.Add(cmbCategory);
            panel1.Controls.Add(cmbPublisher);
            panel1.Controls.Add(pbCover);
            panel1.Controls.Add(txtFileImg);
            panel1.Controls.Add(btnLoadImg);
            panel1.Controls.Add(btnSave);
            panel1.Controls.Add(btnUpdate);
            panel1.Controls.Add(btnDelete);
            panel1.Controls.Add(btnCancel);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(250, 550);
            panel1.TabIndex = 0;
            // 
            // txtId
            // 
            txtId.Location = new Point(10, 30);
            txtId.Name = "txtId";
            txtId.PlaceholderText = "ID";
            txtId.Size = new Size(100, 23);
            txtId.TabIndex = 0;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(10, 70);
            txtTitle.Name = "txtTitle";
            txtTitle.PlaceholderText = "Tên sách";
            txtTitle.Size = new Size(100, 23);
            txtTitle.TabIndex = 1;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(10, 110);
            txtPrice.Name = "txtPrice";
            txtPrice.PlaceholderText = "Giá";
            txtPrice.Size = new Size(100, 23);
            txtPrice.TabIndex = 2;
            // 
            // cmbCategory
            // 
            cmbCategory.Location = new Point(10, 150);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(200, 23);
            cmbCategory.TabIndex = 3;
            // 
            // cmbPublisher
            // 
            cmbPublisher.Location = new Point(10, 190);
            cmbPublisher.Name = "cmbPublisher";
            cmbPublisher.Size = new Size(200, 23);
            cmbPublisher.TabIndex = 4;
            // 
            // pbCover
            // 
            pbCover.BorderStyle = BorderStyle.FixedSingle;
            pbCover.Location = new Point(10, 230);
            pbCover.Name = "pbCover";
            pbCover.Size = new Size(200, 150);
            pbCover.SizeMode = PictureBoxSizeMode.StretchImage;
            pbCover.TabIndex = 5;
            pbCover.TabStop = false;
            // 
            // txtFileImg
            // 
            txtFileImg.Location = new Point(10, 390);
            txtFileImg.Name = "txtFileImg";
            txtFileImg.PlaceholderText = "Đường dẫn ảnh";
            txtFileImg.Size = new Size(150, 23);
            txtFileImg.TabIndex = 6;
            // 
            // btnLoadImg
            // 
            btnLoadImg.Location = new Point(170, 390);
            btnLoadImg.Name = "btnLoadImg";
            btnLoadImg.Size = new Size(75, 23);
            btnLoadImg.TabIndex = 7;
            btnLoadImg.Text = "Chọn ảnh";
            btnLoadImg.Click += BtnLoadImg_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.LawnGreen;
            btnSave.Location = new Point(10, 430);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 8;
            btnSave.Text = "Thêm";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += BtnSave_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Blue;
            btnUpdate.Location = new Point(80, 430);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 9;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += BtnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.Location = new Point(160, 430);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += BtnDelete_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Yellow;
            btnCancel.Location = new Point(10, 470);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // gv
            // 
            gv.Location = new Point(270, 12);
            gv.MultiSelect = false;
            gv.Name = "gv";
            gv.ReadOnly = true;
            gv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gv.Size = new Size(700, 550);
            gv.TabIndex = 1;
            gv.DoubleClick += Gv_DoubleClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 136);
            label1.Name = "label1";
            label1.Size = new Size(29, 15);
            label1.TabIndex = 12;
            label1.Text = "Loai";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 176);
            label2.Name = "label2";
            label2.Size = new Size(78, 15);
            label2.TabIndex = 13;
            label2.Text = "Nha xuat ban";
            // 
            // Btn_refresh
            // 
            Btn_refresh.BackColor = Color.Cyan;
            Btn_refresh.Location = new Point(126, 470);
            Btn_refresh.Name = "Btn_refresh";
            Btn_refresh.Size = new Size(84, 23);
            Btn_refresh.TabIndex = 14;
            Btn_refresh.Text = "Tai Lai";
            Btn_refresh.UseVisualStyleBackColor = false;
            Btn_refresh.Click += Btn_refresh_Click;
            // 
            // F_Book
            // 
            ClientSize = new Size(1000, 580);
            Controls.Add(panel1);
            Controls.Add(gv);
            Name = "F_Book";
            Text = "Quản lý Sách";
            Load += F_Book_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbCover).EndInit();
            ((System.ComponentModel.ISupportInitialize)gv).EndInit();
            ResumeLayout(false);
        }
        #endregion

        private Panel panel1;
        private TextBox txtId, txtTitle, txtPrice, txtFileImg;
        private ComboBox cmbCategory, cmbPublisher;
        private PictureBox pbCover;
        private Button btnLoadImg, btnSave, btnUpdate, btnDelete, btnCancel;
        private DataGridView gv;
        private Label label2;
        private Label label1;
        private Button Btn_refresh;
    }
}
