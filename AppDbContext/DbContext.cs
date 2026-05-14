using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace OneSchool.AppDbContext
{
    public class DbContext : IDbContext
    {
        private readonly string _connectionString;

        public DbContext(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("constr");
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        // GET SINGLE
        public async Task<T> GetAsync<T>(string procName, DynamicParameters param = null)
        {
            using var con = GetConnection();
            await con.OpenAsync();

            using var tran = con.BeginTransaction();

            try
            {
                var result = await con.QueryFirstOrDefaultAsync<T>(procName, param, transaction: tran, commandType: CommandType.StoredProcedure);

                tran.Commit();
                return result;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        // GET ALL
        public async Task<List<T>> GetAllAsync<T>(string procName, DynamicParameters param = null)
        {
            using var con = GetConnection();
            await con.OpenAsync();

            using var tran = con.BeginTransaction();

            try
            {
                var result = await con.QueryAsync<T>(procName, param, transaction: tran, commandType: CommandType.StoredProcedure);

                tran.Commit();
                return result.ToList();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        // INSERT / UPDATE / DELETE (With Return Value)
        public async Task<T> ExecuteAsync<T>(string procName, DynamicParameters param = null)
        {
            using var con = GetConnection();
            await con.OpenAsync();

            using var tran = con.BeginTransaction();

            try
            {
                var result = await con.QueryFirstOrDefaultAsync<T>(procName, param, transaction: tran, commandType: CommandType.StoredProcedure);
                tran.Commit();
                return result;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        // INSERT / UPDATE / DELETE
        public async Task<int> ExecuteAsync(string procName, DynamicParameters param = null)
        {
            using var con = GetConnection();
            await con.OpenAsync();

            using var tran = con.BeginTransaction();

            try
            {
                var result = await con.ExecuteAsync(procName, param, transaction: tran, commandType: CommandType.StoredProcedure);
                tran.Commit();
                return result;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        // SCALAR
        public async Task<T> GetValueAsync<T>(string procName, DynamicParameters param = null)
        {
            using var con = GetConnection();

            var result = await con.ExecuteScalarAsync<object>(procName, param, commandType: CommandType.StoredProcedure);

            if (result == null || result == DBNull.Value)
                return default!;

            return (T)Convert.ChangeType(result, typeof(T));
        }

        // MULTIPLE RESULT SET
        public async Task<(List<T1>, List<T2>)> GetMultipleAsync<T1, T2>(string procName, DynamicParameters param = null)
        {
            using var con = GetConnection();
            using var multi = await con.QueryMultipleAsync(procName, param, commandType: CommandType.StoredProcedure);

            var list1 = (await multi.ReadAsync<T1>()).ToList();
            var list2 = (await multi.ReadAsync<T2>()).ToList();

            return (list1, list2);
        }

        // TRANSACTION (ONLY place where try-catch is required)
        public async Task<bool> ExecuteTransactionAsync(Func<SqlConnection, SqlTransaction, Task> action)
        {
            using var con = GetConnection();
            await con.OpenAsync();
            using var tran = con.BeginTransaction();

            try
            {
                await action(con, tran);
                tran.Commit();
                return true;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

    }
}
