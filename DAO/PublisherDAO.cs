using Core;
using Helpers;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;

namespace DAO
{
    public class PublisherDAO
    {
        public List<Publisher> GetAll()
        {
            List<Publisher> list = new List<Publisher>();
            try
            {
                using (var connect = new SqliteConnection($"Data Source={DBHelper.DbFile}"))
                {
                    connect.Open();
                    string sql = "SELECT * FROM publishers";
                    using (var cmd = new SqliteCommand(sql, connect))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Publisher
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Name = reader["Name"].ToString() ?? "",
                                Description = reader["Description"].ToString() ?? "",
                                FileImg = reader["FileImg"].ToString() ?? ""
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi lấy danh sách nhà xuất bản: {ex.Message}", ex);
            }
            return list;
        }

        public bool Insert(Publisher pub)
        {
            bool re = false;
            try
            {
                using (var connect = new SqliteConnection($"Data Source={DBHelper.DbFile}"))
                {
                    connect.Open();
                    string sql = "INSERT INTO publishers (Name, Description, FileImg) VALUES (@Name, @Description, @FileImg)";
                    using (var cmd = new SqliteCommand(sql, connect))
                    {
                        cmd.Parameters.AddWithValue("@Name", pub.Name);
                        cmd.Parameters.AddWithValue("@Description", pub.Description ?? "");
                        cmd.Parameters.AddWithValue("@FileImg", pub.FileImg ?? "");
                        re = cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi thêm nhà xuất bản: {ex.Message}", ex);
            }
            return re;
        }

        public bool Update(Publisher pub)
        {
            bool re = false;
            try
            {
                using (var connect = new SqliteConnection($"Data Source={DBHelper.DbFile}"))
                {
                    connect.Open();
                    string sql = "UPDATE publishers SET Name=@Name, Description=@Description, FileImg=@FileImg WHERE Id=@Id";
                    using (var cmd = new SqliteCommand(sql, connect))
                    {
                        cmd.Parameters.AddWithValue("@Name", pub.Name);
                        cmd.Parameters.AddWithValue("@Description", pub.Description ?? "");
                        cmd.Parameters.AddWithValue("@FileImg", pub.FileImg ?? "");
                        cmd.Parameters.AddWithValue("@Id", pub.Id);
                        re = cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi cập nhật nhà xuất bản: {ex.Message}", ex);
            }
            return re;
        }

        public bool Delete(int id)
        {
            bool re = false;
            try
            {
                using (var connect = new SqliteConnection($"Data Source={DBHelper.DbFile}"))
                {
                    connect.Open();
                    string sql = "DELETE FROM publishers WHERE Id=@Id";
                    using (var cmd = new SqliteCommand(sql, connect))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        re = cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi xóa nhà xuất bản: {ex.Message}", ex);
            }
            return re;
        }
    }
}
