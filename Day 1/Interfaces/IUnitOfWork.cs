using Day_1.Model;
using Day_1.Repository;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Day_1.Interfaces
{
    public interface IUnitOfWork: IAsyncDisposable
    {
        public IDepartmentInterface DepartmentRepo { get; }
        public IStudentInterface StudentRepo { get; }
        
        Task<int>   Complete(CancellationToken cancellationToken = default);
    }
}
