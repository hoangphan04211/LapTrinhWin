using System;
using System.IO;
using System.Windows.Forms;
using Core;

namespace UI
{
    public partial class MainForm : Form
    {
        // Thuộc tính lưu nhân viên đăng nhập
        public Employee P1 { get; set; }

        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblUser;

        public MainForm(Employee emp)
        {
            P1 = emp;
            InitializeComponent();
            InitializeStatusStrip();
            ApplyPermissions();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            InitializeMenu();
        }

        // Tạo StatusStrip hiển thị họ tên nhân viên
        private void InitializeStatusStrip()
        {
            statusStrip = new StatusStrip();
            lblUser = new ToolStripStatusLabel();
            lblUser.Text = $"Người đăng nhập: {P1.FullName} - Quyền: {(P1.Permit == 1 ? "Admin" : "User")}";
            statusStrip.Items.Add(lblUser);
            this.Controls.Add(statusStrip);
        }

        // Ẩn menu Quản lý danh mục nếu user
        private void ApplyPermissions()
        {
            if (P1.Permit == 0) // User
            {
                foreach (ToolStripMenuItem item in menuStrip1.Items)
                {
                    if (item.Text == "Quản lý danh mục")
                    {
                        item.Visible = false;
                        break;
                    }
                }
            }
        }

        // Mở form con trong MDI
        private void OpenChildForm(Type formType)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child.GetType() == formType)
                {
                    child.BringToFront();
                    return;
                }
            }

            Form frm = (Form)Activator.CreateInstance(formType);
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }

        // Tạo menu
        private void InitializeMenu()
        {
            menuStrip1.Items.Clear();

            ToolStripMenuItem heThong = new ToolStripMenuItem("Hệ thống");
            ToolStripMenuItem thoat = new ToolStripMenuItem("Thoát");
            thoat.Click += (s, e) => { Application.Exit(); };
            heThong.DropDownItems.Add(thoat);

            ToolStripMenuItem quanLy = new ToolStripMenuItem("Quản lý danh mục");
            ToolStripMenuItem mnNhanVien = new ToolStripMenuItem("Nhân viên");
            mnNhanVien.Click += (s, e) => OpenChildForm(typeof(F_Employee));
            ToolStripMenuItem mnLoaiSach = new ToolStripMenuItem("Loại sách");
            mnLoaiSach.Click += (s, e) => OpenChildForm(typeof(F_Category));
            ToolStripMenuItem mnNhaXuatBan = new ToolStripMenuItem("Nhà xuất bản");
            mnNhaXuatBan.Click += (s, e) => OpenChildForm(typeof(F_Publisher));
            ToolStripMenuItem mnSach = new ToolStripMenuItem("Sách");
            mnSach.Click += (s, e) => OpenChildForm(typeof(F_Book));
            quanLy.DropDownItems.AddRange(new ToolStripItem[] { mnNhanVien, mnLoaiSach, mnNhaXuatBan, mnSach });

            ToolStripMenuItem thongKe = new ToolStripMenuItem("Thống kê - Báo cáo");
            ToolStripMenuItem dashboard = new ToolStripMenuItem("Dashboard");
            dashboard.Click += (s, e) => OpenChildForm(typeof(F_Dashboard));

            ToolStripMenuItem timKiemSach = new ToolStripMenuItem("Tìm kiếm sách");
            timKiemSach.Click += (s, e) => OpenChildForm(typeof(F_SearchBook));

            ToolStripMenuItem timKiemNXB_LoaiSach = new ToolStripMenuItem("Tìm kiếm NXB - Loại sách");
            timKiemNXB_LoaiSach.Click += (s, e) => OpenChildForm(typeof(F_SearchNXBCategory));

            thongKe.DropDownItems.AddRange(new ToolStripItem[] { dashboard, timKiemSach, timKiemNXB_LoaiSach });


            menuStrip1.Items.AddRange(new ToolStripItem[] { heThong, quanLy, thongKe });

            // Ẩn menu Quản lý danh mục nếu user
            ApplyPermissions();
        }
    }
}
