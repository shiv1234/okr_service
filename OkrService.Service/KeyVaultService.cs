using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OKRService.Common;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Response;
using System.Threading.Tasks;

namespace OKRService.Service
{
    public class KeyVaultService : BaseService, IKeyVaultService
    {
        public IServicesAggregator _servicesAggregateService { get; set; }
        public ICommonService _commonService { get; set; }
        public ISystemService _systemService { get; set; }

        public KeyVaultService(IServicesAggregator servicesAggregateService, ILogger<BaseService> _logger,
            ICommonService commonService, ISystemService systemService) :
            base(servicesAggregateService, _logger)
        {
            _commonService = commonService;
            _servicesAggregateService = servicesAggregateService;
            _systemService = systemService;
        }


        public async Task<BlobVaultResponse> GetAzureBlobKeys()
        {
            if (!_systemService.IsTokenActive) return null;
            BlobVaultResponse blobVaultResponse = new BlobVaultResponse();
            bool hasTenant = _systemService.HttpContext.Request.Headers.TryGetValue("TenantId", out Microsoft.Extensions.Primitives.StringValues tenantId);
            if ((!hasTenant && _systemService.HttpContext.Request.Host.Value.Contains("localhost")))
                tenantId = _servicesAggregateService.Configuration.GetValue<string>("TenantId");

            if (!string.IsNullOrEmpty(tenantId))
            {
                string tenantString = Encryption.DecryptRijndael(tenantId, Constants.EncryptionPrivateKey);
                blobVaultResponse.BlobCdnUrl = _servicesAggregateService.Configuration.GetValue<string>("AzureBlob:BlobCdnUrl");
                blobVaultResponse.BlobCdnCommonUrl = _servicesAggregateService.Configuration.GetValue<string>("AzureBlob:BlobCdnUrl") + "common/";
            }
            return await Task.FromResult(blobVaultResponse);
        }

        public async Task<ServiceSettingUrlResponse> GetSettingsAndUrls()
        {
            if (!_systemService.IsTokenActive) return null;
            string domain;
            bool hasOrigin = _systemService.HttpContext.Request.Headers.TryGetValue("OriginHost", out Microsoft.Extensions.Primitives.StringValues origin);
            if (!hasOrigin && _systemService.HttpContext.Request.Host.Value.Contains("localhost"))
                domain = _servicesAggregateService.Configuration.GetValue<string>("FrontEndUrl").ToString();
            else
                domain = string.IsNullOrEmpty(origin) ? string.Empty : origin.ToString();
            ServiceSettingUrlResponse settingsResponse = new ServiceSettingUrlResponse
            {
                UnlockLog = _servicesAggregateService.Configuration.GetValue<string>("OkrService:UnlockLog"),
                OkrBaseAddress = _servicesAggregateService.Configuration.GetValue<string>("OkrService:BaseUrl"),
                OkrUnlockTime = Configuration.GetValue<string>("OkrService:UnlockTime"),
                FrontEndUrl = domain,
                ResetPassUrl = _servicesAggregateService.Configuration.GetValue<string>("ResetPassUrl"),
                NotificationBaseAddress = _servicesAggregateService.Configuration.GetValue<string>("Notifications:BaseUrl"),
                ReportBaseAddress = _servicesAggregateService.Configuration.GetValue<string>("ReportService:BaseUrl"),
                FacebookUrl = _servicesAggregateService.Configuration.GetSection("OkrFrontendURL:FacebookURL").Value,
                TwitterUrl = _servicesAggregateService.Configuration.GetSection("OkrFrontendURL:TwitterUrl").Value,
                LinkedInUrl = _servicesAggregateService.Configuration.GetSection("OkrFrontendURL:LinkedInUrl").Value,
                InstagramUrl = _servicesAggregateService.Configuration.GetSection("OkrFrontendURL:InstagramUrl").Value,
                AzureConnectionString = _servicesAggregateService.Configuration.GetValue<string>("AzureServiceBus:ConnectionString"),
                OkrConversationBaseAddress = _servicesAggregateService.Configuration.GetValue<string>("ConversationService:BaseUrl"),
                TenantBaseAddress = _servicesAggregateService.Configuration.GetValue<string>("TenantService:BaseUrl"),
            };

            return await Task.FromResult(settingsResponse);
        }
    }
}
