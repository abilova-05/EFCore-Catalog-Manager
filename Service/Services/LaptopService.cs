using ConsoleApp1.Domain.Models;
using Repository.Repositories;
namespace Service.Services
{
    public class LaptopService
    {
        private readonly LaptopRepository _laptopRepository;

        public LaptopService(LaptopRepository laptopRepository)
        {
            _laptopRepository = laptopRepository;
        }

        public void Create(Laptop laptop)
        {
            if (string.IsNullOrWhiteSpace(laptop.Name))
                throw new Exception("Noutbuk adı boş ola bilməz!");
            if (laptop.RamGB <= 0)
                throw new Exception("RAM həcmi 0-dan böyük olmalıdır!");

            _laptopRepository.Create(laptop);
        }

        public Laptop GetById(int id)
        {
            var laptop = _laptopRepository.GetById(id);
            if (laptop == null)
                throw new Exception("Bu ID-yə uyğun noutbuk tapılmadı!");
            return laptop;
        }

        public List<Laptop> GetAll()
        {
            return _laptopRepository.GetAll();
        }

        public void Update(Laptop laptop)
        {
            var existing = _laptopRepository.GetById(laptop.id);
            if (existing == null)
                throw new Exception("Yenilənəcək noutbuk tapılmadı!");
            if (string.IsNullOrWhiteSpace(laptop.Name))
                throw new Exception("Noutbuk adı boş ola bilməz!");
            if (laptop.RamGB <= 0)
                throw new Exception("RAM həcmi 0-dan böyük olmalıdır!");

            existing.Name = laptop.Name;
            existing.RamGB = laptop.RamGB;
            _laptopRepository.Update(existing);
        }

        public void Delete(int id)
        {
            var laptop = _laptopRepository.GetById(id);
            if (laptop == null)
                throw new Exception("Silinəcək noutbuk tapılmadı!");

            _laptopRepository.Delete(id);
        }
    }
}