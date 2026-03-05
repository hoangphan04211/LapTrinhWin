namespace Core
{
    public class Brand
    {
        public int BrandId {  get; set; }
        public string BrandName { get; set; }
        public string? BrandDescription { get; set; }
        public string? FileImg {  get; set; }
        
        public Brand(int id, string name)
        {
            this.BrandId = id;
            this.BrandName = name;
        }

        public Brand(int id, string name, string description)
        {
            this.BrandId = id;
            this.BrandName = name;
            this.BrandDescription = description;
        }

        public Brand(int id, string name, string description, string fileImg)
        {
            this.BrandId= id;
            this.BrandName = name;
            this.BrandDescription = description;
            this.FileImg = fileImg;
        }

        public string Info() => $"Mã: {this.BrandId} - Thương hiệu: {this.BrandName}";

    }
}
