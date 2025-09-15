using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using OpenSource.Data.Context;
using OpenSource.Domain.Entities.Common;
using OpenSource.Domain.Interfaces.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace OpenSource.Data.Repositories.GenericRepositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext Context;
        private IDbContextTransaction? _transaction;
        protected DbSet<T> entities;

        public Repository(AppDbContext context)
        {
            Context = context;
            entities = Context.Set<T>();
        }

        public async Task AddAsync(T entity)
        {
            try
            {
                await entities.AddAsync(entity);
                await SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await entities.ToListAsync();
        }

        public async Task<IEnumerable<T?>> GetAllAsync(Expression<Func<T, bool>> filter)
        {
            return await entities.Where(filter).ToListAsync();
        }

        public async Task<T?> GetAsync(long id)
        {
            return await entities.FindAsync(id);
        }

        public async Task<T?> SingleOrDefaultAsync(Expression<Func<T, bool>> filter)
        {
            return await entities.SingleOrDefaultAsync(filter);
        }

        public void Remove(T entity)
        {
            entities.Remove(entity);
        }
        public async Task RemoveRangeAsync(List<T> entity)
        {

            try
            {
                entities.RemoveRange(entity);
                await SaveChangesAsync();

            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<int> GetCountAsync(Expression<Func<T, bool>> filter)
        {
            return await entities.Where(filter).CountAsync();
        }

        public async Task<bool> IsExist(Expression<Func<T, bool>> filter)
        {
            return await entities.AnyAsync(filter);
        }

        public async Task AddRangeAsync(List<T> entity)
        {

            try
            {
                await entities.AddRangeAsync(entity);
                await SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> filter)
        {
            return await entities.FirstOrDefaultAsync(filter);
        }
        public async Task<T?> LastOrDefaultAsync(Expression<Func<T, bool>> filter)
        {
            return await entities.LastOrDefaultAsync(filter);
        }

        public async Task UpdateRangeAsync(List<T> item)
        {
            try
            {


                entities.UpdateRange(item);
                await SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IDisposable> BeginTransactionAsync()
        {
            _transaction ??= await Context.Database.BeginTransactionAsync();
            return _transaction;
        }

        public async Task CommitTransactionAsync()
        {
            try
            {
                if (_transaction != null)
                {
                    await SaveChangesAsync();
                    await _transaction.CommitAsync();
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
            }
            catch
            {
                await RollbackTransactionAsync();
                throw;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task SoftDelete(T entity)
        {
            if (entity is BaseEntity baseEntity)
            {
                var entry = Context.Entry(baseEntity);
                entry.State = EntityState.Deleted;
                await SaveChangesAsync();
            }
            else
            {
                throw new InvalidOperationException($"Entity of type {typeof(T).Name} does not support soft delete.");
            }
        }
        public async Task UpdateAsync(T entity)
        {
            if (entity is BaseEntity baseEntity)
            {
                var entry = Context.Entry(baseEntity);
                entry.State = EntityState.Modified;
                await SaveChangesAsync();
            }
            else
            {
                throw new InvalidOperationException($"Entity of type {typeof(T).Name} does not support soft modify.");
            }
        }
        public async Task ToggleActivation(T entity)
        {
            if (entity is BaseEntity baseEntity)
            {
                var entry = Context.Entry(baseEntity);
                entry.State = EntityState.Modified;
                await SaveChangesAsync();
            }
            else
            {
                throw new InvalidOperationException($"Entity of type {typeof(T).Name} does not support soft modify.");
            }
        }

        public async Task<bool> SaveChangesAsync()
        {
            return (await Context.SaveChangesAsync() > 0);
        }
    }
}
