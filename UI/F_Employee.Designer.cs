using System.Windows.Forms;
using System.Xml.Linq;
using System.Drawing;



namespace UI
{
    partial class F_Employee
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panel1 = new Panel();
            dt_Birthday = new DateTimePicker();
            BtnUpdate = new Button();
            BtnDelete = new Button();
            ck_active = new CheckBox();
            BtnSave = new Button();
            BtnCancel = new Button();
            rt_json = new RichTextBox();
            ck_permit = new ComboBox();
            txt_pass = new TextBox();
            txt_username = new TextBox();
            txt_fullname = new TextBox();
            txtId = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            gv = new DataGridView();
            BtnExport = new Button();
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
            panel1.Controls.Add(dt_Birthday);
            panel1.Controls.Add(BtnUpdate);
            panel1.Controls.Add(BtnDelete);
            panel1.Controls.Add(ck_active);
            panel1.Controls.Add(BtnSave);
            panel1.Controls.Add(BtnCancel);
            panel1.Controls.Add(rt_json);
            panel1.Controls.Add(ck_permit);
            panel1.Controls.Add(txt_pass);
            panel1.Controls.Add(txt_username);
            panel1.Controls.Add(txt_fullname);
            panel1.Controls.Add(txtId);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(211, 423);
            panel1.TabIndex = 0;
            // 
            // dt_Birthday
            // 
            dt_Birthday.Format = DateTimePickerFormat.Short;
            dt_Birthday.Location = new Point(9, 167);
            dt_Birthday.Name = "dt_Birthday";
            dt_Birthday.Size = new Size(180, 23);
            dt_Birthday.TabIndex = 19;
            // 
            // BtnUpdate
            // 
            BtnUpdate.BackColor = Color.Blue;
            BtnUpdate.Font = new Font("Segoe UI", 6.75F);
            BtnUpdate.Location = new Point(141, 339);
            BtnUpdate.Name = "BtnUpdate";
            BtnUpdate.Size = new Size(46, 24);
            BtnUpdate.TabIndex = 18;
            BtnUpdate.Text = "Update";
            BtnUpdate.UseVisualStyleBackColor = false;
            BtnUpdate.Click += BtnUpdate_Click;
            // 
            // BtnDelete
            // 
            BtnDelete.BackColor = Color.Red;
            BtnDelete.Font = new Font("Segoe UI", 6.75F);
            BtnDelete.Location = new Point(99, 339);
            BtnDelete.Name = "BtnDelete";
            BtnDelete.Size = new Size(36, 24);
            BtnDelete.TabIndex = 17;
            BtnDelete.Text = "Xóa";
            BtnDelete.UseVisualStyleBackColor = false;
            BtnDelete.Click += BtnDelete_Click;
            // 
            // ck_active
            // 
            ck_active.AutoSize = true;
            ck_active.Location = new Point(9, 288);
            ck_active.Name = "ck_active";
            ck_active.Size = new Size(111, 19);
            ck_active.TabIndex = 16;
            ck_active.Text = "Active tài khoản";
            ck_active.UseVisualStyleBackColor = true;
            // 
            // BtnSave
            // 
            BtnSave.BackColor = Color.LawnGreen;
            BtnSave.Font = new Font("Segoe UI", 6.75F);
            BtnSave.Location = new Point(47, 339);
            BtnSave.Name = "BtnSave";
            BtnSave.Size = new Size(46, 24);
            BtnSave.TabIndex = 15;
            BtnSave.Text = "Thêm";
            BtnSave.UseVisualStyleBackColor = false;
            BtnSave.Click += BtnSave_Click;
            // 
            // BtnCancel
            // 
            BtnCancel.BackColor = Color.Yellow;
            BtnCancel.Font = new Font("Segoe UI", 6.75F);
            BtnCancel.Location = new Point(7, 339);
            BtnCancel.Name = "BtnCancel";
            BtnCancel.Size = new Size(34, 24);
            BtnCancel.TabIndex = 14;
            BtnCancel.Text = "Hủy";
            BtnCancel.UseVisualStyleBackColor = false;
            BtnCancel.Click += BtnCancel_Click;
            // 
            // rt_json
            // 
            rt_json.Location = new Point(7, 369);
            rt_json.Name = "rt_json";
            rt_json.Size = new Size(182, 249);
            rt_json.TabIndex = 13;
            rt_json.Text = "";
            // 
            // ck_permit
            // 
            ck_permit.FormattingEnabled = true;
            ck_permit.Location = new Point(70, 310);
            ck_permit.Name = "ck_permit";
            ck_permit.Size = new Size(121, 23);
            ck_permit.TabIndex = 12;
            // 
            // txt_pass
            // 
            txt_pass.Location = new Point(9, 259);
            txt_pass.Name = "txt_pass";
            txt_pass.Size = new Size(182, 23);
            txt_pass.TabIndex = 11;
            // 
            // txt_username
            // 
            txt_username.Location = new Point(9, 213);
            txt_username.Name = "txt_username";
            txt_username.Size = new Size(182, 23);
            txt_username.TabIndex = 10;
            // 
            // txt_fullname
            // 
            txt_fullname.Location = new Point(7, 121);
            txt_fullname.Name = "txt_fullname";
            txt_fullname.Size = new Size(182, 23);
            txt_fullname.TabIndex = 8;
            // 
            // txtId
            // 
            txtId.Location = new Point(7, 75);
            txtId.Name = "txtId";
            txtId.Size = new Size(182, 23);
            txtId.TabIndex = 7;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F);
            label7.Location = new Point(19, 310);
            label7.Name = "label7";
            label7.Size = new Size(45, 17);
            label7.TabIndex = 6;
            label7.Text = "Quyền";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F);
            label6.Location = new Point(9, 239);
            label6.Name = "label6";
            label6.Size = new Size(62, 17);
            label6.TabIndex = 5;
            label6.Text = "Mật khẩu";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F);
            label5.Location = new Point(7, 193);
            label5.Name = "label5";
            label5.Size = new Size(95, 17);
            label5.TabIndex = 4;
            label5.Text = "Tên đăng nhập";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F);
            label4.Location = new Point(7, 147);
            label4.Name = "label4";
            label4.Size = new Size(66, 17);
            label4.TabIndex = 3;
            label4.Text = "Ngày sinh";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F);
            label3.Location = new Point(9, 101);
            label3.Name = "label3";
            label3.Size = new Size(87, 17);
            label3.TabIndex = 2;
            label3.Text = "Tên nhân viên";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F);
            label2.Location = new Point(7, 55);
            label2.Name = "label2";
            label2.Size = new Size(86, 17);
            label2.TabIndex = 1;
            label2.Text = "Mã nhân viên";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label1.Location = new Point(7, 15);
            label1.Name = "label1";
            label1.Size = new Size(201, 25);
            label1.TabIndex = 0;
            label1.Text = "Thông Tin Nhân Viên";
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.OrangeRed;
            panel2.Controls.Add(gv);
            panel2.Controls.Add(BtnExport);
            panel2.Controls.Add(BtnRefresh);
            panel2.Location = new Point(229, 12);
            panel2.Name = "panel2";
            panel2.Size = new Size(789, 423);
            panel2.TabIndex = 1;
            // 
            // gv
            // 
            gv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gv.Location = new Point(3, 55);
            gv.Name = "gv";
            gv.Size = new Size(783, 544);
            gv.TabIndex = 3;
            gv.DoubleClick += gv_DoubleClick;
            // 
            // BtnExport
            // 
            BtnExport.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            BtnExport.Location = new Point(162, 13);
            BtnExport.Name = "BtnExport";
            BtnExport.Size = new Size(153, 32);
            BtnExport.TabIndex = 2;
            BtnExport.Text = "Xuất JSON";
            BtnExport.UseVisualStyleBackColor = true;
            // 
            // BtnRefresh
            // 
            BtnRefresh.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            BtnRefresh.Location = new Point(3, 13);
            BtnRefresh.Name = "BtnRefresh";
            BtnRefresh.Size = new Size(153, 32);
            BtnRefresh.TabIndex = 1;
            BtnRefresh.Text = "Tải dữ liệu";
            BtnRefresh.UseVisualStyleBackColor = true;
            // 
            // F_Employee
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1030, 466);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "F_Employee";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "F_Employee";
            Load += F_Employee_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gv).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txt_pass;
        private TextBox txt_username;
        private TextBox txt_fullname;
        private TextBox txtId;
        private Label label7;
        private ComboBox ck_permit;
        private RichTextBox rt_json;
        private Button BtnSave;
        private Button BtnCancel;
        private Button BtnExport;
        private Button BtnRefresh;
        private CheckBox ck_active;
        private Button BtnUpdate;
        private Button BtnDelete;
        private DateTimePicker dt_Birthday;
        private DataGridView gv;
    }
}
