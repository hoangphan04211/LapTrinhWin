using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace Helpers
{
    public static class DBHelper
    {
        public static readonly string DbFile = "mydb.db";
        private static readonly string SqlScriptFile = "sqlscript.sql";


        public static bool CheckFileSQLite()
        {
            return File.Exists(DbFile);
        }


        public static string? DatabaseInitialize()
        {
            string? result = null;
            try
            {
                // Xóa file database cũ nếu có
                if (File.Exists(DbFile))
                    File.Delete(DbFile);

                // Tạo mới file DB
                using (var connection = new SqliteConnection($"Data Source={DbFile}"))
                {
                    connection.Open();
                }

                // Nếu có file script SQL thì chạy
                if (File.Exists(SqlScriptFile))
                {
                    #region Đọc và thực thi file script
                    string sqlScript = File.ReadAllText(SqlScriptFile);

                    using (var connection = new SqliteConnection($"Data Source={DbFile}"))
                    {
                        connection.Open();

                        string[] commands = sqlScript.Split(';', StringSplitOptions.RemoveEmptyEntries);

                        foreach (var commandText in commands)
                        {
                            string trimmed = commandText.Trim();
                            if (string.IsNullOrWhiteSpace(trimmed)) continue;

                            using (var cmd = new SqliteCommand(trimmed, connection))
                            {
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                    #endregion
                }
                else
                {
                    result = $"Không tìm thấy file script: {SqlScriptFile}";
                }
            }
            catch (Exception ex)
            {
                result = $"Lỗi (EX): {ex.Message}";
            }

            return result;
        }
    }
}
