using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace OKRService.EF
{
    public interface IRepository<T> where T : class
    {
        void Add(T entity);
        void Update(T entity);
        bool UpdateRange(IEnumerable<T> entities);
        void Delete(T entity);
        T FindOne(Expression<Func<T, bool>> predicate);
        IQueryable<T> FindBy(Expression<Func<T, bool>> predicate);
        IQueryable<T> GetQueryable();
        int GetCount();
    }
}
