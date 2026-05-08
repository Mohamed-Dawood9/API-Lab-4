using Day_1.Data;
using Day_1.Interfaces;
using Day_1.Repository;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections;

namespace Day_1
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _dbContext;

       

        public IDepartmentInterface DepartmentRepo { get; }

        public IStudentInterface StudentRepo { get; }

        public UnitOfWork(AppDbContext dbContext, IDepartmentInterface departmentRepo, IStudentInterface studentRepo)
        {
            _dbContext = dbContext;
            DepartmentRepo = departmentRepo;
            StudentRepo = studentRepo;
          
        }
       
       
        public async ValueTask DisposeAsync()
        => await _dbContext.DisposeAsync();

        public async Task<int>  Complete (CancellationToken cancellationToken = default)
            =>await _dbContext.SaveChangesAsync(cancellationToken);
        
    }
}
