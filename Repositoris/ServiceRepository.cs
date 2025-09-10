using Dapper;
using Dapper.Contrib.Extensions;
using DapperFinalProject.Data;
using DapperFinalProject.DTOs;
using DapperFinalProject.Entities;

namespace DapperFinalProject.Repositoris
{
    public class ServiceRepository : IServiceRepository
    {
        private readonly DapperProfile dapperProfile;

        public ServiceRepository(DapperProfile dapperProfile)
        {
            this.dapperProfile = dapperProfile;
        }

        public async Task<int> Add(Service service)
        {
            using var connection = dapperProfile.GetConnection();
            return await connection.InsertAsync(service);
        }

        public async Task<PaginatedResult<Service>> search(int page, int pageSize, string? category, double? minRating, string sort)
        {
            var conditions = "";
            var parameters = new DynamicParameters();
            if (!string.IsNullOrEmpty(category))
            {
                conditions += (string.IsNullOrEmpty(conditions) ? " WHERE dd " : " AND ") + " Category = @P_Category";
                parameters.Add("P_Category", category);
            }
            if (minRating != null)
            {
                conditions += (string.IsNullOrEmpty(conditions) ? " WHERE " : " AND ") + " RatingAvg >= @P_MinRating";
                parameters.Add("P_MinRating", minRating);
            }
            // 
            parameters.Add("P_Offset", (page - 1) * pageSize);
            parameters.Add("P_Count", pageSize);

            var sortCmd = sort.Split("_");

            var pagingCmd = $"order by {sortCmd[0]} {sortCmd[1]} offset @P_Offset rows fetch next @P_Count rows only";

            var query = $"select * from Services {conditions} {pagingCmd}";

            using var connection = dapperProfile.GetConnection();
            var res = await connection.QueryAsync<Service>(query, parameters);

            var paginatedResult = new PaginatedResult<Service>();

            paginatedResult.Items = res.ToList();

            var countCmd = $"select Count(*) from Services {conditions}";
            var totalCount = await connection.ExecuteScalarAsync<int>(countCmd, parameters);

            paginatedResult.Page = page;
            paginatedResult.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            paginatedResult.TotalItems = totalCount;

            paginatedResult.TotalItems = paginatedResult.Items.Count;

            return paginatedResult;
        }



    }
}
