using Core;
using DAO;
using System;
using System.Collections.Generic;

namespace Service
{
    public class PublisherService
    {
        private readonly PublisherDAO publisherDAO = new PublisherDAO();

        public List<Publisher> GetAll() => publisherDAO.GetAll();

        public bool Add(Publisher pub, out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(pub.Name))
            {
                error = "Tên nhà xuất bản không được để trống!";
                return false;
            }
            return publisherDAO.Insert(pub);
        }

        public bool Update(Publisher pub, out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(pub.Name))
            {
                error = "Tên nhà xuất bản không được để trống!";
                return false;
            }
            return publisherDAO.Update(pub);
        }

        public bool Delete(int id, out string error)
        {
            error = "";
            return publisherDAO.Delete(id);
        }
    }
}
