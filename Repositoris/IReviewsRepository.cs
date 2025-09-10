using DapperFinalProject.DTOs;
using DapperFinalProject.Entities;

namespace DapperFinalProject.Repositoris
{
    public interface IReviewsRepository
    {
        Task<PaginatedResult<Review>> getServiceReviws(int ServiceId, int page, int pageSize);
        Task<int> Add(Review review);
    }
}
