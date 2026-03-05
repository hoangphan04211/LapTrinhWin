namespace UI
{
    partial class F_Dashboard
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panel1;
        private Label label1;
        private DataGridView gv;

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
            this.gv = new DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Dock = DockStyle.Top;
            this.panel1.Height = 60;
            this.panel1.BackColor = Color.DarkCyan;
            this.panel1.Controls.Add(this.label1);
            // 
            // label1
            // 
            this.label1.Text = "Dashboard";
            this.label1.ForeColor = Color.White;
            this.label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.label1.Dock = DockStyle.Fill;
            this.label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gv
            // 
            this.gv.Dock = DockStyle.Fill;
            this.gv.ReadOnly = true;
            this.gv.AllowUserToAddRows = false;
            this.gv.AllowUserToDeleteRows = false;
            this.gv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // 
            // F_Dashboard
            // 
            this.ClientSize = new Size(800, 450);
            this.Controls.Add(this.gv);
            this.Controls.Add(this.panel1);
            this.Text = "F_Dashboard";
            this.Load += F_Dashboard_Load;
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gv)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion
    }
}
