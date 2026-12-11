using ConsoleApp1.Domain.Models;
using Repository.Repositories;

namespace Service.Services
{
    public class DirectorService
    {
        private readonly DirectorRepository _directorRepository;

        public DirectorService(DirectorRepository directorRepository)
        {
            _directorRepository = directorRepository;
        }

        public void Create(Director director)
        {
            if (string.IsNullOrWhiteSpace(director.FullName))
                throw new Exception("Rejissorun adı boş ola bilməz!");

            _directorRepository.Create(director);
        }

        public Director GetById(int id)
        {
            var director = _directorRepository.GetById(id);
            if (director == null)
                throw new Exception("Rejissor tapılmadı!");
            return director;
        }

        public List<Director> GetAll()
        {
            return _directorRepository.GetAll();
        }

        public void Update(Director director)
        {
            var existing = _directorRepository.GetById(director.id);
            if (existing == null)
                throw new Exception("Yenilənəcək rejissor tapılmadı!");
            if (string.IsNullOrWhiteSpace(director.FullName))
                throw new Exception("Rejissorun adı boş ola bilməz!");

            existing.FullName = director.FullName;
            existing.Age = director.Age;
            _directorRepository.Update(existing);
        }

        public void Delete(int id)
        {
            var director = _directorRepository.GetById(id);
            if (director == null)
                throw new Exception("Silinəcək rejissor tapılmadı!");

            _directorRepository.Delete(id);
        }
    }
}