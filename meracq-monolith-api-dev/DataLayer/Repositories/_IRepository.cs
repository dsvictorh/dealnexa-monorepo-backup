using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DataLayer.Repositories
{
    public interface IRepository<T> where T : class
    {
        IQueryable<T> Query { get; }
        EntityEntry<T> Insert(T entity);
        EntityEntry<T> Update(T entity);
        EntityEntry<T> Delete(T entity);
    }
}
