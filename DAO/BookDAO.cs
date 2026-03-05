using Core;
using Helpers;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;

namespace DAO
{
    public class BookDAO
    {
        public List<Book> GetAll()
        {
            var list = new List<Book>();
            try
            {
                using (var conn = new SqliteConnection($"Data Source={DBHelper.DbFile}"))
                {
                    conn.Open();
                    string sql = "SELECT * FROM books";
                    using (var cmd = new SqliteCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Book
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Title = reader["Title"].ToString() ?? "",
                                CategoryId = Convert.ToInt32(reader["CategoryId"]),
                                PublisherId = reader["PublisherId"] != DBNull.Value ? Convert.ToInt32(reader["PublisherId"]) : null,
                                Price = Convert.ToDecimal(reader["Price"]),
                                FileImg = reader["FileImg"].ToString() ?? ""
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi lấy sách: {ex.Message}", ex);
            }
            return list;
        }

        public bool Insert(Book book)
        {
            bool re = false;
            try
            {
                using (var conn = new SqliteConnection($"Data Source={DBHelper.DbFile}"))
                {
                    conn.Open();
                    string sql = "INSERT INTO books (Title, CategoryId, PublisherId, Price, FileImg) " +
                                 "VALUES (@Title, @CategoryId, @PublisherId, @Price, @FileImg)";
                    using (var cmd = new SqliteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Title", book.Title);
                        cmd.Parameters.AddWithValue("@CategoryId", book.CategoryId);
                        cmd.Parameters.AddWithValue("@PublisherId", book.PublisherId.HasValue ? book.PublisherId.Value : (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Price", book.Price);
                        cmd.Parameters.AddWithValue("@FileImg", book.FileImg ?? "");
                        re = cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi thêm sách: {ex.Message}", ex);
            }
            return re;
        }

        public bool Update(Book book)
        {
            bool re = false;
            try
            {
                using (var conn = new SqliteConnection($"Data Source={DBHelper.DbFile}"))
                {
                    conn.Open();
                    string sql = "UPDATE books SET Title=@Title, CategoryId=@CategoryId, PublisherId=@PublisherId, Price=@Price, FileImg=@FileImg WHERE Id=@Id";
                    using (var cmd = new SqliteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Title", book.Title);
                        cmd.Parameters.AddWithValue("@CategoryId", book.CategoryId);
                        cmd.Parameters.AddWithValue("@PublisherId", book.PublisherId.HasValue ? book.PublisherId.Value : (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Price", book.Price);
                        cmd.Parameters.AddWithValue("@FileImg", book.FileImg ?? "");
                        cmd.Parameters.AddWithValue("@Id", book.Id);
                        re = cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi cập nhật sách: {ex.Message}", ex);
            }
            return re;
        }

        public bool Delete(int id)
        {
            bool re = false;
            try
            {
                using (var conn = new SqliteConnection($"Data Source={DBHelper.DbFile}"))
                {
                    conn.Open();
                    string sql = "DELETE FROM books WHERE Id=@Id";
                    using (var cmd = new SqliteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        re = cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi xóa sách: {ex.Message}", ex);
            }
            return re;
        }
    }
}
