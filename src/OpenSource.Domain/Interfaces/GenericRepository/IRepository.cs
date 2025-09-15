using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using OpenSource.Domain.Entities.Common;

namespace OpenSource.Domain.Interfaces.GenericRepository
{
    public interface IRepository<T> where T : class 
    {
        Task<T?> GetAsync(long id);
        Task<bool> IsExist(Expression<Func<T, bool>> filter);
        Task<T?> SingleOrDefaultAsync(Expression<Func<T, bool>> filter);
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> filter);
        Task<T?> LastOrDefaultAsync(Expression<Func<T, bool>> filter);
        Task<IEnumerable<T>> GetAllAsync();
        Task<int> GetCountAsync(Expression<Func<T, bool>> filter);
        Task<IEnumerable<T?>> GetAllAsync(Expression<Func<T, bool>> filter);

        Task<IDisposable> BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();


        Task AddAsync(T entity);
        Task AddRangeAsync(List<T> entity);
        void Remove(T entity);
        Task RemoveRangeAsync(List<T> entity);
        Task UpdateRangeAsync(List<T> entity);
        Task SoftDelete(T entity);
        Task UpdateAsync(T entity);
        Task ToggleActivation(T entity);
        Task<bool> SaveChangesAsync();



    }
}
