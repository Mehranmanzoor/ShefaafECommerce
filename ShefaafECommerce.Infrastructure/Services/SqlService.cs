using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using ShefaafECommerce.Application.Interfaces;

namespace ShefaafECommerce.Infrastructure.Services
{
    public class SqlService : ISqlService
    {
        private readonly string _connectionString;

        public SqlService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<T>> ExecuteQueryAsync<T>(string sql, object parameters = null)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<T>(sql, parameters);
        }

        public async Task<T> ExecuteScalarAsync<T>(string sql, object parameters = null)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteScalarAsync<T>(sql, parameters);
        }

        public async Task<int> ExecuteNonQueryAsync(string sql, object parameters = null)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteAsync(sql, parameters);
        }
    }
}
