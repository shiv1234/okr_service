using Microsoft.AspNetCore.Http;
using OKRService.EF;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OKRService.Service.Contracts
{
    public interface IImportService
    {
        Task<List<ImportCategoryResponse>> ImportLibrary();
        Task<ImportLibraryResponse> ImportOkrLibrary(UserIdentity loginUser);
        Task<List<ImportObjectivesRequest>> ImportOkr(List<ImportObjectivesRequest> importObjectivesRequests, UserIdentity loginUser);
        Task<PageResults<ImportResponse>> GetImportOkr(ImportOkrRequest importOkrRequest);
        Task<PayloadCustom<bool>> BulkUploadImportLibrary(IFormFile formFile, long loginUserId);
    }
}
