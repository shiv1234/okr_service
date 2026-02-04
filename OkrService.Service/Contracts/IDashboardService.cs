using OKRService.EF;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OKRService.Service.Contracts
{
    public interface IDashboardService
    {
        Task<DashboardOkrResponse> GetGoalDetailById(long goalObjectiveId, int cycle, int year, string token, UserIdentity identity);
        Task<GoalObjective> GetDeletedGoalObjective(long goalObjectiveId);
        Task<List<GoalObjective>> GetEmployeeOkrByCycleId(long empId, int cycleId, int year);
        Task<List<GoalKey>> GetGoalKey(long goalObjectiveId);
        Task<GoalObjective> GetGoalObjective(long goalObjectiveId);
        Task<List<TeamOkrCardResponse>> GetTeamOkrCardDetails(long empId, int cycle, int year);

        Task<List<GoalObjective>> GetEmployeeOkrByTeamId(long teamId, long empId, int cycleId, int year);
        Task<TeamOkrResponse> GetTeamOkrGoalDetailsById(long teamId, long empId, int cycle, int year, string token, UserIdentity identity);
        Task<TeamOkrResponse> GetTeamOkrDashboardById(long teamId, long empId, int cycle, int year, string token, UserIdentity identity);
        Task<bool> UpdateTeamOkrCardSequence(List<UpdateTeamSequenceRequest> updateTeamSequenceRequests, UserIdentity userIdentity);
        Task<TeamSequence> GetTeamSequence(UpdateTeamSequenceRequest sequenceRequest, long employeeId);
        Task<TeamSequence> UpdateTeamSequence(TeamSequence teamSequence);
        Task<TeamSequence> InsertTeamSequence(TeamSequence teamSequence);
        Task<List<TeamSequence>> GetTeamSequenceById(long empId, int cycleId);
        Task<List<GoalKey>> GetGoalKeyByTeamId(long teamId, long goalObjectiveId);
        Task<List<DirectReportsResponse>> AllDirectReportsResponseAsync(long empId, List<string> searchTexts, int cycle, int year, string token, UserIdentity identity, string sortBy);

        Task<AllOkrDashboardResponse> AllOkrDashboardAsync(long empId, int cycle, int year, string token, UserIdentity identity);
        Task<DeltaResponse> DeltaScore(long empId, int cycle, UserIdentity identity);
        Task<List<RecentContributionResponse>> RecentContribution(long empId, int cycle, int year, UserIdentity identity);
        Task<List<EmailTeamLeaderResponse>> GetTeamGoals(long teamId, int cycle, int year);
        Task<VirtualAlignmentResponse> GetVirtualAlignment(long goalObjectiveId, UserIdentity identity, string token);
        Task<bool> IsAlreadyCreatedOkr(long employeeId);
        Task<TeamDetails> TeamDetailsById(long teamId, long sourceId, long goalKeyId, string jwtToken, bool isMetricChanged);
        Task<ArchiveDashboardResponse> ArchiveDashboardAsync(long empId, int cycle, int year, string token, UserIdentity identity);
        Task<EmployeeScoreResponse> GetEmployeeScoreDetails(long empId, int cycle, int year, string token, UserIdentity identity);
        Task<AllOkrProgressResponse> AllOkrProgressAsync(long empId, int cycle, int year, string token, UserIdentity identity);
        Task<TeamOkrProgressCardResponse> GetTeamOkrProgressCardById(long teamId, long empId, int cycle, int year, string token, UserIdentity identity);
        Task<CoachDashboardResponse> CoachViewAsync(long empId, int cycle, int year, string token, UserIdentity identity);
        Task<TeamViewResponse> TeamView(long teamId, int cycle, int year, string token, UserIdentity identity);
        Task<TeamCycleDetails> GetTeamCycle(long orgCycleId);
        Task<List<GoalObjective>> GetGoalObjectives(long empId, int cycleId, int year);
        Task<List<GoalObjective>> GetTeamGoalObjectives(long empId, long cycleId, int year, long teamId);
        Task<List<GoalObjective>> GetArcheiveGoalObjectives(long empId, int cycleId, int year);
        int GetDistinctContributorsCount(long employeeId, int cycleId);
        void SeparationKRStatusCount_DashboardAsync(int keyProgressId,
            ref int keyNotStartedCount, ref int keyAtRiskCount, ref int keyLaggingCount, ref int keyOnTrackCount);
        void SeparationOkrStatusCount_DashboardAsync(int objProgressId, ref int objNotStartedCount,
            ref int objAtRiskCount, ref int objLaggingCount, ref int objOnTrackCount);
        Task<List<GoalObjective>> GetLinkFromToObjectives(ICollection<long> objLinkIds, ICollection<long> objIds);
        Task<AllOkrProgressLandingResponse> AllOkrProgressLanding(long empId, int cycle, int year);
        Task<TeamAndDrEmployeeResponse> TeamAndDrEmployee(TeamAndDrEmployeeRequest teamAndDrEmployeeRequest);
        Task<EmployeeTeamResponse> EmployeeTeam(EmployeeTeamRequest request);
    }
}
