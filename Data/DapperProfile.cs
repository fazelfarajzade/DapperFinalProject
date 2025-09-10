using Microsoft.Data.SqlClient;
using System.Data;

namespace DapperFinalProject.Data
{
    public class DapperProfile
    {
        private readonly IConfiguration configuration;

        public DapperProfile(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public IDbConnection GetConnection()
        {
            var coontionString = configuration.GetConnectionString("SqlConnection");

            return new SqlConnection(coontionString);
        }
    }
}
