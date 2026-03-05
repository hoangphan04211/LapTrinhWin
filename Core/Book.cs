namespace Core
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int CategoryId { get; set; }  
        public int? PublisherId { get; set; } 
        public decimal Price { get; set; }
        public string? FileImg { get; set; }

        public Book() { }

        public Book(int id, string title, int categoryId, int? publisherId = null, decimal price = 0, string? fileImg = null)
        {
            Id = id;
            Title = title;
            CategoryId = categoryId;
            PublisherId = publisherId;
            Price = price;
            FileImg = fileImg;
        }

        public string Info() => $"Mã: {Id} - Tên sách: {Title}";
    }
}