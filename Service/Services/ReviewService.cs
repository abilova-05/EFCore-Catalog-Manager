using ConsoleApp1.Domain.Models;
using Repository.Repositories;
namespace Service.Services
{
    public class ReviewService
    {
        private readonly ReviewRepository _reviewRepository;
        private readonly MovieRepository _movieRepository;

        public ReviewService(ReviewRepository reviewRepository, MovieRepository movieRepository)
        {
            _reviewRepository = reviewRepository;
            _movieRepository = movieRepository;
        }

        public void Create(Review review)
        {
            if (string.IsNullOrWhiteSpace(review.Comment))
                throw new Exception("Rəy mətni boş ola bilməz!");
            if (review.Rating < 1 || review.Rating > 10)
                throw new Exception("Reytinq 1 ilə 10 arasında olmalıdır!");

            var movie = _movieRepository.GetById(review.MovieId);
            if (movie == null)
                throw new Exception("Rəy yazmaq istədiyiniz film tapılmadı!");

            _reviewRepository.Create(review);
        }

        public Review GetById(int id)
        {
            var review = _reviewRepository.GetById(id);
            if (review == null)
                throw new Exception("Rəy tapılmadı!");
            return review;
        }

        public List<Review> GetAll()
        {
            return _reviewRepository.GetAll();
        }

        public void Update(Review review)
        {
            var existing = _reviewRepository.GetById(review.id);
            if (existing == null)
                throw new Exception("Yenilənəcək rəy tapılmadı!");
            if (review.Rating < 1 || review.Rating > 10)
                throw new Exception("Reytinq 1 ilə 10 arasında olmalıdır!");

            existing.Comment = review.Comment;
            existing.Rating = review.Rating;
            _reviewRepository.Update(existing);
        }

        public void Delete(int id)
        {
            var review = _reviewRepository.GetById(id);
            if (review == null)
                throw new Exception("Silinəcək rəy tapılmadı!");

            _reviewRepository.Delete(id);
        }
    }
}