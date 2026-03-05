using Core;
using DAO;
using System;
using System.Collections.Generic;

namespace Service
{
    public class CategoryService
    {
        private readonly CategoryDAO categoryDAO = new CategoryDAO();
        private List<Category> categories = new List<Category>();

        public List<Category> GetAll() => categoryDAO.GetAll();

        public bool Add(Category cate, out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(cate.CateName))
            {
                error = "Tên loại sách không được để trống!";
                return false;
            }
            return categoryDAO.Insert(cate);
        }

        public bool Update(Category cate, out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(cate.CateName))
            {
                error = "Tên loại sách không được để trống!";
                return false;
            }
            return categoryDAO.Update(cate);
        }

        public bool Delete(int id, out string error)
        {
            error = "";
            return categoryDAO.Delete(id);
        }
    }
}
