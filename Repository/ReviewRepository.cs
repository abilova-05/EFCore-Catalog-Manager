using ConsoleApp1.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Repository.Data;

namespace Repository.Repositories
{
    public class ReviewRepository
    {
        private readonly AppDbContext _context;

        public ReviewRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Create(Review review)
        {
            _context.Reviews.Add(review);
            _context.SaveChanges();
        }

        public Review GetById(int id)
        {
            return _context.Reviews
                .Include(x => x.Movie)
                .FirstOrDefault(x => x.id == id);
        }

        public List<Review> GetAll()
        {
            return _context.Reviews
                .Include(x => x.Movie)
                .OrderBy(x => x.id)
                .ToList();
        }

        public void Update(Review review)
        {
            _context.Reviews.Update(review);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var review = GetById(id);
            if (review != null)
            {
                _context.Reviews.Remove(review);
                _context.SaveChanges();
            }
        }
    }
}