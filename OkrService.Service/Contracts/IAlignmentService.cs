using OKRService.EF;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OKRService.Service.Contracts
{
    public interface IAlignmentService
    {
        Task<AlignmentMapViewResponse> OkrViewAllLevelResponseAsync(long employeeId, List<string> searchTexts, int cycleId, int year, bool isTeams, long teamId, UserIdentity userIdentity);
        Task ContributorVirtualLink(List<GoalObjective> virtualLink, UserIdentity userIdentity, long employeeId, int year, List<OkrViewResponse> okrViewResponses, string uniqueId, List<GoalKey> allGoalKeyResults, List<GoalObjective> allGoalObjectives, AlignmentMapsData alignmentMapsData);
        Task<string> ParentVirtualLink(GoalObjective parentVirtualLink, UserIdentity userIdentity, long employeeId, int year, List<OkrViewResponse> okrViewResponses, List<GoalKey> allGoalKeyResults, List<GoalObjective> allGoalObjectives, AlignmentMapsData alignmentMapsData);
        Task<OkrViewKeyResults> OkrViewKeyCommonResponse(OkrViewKeyResults okrViewKeyResults, bool isSourceExist, List<GoalKey> contributors, GoalKey sourceKey, GoalKey key, List<GoalKey> allGoalKeyResults, long loggedInUserId, long empId, AlignmentMapsData alignmentMapsData);
        List<OkrViewContributors> ContributorsCommonResponse(IList<long?> contributorsList, List<UserMapResponse> allEmployee, IReadOnlyCollection<GoalKey> sourceIds, long employeeId, bool isMyOkr = false);
        Task OkrViewContributorsResponse(IReadOnlyCollection<GoalKey> goalKeys, List<OkrViewResponse> okrViewResponse, List<KrUniqueIdDetails> krUniqueIdDetails, int year, UserIdentity userIdentity, int actionLevel, long loggedInUserId, string objectiveUniqueId, IReadOnlyCollection<GoalObjective> allGoalObjectives, IReadOnlyCollection<GoalKey> allGoalKeyResults, AlignmentMapsData alignmentMapsData);
        Task OkrViewSourceResponse(List<GoalKey> goalKeys, List<OkrViewResponse> okrViewResponse, List<KrUniqueIdDetails> krUniqueIdDetails, int year, UserIdentity userIdentity, int actionLevel, long loggedInUserId, IReadOnlyCollection<GoalObjective> allGoalObjectives, IReadOnlyCollection<GoalKey> allGoalKeyResults, AlignmentMapsData alignmentMapsData);
        OkrViewResponse OkrViewCommonResponse(OkrViewResponse okrViewResponse, List<OkrViewKeyResults> okrViewKeyResults, List<OkrViewContributors> contributorResponse, List<string> parentIds, bool isAligned, bool isContributorExist, bool isSourceExist, long teamId, string cycle, int objType, bool isSourceLink, int contributorsCount, List<int> krStatusId, List<GoalObjective> allGoalObjectives, List<TeamMapResponse> teamMapResponses);
        void GetTeamDetails(int goalType, GoalObjective goalObjective, OkrViewResponse okrViewResponse, GoalKey key, OkrViewKeyResults okrViewKeyResults, AlignmentMapsData alignmentMapsData);
        Task<List<GoalObjective>> GetGoalObjectives(long empId, bool isTeams, long teamId, int cycleId, int year);
        Task<List<AlignmentMapOkrViewResponse>> AlignmentMapOkrs(long empId, int cycleId, long teamId, UserIdentity userIdentity);
        Task<List<ContributorsAndParentKR>> AllKrs(long employeeId,
            int cycleId, int year, bool isTeams, long teamId, UserIdentity userIdentity);

        Task<AlignmentMapDirectReporteesResponse> DirectReporteesResponse(long empId);
    }
}
