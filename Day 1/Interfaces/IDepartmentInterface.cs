using Day_1.Model;

namespace Day_1.Interfaces
{
    public interface IDepartmentInterface:IGenericInterface<Department>
    {
        Task<IEnumerable<Department>> GetDepartmentsWithStudentsAsync(CancellationToken ct=default);
    }
}
