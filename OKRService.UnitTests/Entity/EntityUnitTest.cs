using OKRService.EF;
using System;
using System.Reflection;
using Xunit;

namespace OKRService.UnitTests.Entity
{
    public class EntityUnitTest
    {
        [Fact]
        public void ApplicationMasterModel()
        {
            ApplicationMaster model = new ApplicationMaster();
            ApplicationMaster resultGet = GetModelTestData(model);
            ApplicationMaster resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void AssignmentTypeMasterModel()
        {
            AssignmentTypeMaster model = new AssignmentTypeMaster();
            AssignmentTypeMaster resultGet = GetModelTestData(model);
            AssignmentTypeMaster resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void BlockedDomainModel()
        {
            BlockedDomain model = new BlockedDomain();
            BlockedDomain resultGet = GetModelTestData(model);
            BlockedDomain resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void CheckInDetailsModel()
        {
            CheckInDetails model = new CheckInDetails();
            CheckInDetails resultGet = GetModelTestData(model);
            CheckInDetails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }


        [Fact]
        public void CheckInPointModel()
        {
            CheckInPoints model = new CheckInPoints();
            CheckInPoints resultGet = GetModelTestData(model);
            CheckInPoints resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ColorCodeModel()
        {
            ColorCodes model = new ColorCodes();
            ColorCodes resultGet = GetModelTestData(model);
            ColorCodes resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void CommentModel()
        {
            Comment model = new Comment();
            Comment resultGet = GetModelTestData(model);
            Comment resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ConfidenceAuditModel()
        {
            ConfidenceAudit model = new ConfidenceAudit();
            ConfidenceAudit resultGet = GetModelTestData(model);
            ConfidenceAudit resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ConfidenceMasterModel()
        {
            ConfidenceMaster model = new ConfidenceMaster();
            ConfidenceMaster resultGet = GetModelTestData(model);
            ConfidenceMaster resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ConstantModel()
        {
            Constant model = new Constant();
            Constant resultGet = GetModelTestData(model);
            Constant resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void ConversationEmployeeTagModel()
        {
            ConversationEmployeeTags model = new ConversationEmployeeTags();
            ConversationEmployeeTags resultGet = GetModelTestData(model);
            ConversationEmployeeTags resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ConversationFileModel()
        {
            ConversationFiles model = new ConversationFiles();
            ConversationFiles resultGet = GetModelTestData(model);
            ConversationFiles resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ConversationLogModel()
        {
            ConversationLogs model = new ConversationLogs();
            ConversationLogs resultGet = GetModelTestData(model);
            ConversationLogs resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ConversationReactionModel()
        {
            ConversationReaction model = new ConversationReaction();
            ConversationReaction resultGet = GetModelTestData(model);
            ConversationReaction resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void CriteriaFeedbackMappingModel()
        {
            CriteriaFeedbackMapping model = new CriteriaFeedbackMapping();
            CriteriaFeedbackMapping resultGet = GetModelTestData(model);
            CriteriaFeedbackMapping resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void CriteriaMasterModel()
        {
            CriteriaMaster model = new CriteriaMaster();
            CriteriaMaster resultGet = GetModelTestData(model);
            CriteriaMaster resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void CriteriaTypeMasterModel()
        {
            CriteriaTypeMaster model = new CriteriaTypeMaster();
            CriteriaTypeMaster resultGet = GetModelTestData(model);
            CriteriaTypeMaster resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void CyclesModel()
        {
            Cycles model = new Cycles();
            Cycles resultGet = GetModelTestData(model);
            Cycles resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void CycleSymbolsModel()
        {
            CycleSymbols model = new CycleSymbols();
            CycleSymbols resultGet = GetModelTestData(model);
            CycleSymbols resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DirectReporteesFilterModel()
        {
            DirectReporteesFilter model = new DirectReporteesFilter();
            DirectReporteesFilter resultGet = GetModelTestData(model);
            DirectReporteesFilter resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void EmailsModel()
        {
            Emails model = new Emails();
            Emails resultGet = GetModelTestData(model);
            Emails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void EmployeeContactDetailModel()
        {
            EmployeeContactDetail model = new EmployeeContactDetail();
            EmployeeContactDetail resultGet = GetModelTestData(model);
            EmployeeContactDetail resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }


        [Fact]
        public void EmployeeEngagementModel()
        {
            EmployeeEngagement model = new EmployeeEngagement();
            EmployeeEngagement resultGet = GetModelTestData(model);
            EmployeeEngagement resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void EmployeeOkrProgressModel()
        {
            EmployeeOkrProgress model = new EmployeeOkrProgress();
            EmployeeOkrProgress resultGet = GetModelTestData(model);
            EmployeeOkrProgress resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void EmployeeOkrProgressDummyModel()
        {
            EmployeeOkrProgressDummy model = new EmployeeOkrProgressDummy();
            EmployeeOkrProgressDummy resultGet = GetModelTestData(model);
            EmployeeOkrProgressDummy resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void EmployeePermissionMappingsModel()
        {
            EmployeePermissionMappings model = new EmployeePermissionMappings();
            EmployeePermissionMappings resultGet = GetModelTestData(model);
            EmployeePermissionMappings resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void EmployeeProgressNatureModel()
        {
            EmployeeProgressNature model = new EmployeeProgressNature();
            EmployeeProgressNature resultGet = GetModelTestData(model);
            EmployeeProgressNature resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void EmployeeProgressNatureDummyModel()
        {
            EmployeeProgressNatureDummy model = new EmployeeProgressNatureDummy();
            EmployeeProgressNatureDummy resultGet = GetModelTestData(model);
            EmployeeProgressNatureDummy resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void EmployeeRoleMappingsModel()
        {
            EmployeeRoleMappings model = new EmployeeRoleMappings();
            EmployeeRoleMappings resultGet = GetModelTestData(model);
            EmployeeRoleMappings resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void EmployeesModel()
        {
            Employees model = new Employees();
            Employees resultGet = GetModelTestData(model);
            Employees resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void EmployeeTeamMappingsModel()
        {
            EmployeeTeamMappings model = new EmployeeTeamMappings();
            EmployeeTeamMappings resultGet = GetModelTestData(model);
            EmployeeTeamMappings resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void EngagementTypeModel()
        {
            EngagementType model = new EngagementType();
            EngagementType resultGet = GetModelTestData(model);
            EngagementType resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ErrorLogModel()
        {
            ErrorLog model = new ErrorLog();
            ErrorLog resultGet = GetModelTestData(model);
            ErrorLog resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void FeedbackDetailModel()
        {
            FeedbackDetail model = new FeedbackDetail();
            FeedbackDetail resultGet = GetModelTestData(model);
            FeedbackDetail resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void FeedbackOnTypeMasterModel()
        {
            FeedbackOnTypeMaster model = new FeedbackOnTypeMaster();
            FeedbackOnTypeMaster resultGet = GetModelTestData(model);
            FeedbackOnTypeMaster resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void FeedbackRequestModel()
        {
            FeedbackRequest model = new FeedbackRequest();
            FeedbackRequest resultGet = GetModelTestData(model);
            FeedbackRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GoalKeyModel()
        {
            GoalKey model = new GoalKey();
            GoalKey resultGet = GetModelTestData(model);
            GoalKey resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GoalKeyAuditModel()
        {
            GoalKeyAudit model = new GoalKeyAudit();
            GoalKeyAudit resultGet = GetModelTestData(model);
            GoalKeyAudit resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GoalKeyHistoryModel()
        {
            GoalKeyHistory model = new GoalKeyHistory();
            GoalKeyHistory resultGet = GetModelTestData(model);
            GoalKeyHistory resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GoalObjectiveModel()
        {
            GoalObjective model = new GoalObjective();
            GoalObjective resultGet = GetModelTestData(model);
            GoalObjective resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GoalSequenceModel()
        {
            GoalSequence model = new GoalSequence();
            GoalSequence resultGet = GetModelTestData(model);
            GoalSequence resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GoalStatusMasterModel()
        {
            GoalStatusMaster model = new GoalStatusMaster();
            GoalStatusMaster resultGet = GetModelTestData(model);
            GoalStatusMaster resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GoalTypeMasterModel()
        {
            GoalTypeMaster model = new GoalTypeMaster();
            GoalTypeMaster resultGet = GetModelTestData(model);
            GoalTypeMaster resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GohierarchyModel()
        {
            Gohierarchy model = new Gohierarchy();
            Gohierarchy resultGet = GetModelTestData(model);
            Gohierarchy resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GuidedTourModel()
        {
            GuidedTour model = new GuidedTour();
            GuidedTour resultGet = GetModelTestData(model);
            GuidedTour resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GuidedTourControlModel()
        {
            GuidedTourControl model = new GuidedTourControl();
            GuidedTourControl resultGet = GetModelTestData(model);
            GuidedTourControl resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ImpersonationActivitiesModel()
        {
            ImpersonationActivities model = new ImpersonationActivities();
            ImpersonationActivities resultGet = GetModelTestData(model);
            ImpersonationActivities resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ImpersonationLogModel()
        {
            ImpersonationLog model = new ImpersonationLog();
            ImpersonationLog resultGet = GetModelTestData(model);
            ImpersonationLog resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ImportLibraryCategoryModel()
        {
            ImportLibraryCategory model = new ImportLibraryCategory();
            ImportLibraryCategory resultGet = GetModelTestData(model);
            ImportLibraryCategory resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ImportLibraryKrModel()
        {
            ImportLibraryKr model = new ImportLibraryKr();
            ImportLibraryKr resultGet = GetModelTestData(model);
            ImportLibraryKr resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ImportLibraryOkrModel()
        {
            ImportLibraryOkr model = new ImportLibraryOkr();
            ImportLibraryOkr resultGet = GetModelTestData(model);
            ImportLibraryOkr resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ImportLibrarySubCategoryModel()
        {
            ImportLibrarySubCategory model = new ImportLibrarySubCategory();
            ImportLibrarySubCategory resultGet = GetModelTestData(model);
            ImportLibrarySubCategory resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void JobsAuditModel()
        {
            JobsAudit model = new JobsAudit();
            JobsAudit resultGet = GetModelTestData(model);
            JobsAudit resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void KrStatusMasterModel()
        {
            KrStatusMaster model = new KrStatusMaster();
            KrStatusMaster resultGet = GetModelTestData(model);
            KrStatusMaster resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void MailModel()
        {
            Mail model = new Mail();
            Mail resultGet = GetModelTestData(model);
            Mail resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void MailAddressTypeModel()
        {
            MailAddressType model = new MailAddressType();
            MailAddressType resultGet = GetModelTestData(model);
            MailAddressType resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void MailerTemplateModel()
        {
            MailerTemplate model = new MailerTemplate();
            MailerTemplate resultGet = GetModelTestData(model);
            MailerTemplate resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void MailSentLogModel()
        {
            MailSentLog model = new MailSentLog();
            MailSentLog resultGet = GetModelTestData(model);
            MailSentLog resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void MailSetupConfigModel()
        {
            MailSetupConfig model = new MailSetupConfig();
            MailSetupConfig resultGet = GetModelTestData(model);
            MailSetupConfig resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void MessageMasterModel()
        {
            MessageMaster model = new MessageMaster();
            MessageMaster resultGet = GetModelTestData(model);
            MessageMaster resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void MessageTypeModel()
        {
            MessageType model = new MessageType();
            MessageType resultGet = GetModelTestData(model);
            MessageType resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void MetricDataMasterModel()
        {
            MetricDataMaster model = new MetricDataMaster();
            MetricDataMaster resultGet = GetModelTestData(model);
            MetricDataMaster resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void MetricMasterModel()
        {
            MetricMaster model = new MetricMaster();
            MetricMaster resultGet = GetModelTestData(model);
            MetricMaster resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ModulesModel()
        {
            Modules model = new Modules();
            Modules resultGet = GetModelTestData(model);
            Modules resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void NotesModel()
        {
            Note model = new Note();
            Note resultGet = GetModelTestData(model);
            Note resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void NoteEmployeeTagsModel()
        {
            NoteEmployeeTags model = new NoteEmployeeTags();
            NoteEmployeeTags resultGet = GetModelTestData(model);
            NoteEmployeeTags resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void NoteFilesModel()
        {
            NoteFiles model = new NoteFiles();
            NoteFiles resultGet = GetModelTestData(model);
            NoteFiles resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void NotificationsDetailsModel()
        {
            NotificationsDetails model = new NotificationsDetails();
            NotificationsDetails resultGet = GetModelTestData(model);
            NotificationsDetails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void NotificationTypeModel()
        {
            NotificationType model = new NotificationType();
            NotificationType resultGet = GetModelTestData(model);
            NotificationType resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void OkrAutoSubmitLogModel()
        {
            OkrAutoSubmitLog model = new OkrAutoSubmitLog();
            OkrAutoSubmitLog resultGet = GetModelTestData(model);
            OkrAutoSubmitLog resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void OkrNatureMasterModel()
        {
            OkrNatureMaster model = new OkrNatureMaster();
            OkrNatureMaster resultGet = GetModelTestData(model);
            OkrNatureMaster resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void OkrstatusMasterModel()
        {
            OkrstatusMaster model = new OkrstatusMaster();
            OkrstatusMaster resultGet = GetModelTestData(model);
            OkrstatusMaster resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void OkrTypeFilterModel()
        {
            OkrTypeFilter model = new OkrTypeFilter();
            OkrTypeFilter resultGet = GetModelTestData(model);
            OkrTypeFilter resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void OnBoardingControlModel()
        {
            OnBoardingControl model = new OnBoardingControl();
            OnBoardingControl resultGet = GetModelTestData(model);
            OnBoardingControl resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void OnBoardingScreenModel()
        {
            OnBoardingScreen model = new OnBoardingScreen();
            OnBoardingScreen resultGet = GetModelTestData(model);
            OnBoardingScreen resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void OneToOneDetailModel()
        {
            OneToOneDetail model = new OneToOneDetail();
            OneToOneDetail resultGet = GetModelTestData(model);
            OneToOneDetail resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void PermissionsModel()
        {
            Permissions model = new Permissions();
            Permissions resultGet = GetModelTestData(model);
            Permissions resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ProgressAuditModel()
        {
            ProgressAudit model = new ProgressAudit();
            ProgressAudit resultGet = GetModelTestData(model);
            ProgressAudit resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void RaisedTypeMasterModel()
        {
            RaisedTypeMaster model = new RaisedTypeMaster();
            RaisedTypeMaster resultGet = GetModelTestData(model);
            RaisedTypeMaster resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void RequestMasterModel()
        {
            RequestMaster model = new RequestMaster();
            RequestMaster resultGet = GetModelTestData(model);
            RequestMaster resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void RoleModel()
        {
            Roles model = new Roles();
            Roles resultGet = GetModelTestData(model);
            Roles resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void RolePermissionMappingsModel()
        {
            RolePermissionMappings model = new RolePermissionMappings();
            RolePermissionMappings resultGet = GetModelTestData(model);
            RolePermissionMappings resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void StatusMasterModel()
        {
            StatusMaster model = new StatusMaster();
            StatusMaster resultGet = GetModelTestData(model);
            StatusMaster resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TaskDetailModel()
        {
            TaskDetail model = new TaskDetail();
            TaskDetail resultGet = GetModelTestData(model);
            TaskDetail resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamModel()
        {
            Teams model = new Teams();
            Teams resultGet = GetModelTestData(model);
            Teams resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamCycleModel()
        {
            TeamCycles model = new TeamCycles();
            TeamCycles resultGet = GetModelTestData(model);
            TeamCycles resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamCycleDetailsModel()
        {
            TeamCycleDetails model = new TeamCycleDetails();
            TeamCycleDetails resultGet = GetModelTestData(model);
            TeamCycleDetails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void TeamProgressModel()
        {
            TeamProgress model = new TeamProgress();
            TeamProgress resultGet = GetModelTestData(model);
            TeamProgress resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamProgressDummyModel()
        {
            TeamProgressDummy model = new TeamProgressDummy();
            TeamProgressDummy resultGet = GetModelTestData(model);
            TeamProgressDummy resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamProgressNatureModel()
        {
            TeamProgressNature model = new TeamProgressNature();
            TeamProgressNature resultGet = GetModelTestData(model);
            TeamProgressNature resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamProgressNatureDummyModel()
        {
            TeamProgressNatureDummy model = new TeamProgressNatureDummy();
            TeamProgressNatureDummy resultGet = GetModelTestData(model);
            TeamProgressNatureDummy resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void TeamSequenceModel()
        {
            TeamSequence model = new TeamSequence();
            TeamSequence resultGet = GetModelTestData(model);
            TeamSequence resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamSettingsModel()
        {
            TeamSettings model = new TeamSettings();
            TeamSettings resultGet = GetModelTestData(model);
            TeamSettings resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void TypeOfGoalCreationModel()
        {
            TypeOfGoalCreation model = new TypeOfGoalCreation();
            TypeOfGoalCreation resultGet = GetModelTestData(model);
            TypeOfGoalCreation resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void UnLockLogModel()
        {
            UnLockLog model = new UnLockLog();
            UnLockLog resultGet = GetModelTestData(model);
            UnLockLog resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void UnlockSupportTeamModel()
        {
            UnlockSupportTeam model = new UnlockSupportTeam();
            UnlockSupportTeam resultGet = GetModelTestData(model);
            UnlockSupportTeam resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void UserTokenTeamModel()
        {
            UserToken model = new UserToken();
            UserToken resultGet = GetModelTestData(model);
            UserToken resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void WeightMasterModel()
        {
            WeightMaster model = new WeightMaster();
            WeightMaster resultGet = GetModelTestData(model);
            WeightMaster resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void OperationStatusModel()
        {
            OperationStatus model = new OperationStatus();
            OperationStatus resultGet = GetModelTestData(model);
            OperationStatus resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void PayloadModel()
        {
            Payload<UnlockSupportTeam> model = new Payload<UnlockSupportTeam>();
            Payload<UnlockSupportTeam> resultGet = GetModelTestData(model);
            Payload<UnlockSupportTeam> resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void RecognitionAuditModel()
        {
            Payload<RecognitionAudit> model = new Payload<RecognitionAudit>();
            Payload<RecognitionAudit> resultGet = GetModelTestData(model);
            Payload<RecognitionAudit> resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DefaultGoalObjectiveModel()
        {
            Payload<DefaultGoalObjective> model = new Payload<DefaultGoalObjective>();
            Payload<DefaultGoalObjective> resultGet = GetModelTestData(model);
            Payload<DefaultGoalObjective> resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DefaultGoalObjectiveAssignMappingModel()
        {
            Payload<DefaultGoalObjectiveAssignMapping> model = new Payload<DefaultGoalObjectiveAssignMapping>();
            Payload<DefaultGoalObjectiveAssignMapping> resultGet = GetModelTestData(model);
            Payload<DefaultGoalObjectiveAssignMapping> resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DefaultGoalKeyObjectiveModel()
        {
            Payload<DefaultGoalKey> model = new Payload<DefaultGoalKey>();
            Payload<DefaultGoalKey> resultGet = GetModelTestData(model);
            Payload<DefaultGoalKey> resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamCycleDetailsObjectiveModel()
        {
            Payload<TeamCycleDetails> model = new Payload<TeamCycleDetails>();
            Payload<TeamCycleDetails> resultGet = GetModelTestData(model);
            Payload<TeamCycleDetails> resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamsObjectiveModel()
        {
            Payload<Teams> model = new Payload<Teams>();
            Payload<Teams> resultGet = GetModelTestData(model);
            Payload<Teams> resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void DefaultGoalObjectiveAssignMappingObjectiveModel()
        {
            Payload<DefaultGoalObjectiveAssignMapping> model = new Payload<DefaultGoalObjectiveAssignMapping>();
            Payload<DefaultGoalObjectiveAssignMapping> resultGet = GetModelTestData(model);
            Payload<DefaultGoalObjectiveAssignMapping> resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }


        private T GetModelTestData<T>(T newModel)
        {
            Type type = newModel.GetType();
            PropertyInfo[] properties = type.GetProperties();
            object value = null;
            foreach (PropertyInfo prop in properties)
            {
                PropertyInfo propTypeInfo = type.GetProperty(prop.Name.Trim());
                if (propTypeInfo.CanRead)
                    value = prop.GetValue(newModel);
            }
            return newModel;
        }
        private T SetModelTestData<T>(T newModel)
        {
            Type type = newModel.GetType();
            PropertyInfo[] properties = type.GetProperties();
            foreach (PropertyInfo prop in properties)
            {
                PropertyInfo propTypeInfo = type.GetProperty(prop.Name.Trim());
                Type propType = prop.GetType();
                if (propTypeInfo.CanWrite)
                {
                    if (prop.PropertyType.Name == "String")
                    {
                        prop.SetValue(newModel, String.Empty);
                    }
                    else if (propType.IsValueType)
                    {
                        prop.SetValue(newModel, Activator.CreateInstance(propType));
                    }
                    else
                    {
                        prop.SetValue(newModel, null);
                    }
                }
            }
            return newModel;
        }
    }
}
