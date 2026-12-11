using ConsoleApp1.Domain.Models;
using Repository.Data;
using Repository.Repositories;

namespace Repository.Repositories
{
    public class LaptopRepository
    {
        private readonly AppDbContext _context;

        public LaptopRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Create(Laptop laptop)
        {
            _context.Laptops.Add(laptop);
            _context.SaveChanges();
        }

        public Laptop GetById(int id)
        {
            return _context.Laptops.FirstOrDefault(x => x.id == id);
        }

        public List<Laptop> GetAll()
        {
            return _context.Laptops.OrderBy(x => x.id).ToList();
        }

        public void Update(Laptop laptop)
        {
            _context.Laptops.Update(laptop);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var laptop = GetById(id);
            if (laptop != null)
            {
                _context.Laptops.Remove(laptop);
                _context.SaveChanges();
            }
        }
    }
}