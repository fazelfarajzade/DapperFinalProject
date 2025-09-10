using DapperFinalProject.DTOs;
using DapperFinalProject.Entities;

namespace DapperFinalProject.Repositoris
{
    public interface IServiceRepository
    {
        Task<PaginatedResult<Service>> search(int page, int pageSize, string? category, double? minRating, string sort);
        Task<int> Add(Service service);
    }
}
