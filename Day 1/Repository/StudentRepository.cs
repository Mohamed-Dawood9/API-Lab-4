using Day_1.Data;
using Day_1.Interfaces;
using Day_1.Model;
using Microsoft.EntityFrameworkCore;

namespace Day_1.Repository
{
    public class StudentRepository : GenericRepository<Student>, IStudentInterface
    {
        public StudentRepository(AppDbContext dbContext) : base(dbContext)
        {
        }
        



         public async Task<Student?> GetByNameAsync(string name, CancellationToken ct=default)
        {
            return await _DbContext.Students
                .FirstOrDefaultAsync(
                    s => s.Name.ToLower() == name.ToLower(),
                    ct
                );
        }

    }
}
