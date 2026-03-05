using Core;
using Helpers;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;

namespace DAO
{
    public class CategoryDAO
    {
        public List<Category> GetAll()
        {
            List<Category> list = new List<Category>();
            try
            {
                using (var connect = new SqliteConnection($"Data Source={DBHelper.DbFile}"))
                {
                    connect.Open();
                    string sql = "SELECT * FROM categories";
                    using (var cmd = new SqliteCommand(sql, connect))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Category
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                CateName = reader["CateName"].ToString() ?? "",
                                Description = reader["Description"].ToString() ?? "",
                                FileImg = reader["FileImg"].ToString() ?? ""
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi lấy danh sách loại sách: {ex.Message}", ex);
            }
            return list;
        }

        public bool Insert(Category cate)
        {
            bool re = false;
            try
            {
                using (var connect = new SqliteConnection($"Data Source={DBHelper.DbFile}"))
                {
                    connect.Open();
                    string sql = "INSERT INTO categories (CateName, Description, FileImg) VALUES (@CateName, @Description, @FileImg)";
                    using (var cmd = new SqliteCommand(sql, connect))
                    {
                        cmd.Parameters.AddWithValue("@CateName", cate.CateName);
                        cmd.Parameters.AddWithValue("@Description", cate.Description);
                        cmd.Parameters.AddWithValue("@FileImg", cate.FileImg ?? "");
                        re = cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi thêm loại sách: {ex.Message}", ex);
            }
            return re;
        }

        public bool Update(Category cate)
        {
            bool re = false;
            try
            {
                using (var connect = new SqliteConnection($"Data Source={DBHelper.DbFile}"))
                {
                    connect.Open();
                    string sql = "UPDATE categories SET CateName=@CateName, Description=@Description, FileImg=@FileImg WHERE Id=@Id";
                    using (var cmd = new SqliteCommand(sql, connect))
                    {
                        cmd.Parameters.AddWithValue("@CateName", cate.CateName);
                        cmd.Parameters.AddWithValue("@Description", cate.Description);
                        cmd.Parameters.AddWithValue("@FileImg", cate.FileImg ?? "");
                        cmd.Parameters.AddWithValue("@Id", cate.Id);
                        re = cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi cập nhật loại sách: {ex.Message}", ex);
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
                    string sql = "DELETE FROM categories WHERE Id=@Id";
                    using (var cmd = new SqliteCommand(sql, connect))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        re = cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi xóa loại sách: {ex.Message}", ex);
            }
            return re;
        }
    }
}
