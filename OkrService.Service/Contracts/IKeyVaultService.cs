using OKRService.ViewModel.Response;
using System.Threading.Tasks;

namespace OKRService.Service.Contracts
{
    public interface IKeyVaultService
    {
        Task<BlobVaultResponse> GetAzureBlobKeys();
        Task<ServiceSettingUrlResponse> GetSettingsAndUrls();
    }
}
