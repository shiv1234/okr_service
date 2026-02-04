using OKRService.EF;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace OKRService.Service.Contracts
{
    public interface IDapper
    {
        DashboardDatabaseResponse GetAllDataFromDBForDashboard(long cycleId, long empId, DateTime? lastLogin, string krIds, string teamIds, string userIds, string okrIds);
        AlignmentMapsData GetAllAlignmentMapsData(long cycleId, long empId, DateTime? lastLogin, string krIds, string teamIds, string userIds, string myokrkrIds);
        List<GoalObjective> GetAllObjectives(long cycleId, long empId);
        List<GoalObjective> GetAllTeamsObjectives(long cycleId, long teamId);
        EmployeeViewDatabaseResponse GetAllDataFromDBForEmployeeView(long cycleId, long empId, DateTime? lastLogin, string krIds, string teamIds, string userIds, string okrIds);
        CommonDataBaseResponse GetCommonDataBaseFromDB(long cycleId, long empId);
        TeamOkrProgressCardDataResponse TeamOkrProgressCardData(long cycleId, long teamid, int year);
        DirectReportData GetDirectReportData(long empId, int cycleId);
        PeopleViewData GetPeopleViewData(long empId, int cycleId, long teamId);

        DeltaScoreData GetDeltaScoreData(long empId, int cycleId, long teamId);
        DeltaScoreData GetRecentContributorData(long empId, int cycleId);
        AllOkrDashboardCardDataResponse GetAllOkrDashboardCardData(long empId, long cycleId, int year);
        List<ProgressReportResponse> ProgressReportData(long cycleId, int year, long empId);
        List<QuarterReportResponse> QuarterReportData(long cycleId, int year, long empId);
        WeeklyTrendDataFromDbResponse GetWeeklyTrendFromDB(long goalKeyId, long cycleId);
        DashboardDatabaseResponse GetAllGoalObjectives(long employeeId, long cycleId, int year, UserIdentity userIdentity);
        DataTable GetEngagementReports(long employeeId, int year, int cycleId, bool isOwnTeam);
        DataTable GetOrgReports(long employeeId, int year, int cycleId, bool isOwnTeam);
        DefaultOKRMastersResponse GetAllMasters();
        List<EngagementReportResponse> GetEngagementReports1(long employeeId, int year, int cycleId, bool isOwnTeam);
        Task<bool> UpdateParentDetails(long goalKeyId, decimal score, bool isNegativeFlow, long loginUserId);
        List<GoalObjective> GetObjective(long employeeId, long cycleId, int year, UserIdentity userIdentity);
        DefaultGoalObjectiveData GetDefaultGoalObjectiveData(DefaultOkrListRequest request, long defaultGoalObjectiveId = 0);
        bool RepublishOkrs(long teamcycleDetailId, long loginUserId);
        PayloadCustom<bool> UploadBulk(List<BulkDefultOkrRequest> bulkDefults, long employeeId, int actionType);
        PayloadCustom<bool> UploadBulk(Dictionary<string, List<BulkDefultOkrRequest>> bulkDefults, long employeeId);
        bool DeleteDefaultOkrNotifications(DeleteDefaultOkrNotificationRequest request);
        Task PublishDefaultOkrs(PublishOkrRequest request);
        Task UpdateStatusAfterRepublish(long id, long empId, long teamcyleDetailsId);
        CreateDefaultOkrRequest GetCloneOKR(long defaultGoalObjectiveId);
        bool UploadBulkImportLibraryDetails(List<BulkImportLibraryRequest> request, long loginUserId);
        TeamAndDrEmployeeDb GetTeamAndDrEmployeeData(long empId, long cycleId, List<long> teamToFilter);
        List<TeamFilterDb> GetTeamFilterDb(long empId, long cycleId);
    }
}
