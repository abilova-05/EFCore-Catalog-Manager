namespace ConsoleApp1.Domain.Models
{
    public class Review : BaseEntity
    {
        public string Comment { get; set; }
        public int Rating { get; set; } 
        public int MovieId { get; set; }
        public Movie Movie { get; set; }
    }
}