namespace ConsoleApp1.Domain.Models
{
    public class Movie : BaseEntity
    {
        public string Name { get; set; }
        public string Genre { get; set; }
        public int ReleaseYear { get; set; }

        public int DirectorId { get; set; }
        public Director Director { get; set; }

        public List<Review> Reviews { get; set; } = new();
    }
}