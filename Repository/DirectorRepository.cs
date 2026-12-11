using ConsoleApp1.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Repository.Data;

namespace Repository.Repositories
{
    public class DirectorRepository
    {
        private readonly AppDbContext _context;

        public DirectorRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Create(Director director)
        {
            _context.Directors.Add(director);
            _context.SaveChanges();
        }

        public Director GetById(int id)
        {
            return _context.Directors
                .Include(x => x.Movies)
                .FirstOrDefault(x => x.id == id);
        }

        public List<Director> GetAll()
        {
            return _context.Directors
                .Include(x => x.Movies)
                .OrderBy(x => x.id)
                .ToList();
        }

        public void Update(Director director)
        {
            _context.Directors.Update(director);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var director = GetById(id);
            if (director != null)
            {
                _context.Directors.Remove(director);
                _context.SaveChanges();
            }
        }
    }
}