using System.Data;

namespace ShefaafECommerce.Application.Interfaces
{
    public interface ISqlService
    {
        Task<IEnumerable<T>> ExecuteQueryAsync<T>(string sql, object parameters = null);
        Task<T> ExecuteScalarAsync<T>(string sql, object parameters = null);
        Task<int> ExecuteNonQueryAsync(string sql, object parameters = null);
    }
}
