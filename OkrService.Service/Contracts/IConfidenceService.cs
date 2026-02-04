using OKRService.EF;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System.Threading.Tasks;

namespace OKRService.Service.Contracts
{
    public interface IConfidenceService
    {
        Task<bool> UpdateConfidence(ConfidenceRequest confidenceRequest, UserIdentity loginUser);
        Task<bool> Audit(ConfidenceAuditRequest request, UserIdentity userIdentity);
        Task<ConfidenceAlertResponse> GetConfidenceAlert(UserIdentity loginUser, int cycle);
        Task UpdateKeyResults(GoalKey goalKey);
    }
}
