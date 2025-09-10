using Dapper;
using Dapper.Contrib.Extensions;
using DapperFinalProject.Data;
using DapperFinalProject.DTOs;
using DapperFinalProject.Entities;

namespace DapperFinalProject.Repositoris
{
    public class ReviewRepository : IReviewsRepository
    {
        private readonly DapperProfile dapperProfile;

        public ReviewRepository(DapperProfile dapperProfile)
        {
            this.dapperProfile = dapperProfile;
        }
        public async Task<int> Add(Review review)
        {
            using var connection = dapperProfile.GetConnection();
            var ReviweId = await connection.InsertAsync<Review>(review);


            await connection.ExecuteAsync("update Services set RatingAvg = (select sum(Rating)/ COUNT(*) from Reviews where ServiceId = @P_ServiceId) " +
                " , RatingCount = (select Count(*) from Reviews where ServiceId = @P_ServiceId)" +
                "where Id = @P_ServiceId",
                new { P_ServiceId = review.ServiceId });

            return ReviweId;
        }

        public async Task<PaginatedResult<Review>> getServiceReviws(int ServiceId, int page, int pageSize)
        {
            var conditions = " Where S.Id = @P_ServiceId ";
            var parameters = new DynamicParameters();
            parameters.Add("P_ServiceId", ServiceId);

            var pagingCmd = $"order by R.Id desc offset @P_Offset rows fetch next @P_Count rows only";

            parameters.Add("P_Offset", (page - 1) * pageSize);
            parameters.Add("P_Count", pageSize);

            var query = @$"select R.* from Reviews R
                        join Services S ON R.ServiceId = S.Id
                        {conditions} {pagingCmd}";



            using var connection = dapperProfile.GetConnection();

            var res = await connection.QueryAsync<Review>(query, parameters);


            var paginatedResult = new PaginatedResult<Review>();


            paginatedResult.Items = res.ToList();

            paginatedResult.Page = page;

            var totalCount = await connection.ExecuteScalarAsync<int>("select count(*) from Reviews where ServiceId = @P_ServiceId", new { P_ServiceId = ServiceId });

            paginatedResult.TotalItems = totalCount;
            paginatedResult.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            return paginatedResult;
        }
    }
}
