using System.Windows.Forms;
using System.Drawing;

namespace UI
{
    partial class F_Category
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
            label4 = new Label();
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
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gv).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel1.BackColor = Color.DarkOrange;
            panel1.Controls.Add(label4);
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
            panel1.Name = "panel1";
            panel1.Size = new Size(250, 423);
            panel1.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(10, 35);
            label4.Name = "label4";
            label4.Size = new Size(18, 15);
            label4.TabIndex = 10;
            label4.Text = "ID";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(10, 130);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(220, 23);
            txtDescription.TabIndex = 0;
            // 
            // txtName
            // 
            txtName.Location = new Point(10, 90);
            txtName.Name = "txtName";
            txtName.Size = new Size(220, 23);
            txtName.TabIndex = 1;
            // 
            // txtId
            // 
            txtId.Location = new Point(10, 50);
            txtId.Name = "txtId";
            txtId.Size = new Size(220, 23);
            txtId.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(10, 110);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 3;
            label3.Text = "Mô tả";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 70);
            label2.Name = "label2";
            label2.Size = new Size(74, 15);
            label2.TabIndex = 4;
            label2.Text = "Tên loại sách";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label1.Location = new Point(10, 10);
            label1.Name = "label1";
            label1.Size = new Size(92, 25);
            label1.TabIndex = 5;
            label1.Text = "Loại sách";
            // 
            // BtnUpdate
            // 
            BtnUpdate.BackColor = Color.Blue;
            BtnUpdate.Location = new Point(90, 180);
            BtnUpdate.Name = "BtnUpdate";
            BtnUpdate.Size = new Size(75, 23);
            BtnUpdate.TabIndex = 6;
            BtnUpdate.Text = "Cập nhật";
            BtnUpdate.UseVisualStyleBackColor = false;
            BtnUpdate.Click += BtnUpdate_Click;
            // 
            // BtnDelete
            // 
            BtnDelete.BackColor = Color.Red;
            BtnDelete.Location = new Point(180, 180);
            BtnDelete.Name = "BtnDelete";
            BtnDelete.Size = new Size(75, 23);
            BtnDelete.TabIndex = 7;
            BtnDelete.Text = "Xóa";
            BtnDelete.UseVisualStyleBackColor = false;
            BtnDelete.Click += BtnDelete_Click;
            // 
            // BtnSave
            // 
            BtnSave.BackColor = Color.LawnGreen;
            BtnSave.Location = new Point(10, 180);
            BtnSave.Name = "BtnSave";
            BtnSave.Size = new Size(75, 23);
            BtnSave.TabIndex = 8;
            BtnSave.Text = "Thêm";
            BtnSave.UseVisualStyleBackColor = false;
            BtnSave.Click += BtnSave_Click;
            // 
            // BtnCancel
            // 
            BtnCancel.BackColor = Color.Yellow;
            BtnCancel.Location = new Point(10, 210);
            BtnCancel.Name = "BtnCancel";
            BtnCancel.Size = new Size(75, 23);
            BtnCancel.TabIndex = 9;
            BtnCancel.Text = "Hủy";
            BtnCancel.UseVisualStyleBackColor = false;
            BtnCancel.Click += BtnCancel_Click;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.OrangeRed;
            panel2.Controls.Add(gv);
            panel2.Controls.Add(BtnRefresh);
            panel2.Location = new Point(270, 12);
            panel2.Name = "panel2";
            panel2.Size = new Size(500, 423);
            panel2.TabIndex = 1;
            // 
            // gv
            // 
            gv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gv.Location = new Point(3, 50);
            gv.MultiSelect = false;
            gv.Name = "gv";
            gv.ReadOnly = true;
            gv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gv.Size = new Size(794, 693);
            gv.TabIndex = 0;
            gv.DoubleClick += Gv_DoubleClick;
            // 
            // BtnRefresh
            // 
            BtnRefresh.Location = new Point(3, 10);
            BtnRefresh.Name = "BtnRefresh";
            BtnRefresh.Size = new Size(75, 23);
            BtnRefresh.TabIndex = 1;
            BtnRefresh.Text = "Tải dữ liệu";
            BtnRefresh.Click += BtnRefresh_Click;
            // 
            // F_Category
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Name = "F_Category";
            Text = "F_Category";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gv).EndInit();
            ResumeLayout(false);
        }
        #endregion

        private Panel panel1;
        private Panel panel2;
        private TextBox txtId, txtName, txtDescription;
        private Label label1, label2, label3;
        private Button BtnSave, BtnUpdate, BtnDelete, BtnCancel, BtnRefresh;
        private DataGridView gv;
        private Label label4;
    }
}
