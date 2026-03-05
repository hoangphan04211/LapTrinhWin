using Core;

namespace Service
{
    public class ProductService
    {
        private List<Product> products = new List<Product>();

        public void Add(Product product)
        {
            this.products.Add(product);
        }

        public void DisplayInfoAll()
        {
            this.products.ForEach(p => Console.WriteLine(p.Info()));
        }

        //tim kiem sp theo id
        public Product? SearchById(int id)
        {
            var query = from p in this.products
                        where p.ID==id
                        select p;
            
            return query.FirstOrDefault();
        }

        //method static: hien thi sp theo list truyen vao
        public static void Display(List<Product> products) => products.ForEach(p => Console.WriteLine(p.Info()));

        //tim kiem sp theo catid
        public List<Product> FindByCatId(int catId)
        {
            var query = from p in this.products
                        where p.Category != null && p.Category.Id == catId
                        select p;
            return query.ToList();
        }

        //tim kiem sp theo brand
        public List<Product> FindByBrandId(int brandId)
        {
            var query = from p in this.products
                        where p.Brand != null && p.Brand.BrandId == brandId
                        select p;
            return query.ToList();
        }

        //tinh tong so luong co trong kho
        public int TotalQuantity()
        {
            var query = from p in this.products
                        select p.Quantity;
            return query.Sum();
        }

        //xoa sp theo ID
        public int RemoveById(int id)
        {
            var product = SearchById(id);
            if (product != null)
            {
                products.Remove(product);
                //Console.WriteLine("xoa thanh cong");
                return 1;
            }
            else
            {
                //Console.WriteLine("khong xoa duoc, khong tim thay");
                return 0;
            }
        }

        // Tìm kiếm theo tên sản phẩm (chứa chuỗi)
        public List<Product> FindByName(string keyword)
        {
            var query = from p in this.products
                        where p.ProName != null && p.ProName.ToLower().Contains(keyword.ToLower())
                        select p;
            return query.ToList();
        }

        // Tìm kiếm theo thương hiệu
        public List<Product> FindByBrandName(string brandName)
        {
            var query = from p in this.products
                        where p.Brand != null && p.Brand.BrandName.ToLower().Contains(brandName.ToLower())
                        select p;
            return query.ToList();
        }

        // Tìm kiếm theo loại sản phẩm
        public List<Product> FindByCategoryName(string cateName)
        {
            var query = from p in this.products
                        where p.Category != null && p.Category.CateName.ToLower().Contains(cateName.ToLower())
                        select p;
            return query.ToList();
        }



        public List<Product> GenerateInitData()
        {
            Category c1 = new Category();
            c1.Id = 1;
            c1.CateName = "ban phim";
            Category c2 = new Category();
            c2.Id = 2;
            c2.CateName = "man hinh";

            Brand b1 = new Brand(1, "thuong hieu 1");
            Brand b2 = new Brand(2, "thuong hieu 2");

            Random rd = new Random();

            for(int i = 0; i <= 50; i++)
            {
                this.products
                    .Add(new Product(i, "San Pham" + i,
                    rd.Next(50000, 500000), rd.Next(10, 500), b1, c1));
            }

            for (int i = 51; i <= 100; i++)
            {
                this.products
                    .Add(new Product(i, "San Pham" + i,
                    rd.Next(50000, 500000), rd.Next(10, 500), b2, c2));
            }


            return this.products;
        }


    }
}
