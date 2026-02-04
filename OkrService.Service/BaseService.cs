using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OKRService.Common;
using OKRService.EF;
using OKRService.Service.Contracts;
using System.Net;

namespace OKRService.Service
{
    public class BaseService : IBaseService
    {
        public IUnitOfWorkAsync UnitOfWorkAsync { get; set; }
        public IOperationStatus OperationStatus { get; set; }
        public OkrServiceDbContext DBContext { get; set; }
        public IConfiguration Configuration { get; set; }
        public IHostingEnvironment HostingEnvironment { get; set; }

        protected ILogger<BaseService> Logger { get; private set; }

        public string ConnectionString
        {
            get => DBContext?.Database.GetDbConnection().ConnectionString;
            set
            {
                if (DBContext != null)
                    DBContext.Database.GetDbConnection().ConnectionString = value;
            }
        }

        protected BaseService(IServicesAggregator servicesAggregateService, ILogger<BaseService> _logger)
        {
            UnitOfWorkAsync = servicesAggregateService.UnitOfWorkAsync;
            DBContext = servicesAggregateService.DbContext;
            OperationStatus = servicesAggregateService.OperationStatus;
            Configuration = servicesAggregateService.Configuration;
            HostingEnvironment = servicesAggregateService.HostingEnvironment;
            Logger = _logger;
        }
        public PayloadCustom<T> GetPayloadStatus<T>(PayloadCustom<T> payload, string key = null, string errorMessage = null)
        {
            if (payload != null)
            {
                if (!string.IsNullOrEmpty(key) && !payload.MessageList.ContainsKey(key))
                {
                    payload.MessageList.Add(key, errorMessage);
                }
                if (payload.MessageList.Count == 0)
                {
                    payload.IsSuccess = true;
                    payload.Status = (int)HttpStatusCode.OK;
                    payload.MessageType = EnumMessageType.Success.ToString();
                }
                else
                {
                    payload.IsSuccess = false;
                    payload.Status = (int)HttpStatusCode.BadRequest;
                    payload.MessageType = EnumMessageType.Error.ToString();
                }
            }

            return payload;
        }

        public PayloadCustom<T> GetPayloadStatusSuccess<T>(PayloadCustom<T> payload, string key = null, string errorMessage = null)
        {
            if (payload != null)
            {
                if (!string.IsNullOrEmpty(key) && !payload.MessageList.ContainsKey(key))
                {
                    payload.MessageList.Add(key, errorMessage);
                }
                payload.IsSuccess = true;
                payload.Status = (int)HttpStatusCode.OK;
                payload.MessageType = EnumMessageType.Success.ToString();
            }
            return payload;
        }
    }
}
