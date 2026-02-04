using OKRService.EF;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace OKRService.Service.Contracts
{
    public interface ICommonService
    {
        List<CycleDetails> GetOrganisationCycleDetail(long orgId, string jwtToken);
        EmployeeResult GetAllUserFromUsers(string jwtToken);

        Task<UserIdentity> GetUserIdentity(string jwtToken);
        Task<UserIdentity> GetUserIdentity();
        OrganisationCycleDetails GetOrganisationCycleDurationId(long orgId, string jwtToken);

        List<KeyContributorsResponse> GetKeyContributors(int goalType, long goalId, List<UserResponse> allEmployee,
            long organisationId);

        List<ContributorsDotResponse> GetContributors(int goalType, long goalId, List<UserResponse> allEmployee,
            long organisationId);

        List<ContributorsResponse> GetObjectiveContributor(int goalType, long goalId, List<UserResponse> allEmployee);
        List<GoalObjective> GetObjectiveContributor(int goalType, long goalId);

        Task<List<ContributorsResponse>> GetObjectiveContributorAsync(int goalType, long goalId,
            List<UserResponse> allEmployee);

        Task<List<GoalObjective>> GetObjectiveContributorAsync(int goalType, long goalId);

        List<ContributorsResponse> GetKRContributor(int goalType, long goalId, List<UserResponse> allEmployee, UserIdentity identity,
            decimal sourceTargetValue = 0);

        List<GoalKey> GetKRContributor(int goalType, long goalId);
        Task<List<GoalKey>> GetKRContributorAsync(int goalType, long goalId);

        Task<List<ContributorsResponse>> GetKRContributorAsync(int goalType, long goalId,
            List<UserResponse> allEmployee, decimal sourceTargetValue = 0);

        List<ContributorsResponse> GetContributor(int goalType, long goalId, List<UserResponse> allEmployee, UserIdentity identity,
            decimal sourceTargetValue = 0);

        Task<List<ContributorsResponse>> GetContributorAsync(int goalType, long goalId, List<UserResponse> allEmployee,
            decimal sourceTargetValue = 0);

        Task<CycleLockDate> IsOkrLocked(DateTime startDate, DateTime dueDate, long empId, int cycleId, int year,
            string jwtToken);
        Task<CycleLockDate> IsOkrLocked(DateTime startDate, DateTime dueDate, long empId, int cycleId, int year,
            string jwtToken, List<UnLockLog> unLockLogs);

        Task<CycleLockDate> IsOkrOpen(long empId, int cycleId, List<UnLockLogResponse> unLockLogs, CycleDashboardResponse cycleDashboardResponse);

        int GetContributeKrUpdates(int goalType, long goalId);
        void SaveLog(string pageName, string functionName, string errorDetail);
        List<PassportEmployeeResponse> GetAllPassportUsers();
        Task<MailerTemplateRequest> GetMailerTemplate(string templateCode, string jwtToken = null);
        void SendEmail(MailRequest mailRequest, ServiceSettingUrlResponse settings);
        void SaveNotification(NotificationsRequest notificationsResponse, ServiceSettingUrlResponse settings);
        Task<List<FeedbackResponse>> GetAllFeedback(string jwtToken, long employeeId);
        void Notifications(NotificationsCommonRequest notificationsCommonRequest, ServiceSettingUrlResponse settings);
        List<long> GetAllLevelContributors(int goalType, long goalId, long empId);
        Task<AlignStatusResponse> GetGoalObjectiveSource(long employeeId, long sourceId);
        Task<AlignStatusResponse> GetGoalKeySource(long employeeId, long sourceId, bool isMetricChange);
        GoalKeyAudit LatestUpdateGoalKey(long goalKeyId);
        List<KrContributors> GetAllLevelKrContributors(int goalType, long goalId, long empId);
        UnLockLog GetApproveUnlockLog(long empId, int cycleId, int year, int status);
        string MinimumOrganisationThreshold();
        int GetKrUpdates(long GoalKeyId);
        long GetGoalkeyId(long goalobjective);
        int GetKrCount(long goalObjectiveId);
        int GetObjCount(long goalObjectiveId);
        DateTime GetDueDate(long goalkeyId);

        List<ContributorPdfResponse> GetObjectiveContributorForPdf(int goalType, long goalId,
            List<UserResponse> allEmployee);

        List<ContributorPdfResponse> GetKRContributorForPdf(int goalType, long goalId, List<UserResponse> allEmployee);
        List<ContributorPdfResponse> GetContributorForPdf(int goalType, long goalId, List<UserResponse> allEmployee);
        Task<string> GetBase64ImagePath(string imagePath);

        int GetProgressIdWithFormula(DateTime dueDate, DateTime cycleStartDate, DateTime cycleEndDate, decimal score, long cycleDurationId);

        Task<AllOkrMasterData> GetAllOkrMasterData(string jwtToken);
        Task<OrganisationCycleResponse> GetCurrentCycleAsync(long orgId, string jwtToken = null);
        Task<OrganisationCycleResponse> GetCurrentCycleAsync(long orgId);

        List<KrStatusContributorResponse> GetKrStatusContributor(int goalType, long goalId,
            List<UserResponse> allEmployee);


        List<KrContributorResponse> GetKrContributor(int goalType, long goalKeyId, List<UserResponse> allEmployee);

        Task<List<ContributorsResponse>> GetAllContributorAsync(int goalType, long goalId,
            List<UserResponse> allEmployee, UserIdentity userIdentity, string token);

        long GetSourceId(long importedId, int importedType);
        Task UpdateNotificationText(UpdateNotificationUrlRequest updateNotificationUrlRequest);
        Task<NotificationsDetailsResponse> GetNotifications(long id, string jwtToken = null);
        TeamDetails GetTeamEmployeeByTeamId(long teamId, string jwtToken);
        Task<List<TeamDetails>> GetTeamEmployees();
        Task<TeamDetailsWithAllUsersMap> GetTeamEmployeesMap(AllTeamsWithUserRequest allUserMapRequest);
        Task<OkrStatusMasterDetails> GetAllOkrFiltersAsync(long orgId, string jwtToken = null);
        Task<List<LeaderDetailsResponse>> SearchUserAsync(string finder, string jwtToken = null);
        Task<List<TeamHeadDetails>> GetLeaderOrganizationsAsync(int goalType, string jwtToken = null, long empId = 0, bool isCoach = false);
        List<KrContributors> GetAllLevelTeamKrContributors(int goalType, long goalId, long empId, long teamId);
        List<long> GetAllLevelTeamContributors(int goalType, long goalId, long empId, long teamId);
        List<DirectReportsDetails> GetDirectReportsById(long employeeId, string jwtToken);

        Task<LastSevenDaysProgressResponse> GetLastSevenDaysProgressTeam(long empId, long teamId, int cycle,
            bool isTeamOkrDashboard, UserIdentity identity, long teamLeaderEmployeeId, bool isOwner);

        Task<LastSevenDaysProgressResponse> GetLastSevenDaysProgress(long empId, long teamId,
            UserIdentity identity, long teamLeaderEmployeeId, bool isOwner,
            List<DeltaKeyResults> keyResults, List<DeltaGoalKeyHistory> goalKeyHistories, string deltaTimeDifference);

        decimal KeyScore(decimal score);

        Task<List<ContributorsLastSevenDaysProgressResponse>> GetContributorsLastUpdateSevenDaysTeam(long employeeId,
            long teamId, int cycleId, bool isTeamOkrDashboard, List<UserResponse> userResponses, UserIdentity identity,
            long teamLeaderEmployeeId, DateTime cycleEndDate);
        Task<List<ContributorsLastSevenDaysProgressResponse>> GetContributorsLastUpdateSevenDays(long employeeId,
            long teamId, UserIdentity identity,
            long teamLeaderEmployeeId, DateTime cycleEndDate, List<DeltaObjectives> objectives, List<UserCommonResponse> users,
            List<DeltaKeyResults> keyResults, List<DeltaGoalKeyHistory> goalKeyHistories, string deltaTimeDifference);

        Task<LastSevenDaysStatusCardProgress> GetLastSevenDaysStatusCardProgressTeam(long empId, long teamId, int cycle,
            bool isTeamOkrDashboard, QuarterDetails quarterDetails, OrganisationCycleDetails cycleDurationDetails,
            UserIdentity identity, long teamLeaderEmployeeId);
        Task<LastSevenDaysStatusCardProgress> GetLastSevenDaysStatusCardProgress(long empId, long teamId,
            UserIdentity identity, long teamLeaderEmployeeId,
            List<DeltaKeyResults> keyResults, List<DeltaGoalKeyHistory> goalKeyHistories, string deltaTimeDifference);

        EmployeeOrganizationDetails GetOrganizationByEmployeeId(long employeeId, string jwtToken);
        DateTime DeltaProgressLastDay();
        DateTime DeltaProgressLastDay(string timeValue);
        Task<decimal> GetGoalKeyRecentProgress(long goalKeyId, DateTime? lastLoginTime);
        Task<decimal> GetGoalKeyRecentContributorValue(long goalKeyId, DateTime? lastLoginTime);

        Task<List<ContributorsLastSevenDaysProgressResponse>> GetContributorRecentProgress(long goalKeyId,
            DateTime? lastLoginTime, UserIdentity identity, DeltaScoreData deltaScoreData);

        Task<bool> GetReadFeedbackResponse(long okrId, string jwtToken);
        Task<List<NotificationOkrResponse>> GetAllUnreadFeedbackResponse(NotificationKrRequest notificationKrRequest, string jwtToken);
        Task<List<ActiveOrganisations>> GetAllActiveOrganisations(string jwtToken = null);
        List<AllLevelObjectiveResponse> GetObjectiveSubCascading(long goalKeyId);
        List<ContributorsResponse> GetDistinctObjContributor(List<UserResponse> allEmployee, long empId, List<AllOkrDashboardKeyResponse> keyResponse, bool isCoach, long ownerId);
        public ParentTeamDetails ParentTeamDetails(int goalType, long goalId, List<TeamDetails> teamDetails, long teamId);


        public ParentTeamDetails ParentTeamDetailsDashboard(int goalType, long goalId, List<TeamDashboardResponse> teamDetails, long teamId, List<GoalKey> allKeyResults, List<GoalObjective> allGoalObjectives);

        public ParentTeamDetails ParentTeamDetailsMap(long goalId, List<TeamMapResponse> teamDetails, long teamId, List<GoalObjective> allGoalObjectives);
        Task<OnBoardingControlResponse> OnBoardingControlDetailById(string jwtToken = null);
        Task<int> GetKeyCount(long empId, int cycleId);
        Task<List<GoalObjective>> GetTeamObjectives(long empId, int cycleId, long teamId);
        Task<List<GoalObjective>> GetObjectives(long empId, int cycleId);
        Task<List<long>> GetCollaboratorKeys(int cycleId, long teamId, int year);
        Task<List<GoalObjective>> GetCollaboratorOkr(int cycleId, long teamId, int year);
        List<ContributorsResponse> GetDistinctArchiveObjContributor(List<UserDashboardResponse> allEmployee, long empId, List<ArchiveDashboardKeyResponse> keyResponse, bool isCoach, long ownerId);
        Task<List<DashboardContributorsResponse>> GetAllDashboardContributorAsync(int goalType, long goalId, List<UserResponse> allEmployee, UserIdentity identity, string token);
        Task<List<DashboardContributorsResponse>> GetAllContributorMapAsync(List<GoalKey> contributors, GoalKey selfKey, GoalKey sourceKey, UserIdentity identity, AlignmentMapsData alignmentMapsData);
        Task<bool> IsTeamKrAlreadyAligned(long contribtorId, long sourceId, long goalKeyId);
        Task<List<TeamResponse>> GetParentDetails(string jwtToken = null);
        Task<List<UnLockLog>> UnlockLogResponseAsync(UnLockRequest unLockRequest);
        Task<List<ContributorsResponse>> GetAllContributorAsyncDashboard(List<GoalKey> allKeyResults, List<GoalObjective> allGoalObjectives, List<GoalKeyResponse> allGoalKeySource, GoalKey selfKey, int goalType, long goalId, List<UserDashboardResponse> allEmployee, UserIdentity identity, string token, List<KrStatusMessageResponse> krStatusMessages, List<GoalKeyAuditDashboardResponse> allKRAudits, List<GoalKeyHistoryDashboardResponse> allKRHistory, List<TeamDashboardResponse> allTeams, List<EmployeeTeamMappings> employeeTeamMappings, List<RecognitionAudit> recognitionAudits = null);
        Task<List<UserDashboardResponse>> GetAllDashboardUsers(string jwtToken, List<long> userIds);
        List<ContributorsResponse> GetDistinctObjContributorDashboard(List<UserDashboardResponse> allEmployee, long empId, List<AllOkrDashboardKeyResponse> keyResponse, bool isCoach, long ownerId);
        Task<OrganizationDetailsResponse> GetParentTeamDetails(string jwtToken = null);
        Task<List<TeamDetailsDashboard>> GetAllTeamsByIds(List<long> teamIds);
        public void LoggingInfo(LogModel logModel);

        Task AuditEngagementReport(CreateEngagementReportRequest request);
        Task<List<TeamResponse>> GetAllTeams();
        Task<List<UnreadConversationResponse>> GetUnreadConversation(long empId);
        Task<SubTeamDetails> GetTeamDetailsById(long teamId);
        Task<AlignStatusResponse> GetEmployeeViewGoalKeySource(long employeeId, long sourceId, List<GoalKeyResponse> allKeyResults);
        Task<int> GetStatusType(long employeeId, long sourceId, List<GoalKey> allKeyResults);

        Task<bool> CallSignalRFunctionForContributors(SignalrRequestModel signalrRequestModel);
        decimal KeySourceRoundOff(decimal score);

        Task<List<ContributorsResponse>> GetAllContributorOfGoalKeyAsync(int goalType, GoalKey goalKey, UserIdentity userIdentity, List<GoalKey> contributors);
        Task<bool> KrProgressAudit(KRProgressAuditRequest request, UserIdentity userIdentity);
        Task<int> GetContributorConfidenceAverage(long goalKeyId);
        Task<int> GetContributorProgressAverage(long goalKeyId);
        Task<bool> DraftToPublicUserNotificationsAndEmails(List<NoteDraftEmailRequest> goal, string jwtToken = null);
        HttpClient GetHttpClient(string jwtToken);
        ClientDetail SetClientDetail();
        Task ImpersonateAuditLog(AuditLogRequest auditLogRequest);
        ParentTeamDetails ParentTeamDetailsImportOkr(int goalType, long goalId, List<Teams> teamDetails, long teamId, List<GoalKey> allKeyResults, List<GoalObjective> allGoalObjectives);
        Task<PayloadCustom<TenantMasterResponse>> GetTenantMaster(string tenantId);
        decimal GetActualScore(decimal curentValue, decimal contributorValue, decimal score, int metricType);
        Task CreateRecentSearches(CreateRecentSearchRequest request, UserIdentity userIdentity);
        Task<List<RecentSearchResponse>> RecentSearches(long empId);
        Task<List<TimeframeResponse>> GetAllTimeframe();
        Task<PayloadCustom<string>> GetTenantIndustryType(string tenantId);
        List<CteResponse> GetSubCascadingGroupAlignment(long goalKeyId);
        string GetProgressColorCode(int progress);
        List<ContributorsResponse> GetDistinctObjContributorEmployeeView(List<PeopleKeyResponse> keyResponse);
        List<ContributorsResponse> GetDistinctObjContributorTeamView(List<TeamViewKeyResponse> keyResponse);
        List<ContributorsResponse> GetDistinctObjContributorTeamDashBoard(List<DashboardKeyResponse> keyResponse);
        decimal GetActualContribution(GoalKey selfKr, GoalKey contributorGoalKey);
        decimal GetRealScore(GoalKey contributorGoalKey, GoalKey selfKey);
        decimal GetOverallScorePercentage(GoalKey GoalKey);
        PayloadCustom<bool> PublishOkrs(PublishOkrRequest request);
        PayloadCustom<bool> RepublishGoalsForAllEmployees(RepublishDefaultOkrRequest request);
        PayloadCustom<bool> RepublishGoalsForDesignation(RepublishDefaultOkrRequest request);
        PayloadCustom<bool> RepublishGoalsForJobLevel(RepublishDefaultOkrRequest request);
        PayloadCustom<bool> RepublishGoalsForUserType(RepublishDefaultOkrRequest request);
        PayloadCustom<bool> RepublishOkrs(RepublishRequest request);
    }
}
