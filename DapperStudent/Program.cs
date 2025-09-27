using DapperStudent.Entities;
using DapperStudent.Repositories;
using Microsoft.Data.SqlClient;
using System.Data;

class Program
{
    static async Task Main()
    {
        string connectionString = "Data Source=DESKTOP-T2E5K7I;Initial Catalog=DapperStDb;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True";

        using IDbConnection connection = new SqlConnection(connectionString);

        var studentRepo = new StudentRepository(connection);

        await studentRepo.InsertAsync(new Student { FullName = "Ferid Jamaloff", Age = 22 });

        var students = await studentRepo.GetAllAsync();
        foreach (var s in students)
        {
            Console.WriteLine($"{s.Id} - {s.FullName} ({s.Age})");
        }

        var student = await studentRepo.GetByIdAsync(1);
        if (student != null)
        {
            student.FullName = "Ferid J.";
            await studentRepo.UpdateAsync(student);
        }

        await studentRepo.DeleteAsync(2);
    }
}
