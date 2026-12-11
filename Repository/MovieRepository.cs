using ConsoleApp1.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Repository.Data;

namespace Repository.Repositories
{
    public class MovieRepository
    {
        private readonly AppDbContext _context;

        public MovieRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Create(Movie movie)
        {
            _context.Movies.Add(movie);
            _context.SaveChanges();
        }

        public Movie GetById(int id)
        {
            return _context.Movies
                .Include(x => x.Director)
                .Include(x => x.Reviews)
                .FirstOrDefault(x => x.id == id);
        }

        public List<Movie> GetAll()
        {
            return _context.Movies
                .Include(x => x.Director)
                .Include(x => x.Reviews)
                .OrderBy(x => x.id)
                .ToList();
        }

        public void Update(Movie movie)
        {
            _context.Movies.Update(movie);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var movie = GetById(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
                _context.SaveChanges();
            }
        }
    }
}