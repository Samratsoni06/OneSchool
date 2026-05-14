using Dapper;
using Microsoft.Data.SqlClient;

namespace OneSchool.AppDbContext
{
    public interface IDbContext
    {
        Task<T> GetAsync<T>(string procName, DynamicParameters param = null);

        Task<List<T>> GetAllAsync<T>(string procName, DynamicParameters param = null);

        // INSERT / UPDATE / DELETE
        Task<int> ExecuteAsync(string procName, DynamicParameters param = null);

        // INSERT / UPDATE / DELETE (With Return Value)
        Task<T> ExecuteAsync<T>(string procName, DynamicParameters param = null);

        Task<T> GetValueAsync<T>(string procName, DynamicParameters param = null);

        Task<(List<T1>, List<T2>)> GetMultipleAsync<T1, T2>(string procName, DynamicParameters param = null);

        Task<bool> ExecuteTransactionAsync(Func<SqlConnection, SqlTransaction, Task> action);
    }
}
