namespace UI
{
    partial class F_SearchNXBCategory
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView gv;
        private Panel panel1;
        private Label label1;
        private ComboBox cbCategory;
        private ComboBox cbPublisher;
        private Button btnSearch;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panel1 = new Panel();
            this.label1 = new Label();
            this.cbCategory = new ComboBox();
            this.cbPublisher = new ComboBox();
            this.btnSearch = new Button();
            this.gv = new DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Dock = DockStyle.Top;
            this.panel1.Height = 100;
            this.panel1.BackColor = Color.DarkOrange;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.cbCategory);
            this.panel1.Controls.Add(this.cbPublisher);
            this.panel1.Controls.Add(this.btnSearch);
            // 
            // label1
            // 
            this.label1.Text = "Tìm kiếm NXB - Loại sách";
            this.label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.label1.ForeColor = Color.White;
            this.label1.Location = new Point(10, 10);
            this.label1.AutoSize = true;
            // 
            // cbCategory
            // 
            this.cbCategory.Location = new Point(10, 50);
            this.cbCategory.Width = 200;
            this.cbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            // 
            // cbPublisher
            // 
            this.cbPublisher.Location = new Point(220, 50);
            this.cbPublisher.Width = 200;
            this.cbPublisher.DropDownStyle = ComboBoxStyle.DropDownList;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new Point(430, 50);
            this.btnSearch.Text = "Tìm kiếm";
            this.btnSearch.Click += btnSearch_Click;
            // 
            // gv
            // 
            this.gv.Dock = DockStyle.Fill;
            this.gv.ReadOnly = true;
            this.gv.AllowUserToAddRows = false;
            this.gv.AllowUserToDeleteRows = false;
            this.gv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // 
            // F_SearchNXBCategory
            // 
            this.ClientSize = new Size(800, 450);
            this.Controls.Add(this.gv);
            this.Controls.Add(this.panel1);
            this.Text = "F_SearchNXBCategory";
            this.Load += F_SearchNXBCategory_Load;
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion
    }
}
