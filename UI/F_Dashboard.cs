using System;
using System.Windows.Forms;

namespace UI
{
    public partial class F_Dashboard : Form
    {
        public F_Dashboard()
        {
            InitializeComponent();
        }

        private void F_Dashboard_Load(object sender, EventArgs e)
        {
            // Hiển thị ví dụ dashboard tĩnh
            gv.DataSource = new[]
            {
                new { Metric = "Số sách", Value = 120 },
                new { Metric = "Nhân viên", Value = 8 },
                new { Metric = "NXB", Value = 10 },
                new { Metric = "Loại sách", Value = 5 }
            };
        }
    }
}
