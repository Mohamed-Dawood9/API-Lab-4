namespace Day_1.Interfaces
{
    public interface IGenericInterface<T>
    {
        Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default);

        Task<T?> GetByIdAsync(int id, CancellationToken ct = default);

        Task<T> AddAsync(T entity, CancellationToken ct = default);
        Task<T> UpdateAsync(T entity, CancellationToken ct = default);

        Task DeleteAsync(T entity, CancellationToken ct = default);
    }
}
