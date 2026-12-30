using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace SmsGatewayMonitoringSystem.Services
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
                logger.LogInformation(
                    "[Query][{SpName}] parameter: {@Parameter}",
                    spName,
                    parameters
                );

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
                logger.LogInformation(
                    "[QueryFirstOrDefault][{SpName}] parameter: {@Parameter}",
                    spName,
                    parameters
                );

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


        public async Task<(int TotalRecords, int FilteredRecords, List<T> Data)> QueryPaged<T>(string spName, object parameters)
        {
            try
            {
                logger.LogInformation(
                    "[QueryPaged][{SpName}] parameter: {@Parameter}",
                    spName,
                    parameters
                );

                using var connection = new SqlConnection(_connectionString);

                using var multi = await connection.QueryMultipleAsync(
                    spName,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                // Result set 1: TotalRecords and FilteredRecords
                var counts = await multi.ReadSingleAsync();

                int totalRecords = counts.TotalRecords;
                int filteredRecords = counts.FilteredRecords;

                // Result set 2: Paginated records
                var data = (await multi.ReadAsync<T>()).ToList();

                return (totalRecords, filteredRecords, data);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "[QueryPaged][{StoredProcedure}] Database error",
                    spName
                );

                throw;
            }
        }
    }
}
