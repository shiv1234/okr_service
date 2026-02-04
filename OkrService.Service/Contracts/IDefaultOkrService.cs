using OKRService.EF;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OKRService.Service.Contracts
{
    public interface IDefaultOkrService
    {
        Task<PayloadCustom<DefaultOkrListResponse>> GetDefaultOkrList(DefaultOkrListRequest request, UserIdentity loginUser);
        Task<PayloadCustom<GetDefaultOkrDetailsResponse>> GetDefaultOkrDetails(long defaultGoalObjectiveId, UserIdentity loginUser);
        Task<PayloadCustom<CreateDefaultOkrRequest>> CreateDefaultOkr(CreateDefaultOkrRequest request, UserIdentity loginUser);
        Task<PayloadCustom<CreateDefaultOkrRequest>> EditDefaultOkr(CreateDefaultOkrRequest request, UserIdentity loginUser);
        Task<PayloadCustom<bool>> CloneDefaultOkr(CloneDefaultOkrRequest request, UserIdentity loginUser);
        Task<PayloadCustom<BulkDefultOkrUploadValidateResponse>> UploadBulkValidate(BulkDefultOkrUploadValidateRequest request);
        Task<PayloadCustom<bool>> PublishDefaultOkrs(PublishOkrRequest request, UserIdentity loginUser);
        Task<PageResults<DefaultCopyResponse>> GetDefaultCopyOkr(DefaultCopyOkrRequest request);
        Task<List<DefaultCopyObjectiveRequest>> CreateCopyDefaultOkr(List<DefaultCopyObjectiveRequest> request, UserIdentity userIdentity);
        Task<PayloadCustom<long>> DeleteDefaultOkr(long id, bool isGoalObjective, UserIdentity loginUser, string userToken);
        Task<PayloadCustom<bool>> RePublishDefaultOkrs(RepublishRequest republishRequest, UserIdentity loginUser);
        Task<PayloadCustom<bool>> UploadBulk(BulkDefultOkrUploadValidateRequest request);
    }
}
