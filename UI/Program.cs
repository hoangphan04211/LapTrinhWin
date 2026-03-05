using Helpers;
using UI;

namespace UI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            //================================================
            string? re = null;
            bool exists = DBHelper.CheckFileSQLite();
            if (exists)
            {
                DialogResult d =
                        MessageBox.Show("ban co muon xoa file cu va tao file moi theo script", "Thong bao",
                        MessageBoxButtons.YesNo);
                if (d == DialogResult.Yes)
                {
                    re = DBHelper.DatabaseInitialize();
                }
            }
            else
            {
                re = DBHelper.DatabaseInitialize();
            }

            //kiem tra thanh cong
            if (re != null)
            {
                MessageBox.Show($"Loi: {re}", "Thong bao");
                return;
            }

            //==========================================
            Application.Run(new LoginForm());
        }
    }
}