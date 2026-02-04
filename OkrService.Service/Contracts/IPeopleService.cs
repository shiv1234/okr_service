using OKRService.EF;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OKRService.Service.Contracts
{
    public interface IPeopleService
    {
        Task<PeopleResponse> EmployeeView(long empId, int cycle, int year, string token, UserIdentity identity);
        Task<List<GoalObjective>> GetEmployeeOkrByCycleId(long empId, int cycleId, int year);
        Task<List<GoalKey>> GetGoalKey(long goalObjectiveId);
        Task<int> EmployeeOkrCount(long empId, int cycleId);
        Task<List<PeopleViewResponse>> AllPeopleViewResponse(PeopleViewRequest peopleViewRequest, List<string> searchTexts, int cycleId, long orgId);
        Task<List<PeopleViewResponse>> PeopleViewSource(PeopleViewRequest peopleViewRequest, PeopleViewData peopleViewData, List<long> sourceParentObjList);
        Task<List<PeopleViewResponse>> PeopleViewContributor(PeopleViewRequest peopleViewRequest, PeopleViewData peopleViewData);

        Task<List<PeopleKeyResponse>> SeparationKeyDetails_EmployeeView(List<GoalKey> keyDetail,
            List<UserDashboardResponse> allEmployee, CycleDashboardResponse quarterDetails, string token,
            UserIdentity identity, List<TaskDashboardResponse> taskDetail, List<NoteDashboardResponse> note,
            List<TeamDashboardResponse> teamDashboardResponses, List<GoalKey> goalKeys, List<GoalObjective> objectives,
            List<GoalKeyResponse> keySource, List<KrStatusMessageResponse> krStatusMessages,
            List<GoalKeyAuditDashboardResponse> goalKeyAudits, List<GoalKeyHistoryDashboardResponse> goalKeyHistories);
        Task<List<PeopleViewObjectives>> GetPeopleViewObjectives(List<PeopleViewKeyResultData> keyResults,
            PeopleViewRequest peopleViewRequest, PeopleViewData peopleViewData);
        void PeopleViewCommonResponse(PeopleViewResponse peopleViewResponse,
            PeopleViewRequest peopleViewRequest, PeopleViewData peopleViewData);
        Task<List<GoalObjective>> GetGoalObjectives(long empId, int cycleId, int year);
        Task<long> Recognition(long goalKeyId, long employeeId, UserIdentity identity, string jwtToken, long sourceId);
    }
}
