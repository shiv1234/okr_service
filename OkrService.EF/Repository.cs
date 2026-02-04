using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace OKRService.EF
{
    [ExcludeFromCodeCoverage]
    public class Repository<T> : IRepositoryAsync<T> where T : class
    {
        protected readonly OkrServiceDbContext Context;
        private readonly DbSet<T> dbSet;
        public Repository(OkrServiceDbContext context)
        {
            Context = context;
            dbSet = context.Set<T>();
        }
        public void Add(T entity)
        {
            dbSet.Add(entity);
        }

        public async Task<T> AddAsync(T entity)
        {
            await dbSet.AddAsync(entity);
            return entity;
        }

        public async Task<bool> AddRangeAsync(IEnumerable<T> entities)
        {

            await dbSet.AddRangeAsync(entities);
            return true;
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>> predicate)
        {
            return await dbSet.CountAsync();
        }

        public bool UpdateRange(IEnumerable<T> entities)
        {
            dbSet.UpdateRange(entities);
            return true;
        }

        public void Delete(T entity)
        {
            dbSet.Remove(entity);
        }

        public async Task<bool> DeleteAsync(params object[] keyValues)
        {
            T entity = await FindAsync(keyValues);
            if (entity == null)
                return false;
            dbSet.Remove(entity);
            return true;
        }

        public async Task<bool> DeleteAsync(CancellationToken ct, params object[] keyValues)
        {
            T entity = await FindAsync(ct, keyValues);
            if (entity == null)
                return false;
            dbSet.Remove(entity);
            return true;
        }

        public async Task<T> FindAsync(params object[] keyValues)
        {
            return await dbSet.FindAsync(keyValues);
        }

        public async Task<T> FindAsync(CancellationToken ct, params object[] keyValues)
        {
            return await dbSet.FindAsync(keyValues, ct);
        }

        public async Task<IQueryable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await Task.Run(() => dbSet.Where(predicate));
        }

        public IQueryable<T> FindBy(Expression<Func<T, bool>> predicate)
        {
            return dbSet.Where(predicate);
        }

        public T FindOne(Expression<Func<T, bool>> predicate)
        {
            return dbSet.SingleOrDefault(predicate);
        }

        public async Task<T> FindOneAsync(Expression<Func<T, bool>> predicate)
        {
            return await dbSet.SingleOrDefaultAsync(predicate);
        }
        public async Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
        {
            return await dbSet.FirstOrDefaultAsync(predicate);
        }
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await dbSet.ToListAsync();
        }

        public int GetCount()
        {
            return dbSet.Count();
        }

        public IQueryable<T> GetQueryable()
        {
            return dbSet.AsQueryable();
        }

        public void Update(T entity)
        {
            dbSet.Update(entity);
        }
    }
}
