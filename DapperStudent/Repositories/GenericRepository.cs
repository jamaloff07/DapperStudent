using Dapper;
using System.Data;

namespace DapperStudent.Repositories
{
    public class GenericRepository<T> : IRepository<T> where T : class
    {
        protected readonly IDbConnection _connection;
        private readonly string _tableName;

        public GenericRepository(IDbConnection connection, string tableName)
        {
            _connection = connection;
            _tableName = tableName;
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            var sql = $"SELECT * FROM {_tableName}";
            return await _connection.QueryAsync<T>(sql);
        }

        public virtual async Task<T?> GetByIdAsync(int id)
        {
            var sql = $"SELECT * FROM {_tableName} WHERE Id = @Id";
            return (await _connection.QueryAsync<T>(sql, new { Id = id })).FirstOrDefault();
        }

        public virtual Task<int> InsertAsync(T entity)
        {
            throw new System.NotImplementedException("Override lazimdir");
        }

        public virtual Task<int> UpdateAsync(T entity)
        {
            throw new System.NotImplementedException("Override lazimdir");
        }

        public virtual async Task<int> DeleteAsync(int id)
        {
            var sql = $"DELETE FROM {_tableName} WHERE Id = @Id";
            return await _connection.ExecuteAsync(sql, new { Id = id });
        }
    }
}
