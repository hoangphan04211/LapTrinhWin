using Core;
using DAO;
using System;
using System.Collections.Generic;

namespace Service
{
    public class BookService
    {
        private readonly BookDAO bookDAO = new BookDAO();
        private readonly CategoryDAO categoryDAO = new CategoryDAO();
        private readonly PublisherDAO publisherDAO = new PublisherDAO();

        public List<Book> GetAll() => bookDAO.GetAll();
        public List<Category> GetCategories() => categoryDAO.GetAll();
        public List<Publisher> GetPublishers() => publisherDAO.GetAll();

        public bool Add(Book book, out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(book.Title))
            {
                error = "Tên sách không được để trống!";
                return false;
            }
            if (book.CategoryId <= 0)
            {
                error = "Bạn phải chọn loại sách!";
                return false;
            }
            return bookDAO.Insert(book);
        }

        public bool Update(Book book, out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(book.Title))
            {
                error = "Tên sách không được để trống!";
                return false;
            }
            if (book.CategoryId <= 0)
            {
                error = "Bạn phải chọn loại sách!";
                return false;
            }
            return bookDAO.Update(book);
        }

        public bool Delete(int id, out string error)
        {
            error = "";
            return bookDAO.Delete(id);
        }
    }
}
