using Day_1.Data;
using Day_1.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Day_1.Repository
{
    public class GenericRepository<T> : IGenericInterface<T> where T : class

    {
        protected readonly AppDbContext _DbContext;

        public GenericRepository(AppDbContext dbContext)
        {
            _DbContext = dbContext;
        }

        public async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct=default)
        {
            return await _DbContext
                .Set<T>()
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<T?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _DbContext
                .Set<T>()
                .FindAsync(new object[] { id }, ct);
        }

        public async Task<T> AddAsync(T entity, CancellationToken ct = default)
        {
            await _DbContext.Set<T>().AddAsync(entity, ct);

        

            return entity;
        }

        public async Task<T> UpdateAsync(T entity, CancellationToken ct = default)
        {
            _DbContext.Update(entity);


            return entity;
        }

        public async Task DeleteAsync(T entity, CancellationToken ct = default)
        {
            _DbContext.Remove(entity);

        }
    }
}
