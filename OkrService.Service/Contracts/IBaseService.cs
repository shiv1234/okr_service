using OKRService.EF;

namespace OKRService.Service.Contracts
{
    public interface IBaseService
    {
        IUnitOfWorkAsync UnitOfWorkAsync { get; set; }
        IOperationStatus OperationStatus { get; set; }
        OkrServiceDbContext DBContext { get; set; }
        string ConnectionString { get; set; }
    }
}
