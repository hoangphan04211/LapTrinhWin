using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Service
{
    public class CustomerService
    {
        private List<Customer> customers = new List<Customer>();
        public List<Customer> ListCus => customers;

        public List<Customer> GenerateInitData()
        {
            customers = new List<Customer>();
            Random rd = new Random();
            for (int i = 1; i <= 10; i++)
            {
                customers.Add(new Customer()
                {
                    Id = "C" + i,
                    FullName = "Nguyen Van Customer " + i,
                    Birthday = new DateTime(rd.Next(1980, 2010), rd.Next(1, 13), rd.Next(1, 28)),
                    Phone = "09" + rd.Next(10000000, 99999999),
                    Address = "Hà Nội - Quận " + rd.Next(1, 10),
                    IsMember = rd.Next(2) == 0
                });
            }
            return customers;
        }

        public bool ValidatePhone(string phone)
        {
            return Regex.IsMatch(phone, @"^0\d{9}$");
        }

        public bool ValidateBirthday(DateTime birthday)
        {
            int age = DateTime.Now.Year - birthday.Year;
            if (birthday > DateTime.Now.AddYears(-age)) age--;
            return age >= 15;
        }

        public bool CheckExistId(string id)
        {
            return customers.Any(c => c.Id == id);
        }

        public bool Add(Customer c, out string error)
        {
            error = "";

            if (CheckExistId(c.Id))
            {
                error = "Mã khách hàng đã tồn tại!";
                return false;
            }

            if (string.IsNullOrWhiteSpace(c.FullName))
            {
                error = "Tên khách hàng không được để trống!";
                return false;
            }

            if (!ValidatePhone(c.Phone))
            {
                error = "Số điện thoại không hợp lệ!";
                return false;
            }

            if (!ValidateBirthday(c.Birthday))
            {
                error = "Khách hàng phải đủ 15 tuổi!";
                return false;
            }

            customers.Add(c);
            return true;
        }

        public bool Update(Customer c, out string error)
        {
            error = "";
            var existing = customers.FirstOrDefault(x => x.Id == c.Id);
            if (existing == null)
            {
                error = "Không tìm thấy khách hàng cần cập nhật!";
                return false;
            }

            if (!ValidatePhone(c.Phone))
            {
                error = "Số điện thoại không hợp lệ!";
                return false;
            }

            if (!ValidateBirthday(c.Birthday))
            {
                error = "Khách hàng phải đủ 15 tuổi!";
                return false;
            }

            existing.FullName = c.FullName;
            existing.Birthday = c.Birthday;
            existing.Phone = c.Phone;
            existing.Address = c.Address;
            existing.IsMember = c.IsMember;
            return true;
        }

        public bool DeleteById(string id)
        {
            return customers.RemoveAll(x => x.Id == id) > 0;
        }
    }
}
