using Dapper;
namespace TenantService.Infrastructure.Dapper
{
    using Microsoft.Data.SqlClient;
    using Microsoft.Extensions.Configuration;
    using System.Data;
    public class DapperContext(IConfiguration config)
    {
        public IDbConnection CreateConnection()
            => new SqlConnection(config.GetConnectionString("TenantDB"));
    }
}
