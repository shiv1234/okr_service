using OKRService.EF;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OKRService.Service.Contracts
{
    public interface IStrategicObjectiveService
    {
        Task<PayloadCustom<bool>> CreationSoDetail(SoCreationPageRequest request, long loggedInUserId, string userToken);
        Task<PayloadCustom<bool>> EditSoDetail(SoUpdateRequest request, long loggedInUserId, string userToken);
        Task<PayloadCustom<bool>> DeleteSoDetail(long soDetailsId, long loggedInUserId);
        Task<List<SOLinkedOkrResponse>> SearchLinkedOkrs(SoLinkedRequest request);
        Task<PayloadCustomList<GetSoPermission>> GetSoResponse(int timeFrameId, int pageIndex, int pageSize, long loginUserId, long soDetailsId);
        Task<GetSoLinked> GetLinkedOKrs(long soDetailsId);
        Task<bool> UpdateScoreManual(long soDetailsId, decimal score, long loginUserId);
        Task<PayloadCustom<bool>> DeleteTimeFrame(long soTimeframeId, long loggedInUserId);
        Task UpdateSoScoreAfterUpdatingKr(long sodetailsId);
        Task<PayloadCustom<bool>> EditTimeFrame(EditTimeFrameRequest request, UserIdentity userIdentity);
        Task<bool> IsSoVisible(long loginUserId);
    }
}
