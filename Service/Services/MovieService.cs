using ConsoleApp1.Domain.Models;
using Repository.Repositories;
namespace Service.Services
{
    public class MovieService
    {
        private readonly MovieRepository _movieRepository;
        private readonly DirectorRepository _directorRepository;

        public MovieService(MovieRepository movieRepository, DirectorRepository directorRepository)
        {
            _movieRepository = movieRepository;
            _directorRepository = directorRepository;
        }

        public void Create(Movie movie)
        {
            if (string.IsNullOrWhiteSpace(movie.Name))
                throw new Exception("Film adı boş ola bilməz!");
            if (string.IsNullOrWhiteSpace(movie.Genre))
                throw new Exception("Janr boş ola bilməz!");
            if (movie.ReleaseYear < 1888)
                throw new Exception("Buraxılış ili düzgün deyil!");

            var director = _directorRepository.GetById(movie.DirectorId);
            if (director == null)
                throw new Exception("Seçilən ID-də rejissor mövcud deyil!");

            _movieRepository.Create(movie);
        }

        public Movie GetById(int id)
        {
            var movie = _movieRepository.GetById(id);
            if (movie == null)
                throw new Exception("Film tapılmadı!");
            return movie;
        }

        public List<Movie> GetAll()
        {
            return _movieRepository.GetAll();
        }

        public void Update(Movie movie)
        {
            var existing = _movieRepository.GetById(movie.id);
            if (existing == null)
                throw new Exception("Yenilənəcək film tapılmadı!");
            if (string.IsNullOrWhiteSpace(movie.Name))
                throw new Exception("Film adı boş ola bilməz!");

            var director = _directorRepository.GetById(movie.DirectorId);
            if (director == null)
                throw new Exception("Seçilən ID-də rejissor mövcud deyil!");

            existing.Name = movie.Name;
            existing.Genre = movie.Genre;
            existing.ReleaseYear = movie.ReleaseYear;
            existing.DirectorId = movie.DirectorId;
            _movieRepository.Update(existing);
        }

        public void Delete(int id)
        {
            var movie = _movieRepository.GetById(id);
            if (movie == null)
                throw new Exception("Silinəcək film tapılmadı!");

            _movieRepository.Delete(id);
        }
    }
}