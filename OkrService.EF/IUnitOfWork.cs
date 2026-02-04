using System;

namespace OKRService.EF
{
    public interface IUnitOfWork : IDisposable
    {
        IOperationStatus SaveChanges();
        bool Commit();
        void Rollback();
        IRepository<TEntity> Repository<TEntity>() where TEntity : class;
    }
}
