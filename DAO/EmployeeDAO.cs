using Core;
using Helpers;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO
{
    public class EmployeeDAO
    {
        public List<Employee> GetAll()
        {
            List<Employee> list = new List<Employee>();
            try
            {
                using (var connect=new SqliteConnection($"Data Source={DBHelper.DbFile}"))
                {
                    connect.Open();

                    string sql = "SELECT * FROM employees";
                    using (var cmd = new SqliteCommand(sql, connect))
                    {
                        using(var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new Employee()
                                {
                                    Id = reader["Id"].ToString()??"",
                                    FullName = reader["FullName"].ToString()??"",
                                    Birthday = DateTime.Parse(reader["Birthday"].ToString()),
                                    UserName = reader["UserName"].ToString()??"",
                                    Password = reader["Password"].ToString()??"",
                                    ActiveLogin = Convert.ToBoolean(reader["ActiveLogin"]),
                                    Permit =Convert.ToInt32(reader["Permit"]),


                                });
                            }
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                throw;
            }
            return list;
        }

        public bool Insert(Employee emp)
        {
            bool re = false;
            try
            {
                using (var connect = new SqliteConnection($"Data Source={DBHelper.DbFile}"))
                {
                    connect.Open();

                    string sql = @"INSERT INTO employees 
                           (Id, FullName, BirthDay, UserName, Password, ActiveLogin, Permit)
                           VALUES (@Id, @FullName, @BirthDay, @UserName, @Password, @ActiveLogin, @Permit)";

                    using (var cmd = new SqliteCommand(sql, connect))
                    {
                        // Gán giá trị cho tham số trong câu truy vấn SQL
                        cmd.Parameters.AddWithValue("@Id", emp.Id);
                        cmd.Parameters.AddWithValue("@FullName", emp.FullName);
                        cmd.Parameters.AddWithValue("@BirthDay", emp.Birthday.ToString("yyyy-MM-dd HH:mm:ss"));
                        cmd.Parameters.AddWithValue("@UserName", emp.UserName);
                        cmd.Parameters.AddWithValue("@Password", emp.Password);
                        cmd.Parameters.AddWithValue("@ActiveLogin", emp.ActiveLogin ? 1 : 0);
                        cmd.Parameters.AddWithValue("@Permit", emp.Permit);

                        re = cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi thêm nhân viên: {ex.Message}", ex);
            }
            return re;
        }

        public bool Update(Employee emp)
        {
            bool re = false;
            try
            {
                using (var connect = new SqliteConnection($"Data Source={DBHelper.DbFile}"))
                {
                    connect.Open();

                    string sql = @"UPDATE employees 
                           SET FullName = @FullName, 
                               BirthDay = @BirthDay, 
                               UserName = @UserName, 
                               Password = @Password, 
                               ActiveLogin = @ActiveLogin, 
                               Permit = @Permit
                           WHERE Id = @Id";

                    using (var cmd = new SqliteCommand(sql, connect))
                    {
                        cmd.Parameters.AddWithValue("@Id", emp.Id);
                        cmd.Parameters.AddWithValue("@FullName", emp.FullName);
                        cmd.Parameters.AddWithValue("@BirthDay", emp.Birthday.ToString("yyyy-MM-dd HH:mm:ss"));
                        cmd.Parameters.AddWithValue("@UserName", emp.UserName);
                        cmd.Parameters.AddWithValue("@Password", emp.Password);
                        cmd.Parameters.AddWithValue("@ActiveLogin", emp.ActiveLogin ? 1 : 0);
                        cmd.Parameters.AddWithValue("@Permit", emp.Permit);

                        re = cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi cập nhật nhân viên: {ex.Message}", ex);
            }
            return re;
        }

        public bool Delete(string id)
        {
            bool re = false;
            try
            {
                using (var connect = new SqliteConnection($"Data Source={DBHelper.DbFile}"))
                {
                    connect.Open();
                    string sql = "DELETE FROM employees WHERE Id = @Id";

                    using (var cmd = new SqliteCommand(sql, connect))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        re = cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi xóa nhân viên: {ex.Message}", ex);
            }
            return re;
        }


    }
}
