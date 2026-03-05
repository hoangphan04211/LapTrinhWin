using Core;
using DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Service
{
    public class EmployeerService
    {


        #region DAO
        private readonly EmployeeDAO employeeDAO = new EmployeeDAO();
        public List<Employee> DGetAll() => employeeDAO.GetAll();
        #endregion


        private List<Employee> employees = new List<Employee>();
        public List<Employee> ListEmp
        {
            get { return this.employees; }
        }

        public List<Employee> GenerateInitData()
        {
            employees = new List<Employee>();
            Random rd = new Random();
            for(int i = 1; i <= 10; i++)
            {
                employees.Add(new Employee()
                {
                    Id = "E" + i,
                    FullName = "Phan Van Hoang" + i,
                    Birthday = new DateTime(rd.Next(1990, 2015), rd.Next(1, 13), rd.Next(1, 17)),
                    ActiveLogin = rd.Next(2) == 0,
                    UserName = "phanvanh" + i,
                    Password = "123456" + rd.Next(100, 999),
                    Permit = rd.Next(2),
                });
            }
            return this.employees;
        }

        public bool ValidateUserName(string userName)
        {
            return Regex.IsMatch(userName, @"^[a-zA-Z0-9]{1,15}$");
        }

        public bool ValidatePassword(string password)
        {
            return Regex.IsMatch(password, @"^[a-zA-Z0-9@#^]{1,15}$");
        }

        public bool ValidateBirthday(DateTime birthday)
        {
            int age = DateTime.Now.Year - birthday.Year;
            if (birthday > DateTime.Now.AddYears(-age)) age--;
            return age >= 18;
        }

        public bool CheckExisUserName(string userName)
        {
            return employees.Any(e => e.UserName == userName);
        }

        public bool CheckExistId(string id)
        {
            return employees.Any(e => e.Id == id);
        }


        public bool Add(Employee employee, out string error)
        {
            error = "";

            if (CheckExisUserName(employee.UserName))
            {
                error = "Tên đăng nhập đã tồn tại!";
                return false;
            }
            if (CheckExistId(employee.Id))
            {
                error = "Id đã tồn tại!";
                return false;
            }
            if (!ValidateUserName(employee.UserName))
            {
                error = "Tên đăng nhập chỉ chứa chữ, số và tối đa 15 ký tự!";
                return false;
            }
            if (!ValidatePassword(employee.Password))
            {
                error = "Mat khau khong dung ding dang";
                return false;
            }
            if (!ValidateBirthday(employee.Birthday))
            {
                error = "Nhân viên phải đủ 18 tuổi!";
                return false;
            }

            this.employees.Add(employee);
            return true;
        }

        public bool Update(Employee employee, out string error)
        {
            error = "";

            // Kiểm tra tồn tại ID trước khi update
            Employee? e = employees.FirstOrDefault(x => x.Id == employee.Id);
            if (e == null)
            {
                error = "Không tìm thấy nhân viên cần cập nhật!";
                return false;
            }

            // Validate UserName
            if (CheckExisUserName(employee.UserName) && e.UserName != employee.UserName)
            {
                error = "Tên đăng nhập đã tồn tại!";
                return false;
            }

            if (!ValidateUserName(employee.UserName))
            {
                error = "Tên đăng nhập chỉ chứa chữ, số và tối đa 15 ký tự!";
                return false;
            }

            // Validate Password
            if (!ValidatePassword(employee.Password))
            {
                error = "Mật khẩu chỉ chứa chữ, số, @, #, ^ và tối đa 15 ký tự!";
                return false;
            }

            // Validate tuổi >= 18
            if (!ValidateBirthday(employee.Birthday))
            {
                error = "Nhân viên phải đủ 18 tuổi!";
                return false;
            }

            // Cập nhật dữ liệu
            e.FullName = employee.FullName;
            e.UserName = employee.UserName;
            e.Password = employee.Password;
            e.Birthday = employee.Birthday;
            e.ActiveLogin = employee.ActiveLogin;
            e.Permit = employee.Permit;

            return true;
        }
        public bool DeleteById(string id)
        {
            return employees.RemoveAll(x => x.Id == id) > 0;
        }

        #region DATABASE CRUD
        public bool DInsert(Employee emp, out string error)
        {
            error = "";
            try
            {
                // Kiểm tra dữ liệu
                if (!ValidateUserName(emp.UserName))
                {
                    error = "Tên đăng nhập chỉ chứa chữ, số và tối đa 15 ký tự!";
                    return false;
                }
                if (!ValidatePassword(emp.Password))
                {
                    error = "Mật khẩu chỉ chứa chữ, số, @, #, ^ và tối đa 15 ký tự!";
                    return false;
                }
                if (!ValidateBirthday(emp.Birthday))
                {
                    error = "Nhân viên phải đủ 18 tuổi!";
                    return false;
                }

                return employeeDAO.Insert(emp);
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        public bool DUpdate(Employee emp, out string error)
        {
            error = "";
            try
            {
                return employeeDAO.Update(emp);
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        public bool DDelete(string id, out string error)
        {
            error = "";
            try
            {
                return employeeDAO.Delete(id);
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
        #endregion

        public bool ExistsUsername(string userName)
        {
            return employees.Any(e => e.UserName == userName);
        }
        public Employee? Login(string userName, string password)
        {
            // Kiểm tra trong dữ liệu hiện tại (employees) trước
            Employee? emp = employees.FirstOrDefault(e => e.UserName == userName);
            if (emp != null)
            {
                if (emp.Password == password)
                {
                    return emp;
                }
            }

            //Nếu muốn kiểm tra từ DB, uncomment:
             List<Employee> listDb = DGetAll();
            emp = listDb.FirstOrDefault(e => e.UserName == userName && e.Password == password);
            if (emp != null) return emp;

            return null;
        }

    }
}
