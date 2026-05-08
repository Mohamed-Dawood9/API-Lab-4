using Day_1.Data;
using Day_1.Interfaces;
using Day_1.Model;
using Microsoft.EntityFrameworkCore;

namespace Day_1.Repository
{
    public class DepartmentRepository:GenericRepository<Department>, IDepartmentInterface
    {
        public DepartmentRepository(AppDbContext dbContext) : base(dbContext)
        {
        }


        public async Task<IEnumerable<Department>> GetDepartmentsWithStudentsAsync(CancellationToken ct = default)
        {
            return await _DbContext.Departments
                .Include(d => d.Students)
                .ToListAsync(ct);
        }
    }
}

