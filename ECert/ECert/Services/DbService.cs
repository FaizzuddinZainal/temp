using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ECert.Services
{
    public class DbService(
        IConfiguration configuration,
        ILogger<DbService> logger)
    {
        private readonly string _connectionString = configuration.GetConnectionString("SQLString")!;

        public async Task<IEnumerable<T>> Query<T>(string spName, object parameters)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                return await connection.QueryAsync<T>(
                    spName,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "[Query][{StoredProcedure}] Database error",
                    spName
                );
                throw;
            }
        }

        public async Task<T?> QueryFirstOrDefault<T>(string spName, object parameters)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                return await connection.QueryFirstOrDefaultAsync<T>(
                    spName,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "[QueryFirstOrDefault][{StoredProcedure}] Database error",
                    spName
                );
                throw;
            }
        }
    }
}