using System;
using System.Collections.Generic;

namespace OKRService.Common
{

    public static class Constants
    {
        public const int AppID = 3;
        public const string MSGsucess = "Success";
        public const string ResetOkrMessage = "RESET period for <user> approved";
        public const string AmberMessage = "<OKR> have gone AMBER.";
        public const string RedMessage = "<OKR> have gone RED.";
        public const string LockGoalsForManager = "<user> has requested a RESET for 48hrs";
        public const string LockGoalsForUser = "<user> , okr reset is successfully initiated";
        public const string ObjContributors = "A new objective you can contribute to: <OKR>";
        public const string ObjAlign = "Great teamwork in aligning <contributor> with <user receiving contribution>";
        public const string ImportPreviousOkr = "You imported <OKR> from previous cycle.";
        public const string DeleteOkrUser = "<user>, your okr <OKR> has been deleted successfully!";
        public const string DeleteOkrManager = "The OKR <OKR> that belongs to <cycle> and to which others are connected has either been deleted or has a modified visibility scope.";
        public const string ArrowImage = "arrow.png";
        public const string TopBar = "topBar.png";
        public const string LogoImages = "logo.png";
        public const string TickImages = "tick.png";
        public const string GoToGoalImage = "got-to-goal-btn.png";
        public const string DeleteKrUser = "<user> has deleted an KR <KR> that others are connected too!";
        public const string DeleteKrManager = "<user> has deleted an KR <KR> and along with OKR <OKR> has been deleted.";
        public const string ModifiedLogin = "unlock-me";
        public const string SupportEmailId = "support@unlocku.com";
        public const string LoginButtonImage = "login.png";
        public const int NewItemTime = 5;
        public const string DueCycleQ3 = "Q3-2020";
        public const int ObjFeedbackOnTypeId = 1;
        public const int KeyFeedbackOnTypeId = 2;
        public const string Base64Regex = @"^[a-zA-Z0-9\+/]*={0,3}$";
        public const string Score = "Score";
        public const long Quarterly = 1;
        public const long HalfYearly = 2;
        public const long Annually = 3;
        public const long ThreeYears = 4;
        public const string POST = "POST";
        public const string GET = "GET";
        public const string ApplicationJson = "application/json";
        public const string Lowest = "Lowest";
        public const string Highest = "Highest";
        public const string EmpId = "empId";
        public const string EmpIdMsg = "EmployeeId cant be 0.";
        public const string Cycle = "cycle";
        public const string CycleMsg = "Cycle cant be 0.";
        public const string Year = "year";
        public const string YearMsg = "Year cant be 0.";
        public const string ObjectiveName = "ObjectiveName";
        public const string ObjectiveNameMsg = "Add objective title.";
        public const string StartDate = "StartDate";
        public const string StartDateMsg = "Start Date cant be blank.";
        public const string EndDate = "EndDate";
        public const string EndDateMsg = "End Date cant be blank.";
        public const string KeyDescription = "KeyDescription";
        public const string KeyDescriptionMsg = "Key Description cant be blank.";
        public const string Goal = "goal";
        public const string GoalMsg = "ObjectiveId cant be 0.";
        public const string ObjId = "ObjId";
        public const string ObjIdMsg = "ObjId cant be 0.";
        public const string OrgId = "OrgId";
        public const string OrgIdMsg = "OrgId can not be 0.";
        public const string Metric = "MetricId";
        public const string MetricMessage = "MetricId cannot be 0";
        public const string ContributorTargetValue = "ContributorTargetValue";
        public const string ContributorTargetValueMessage = "Please enter Target value for contributor lesser than source";
        public const string TargetValueKr = "TargetValue";
        public const string TargetValueMessage = "Please enter TargetValue for your KR";
        public const string CurrencyId = "CurrencyId";
        public const string CurrencyIdMessage = "Please enter CurrencyId";
        public const string BooleanMetric = "Traget Value";
        public const string BooleanMetricMessage = "Target value cannot be inserted in case of boolean metric";
        public const string GoalKey = "GoalKeyId";
        public const string GoalKeyMessage = "KeyResultId cant be 0";
        public const string GoalCreationSuccessful = "Objective is Created Successfully";
        public const string DraftGoalCreationSuccessful = "OKR saved successfully in draft";
        public const string GoalUpdatedSuccessfully = "That's great! Now you can assign contributors to achieve this Objective.";
        public const string ContributorKeyAccept = "Key Result successfully added to your objective";
        public const string ContributorKeyDecline = "Key Result successfully removed";
        public const string GoalKeyFetched = " Key Result fetched successfully";
        public const string GoalKeyUpdate = "Key result changes saved successfully"; ////"Key Result attributes updated successfully";
        public const string KeyValueUpdate = "Key value updated successfully";
        public const string SpUpdateKrValue = "EXEC sp_UpdateKRValue ";
        public const string GoalSuccessMsg = "Objective updated successfully";
        public const string GoalTypeMsg = "Objective Type cant be 0.";
        public const string GoalKeyId = "Key Result id is required";
        public const string GoalObjective = "GoalObjectiveId";
        public const string GoalObjectiveId = "Objectiveid is required";
        public const string Result = "Result";
        public const string DateFormat = "MM/dd/yyyy";
        public const decimal DefaultTargetValue = 100;
        public const string SpDeleteContributor = "EXEC sp_DeleteContributor ";
        public const string Comma = ",";
        public const string Quotation = "'";
        public const string ContributorDeleted = "Contributor is deleted successfully";
        public const string SpDeleteObjective = "EXEC sp_DeleteObjective ";
        public const string GoalDeleted = "Objective deleted successfully";
        public const string OwnerChange = "Owner changed successfully";
        public const string IsAlreadyAligned = "IsAlreadyAligned";
        public const string IsAlreadyAlignedMessage = "Employee is already aligned with the KR";
        public const string ImportedId = "ImportedId";
        public const string ImportedIdMessage = "ImportedId cannot be 0";
        public const string ImportedType = "ImportedType";
        public const string ImportedTypeMessage = "ImportedType cannot be 0";
        public const string Contributor = "Contributor";
        public const string ContributorMessage = "You cannot assign yourself as contributor in your own KR";
        public const string StartDateMessage = "Start Date of KR cannot be less than start date of objective";
        public const string DueDate = "DueDate";
        public const string DueDateMsg = "Due date of KR cannot be greater than end date of objective";
        public const string StartDateContMessage = "Start Date of contributor cannot be less than start date of source KR";
        public const string DueDateContMsg = "Due date of contributor cannot be greater than end date of source KR";
        public const int MinScore = 0;
        public const int MaxScore = 100;
        public const string ContributorStandaloneKeyAccept = "Key Result successfully added";
        public const string AssignContriAlert = "<user> added as a contributor to : <OKR>";
        public const string ParentObjectiveMsg = "'<Contributorname>' has aligned to contribute to the target of <MV> of the KR '<KR>' of Objective 'title' which belongs to the <cycle>. It would be good to discuss your strategy and vision for this Key Result.";
        public const string StandaloneMsg = "Hey <Sourcename>, <Contributorname> has aligned with your key result <KR> to contribute <MV>. You may want to review and share feedback to help them realize your vision on this OKR";
        public const int Zero = 0;
        public const long ZeroId = 0;
        public const string ContributorDueDateMsg = "Due date cannot be changed as you have contributors who are assisting you";

        public const string NoUnitBoolMsg = "<Contributorname> has aligned to contribute on your KR <KR> which belongs to <cycle>. It would be good to discuss your strategy & vision on this OKR.";
        public const string Percentage = "percentage";
        public const string Numbers = "numbers";
        public const string Currency = "currency";
        public const string AcceptChangesSource = "Hi <SourceName>, <user> has accepted your assigned KR and made some changes. You can see those changes here.";
        public const string AcceptChangesUser = "<user>, for sure <SourceName> is grateful you accepted this assignment.We have already shared with him the changes you requested on this assignment!";
        public const string AcceptNoChangeSource = "Great news <SourceName>, <user> accepted to help you with <KR> Keep Unlocking!";
        public const string dotImage = "dot.png";
        public const string LinkedInImage = "linkden.png";
        public const string FooterLogo = "footer-logo.png";
        public const string Privacy = "privacy-policy";
        public const string Terms = "terms-of-use";
        public const string Hand = "handshake.png";
        public const string DeclinedKr = " Hi <SourceName>, <user> has declined to pick up your assigned KR because <declinedmsg>.";
        public const string OkrAssignment = "okr-assignment-completed.png";
        public const string Calender = "duel-calendar.png";
        public const string AlignmentofKr = "<assignername> has requested you to contribute <MV> <MN> to the KR <KR> which belongs to <cycle>. You may want to review it, to take the best action.";
        public const string NoUnitAlignmentofKr = "Hi <contributorname>, <assignername> has requested you to contribute to the KR <KR> which belongs to <cycle>. You may want to review it to take the best action.";
        public const string pp = "";
        public const string cantkeyword = "can't";
        public const string DraftOkrAlert = "<OKR name> which belongs to <cycle>, has now been successfully saved as draft. ";
        public const string DraftImage = "draft.png";
        public const string KrAssignee = "KrAssigneeMessage";
        public const string message = "Action already taken";
        public const string NudgeTeamMsg = "<Nugder name> has nudged to draw your attention on the OKRs";
        public const string TeamId = "teamId";
        public const string TeamIdMsg = "TeamId cant be 0.";
        public const bool Falsemsg = false;
        public const string Progress = "Progress";
        public const string SpDeleteObjective_Team = "EXEC sp_DeleteObjective_TeamId ";
        public const string UpdateContributorOkrMsg = "<ownername> has edited the <OKR> which belongs to <cycle>, have a read, and works on an updated plan, if required.";
        public const string NoRecordMsg = "No record found";
        public const string BlankSpace = "";
        public const int ParentActionLevel = -1;
        public const string ParentPrefix = "P-";
        public const string ContributorPrefix = "C-";
        public const string AtRisk = "atrisk";
        public const string Lagging = "lagging";
        public const string NotStarted = "notstarted";
        public const string OnTrack = "ontrack";
        public const string Assigned = "assigned";
        public const string StandAlone = "standalone";
        public const string Individual = "individual";
        public const string Aligned = "aligned";
        public const string ResetOkrPermission = "You don't have rights to reset this okr.";
        public const string Private = "private";
        public const string Facebook = "facebook.png";
        public const string Linkedin = "linkedin.png";
        public const string Twitter = "twitter.png";
        public const string ChangesinOkr = "changes-in-okr.png";
        public const string Instagram = "instagram.png";
        public const string Decline = "decline.png";
        public const string Accept = "message.png";
        public const string ProgressUpdate = "It looks like <contributor> has contributed to your <KR> which belongs to <cycle>.";
        public const string DeleteOkrPermission = "You don't have rights to delete this okr.";
        public const string VirtualLinkingMsg = "Hello <LeaderName>, <UserName> has linked one of the created OKRs with one of your team member’s OKRs which belongs to <cycle>.";
        public const string AcceptwithModifications = "<firstname> has accepted your key result <KR> assignment which belongs to <cycle> with some modification.";
        public const string AcceptwithoutModifications = "<firstname> has accepted your key result <KR> assignment which belongs to <cycle>.";
        public const string DeclineKR = "<firstname> has sadly declined your key result <KR> assignment which belongs to <cycle>.";
        public const string PrivateMsg = "That's great! Private objective saved successfully.";
        public const string ObjectiveSaved = "Objective saved successfully";
        public const string DollarSymbol = "$";
        public const string EuroSymbol = "€";
        public const string RupeeSymbol = "₹";
        public const string YenSymbol = "¥";
        public const string PoundSymbol = "£";
        public const string NoOkrReset = "There is no objective for reset this okr.";
        public const string GoalReset = "Objective reset successfully";
        public const string InvalidEmpId = "EmployeeId is not valid";
        public const string InvalidYear = "Invalid CycleId or Year";
        public const string InvalidToken = "The access token is invalid for the particular employeeId";
        public const string UpdateLeaderTeamOkr = "Team leader objectives and key results updated successfully to new team leader.";
        public const string OldLeaderMsg = "OldLeader cant be zero.";
        public const string NewLeaderMsg = "NewLeader cant be zero.";
        public const string LeastProgress = "leastprogress";
        public const string MostProgress = "mostprogress";
        public const string MostContribution = "mostcontribution";
        public const string LeastContribution = "leastcontribution";
        public const string LeastProgress7days = "leastprogress7days";
        public const string LeastProgress15days = "leastprogress15days";
        public const string LeastProgress30days = "leastprogress30days";
        public const string progress7days = "Least progress 7 days";
        public const string progress15days = "Least progress 15 days";
        public const string progress30days = "Least progress 30 days";
        public const string numberText = " unit count";
        public const string percentageText = "% units";
        public const string DueDateUpdate = "DueDate updated successfully";
        public const int GoalObjectiveType = 1;
        public const int GoalKeyType = 2;
        public const string UpdateGoalObjective = "Attribute(s) of OKR <OKR> which belongs to <cycle>, have been modified by <Owner>. Please review the same.";
        public const string UpdateStartDate = "Selected start date of the objective can not be greater than existing KR(s) due date.";
        public const string UpdateDueDate = "Selected due date of the objective can not be less than existing KR(s) start date.";
        public const string ContributorKeyAcceptWithTeam = "All the best! Now, you & your team are contributing to this Objective.";
        public const string ParentUpdateDueDate = "Selected due date of the objective can not be greater than parent due date";
        public const string ParentUpdateStartDate = "Selected start date of the objective can not be less than parent start date";
        public const string ParentDueDate = "ParentDueDate";
        public const string GetAllUsers = "GetAllUsers";
        public const string TeamsDetails = "TeamsDetails";
        public const string TeamsById = "TeamsById";
        public const string OrganizationCycleDetails = "OrganizationCycleDetails";
        public const string OkrFilters = "OkrFilters";
        public const string Count = "Result is successfull.";
        public const string GoalNatureId = "GoalNatureId";
        public const string GoalNatureIdMsg = "Goal nature cant be 0.";
        public const string Accepted = "Accepted";
        public const string Declined = "Declined";
        public const string Pending = "Pending";
        public const string SelfAligned = "Self Aligned";
        public const string Aspirational = "aspirational";
        public const string Committed = "committed";
        public const string InvalidGoalKeyIdMsg = "KR no longer exists";
        public const string InvalidGoalMsg = "OKR no longer exists";
        public const string CoachPublicOkrNotificationsForTeamLeader = "Coach <Coach Name> has created a Team OKR <OKR name> for <cycle> on your behalf. Please review, discuss with your team and encourage alignment OR start adding your contributors";

        public const string GetAllUserForFeedback = "GetAllUserForFeedback";
        public const string GetAllUserForNotification = "GetAllUserForNotification";

        public const string CreatedUser = "CreatedUser";
        public const string CreatedBy = "CreatedBy";
        public const string ObjDraft = "ObjDraft";
        public const string KRDraft = "KRDraft";
        public const string SearchUser = "SearchUser";
        public const string SearchUserId = "SearchUserId";
        public const string ObjCreated = "ObjCreated";
        public const string ObjUpdated = "ObjUpdated";
        public const string ObjDeleted = "ObjDeleted";
        public const string ObjStatus = " ObjStatus: ";
        public const string ObjCycle = " ObjCycle: ";


        public const string EmailTopicName = "email-topic";
        public const string NotificationTopicName = "notification-topic";
        public const string GoalKeyMsg = "GoalKeyId cant be 0";
        public const string KeyValue = "Please enter the correct value";

        public const string EncryptionPrivateKey = "11b8ad45-152d-4ab4-b848-be7378a0baeb";
        public const string EncryptionSecretKey = "aB8978GGjkio02K4";
        public const string EncryptionSecretIvKey = "huI5K8o90Lhn4Jel";

        public const string TopicAddContributor = "TopicAddContributor";
        public const string TopicAcceptOKR = "TopicAcceptOKR";
        public const string TopicDeclineOKR = "TopicDeclineOKR";
        public const string TopicDeleteOKR = "TopicDeleteOKR";
        public const string TopicUpdateKrScore = "TopicUpdateKrScore";
        public const string TopicNudge = "TopicNudge";
        public const string TopicNudgeTeam = "TopicNudgeTeam";
        public const string TopicUpdateOKRDueDate = "TopicUpdateOKRDueDate";
        public const string TopicOKRCoach = "TopicOKRCoach";
        public const string TopicUpdateKrValueAlignmentMap = "TopicUpdateKrValueAlignmentMap";
        public const string TopicUpdateKRDueDate = "TopicUpdateKRDueDate";
        public const string DummyUserFirstName = "Unlock";
        public const string DummyUserLastName = "Valet (dummy temporary owner)";
        public const string DummyUserDesignation = "Leader";
        public const string CurrentCycle = "current";
        public const string FutureCycle = "future";
        public const string PastCycle = "past";
        public const string MetricValueChange = "The start or target values for KR <KR> which belongs to <cycle>, that you were contributing to, have been modified. Please review & discuss with the owner to adjust your target accordingly, if needed.";
        public const string MetricTypeChange = "The metric for KR <KR> which belongs to <cycle>, that you were contributing to, has been modified and hence has been removed from your dashboard.";


        public const int DefaultWeightId = 1;
        public const int DefaultConfidenceId = 0;
        public const string ConfidenceSuccess = "Confidence has been updated successfully";
        public const string ZeroMessage = "Value cannot be less than 0";
        public const string Confidence = "ConfidenceId";
        public const string InvalidConfidence = "Invalid Confidence Id";

        public const string ConfidenceAlertDays = "ConfidenceAlertDays";
        public const string MinimumOrganisationalThreshold = "Minimum Organisational Threshold";
        public const string DeltaDays = "DeltaDays";

        public const string GoalStatusId = "goalStatusId";
        public const string GoalStatusIdMsg = "No one can become a contributor on draft OKR";
        public const string KrAssignment = "'<Owner>' has assigned a Key Result '<KR>' of Objective '<title>' for <cycle>, with target '<target>' to you. If you are not aligned with your assignment, you may discuss it with OKR owner '<Owner>' offline or Request a 1-on-1.";
        public const string RecognitionMsg = "Recognition successfully";
        public const string RecognitionNotification = "'<Username>' has congratulated you for your achievement on Key Result '<title>'";
        #region ImpersonationConstant

        public const string ImpersonateActivities = "ImpersonateActivities";
        public const string CreateOKR = "CreateOKR";
        public const string EditOKR = "EditOKR";
        public const string DeleteOKR = "DeleteOKR";
        public const string AddContributor = "AddContributor";
        public const string RemoveContributor = "RemoveContributor";
        public const string AlignOKR = "AlignOKR";
        public const string UpdateProgress = "UpdateProgress";
        public const string ViewAlignmentMapsAndPerformActions = "ViewAlignmentMapsAndPerformActions";
        public const string ViewDirectReport = "ViewDirectReport";
        public const string PeopleViewReportDownload = "PeopleViewReportDownload";
        public const string DirectReportDownload = "DirectReportDownload";
        public const string ViewReport = "ViewReport";
        public const string AddConversation = "AddConversation";
        public const string EditConversation = "EditConversation";
        public const string DeleteConversation = "DeleteConversation";
        public const string AddTask = "AddTask";
        public const string EditTask = "EditTask";
        public const string DeleteTask = "DeleteTask";
        public const string AddNote = "AddNote";
        public const string EditNote = "EditNote";
        public const string DeleteNote = "DeleteNote";
        public const string RequestPersonalFeedback = "RequestPersonalFeedback";
        public const string GivePersonalFeedback = "GivePersonalFeedback";
        public const string RequestPersonal1To1 = "RequestPersonal1To1";
        public const string RequestOKR1To1 = "RequestOKR1To1";
        public const string AddCheckIn = "AddCheckIn";
        public const string EditCheckIn = "EditCheckIn";
        public const string CreateUser = "CreateUser";
        public const string EditUser = "EditUser";
        public const string DeleteUser = "DeleteUser";
        public const string CreateRole = "CreateRole";
        public const string EditRole = "EditRole";
        public const string DeleteRole = "DeleteRole";
        public const string CreateOrg = "CreateOrg";
        public const string EditOrg = "EditOrg";
        public const string DeleteOrg = "DeleteOrg";
        public const string AdminReportDownload = "AdminReportDownload";
        public const string ViewAdminPanel = "ViewAdminPanel";
        public const string AcceptKeyResult = "AcceptKR";
        public const string DeclineKeyResult = "DeclineKR";
        public const string UpdateConfidence = "UpdateConfidence";
        public const string ImportOKRs = "ImportOKR";
        public const string EditKR = "EditKR";
        public const string ChangeOwner = "ChangeOwner";
        public const string ChangeTeamLeader = "ChangeTeamLeader";


        #endregion
        public const string ImportCategoryLibrary = "Import Category Library fetched successfully";
        public const string ImportLibrary = "OKRs copied successfully";
        public const int AssignmentTypeId = 2;
        public const string ImportOkr = "OKRs copied successfully";
        public const string WeightChange = "'Owner' has modified the Weight of the Key Result 'KR' of Objective 'abc' for Cycle 'year'. Please review.";
        #region Topics
        public const string QueueEmail = "Email";
        public const string QueueReport = "Report";
        public const string QueueTeam = "Team";
        public const string QueueRole = "Role";
        public const string QueueUser = "User";
        public const string QueueNotification = "Notification";
        public const string QueueAuditLog = "AuditLog";
        #endregion
        public const string EngaEngagementNoRecordFound = "No Record Found!";
        public const string EngagementReport = "Engagement_Report.xlsx";
        public const string OrgReport = "Org_Report.xlsx";

        public const string UserDetails = "User Details";
        public const string OKRs = "OKRs";
        public const string STATUS = "STATUS";
        public const string Engagement = "Engagement";
        public const string Feedback = "Feedback";
        public const string OneOnOnes = "1 on 1s";
        public const string ContributorReducedTarget = "'<name>' has changed the target or start of Key Result 'KR' of the objective 'abc' hence your target and start has been adjusted accordingly. Please review to distribute the target to other colleagues, if required.";
        public const string ContributorAssignedDeleted = "'<name>' has deleted the key Result 'KR' of the objective 'abc' from their dashboard and hence the start & target have been adjusted accordingly to your bucket. Please review to distribute the target to other colleagues, if required.";
        public const string ContributorAssignedGroupTargetDeleted = "'<name>' has deleted the key Result 'KR' of the objective 'abc' from their dashboard, however, there will be no impact on the group target assigned by you.";
        public const string RequiredField = "Required field";
        public const string SoDetails = "Strategic Objectives Details added successfully.";
        public const string SoDetailsUpdated = "Strategic Objectives Details updated successfully.";
        public const string SoDetailsIdMsg = "SoDetailsId cant be 0.";
        public const string SoTimeframeIdMsg = "SoTimeframeId cant be 0.";

        public const string SoDetailsDeleted = "Strategic Objectives Details deleted successfully";
        public const string SoTimeFrameDeleted = "Timeframe deleted successfully.";
        public const string NoRecordFoundMsg = "No record found in the system.";

        public const string SoPerspectiveMappingIdMsg = "SoDimensionMappingId cant be 0.";
        public const string SoPerspectiveMappingIdDeleted = "SoDimension  deleted successfully.";

        public const string SoGoalMappingIdMsg = "SoGoalMappingId cant be 0.";
        public const string SoGoalMappingIdDeleted = "SoGoalMapping deleted successfully.";
        public const string TimeFrameId = "TimeFrameId cant be 0.";
        public const string SoOwnerNotifications = "Few of your Objectives or Key Results have been linked to contribute to the Strategic Objective 'title'.";
        public const string SoPermission = "You don't have permission to access the Strategic Objectives";
        public const string SectionName = "Unlock Recommended";
        public const string SectionNameForDB = "DefaultSection";
        public const string TimeFrameIdMsg = "timeFrameId";
        public const string TimeFrameIdDbMsg = "So timeFrame already exists";
        public const string RecommendedObjMsg = "Recommended Objective Generated Successfully.";
        public const string RecommendedKrMsg = "Recommended Key Results Generated Successfully.";
        public const string GenerateMoreMsg = "Key Results Generated Successfully.";
        public const string RecommendedNoContent = "No Record Found.";

        public const string ObjectivePrefix = "Suggest 5 objectives with 4 key results each";
        public const string ObjectiveSuffix = ", give the response which starts with objective 1: and key result : 1 prefix format";
        public const string AssignTypeRequired = "Designation, job level, or users is required.";
        public const string KRPrefix = "Suggest me 5 key results based on my objective -";
        public const string KRSuffix = ". give the response which starts with key result : 1 prefix format";
        public const string KrAssignmentGroupTarget = "'<Owner>' has assigned a Key Result '<KR>' of Objective '<title>' for <cycle>, with group target of '<target>' to you.If you are not aligned with your assignment, you may discuss it with the owner '<Owner>' offline or request a 1-on-1.";
        public const string ParentGroupTargetObjectiveMsg = "'<Contributorname>' has aligned to contribute to the group target of <MV> of the KR '<KR>' of Objective 'title' which belongs to the <cycle>. It would be good to discuss your strategy and vision for this Key Result.";
        public const string DeleteContributorsOnKrDelete = " 'Owner' has deleted the KR or removed you from the KR '<KR>' of the objective 'title'. This KR will no longer exist in your dashboard.";
        public const string GroupTargetChanged = "There have been some changes made to the KR result '<KR>' of objective 'title' for <cycle>, hence has been removed from your dashboard. If you still wish to contribute to the KR, connect with your parent 'name'.";
        public const string DefultOKRCreated = "Default OKR  is created successfully";
        public const string DefultOKRInDraft = "OKR saved successfully in draft";
        public const string DefultOKRUpdated = "Default OKR updated successfully";
        public const string CloneOKRCreated = "Default OKR  is cloned successfully";
        public const string CloneOKRCreatedError = "Error occur in Clone Default OKR Creation";
        public const string DeleteDefaultObjectives = "The Objective 'title' has been deleted. This Objective will no longer exist in your dashboard.";
        public const string DeleteDefaultGoalKey = "The Key Result 'abc' of the Objective 'title'  has been deleted. This KR will no longer exist in your dashboard.";
        public static readonly Dictionary<string, Tuple<string, bool>> EngagementReportExceclStaticColumnsConstant = new Dictionary<string, Tuple<string, bool>>()
                {
                    { "EmailId", Tuple.Create("Email ID",true) },
                    { "FirstName", Tuple.Create("First Name",true) },
                    { "LastName", Tuple.Create("Last Name",true)},
                    { "EmployeeId", Tuple.Create("Employee ID",true) },
                    { "Objectives", Tuple.Create("No.Of Objectives this cycle",true) },
                    { "KRs", Tuple.Create("No. Of KRs this cycle",true) },
                    { "OverallProgressScore", Tuple.Create("Overall Progress Score",true) },
                    { "ObjectivesWithNoProgress", Tuple.Create("No. of Objectives with No Progress",true) },
                    { "KrsWithNoProgress", Tuple.Create("No. of KRs with No Progress",true) },
                    { "ObjectivesAtRisks", Tuple.Create("No. of Objectives at Risks",true) },
                    { "ObjectivesLagging", Tuple.Create("No. of Objectives Lagging",true) },
                    { "ObjectivesOnTrack", Tuple.Create("No. of Objectives On-track",true) },
                    { "KrsAtRisk", Tuple.Create("No. of KRs at Risks",true) },
                    { "KrsLagging", Tuple.Create("No. of KRs Lagging",true) },
                    { "KrsOnTrack", Tuple.Create("No. of KRs On-track",true) },
                    { "ObjectivesVirtuallyLinked", Tuple.Create("No. of Objectives virtually linked",true) },
                    { "ObjectivesNotLinked", Tuple.Create("No. of Objectives not virtually linked",true) },
                    { "LastActivityDate", Tuple.Create("Engagement score",true) },
                    { "KRsProgressedInLast7Days", Tuple.Create("No. of KRs Progressed in last 7 days",true) },
                    { "CheckInsSubmittedThisCycle", Tuple.Create("No. of Check-ins Submitted this cycle",true) },
                    { "CheckInsSubmissionRate", Tuple.Create("Check-ins Submissions Rate",true) },
                    { "FeedbackGivenThisCycle", Tuple.Create("No. of Feedback Given this Cycle",true) },
                    { "FeedbackReceivedThisCycle", Tuple.Create("No. of Feedback Received This cycle.",true) },
                    { "FeedbackRequestedThisCycle", Tuple.Create("No. of Feedback Requested this cycle",true) },
                    { "RequestedThisCycle1On1s", Tuple.Create("No. of 1 on 1s Requested this cycle",true) },
                    { "ReceivedThisCycle1On1s", Tuple.Create("No. of 1 on 1s received this cycle",true) },
};
        public const string StartDateGreaterMsg = "Start date of KR cannot be greater than end date of objective";
        public const string DefaultGoalObjectiveIdMsg = "Default ObjectiveId cant be 0.";
        public const string FileSouldCsvOnly = "File should be in correct format.";
        public const string FileUploadedWithError = "All or Some users aren't uploaded, please check the error file.";
        public const string FileValidatedSuccessfully = "All or Some users aren't uploaded, please check the error file.";
        public const string WrongFileFormat = "File should be in correct format.";
        public const string RecordNotFound = "Resource not found.";
        public const string RecordsMoreThan500 = "Your file contains more than 500 records. Bulk upload supports 500 users in one go. Please update file and upload again.";
        public static readonly Dictionary<string, Tuple<string, bool>> ExcelStaticColSpanColumnsConstant = new Dictionary<string, Tuple<string, bool>>()
                {

                    { "UserDetails", Tuple.Create("User Details",true) },
                    { "OKRs", Tuple.Create("OKRs",true) },
                    { "STATUS", Tuple.Create("STATUS",true) },
                    { "Engagement", Tuple.Create("Engagement",true) },

                    { "Feedback", Tuple.Create("Feedback",true) },
                    { "1 on 1s", Tuple.Create("1 on 1s",true) },

                };
        public const string BulkExcelColumn_Cycle = "Cycle (Format Q1, 2023)*";
        public const string BulkExcelColumn_Designations = "Designations* (Add multiple designations with | as delimiter)";
        public const string BulkExcelColumn_Roles = "Job level* (Add multiple job level with | as delimiter)";
        public const string BulkExcelColumn_Employees = "Users EmailId* (Add multiple emailids with | as delimiter)";
        public const string BulkExcelColumn_AllUsers = "All Users";

        public const string BulkExcelColumn_Objective = "Objective Name*";
        public const string BulkExcelColumn_ObjectiveStartDate = "Objective Start Date* (mm/dd/yyyy)";
        public const string BulkExcelColumn_ObjectiveEndDate = "Objective End Date* (mm/dd/yyyy)";
        public const string BulkExcelColumn_KRName = "KR Name*";
        public const string BulkExcelColumn_KRStartDate = "KR Start Date* (mm/dd/yyyy)";
        public const string BulkExcelColumn_KREndDate = "KR End Date* (mm/dd/yyyy)";
        public const string BulkExcelColumn_KRWeight = "Weight (1,2,3,4,5)";
        public const string BulkExcelColumn_KRMetric = "Metric* (Percentage, Currency, Number)";
        public const string BulkExcelColumn_KRIfCurrency = "If currency (Dollar, Euro,Rupee,Yen,Pound)";
        public const string BulkExcelColumn_KRStartValue = "Start value*";
        public const string BulkExcelColumn_KRTargetValue = "Target value*";
        public const string ColumnNameRequired = "column name is required.";
        public const string FileUploadedDefaultWithError = "All or Some default OKR aren't uploaded, please check the error file.";
        //public const string BulkUploadDefaultOkrColumns = "CycleName,ActionTypeName,ObjectiveName," +
        //    "ObjectiveStartDate,ObjectiveEndDate,KRName,KRStartDate,KREndDate,Weight,MetricType" +
        //    "CurrencyType,StartValue,TargetValue";
        public const string BulkUploadDefaultOkrColumnsDataTypes = "CycleName Varchar(200),ActionTypeName varchar(1000),ObjectiveName varchar(max),ObjectiveStartDate DateTime," +
            "ObjectiveEndDate DateTime,KRName varchar(max),KRStartDate DateTime," +
            "KREndDate DateTime, Weight varchar(5),MetricType varchar(100),CurrencyType varchar(100)," +
            "StartValue decimal(35,2),TargetValue decimal(35, 2)";
        public const string FileUploadSuccessfully = "Bulk default OKR added successfully.";
        public const string CycleNameRequired = "Cycle Name is required.";
        public const string CycleNameInvalidCycleName = "Please enter valid Cycle Name.";
        public const string PastCycleNotAllowMessage = "Can not create past cycle default OKR.";
        public const string Bulk_DesignationRequired = "Designation name is required.";
        public const string Bulk_RoleRequired = "Job level is required.";
        public const string Bulk_EmployeeRequired = "Email id is required.";
        public const string Bulk_DesignationInvalid = "Please enter valid Designation.";
        public const string Bulk_DesignationDuplicate = "{0} Designation is duplicate.";
        public const string Bulk_UserEmailDuplicate = "{0} user email is duplicate.";
        public const string Bulk_JobLevelDuplicate = "{0} job level is duplicate.";
        public const string Bulk_RoleInvalid = "Please enter valid job level.";
        public const string Bulk_EmailIdNotExists = "Email id does n't exist in database.";
        public const string Bulk_RowsNotExists = "Duplicate rows in excel.";
        public const string OKRNameRequired = "Objective Name is required.";
        public const string ObjectiveStartRequired = "Objective StartDate is required.";
        public const string ObjectiveStartInvalid = "Please enter valid Objective StartDate.";
        public const string ObjectiveStartDateInValid = "Objective Start Date falls between or is equal to OKR Cycle Dates.";
        public const string ObjectiveEndDateInValid = "Objective End Date falls between or is equal to OKR Cycle Dates.";
        public const string KrStartDateInValid = "KR Start Date falls between or is equal to OKR Cycle Dates.";
        public const string KrEndDateInValid = "KR End Date falls between or is equal to OKR Cycle Dates.";
        public const string ObjectiveEndDateRequired = "Objective EndDate is required.";
        public const string ObjectiveEndInvalid = "Please enter valid Objective EndDate.";
        public const string OKRWeightRequired = "Okr weight is required.";
        public const string OKRWeightShouldInt = "Okr weight  is allow between 1 to 5.";
        public const string InvalidEmail = "Invalid emailId.";

        public const string EmailRegex = "^[_A-Za-z0-9-\\+]+(\\.[_A-Za-z0-9-]+)*@"
                                        + "[A-Za-z0-9-]+(\\.[A-Za-z0-9]+)*(\\.[A-Za-z]{2,})$";


        public const string KRNameRequired = "kr Name is required.";
        public const string KRStartRequired = "Kr StartDate is required.";
        public const string KRStartInvalid = "Please enter valid Kr StartDate.";

        public const string KrEndDateRequired = "Kr EndDate is required.";
        public const string KrEndInvalid = "Please enter valid Kr EndDate.";
        public const string OKRMetricRequired = "Okr metric is required.";
        public const string OKRMericNameInvalid = "Please enter valid Metric Name.";
        public const string OKRCurrenrcyRequired = "Okr currency is required.";
        public const string OKRStartValueRequired = "Okr startvalue is required.";
        public const string OKRTragetValueRequired = "Okr targetvalue is required.";
        public const string OKRTragetValueNumericRequired = "Okr targetvalue should be number.";
        public const string OKRStartValueNumericRequired = "Okr startvalue should be number.";
        public const string DefaultUserListSorting = "date";

        #region  EngagementType
        public const int Engagement_AllOkrDashboard = 1;
        public const int Engagement_TeamDashboard = 2;
        public const int Engagement_PeopleSearch = 3;
        public const int Engagement_Alignment = 4;
        public const int Engagement_AskPersonalFeedback = 5;
        public const int Engagement_GivePersonalFeedback = 6;
        public const int Engagement_PersonalRequestOneandOne = 7;
        public const int Engagement_RequestingFeedback = 8;
        public const int Engagement_GivingFeedback = 9;
        public const int Engagement_RequestOneandOne = 10;
        public const int Engagement_ViewAlignmentMapAll = 11;
        public const int Engagement_ViewAlignmentMapTeam = 12;
        public const int Engagement_ViewAlignmentMapPeople = 13;
        public const int Engagement_ViewAlignmentMapOther = 14;
        public const int Engagement_UpdateOkrProgress = 15;
        public const int Engagement_Conversation = 16;
        public const int Engagement_Task = 17;
        public const int Engagement_Notes = 18;
        public const int Engagement_CheckIn = 19;
        public const int Engagement_ConfidenceUpdate = 20;
        public const int Engagement_RecognitionUpdate = 21;
        public const int Engagement_LikeConversation = 22;
        public const int Engagement_ShareRecognition = 23;
        public const int Engagement_LikeRecognition = 24;
        public const int Engagement_CommentRecognition = 25;
        public const int Engagement_SubmitOKR = 26;
        public const int Engagement_AddProgressNote = 27;
        public const int Engagement_ReplyFeedback = 28;
        public const int Engagement_MeetingRequest = 29;
        public const int Engagement_AddMeetingNotes = 30;
        public const int Engagement_CompletetedTask = 31;
        #endregion

    }
}
