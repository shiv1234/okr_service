using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using OKRService.EF;
using OKRService.Service.Contracts;

namespace OKRService.Service
{

    public class ServicesAggregator : IServicesAggregator
    {
        public IUnitOfWorkAsync UnitOfWorkAsync { get; set; }
        public IOperationStatus OperationStatus { get; set; }
        public IConfiguration Configuration { get; set; }
        public IMapper Mapper { get; set; }
        public OkrServiceDbContext DbContext { get; set; }
        public IHostingEnvironment HostingEnvironment { get; set; }

        public ServicesAggregator(IUnitOfWorkAsync unitOfWorkAsync, IOperationStatus operationStatus,
            IConfiguration configuration, IMapper mapper, IHostingEnvironment environment, OkrServiceDbContext dbContext)
        {
            UnitOfWorkAsync = unitOfWorkAsync;
            OperationStatus = operationStatus;
            Configuration = configuration;
            HostingEnvironment = environment;
            Mapper = mapper;
            DbContext = dbContext;
        }
    }
}
