namespace Core
{
    public class Product
    {
        private int id;
        private string proName;
        private int price;
        private int quantity;

        public string Description {  get; set; }
        public string FileImg {  get; set; }
        public Category Category { get; set; }
        public Brand Brand { get; set; }

        public int ID {  get { return this.id; } }
        public string ProName { get { return this.proName; } }


        public int Quantity
        {
            get { return this.quantity; }
            set { this.quantity = value > 0 ? value : 0; }
        }

        public int Price
        {
            get { return this.price; }
            set { this.price = value > 0 ? value : 0; }
        }

        public Product(int id, string name, int v)
        {
            this.id = id;
            this.proName = name;
        }

        public Product(int id,  string proName, int price, int quantity, Category c1)
        {
            this.id=id;
            this.proName = proName;
            this.price = price;
            this.quantity = quantity;
        }

        public Product(int id, string proName,  int price, int quantity, Brand brand, Category category)
        {
            this.id= id;
            this.proName = proName;
            this.price= price;
            this.quantity = quantity;
            this.Brand= brand;
            this.Category= category;
        }

        public string Info()
        {
            if (Category == null || Brand == null) {
                return 
                    $"Mã: {this.id} " +
                    $"- Tên sản phẩm: {this.proName} " +
                    $"- Giá: {this.price} ";
            }
            else
            {
                return 
                    $"Mã: {this.id} " +
                    $"- Tên sản phẩm: {this.proName} " +
                    $"- Giá: {this.price} " +
                    $"- Tên loại sản phẩm: {this.Category.CateName} " +
                    $"- Ten thuong hieu: {this.Brand.BrandName}";
            }
        }  
    }
}
