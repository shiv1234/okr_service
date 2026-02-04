using OKRService.EF;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System.Threading.Tasks;

namespace OKRService.Service.Contracts
{
    public interface IRecommendationService
    {
        Task<PayloadCustom<ObjectiveRecommendationResponse>> UserRecommandationObjective(OkrRecommendationRequest okrRecommendationRequest);
        Task<PayloadCustom<SectionData>> GenerateMoreOkr(GenerateMoreOkrRequest okrRecommendationRequest);
        Task<PayloadCustom<KRRecommendationResponse>> UserRecommandationKeyResult(OkrRecommendationRequest okrRecommendationRequest);
        Task<PayloadCustom<KRSectionData>> GenerateMoreKr(GenerateMoreOkrRequest okrRecommendationRequest);
    }
}
