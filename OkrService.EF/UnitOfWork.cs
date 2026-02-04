using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;

namespace OKRService.EF
{
    [ExcludeFromCodeCoverage]
    public class UnitOfWork : IUnitOfWorkAsync
    {
        private Dictionary<string, dynamic> repositories;
        private bool disposed;
        public OkrServiceDbContext Context { get; private set; }


        public UnitOfWork(OkrServiceDbContext okrServiceDbContext)
        {
            Context = okrServiceDbContext;
            repositories = new Dictionary<string, dynamic>();
        }

        public async Task<IOperationStatus> SaveChangesAsync()
        {
            IOperationStatus opStatus = new OperationStatus { Success = false };
            try
            {
                int numRec = await Context.SaveChangesAsync();
                opStatus.Success = true;
                opStatus.Message = "Record successfully saved!";
                opStatus.RecordsAffected = numRec;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                string message = $"The object is already modified. Please refresh the container before updating the object again.";
                opStatus = opStatus.CreateFromException(ex);

                opStatus.Message = message;
            }
            catch (SystemException ex)
            {
                opStatus = opStatus.CreateFromException(ex);
                if (!string.IsNullOrWhiteSpace(opStatus.InnerInnerMessage))
                    opStatus.Message = opStatus.Message + $"{Environment.NewLine} Exception: {opStatus.InnerInnerMessage}";
            }
            return opStatus;
        }

        public IRepositoryAsync<T> RepositoryAsync<T>() where T : class
        {
            if (repositories == null)
                repositories = new Dictionary<string, dynamic>();

            string type = typeof(T).Name;

            if (repositories.ContainsKey(type))
                return (IRepositoryAsync<T>)repositories[type];

            Type repositoryType = typeof(Repository<>);
            repositories.Add(type, Activator.CreateInstance(repositoryType.MakeGenericType(typeof(T)), Context));

            return repositories[type];
        }

        public IOperationStatus SaveChanges()
        {
            IOperationStatus opStatus = new OperationStatus { Success = false };
            try
            {
                int numRec = Context.SaveChanges();
                opStatus.Success = true;
                opStatus.RecordsAffected = numRec;
            }
            catch (SystemException ex)
            {
                opStatus = opStatus.CreateFromException(ex);
            }
            return opStatus;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposed)
                return;

            if (disposing && Context != null)
            {
                Context.Dispose();
                Context = null;
            }
            disposed = true;
        }

        public bool Commit()
        {
            return true;
        }

        public void Rollback()
        {
            throw new NotImplementedException();
        }

        public IRepository<T> Repository<T>() where T : class
        {
            return RepositoryAsync<T>();
        }
    }
}
