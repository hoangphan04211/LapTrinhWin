namespace Core
{
    public class Publisher
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? FileImg { get; set; }

        public Publisher() { }

        public Publisher(int id, string name)
        {
            this.Id = id;
            this.Name = name;
        }

        public Publisher(int id, string name, string description, string fileImg = null)
        {
            this.Id = id;
            this.Name = name;
            this.Description = description;
            this.FileImg = fileImg;
        }

        public string Info() => $"Mã: {Id} - Nhà xuất bản: {Name}";
    }
}