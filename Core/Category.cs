namespace Core
{
    public class Category
    {
        public int Id { get; set; }
        public string CateName { get; set; }
        public string Description { get; set; }
        public string FileImg { get; set; }
        public string Info() => $"Mã:{this.Id} - Loại: {this.CateName}";
    }
}
