namespace UI
{
    partial class F_Publisher
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            panel1 = new Panel();
            txtDescription = new TextBox();
            txtName = new TextBox();
            txtId = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            BtnUpdate = new Button();
            BtnDelete = new Button();
            BtnSave = new Button();
            BtnCancel = new Button();

            panel2 = new Panel();
            gv = new DataGridView();
            BtnRefresh = new Button();

            // panel1
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel1.BackColor = Color.DarkOrange;
            panel1.Controls.Add(txtDescription);
            panel1.Controls.Add(txtName);
            panel1.Controls.Add(txtId);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(BtnUpdate);
            panel1.Controls.Add(BtnDelete);
            panel1.Controls.Add(BtnSave);
            panel1.Controls.Add(BtnCancel);
            panel1.Location = new Point(12, 12);
            panel1.Size = new Size(250, 423);

            // txtDescription
            txtDescription.Location = new Point(10, 130);
            txtDescription.Size = new Size(220, 23);

            // txtName
            txtName.Location = new Point(10, 90);
            txtName.Size = new Size(220, 23);

            // txtId
            txtId.Location = new Point(10, 50);
            txtId.Size = new Size(220, 23);

            // label3
            label3.AutoSize = true;
            label3.Location = new Point(10, 110);
            label3.Text = "Mô tả";

            // label2
            label2.AutoSize = true;
            label2.Location = new Point(10, 70);
            label2.Text = "Tên nhà xuất bản";

            // label1
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label1.Location = new Point(10, 10);
            label1.Text = "Nhà xuất bản";

            // BtnSave
            BtnSave.Text = "Thêm";
            BtnSave.BackColor = Color.LawnGreen;
            BtnSave.Location = new Point(10, 180);
            BtnSave.Click += BtnSave_Click;

            // BtnUpdate
            BtnUpdate.Text = "Cập nhật";
            BtnUpdate.BackColor = Color.Blue;
            BtnUpdate.Location = new Point(90, 180);
            BtnUpdate.Click += BtnUpdate_Click;

            // BtnDelete
            BtnDelete.Text = "Xóa";
            BtnDelete.BackColor = Color.Red;
            BtnDelete.Location = new Point(180, 180);
            BtnDelete.Click += BtnDelete_Click;

            // BtnCancel
            BtnCancel.Text = "Hủy";
            BtnCancel.BackColor = Color.Yellow;
            BtnCancel.Location = new Point(10, 210);
            BtnCancel.Click += BtnCancel_Click;

            // panel2
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.OrangeRed;
            panel2.Controls.Add(gv);
            panel2.Controls.Add(BtnRefresh);
            panel2.Location = new Point(270, 12);
            panel2.Size = new Size(500, 423);

            // gv
            gv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gv.Location = new Point(3, 50);
            gv.Size = new Size(494, 370);
            gv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gv.MultiSelect = false;
            gv.ReadOnly = true;
            gv.DoubleClick += Gv_DoubleClick;

            // BtnRefresh
            BtnRefresh.Text = "Tải dữ liệu";
            BtnRefresh.Location = new Point(3, 10);
            BtnRefresh.Click += BtnRefresh_Click;

            // Form
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Text = "F_Publisher";
        }
        #endregion

        private Panel panel1;
        private Panel panel2;
        private TextBox txtId, txtName, txtDescription;
        private Label label1, label2, label3;
        private Button BtnSave, BtnUpdate, BtnDelete, BtnCancel, BtnRefresh;
        private DataGridView gv;
    }
}
