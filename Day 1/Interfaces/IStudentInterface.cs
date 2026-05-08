using Day_1.Model;

namespace Day_1.Interfaces
{
    public interface IStudentInterface :IGenericInterface<Student>
    {
        Task<Student?> GetByNameAsync(string name, CancellationToken ct=default);
    }
}
