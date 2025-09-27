using Dapper;
using DapperStudent.Entities;
using System.Data;

namespace DapperStudent.Repositories
{
    public class StudentRepository : GenericRepository<Student>
    {
        public StudentRepository(IDbConnection connection)
            : base(connection, "Students")
        {
        }

        public override async Task<int> InsertAsync(Student student)
        {
            var sql = "INSERT INTO Students (FullName, Age) VALUES (@FullName, @Age)";
            return await _connection.ExecuteAsync(sql, student);
        }

        public override async Task<int> UpdateAsync(Student student)
        {
            var sql = "UPDATE Students SET FullName = @FullName, Age = @Age WHERE Id = @Id";
            return await _connection.ExecuteAsync(sql, student);
        }
    }
}
