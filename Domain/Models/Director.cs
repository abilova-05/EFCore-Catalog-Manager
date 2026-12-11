namespace ConsoleApp1.Domain.Models
{
    public class Director : BaseEntity
    {
        public string FullName { get; set; }
        public int Age { get; set; } 

        public List<Movie> Movies { get; set; } = new();
    }
}