using OKRService.EF;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OKRService.Service.Contracts
{
    public interface INotificationService
    {
        Task ObjContributorsNotifications(string jwtToken, long loginUser, long ContriEmployeeId, long objId, long ContribObjId);
        Task LockGoalsNotifications(long empId, string jwtToken);
        Task AlignObjNotifications(string jwtToken, long loginUser, int importedType, long importedId);
        Task BulkUnlockApproveNotificationsAndEmails(EmployeeResult users, UnLockRequest item, string jwtToken);
        Task DeleteContributorsByChangingType(long loginempId, string jwtToken, string objective, long ContriEmp);
        GoalObjective GetGoalObjective(long GoalObjectiveId);
        GoalObjective GetImportedObjective(long importedId);
        GoalObjective GetObjective(long goalId);
        long GetObjectiveParent(long goalId);
        GoalKey GetDeletedKey(long GoalKeyId);
        long? GetKeyParent(long goalkeyId);
        GoalKey GetGoalKey(long goalKeyId);
        Task KeyContributorsNotifications(string jwtToken, long loginUser, long contriEmployeeId, long keyId, long contribKeyId, GoalKey goalKey);
        Task AligningParentObjective(string jwtToken, long loginUser, AddContributorRequest addContributorRequest, GoalKey goalKey);

        Task DraftOkrNotifications(string jwtToken, UserIdentity loginUser, GoalObjective goalObjective);
        Task TeamKeyContributorsNotifications(string jwtToken, long loginUser, long contribEmployeeId, long keyId, long contribKeyId, GoalKey goalKey);
        Task UpdateContributorsOkrNotifications(GoalObjective goalObjective, UserIdentity userIdentity, string jwtToken);
        Task UpdateContributorsKeyNotifications(GoalKey goalKey, UserIdentity userIdentity, string jwtToken);
        Task UpdateProgress(long? senderEmpid, GoalKey contributors, string jwtToken, long keyId, decimal currentValue, int year);
        Task VirtualLinkingNotifications(long empId, UserIdentity userIdentity, string jwtToken);
        Task UpdateDueDateNotifications(List<DueDateResponse> dueDateResponse, int goaltype, string jwtToken, long loginEmpId);
        Task CoachPublicOkrNotificationsForTeamLeader(string jwtToken, UserIdentity loginUser, GoalObjective goalObjective);
        Task TeamKeyContributorsNotifications2(string jwtToken, long loginUser, List<ContributorGoalKeyMapping> contribEmployeeId, List<GoalKey> contributorGoalKeyDetails, List<GoalKey> keyAllDetails, List<GoalObjective> objectives);
        Task KeyContributorsNotifications2(string jwtToken, long loginUser, List<ContributorGoalKeyMapping> contribEmployeeId, List<GoalKey> contributorGoalKeyDetails, List<GoalKey> keyAllDetails, List<GoalObjective> objectives);
        Task UpdateContributorsKeyNotifications2(List<GoalKey> goalKey, UserIdentity userIdentity, string jwtToken);
        Task MetricTypeChange(GoalKey goalKey, string jwtToken, UserIdentity identity, List<KrContributors> getAllLevelContributorsList);
        Task MetricValueChange(GoalKey goalKey, string jwtToken, long loginUser, string keyResult, long contriId);
        Task<CycleDetailRequest> GetCycleDetailGoalObject(GoalObjective goalObject);
        Task<CycleDetailRequest> GetCycleDetailGoalKey(GoalKey goalKey);
        Task WeightChange(List<GoalKey> goalKeys, UserIdentity loginUser, List<GoalObjective> objective, string jwtToken);
        Task RecognitionNotification(long employeeId, long goalKeyId, UserIdentity identity, string jwtToken, long sourceId);
        Task ContributorReducedTarget(GoalKey goalKey, GoalObjective goalObjective, UserIdentity userIdentity, GoalKey parentGoalkey, string jwtToken);
        Task ContributorAssignedDeleted(GoalKey goalKey, GoalObjective goalObjective, UserIdentity userIdentity, GoalKey parentGoalkey, string jwtToken);
        Task SoNotificationsToOwner(long soDetailsId, string soName, long timeFrameId, long loginUserId, string jwtToken, SoSettings soSettings, List<SoGoalMappingRequest> soGoalMappingRequest);
        Task GroupTargetNotifications(string jwtToken, long loginUser,
            List<ContributorGoalKeyMapping> contribEmployeeId, List<GoalKey> contributorGoalKeyDetails,
            List<GoalKey> keyAllDetails, List<GoalObjective> objectives);
        Task AligningGroupTargetParentObjective(string jwtToken, long loginUser,
          AddContributorRequest addContributorRequest, GoalKey goalKey);

        Task DeleteContributorsOnDeletingKr(List<long> empIds, UserIdentity userIdentity, GoalKey goalKey, GoalObjective goalObjective, string jwtToken);
        Task GroupTargetChange(UserIdentity userIdentity, List<KrContributors> getAllLevelContributorsList, string jwtToken, GoalKey goalKey, MyGoalsDetails request);

    }
}
