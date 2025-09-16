using Microsoft.Data.SqlClient;
using MyApi.Models;
using Dapper;
namespace MyApi.Repositories
{
    public class RequestsRepository : IProcessedRequestsRepository, IUnprocessedRequestsRepository
    {
        private readonly string _connectionString;
        public RequestsRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<newProcessedRequests?> GetByIdAsync(int id)
        {
            const string sql = "SELECT * FROM newProcessedRequests WHERE ID = @Id";
            using var conn = new SqlConnection(_connectionString);
            return await conn.QueryFirstOrDefaultAsync<newProcessedRequests>(sql, new { Id = id });
        }

        public async Task<IEnumerable<newUnprocessedRequests>> GetByIdAsyncu(IEnumerable<int> id)
        {
            const string sql = "SELECT * FROM newUnprocessedRequests WHERE ID IN @Id";
            using var conn = new SqlConnection(_connectionString);
            return await conn.QueryAsync<newUnprocessedRequests>(sql, new { Id = id });
        }
    }

}
