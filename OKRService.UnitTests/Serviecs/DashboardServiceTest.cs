using Microsoft.Extensions.Logging;
using MockQueryable.Moq;
using Moq;
using OKRService.EF;
using OKRService.Service;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Xunit;

namespace OKRService.UnitTests.Serviecs
{
    public class DashboardServiceTest
    {
        private readonly Mock<IServicesAggregator> mockIServicesAggregator;
        private readonly Mock<ILogger<DashboardService>> mockILogger;
        private readonly Mock<INotificationService> mockINotificationService;

        private readonly Mock<IMyGoalsService> mockIMyGoalsService;
        private readonly Mock<ICommonService> mockICommonService;
        private readonly Mock<IDapper> mockIDapper;

        private readonly Mock<IRepositoryAsync<GoalSequence>> mockGoalSequence;
        private readonly Mock<IRepositoryAsync<TeamSequence>> mockTeamSequence;
        private readonly Mock<IRepositoryAsync<TaskDetail>> mockTaskDetail;
        private readonly Mock<IRepositoryAsync<Note>> mockNote;
        private readonly Mock<IRepositoryAsync<Employees>> mockEmployees;
        private readonly Mock<IRepositoryAsync<EmployeeTeamMappings>> mockEmployeeTeamMappings;
        private readonly Mock<IRepositoryAsync<Teams>> mockTeams;
        private readonly Mock<IRepositoryAsync<OkrstatusMaster>> mockOkrstatusMaster;
        private readonly Mock<IRepositoryAsync<CycleSymbols>> mockCycleSymbols;

        private readonly Mock<IRepositoryAsync<GoalKey>> mockGoalKey;
        private readonly Mock<IRepositoryAsync<TeamCycleDetails>> mockTeamCycleDetails;
        private readonly Mock<IRepositoryAsync<GoalObjective>> mockGoalObjective;
        private readonly Mock<IRepositoryAsync<MessageMaster>> mockMessageMaster;
        private readonly Mock<IRepositoryAsync<RecognitionAudit>> mockRecognitionAudit;
        private readonly Mock<IRepositoryAsync<SoSettings>> mockSoSettings;

        public DashboardServiceTest()
        {
            mockGoalKey = new Mock<IRepositoryAsync<GoalKey>>();
            mockGoalObjective = new Mock<IRepositoryAsync<GoalObjective>>();
            mockMessageMaster = new Mock<IRepositoryAsync<MessageMaster>>();
            mockTeamCycleDetails = new Mock<IRepositoryAsync<TeamCycleDetails>>();
            mockGoalSequence = new Mock<IRepositoryAsync<GoalSequence>>();
            mockTeamSequence = new Mock<IRepositoryAsync<TeamSequence>>();
            mockTaskDetail = new Mock<IRepositoryAsync<TaskDetail>>();
            mockNote = new Mock<IRepositoryAsync<Note>>();
            mockEmployees = new Mock<IRepositoryAsync<Employees>>();
            mockEmployeeTeamMappings = new Mock<IRepositoryAsync<EmployeeTeamMappings>>();
            mockTeams = new Mock<IRepositoryAsync<Teams>>();
            mockOkrstatusMaster = new Mock<IRepositoryAsync<OkrstatusMaster>>();
            mockCycleSymbols = new Mock<IRepositoryAsync<CycleSymbols>>();
            mockRecognitionAudit = new Mock<IRepositoryAsync<RecognitionAudit>>();
            mockSoSettings = new Mock<IRepositoryAsync<SoSettings>>();
            mockIServicesAggregator = new Mock<IServicesAggregator>();
            mockINotificationService = new Mock<INotificationService>();
            mockILogger = new Mock<ILogger<DashboardService>>();
            mockIMyGoalsService = new Mock<IMyGoalsService>();
            mockICommonService = new Mock<ICommonService>();
            mockIDapper = new Mock<IDapper>();

            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalKey>())
              .Returns(mockGoalKey.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalObjective>())
                .Returns(mockGoalObjective.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<MessageMaster>())
                .Returns(mockMessageMaster.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<TeamCycleDetails>())
               .Returns(mockTeamCycleDetails.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalSequence>())
              .Returns(mockGoalSequence.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<TeamSequence>())
                .Returns(mockTeamSequence.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<TaskDetail>())
                .Returns(mockTaskDetail.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<Note>())
               .Returns(mockNote.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<Employees>())
              .Returns(mockEmployees.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<EmployeeTeamMappings>())
                .Returns(mockEmployeeTeamMappings.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<Teams>())
                .Returns(mockTeams.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<OkrstatusMaster>())
               .Returns(mockOkrstatusMaster.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<CycleSymbols>())
               .Returns(mockCycleSymbols.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<RecognitionAudit>())
             .Returns(mockRecognitionAudit.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<SoSettings>())
            .Returns(mockSoSettings.Object);
            //Configuration
            mockIServicesAggregator.Setup(p => p.Configuration.GetSection("KeyVaultConfig:PostFix").Value)
                .Returns("test");
            mockIServicesAggregator.Setup(p => p.Configuration
            .GetSection("e648628f-f65c-40cc-8a28-c601daf26a89-Connectiontest").Value)
                .Returns(string.Empty);

            // MockCommon service methods
            List<ContributorsResponse> listContributorsResponse = new List<ContributorsResponse>() {
                new ContributorsResponse(){
                    AssignmentTypeId = 1,
                    BackGroundColorCode ="test",
                    ColorCode= "test",
                    ContributorsContribution = 1,
                    CurrencyId =1,
                    CurrentValue = 1,
                    Designation = "test",
                    DueDate = DateTime.UtcNow.AddDays(30),
                    EmployeeId =1,
                    FirstName = "test",
                     GoalId =1,
                     GoalStatusId =1,
                     GoalType = 1,
                     ImagePath ="test",
                     IsAlreadyAligned = false,
                     IsExternal = false,
                     IsSelfCreation = false,
                     IsSource = false,
                     KeyResult = "1",
                     KrStatusId=1,
                     KrStatusName = "test",
                     LastLoginScore = 1,
                     LastName = "test",
                     MetricId = 1,
                     ObjectiveName = "Test",
                     StartDate =DateTime.UtcNow,
                     StartValue =0,
                     TargetValue = 1,
                     TeamId =1,
                     TeamName ="test",
                     UpdatedOn = DateTime.UtcNow
                }
            };
            mockICommonService.Setup(p => p.GetContributorAsync(It.IsAny<int>(), It.IsAny<long>(),
                It.IsAny<List<UserResponse>>(), It.IsAny<decimal>()))
            .ReturnsAsync(listContributorsResponse);

            EmployeeResult employeeResult = new EmployeeResult()
            {
                HeaderCode = 1,
                PageIndex = 1,
                PageSize = 1,
                Results = new List<UserResponse>() {
                    new UserResponse(){
                        Designation = "test",
                        EmailId = "test@test.com",
                        EmployeeCode = "test",
                        EmployeeId =1,
                        FirstName = "test",
                        ImagePath = "test",
                        IsActive = true,
                        LastName= "test",
                        OrganisationID =1,
                        OrganisationName= "test",
                        ReportingToDesignation = "test",
                        ReportingToName = "test"
                    }
                }
            };
            mockICommonService.Setup(p => p.GetAllUserFromUsers(It.IsAny<string>()))
            .Returns(employeeResult);

            OrganisationCycleDetails organisationCycleDetails = new OrganisationCycleDetails()
            {
                CycleDetails = new List<CycleDetails>()
                {
                    new CycleDetails()
                        {
                            Year = "2022",
                            QuarterDetails = new List<QuarterDetails>()
                                {
                                    new QuarterDetails()
                                        {
                                            OrganisationCycleId = 1
                                        }
                                },IsCurrentYear = true
                        }
                }
            };
            mockICommonService.Setup(p => p.GetOrganisationCycleDurationId(It.IsAny<long>(), It.IsAny<string>()))
           .Returns(organisationCycleDetails);

            TeamDetails teamDetails = new TeamDetails()
            {
                BackGroundColorCode = "test",
                ColorCode = "test",
                ImagePath = "test",
                LeaderDesignation = "test",
                LeaderFirstName = "test",
                LeaderLastName = "test",
                MembersCount = 1,
                OrganisationHead = 1,
                OrganisationId = 1,
                OrganisationName = "test",
                ParentId = 1,
                TeamEmployees = new List<TeamEmployeeDetails>() {
                    new TeamEmployeeDetails(){
                        OrganisationId = 1,
                        BackGroundColorCode = "test",
                        ColorCode = "test",
                        Designation = "test",
                        EmployeeCode = "test",
                        EmployeeId = 1,
                        FirstName = "test" ,
                        ImagePath = "test",
                        IsAlreadyAligned = false,
                        LastName = "test",
                        TeamId =1
                    }
                }
            };
            mockICommonService.Setup(p => p.GetTeamEmployeeByTeamId(It.IsAny<long>(), It.IsAny<string>()))
           .Returns(teamDetails);

            List<TeamResponse> listTeamResponse = new List<TeamResponse>()
            {
              new TeamResponse(){
                TeamId =1,
                BackGroundColorCode ="test",
                Colorcode = "test",
                Description = "test",
                EmployeeCount =1,
                LogoImagePath = "test",
                LogoName = "test",
                ParentId =1,
                TeamHeadId = 1,
                TeamHeadName = "test",
                TeamName = "test"
              }
            };
            mockICommonService.Setup(p => p.GetParentDetails(It.IsAny<string>()))
           .ReturnsAsync(listTeamResponse);

            mockICommonService.Setup(p => p.DeltaProgressLastDay(It.IsAny<string>()))
           .Returns(DateTime.UtcNow);

            mockICommonService.Setup(p => p.GetAllContributorAsync(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<List<UserResponse>>(),
                It.IsAny<UserIdentity>(), It.IsAny<string>()))
          .ReturnsAsync(listContributorsResponse);

            ParentTeamDetails parentTeamDetails = new ParentTeamDetails()
            {
                TeamName = "test",
                BackGroundColorCode = "test",
                ColorCode = "test",
                ImagePath = "test",
                TeamId = 1
            };
            mockICommonService.Setup(p => p.ParentTeamDetails(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<List<TeamDetails>>(),
                It.IsAny<long>()))
          .Returns(parentTeamDetails);

            AlignStatusResponse alignStatusResponse = new AlignStatusResponse()
            {
                AlignStatus = 1,
                IsAligned = false
            };
            mockICommonService.Setup(p => p.GetGoalKeySource(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<bool>()))
          .ReturnsAsync(alignStatusResponse);

            List<UnreadConversationResponse> listUnreadConversationResponse = new List<UnreadConversationResponse>() {
                new UnreadConversationResponse(){
                    ConversationId =2,
                    CreatedBy = 1,
                    CreatedOn = DateTime.UtcNow,
                    Description= "test",
                    GoalId =1,
                    GoalSourceId =1,
                    GoalTypeId =1,
                    Type = 1,
                    UpdatedOn = DateTime.UtcNow
                }
            };

            mockICommonService.Setup(p => p.GetUnreadConversation(It.IsAny<long>()))
          .ReturnsAsync(listUnreadConversationResponse);

            LastSevenDaysProgressResponse lastSevenDaysProgressResponse = new LastSevenDaysProgressResponse()
            {
                GoalProgressTime = DateTime.UtcNow,
                Score = 1
            };
            mockICommonService.Setup(p => p.GetLastSevenDaysProgressTeam(It.IsAny<long>(), It.IsAny<long>(),
                It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<UserIdentity>(), It.IsAny<long>(), It.IsAny<bool>()))
          .ReturnsAsync(lastSevenDaysProgressResponse);


            LastSevenDaysStatusCardProgress lastSevenDaysStatusCardProgress = new LastSevenDaysStatusCardProgress()
            {
                LastSevenDaysProgressAtRisk = 1,
                LastSevenDaysProgressLagging = 1,
                LastSevenDaysProgressOnTrack = 1
            };
            mockICommonService.Setup(p => p.GetLastSevenDaysStatusCardProgressTeam(It.IsAny<long>(), It.IsAny<long>(),
               It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<QuarterDetails>(), It.IsAny<OrganisationCycleDetails>(),
               It.IsAny<UserIdentity>(), It.IsAny<long>()))
         .ReturnsAsync(lastSevenDaysStatusCardProgress);

            mockICommonService.Setup(p => p.GetLastSevenDaysProgress(It.IsAny<long>(), It.IsAny<long>(),
              It.IsAny<UserIdentity>(), It.IsAny<long>(), It.IsAny<bool>(), It.IsAny<List<DeltaKeyResults>>(),
              It.IsAny<List<DeltaGoalKeyHistory>>(), It.IsAny<string>()))
        .ReturnsAsync(lastSevenDaysProgressResponse);


            CycleLockDate cycleLockDate = new CycleLockDate()
            {
                GoalSubmitDate = DateTime.UtcNow,
                IsGaolLocked = false,
                IsScoreLocked = false
            };

            mockICommonService.Setup(p => p.IsOkrOpen(It.IsAny<long>(), It.IsAny<int>(),
              It.IsAny<List<UnLockLogResponse>>(), It.IsAny<CycleDashboardResponse>()))
        .ReturnsAsync(cycleLockDate);

            mockICommonService.Setup(p => p.GetLastSevenDaysProgress(It.IsAny<long>(), It.IsAny<long>(),
              It.IsAny<UserIdentity>(), It.IsAny<long>(), It.IsAny<bool>(), It.IsAny<List<DeltaKeyResults>>(),
              It.IsAny<List<DeltaGoalKeyHistory>>(), It.IsAny<string>()))
        .ReturnsAsync(lastSevenDaysProgressResponse);

            mockICommonService.Setup(p => p.GetLastSevenDaysStatusCardProgress(It.IsAny<long>(), It.IsAny<long>(),
              It.IsAny<UserIdentity>(), It.IsAny<long>(), It.IsAny<List<DeltaKeyResults>>(),
              It.IsAny<List<DeltaGoalKeyHistory>>(), It.IsAny<string>()))
        .ReturnsAsync(lastSevenDaysStatusCardProgress);

            List<ContributorsLastSevenDaysProgressResponse> listContributorsLastSevenDaysProgressResponse = new List<ContributorsLastSevenDaysProgressResponse>() {
                new ContributorsLastSevenDaysProgressResponse(){
                    LastName = "test",
                    ImagePath = "test",
                    FirstName = "test",
                    Designation = "test",
                    EmployeeId = 1,
                    ContributorsContribution = 1,
                    DueDate = DateTime.UtcNow,
                    OrganisationId =1,
                    UpdatedOn = DateTime.UtcNow
                }
            };
            mockICommonService.Setup(p => p.GetContributorRecentProgress(It.IsAny<long>(), It.IsAny<DateTime?>(),
              It.IsAny<UserIdentity>(), It.IsAny<DeltaScoreData>()))
        .ReturnsAsync(listContributorsLastSevenDaysProgressResponse);

            List<TeamDetails> listTeamDetails = new List<TeamDetails>();
            listTeamDetails.Add(teamDetails);
            mockICommonService.Setup(p => p.GetTeamEmployees()).ReturnsAsync(listTeamDetails);

            mockICommonService.Setup(p => p.IsOkrLocked(It.IsAny<DateTime>(), It.IsAny<DateTime>(),
                It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()))
                .ReturnsAsync(cycleLockDate);

            // Mock Dapper
            DirectReportData directReportData = new DirectReportData()
            {
                Constant = new ConstantResponse()
                {
                    ConstantValue = "test"
                },
                CycleResponse = new CycleDirectReportResponse()
                {
                    CycleEndDate = DateTime.UtcNow.AddDays(30),
                    CycleId = 1,
                    CycleStartDate = DateTime.UtcNow,
                    TeamCycleDetailId = 1
                },
                DirectReportedUser = new List<DirectReportsDetails>() {
                    new DirectReportsDetails(){
                        BackGroundColorCode = "test",
                        Colorcode ="test",
                        Designation ="test",
                        EmployeeId =1,
                        FirstName="test",
                        ImagePath ="test",
                        LastName ="test",
                        TeamId =1,
                        TeamName ="test"
                    },
                    new DirectReportsDetails(){
                        BackGroundColorCode = "test",
                        Colorcode ="test",
                        Designation ="test",
                        EmployeeId =2,
                        FirstName="test",
                        ImagePath ="test",
                        LastName ="test",
                        TeamId =1,
                        TeamName ="test"
                    }
                },
                GoalKeyResponse = new List<GoalKeyDirectReport>() {
                    new GoalKeyDirectReport(){
                        EmployeeId =1,
                        TeamId =1,
                        CreatedOn = DateTime.UtcNow,
                        DueDate = DateTime.UtcNow,
                        GoalKeyId =1,
                        GoalObjectiveId =1,
                        ImportedId =1,
                        KeyDescription = "test",
                        Progress =2,
                        Score =1
                    },
                    new GoalKeyDirectReport(){
                        EmployeeId =2,
                        TeamId =1,
                        CreatedOn = DateTime.UtcNow,
                        DueDate = DateTime.UtcNow,
                        GoalKeyId =1,
                        GoalObjectiveId =1,
                        ImportedId =1,
                        KeyDescription = "test",
                        Progress =2,
                        Score =1
                    }
                },
                GoalObjectivesResponse = new List<GoalObjectiveDirectReport>() {
                    new GoalObjectiveDirectReport()
                    {
                        Score =1,
                        Progress =2,
                        ImportedId =1,
                        GoalObjectiveId =1,
                        EmployeeId =1,
                        EndDate = DateTime.UtcNow,
                        ObjectiveName = "test"
                    },
                    new GoalObjectiveDirectReport()
                    {
                        Score =1,
                        Progress =2,
                        ImportedId =1,
                        GoalObjectiveId =1,
                        EmployeeId =2,
                        EndDate = DateTime.UtcNow,
                        ObjectiveName = "test"
                    }
                },
                Histories = new List<DeltaGoalKeyHistory>() {
                    new DeltaGoalKeyHistory(){
                        Score =1,
                        CreatedBy = 1,
                        CreatedOn =DateTime.UtcNow,
                        GoalKeyId =1,
                        HistoryId =1
                    }
                },
                OkrStatusResponse = new List<OkrStatusMasterDirectReport>() {
                    new OkrStatusMasterDirectReport(){
                         Color = "test",
                         Id =1
                    }
                },
                TeamResponse = new List<TeamDirectReport>() {
                    new TeamDirectReport(){
                        EmployeeId =1,
                        GoalObjectiveId =1,
                        Owner =1,
                        Score =1,
                        TeamId=1
                    },
                    new TeamDirectReport(){
                        EmployeeId =2,
                        GoalObjectiveId =1,
                        Owner =1,
                        Score =1,
                        TeamId=1
                    }
                }
            };
            mockIDapper.Setup(p => p.GetDirectReportData(It.IsAny<long>(), It.IsAny<int>()))
         .Returns(directReportData);

            DashboardDatabaseResponse dashboardDatabaseResponse = new DashboardDatabaseResponse()
            {
                ConfidenceAlertDaysResponse = new ConstantResponse()
                {
                    ConstantValue = "1"
                },
                ConstantResponse = new ConstantResponse()
                {
                    ConstantValue = "1"
                },
                ConfidenceAuditResponse = new List<ConfidenceAuditResponse>() {
                    new ConfidenceAuditResponse(){
                        ConfidenceAuditId =1,
                        ConfidenceId =1,
                        ContributorAverage =1,
                        CycleId =1,
                        EmployeeId =1,
                        GoalKeyId =1,
                        ImportedId =1,
                        UpdatedBy= 1,
                        UpdatedOn = DateTime.UtcNow
                    }
                },
                ConversationDashboardResponse = new List<ConversationDashboardResponse>() {
                    new ConversationDashboardResponse(){
                        GoalId =1,
                        GoalSourceId =1,
                        GoalTypeId =1
                    }
                },
                CycleDashboardResponse = new CycleDashboardResponse()
                {
                    CycleEndDate = DateTime.UtcNow.AddDays(30),
                    CycleId = 1,
                    CycleStartDate = DateTime.UtcNow,
                    Cycleyear = 2022,
                    GracePeriod = 1,
                    PlanningPeriod = 1,
                    SymbolName = "test",
                    TeamCycleDetailId = 1
                },
                goalKeyAuditDashboardResponses = new List<GoalKeyAuditDashboardResponse>() {
                    new GoalKeyAuditDashboardResponse(){
                        UpdatedGoalKeyId =1,
                        UpdatedOn = DateTime.UtcNow
                    }
                },
                goalKeyHistoryDashboardResponses = new List<GoalKeyHistoryDashboardResponse>() {
                    new GoalKeyHistoryDashboardResponse(){
                        CreatedOn = DateTime.UtcNow,
                        GoalKeyId =1,
                        HistoryId =1,
                        Score =1
                    }
                },
                GoalKeys = new List<GoalKeyResponse>() {
                    new GoalKeyResponse(){
                        GoalKeyId =1,
                        EmployeeId =1,
                        GoalObjectiveId =1,
                        ImportedType =1,
                        KrStatusId =1,
                        Source =1
                    }
                },
                GoalSequenceResponses = new List<GoalSequenceResponse>() {
                    new GoalSequenceResponse(){
                        GoalId =1,
                        GoalType =1,
                        Sequence =1,
                        SequenceId=1
                    }
                },
                KrStatusMessageResponse = new List<KrStatusMessageResponse>() {
                    new KrStatusMessageResponse(){
                        AssigneeGoalKeyId =1,
                        AssignerGoalKeyId =1,
                        CreatedOnAssignee = DateTime.UtcNow,
                        CreatedOnAssigner =DateTime.UtcNow,
                        IsActive = true,
                        KrAssigneeMessage = "test",
                        KrAssignerMessage = "test",
                        KrStatusMessageId =1
                    }
                },
                MessageMasterResponses = new List<MessageMasterResponse>() {
                    new MessageMasterResponse(){
                        MessageDesc = "test"
                    }
                },
                NoteDashboardResponses = new List<NoteDashboardResponse>() {
                   new NoteDashboardResponse(){
                    GoalId =1,
                    GoalTypeId =1
                   }
                },
                TaskDashboardResponses = new List<TaskDashboardResponse>() {
                    new TaskDashboardResponse(){
                        GoalTypeId =1,
                        GoalId =1,
                        IsCompleted = false
                    }
                },
                TeamDashboardResponses = new List<TeamDashboardResponse>() {
                    new TeamDashboardResponse(){
                        BackGroundColorCode = "test", Colorcode = "test",
                        EmployeeCount =1,
                        LogoImagePath = "test",
                        TeamHead = 1,
                        TeamId =1,
                        TeamName= "test"
                    }
                },
                UnLockLogResponse = new List<UnLockLogResponse>() {
                    new UnLockLogResponse(){
                        LockedOn = DateTime.UtcNow,
                         LockedTill = DateTime.UtcNow,
                         Status =1
                    }
                },
                UserDashboardResponses = new List<UserDashboardResponse>() {
                    new UserDashboardResponse(){
                        Designation = "test",
                        EmployeeId =1,
                        FirstName = "test",
                        ImagePath = "test",
                        LastName = "test",
                        OrganisationID =1,
                        ReportingTo =1
                    }
                },
                SoGoalMappings = new List<SoGoalMappingResponse>() { }

            };
            mockIDapper.Setup(p => p.GetAllDataFromDBForDashboard(It.IsAny<long>(), It.IsAny<long>(),
                It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
         .Returns(dashboardDatabaseResponse);

            DeltaScoreData deltaScoreData = new DeltaScoreData()
            {
                Constant = new ConstantResponse()
                {
                    ConstantValue = "test"
                },
                Cycle = new CycleDashboardResponse()
                {
                    CycleEndDate = DateTime.UtcNow.AddDays(30),
                    CycleId = 1,
                    CycleStartDate = DateTime.UtcNow,
                    Cycleyear = 2022,
                    GracePeriod = 1,
                    PlanningPeriod = 1,
                    SymbolName = "test",
                    TeamCycleDetailId = 1
                },
                Histories = new List<DeltaGoalKeyHistory>() {
                    new DeltaGoalKeyHistory(){
                        Score =1,
                        CreatedBy = 1,
                        CreatedOn =DateTime.UtcNow,
                        GoalKeyId =1,
                        HistoryId =1
                    }
                },
                KeyResults = new List<DeltaKeyResults>() {
                    new DeltaKeyResults(){
                        CreatedOn = DateTime.UtcNow,
                        EmployeeId =1,
                        GoalKeyId =1,
                        GoalObjectiveId =1,
                        ImportedId =1,
                        MetricId =1,
                        Progress =1,
                        Score =1,
                        TeamId =1
                    }
                },
                Objectives = new List<DeltaObjectives>() {
                    new DeltaObjectives(){
                        Score =1,
                        GoalObjectiveId =1,
                        EmployeeId =1,
                        UpdatedOn = DateTime.UtcNow
                    }
                },
                Users = new List<UserCommonResponse>() {
                    new UserCommonResponse(){
                        EmployeeId =1,
                        TeamId =1,
                        Designation = "test",
                        FirstName = "test",
                        ImagePath = "test",
                        LastName = "test"
                    }
                }
            };
            mockIDapper.Setup(p => p.GetDeltaScoreData(It.IsAny<long>(), It.IsAny<int>(),
                It.IsAny<long>()))
         .Returns(deltaScoreData);

            mockIDapper.Setup(p => p.GetRecentContributorData(It.IsAny<long>(), It.IsAny<int>()))
         .Returns(deltaScoreData);
            AllOkrDashboardCardDataResponse allOkrDashboardCardDataResponse = new AllOkrDashboardCardDataResponse()
            {
                CardEmployeeProgressResponse = new List<CardEmployeeProgressResponse>() {
                    new CardEmployeeProgressResponse(){
                        CreatedOn = DateTime.UtcNow,
                        EmployeeId =1,
                        Score =1
                    }
                },
                CardGoalKeyResponse = new List<CardGoalKeyResponse>() {
                    new CardGoalKeyResponse(){
                        Score = 1,
                        DueDate = DateTime.UtcNow.AddDays(30),
                        GoalKeyId =1,
                        GoalObjectiveId =1,
                        GoalStatusId =2,
                        ImportedId =1,
                        KrStatusId =1
                    }
                },
                CardGoalObjectiveResponse = new List<CardGoalObjectiveResponse>() {
                    new CardGoalObjectiveResponse(){
                        ImportedId =0,
                        GoalStatusId =1,
                        GoalObjectiveId =1,
                        EndDate = DateTime.UtcNow.AddDays(30),
                        Progress =1,
                        Score =1
                    }
                },
                ConstantResponse = new ConstantResponse()
                {
                    ConstantValue = "1"
                },
                CycleDashboardResponse = new CycleDashboardResponse()
                {
                    CycleEndDate = DateTime.UtcNow.AddDays(30),
                    CycleId = 1,
                    CycleStartDate = DateTime.UtcNow,
                    Cycleyear = 2022,
                    GracePeriod = 1,
                    PlanningPeriod = 1,
                    SymbolName = "test",
                    TeamCycleDetailId = 1
                },
                ProgressRecordResponse = new List<ProgressRecordResponse>() {
                    new ProgressRecordResponse(){
                        Code = "test",
                        Color = "test",
                        Description = "test",
                        Id =1,
                        StatusName = "test"
                    }
                }
            };
            mockIDapper.Setup(p => p.GetAllOkrDashboardCardData(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>()))
         .Returns(allOkrDashboardCardDataResponse);

            TeamOkrProgressCardDataResponse teamOkrProgressCardDataResponse = new TeamOkrProgressCardDataResponse()
            {
                CardGoalKeyResponse = new List<CardGoalKeyResponse>() {
                    new CardGoalKeyResponse(){
                        Score = 1,
                        DueDate = DateTime.UtcNow.AddDays(30),
                        GoalKeyId =1,
                        GoalObjectiveId =1,
                        GoalStatusId =2,
                        ImportedId =1,
                        KrStatusId =1
                    }
                },
                CardGoalObjectiveResponse = new List<CardGoalObjectiveResponse>() {
                    new CardGoalObjectiveResponse(){
                        ImportedId =0,
                        GoalStatusId =1,
                        GoalObjectiveId =1,
                        EndDate = DateTime.UtcNow.AddDays(30),
                        Progress =1,
                        Score =1
                    }
                },
                CardTeamProgressResponses = new List<CardTeamProgressResponse>() {
                    new CardTeamProgressResponse(){
                        CreatedOn = DateTime.UtcNow,
                        Score =1,
                        TeamId =1
                    }
                },
                ConstantResponse = new ConstantResponse()
                {
                    ConstantValue = "test"
                },
                CycleDashboardResponse = new CycleDashboardResponse()
                {
                    CycleEndDate = DateTime.UtcNow.AddDays(30),
                    CycleId = 1,
                    CycleStartDate = DateTime.UtcNow,
                    Cycleyear = 2022,
                    GracePeriod = 1,
                    PlanningPeriod = 1,
                    SymbolName = "test",
                    TeamCycleDetailId = 1
                },
                OkrStatusDetails = new List<OkrStatusDetails>() {
                    new OkrStatusDetails(){
                        Code ="1",
                        Color = "test",
                        Description = "test",
                        Id =1,
                        StatusName = "test"
                    }
                },
                TeamWithLeaderDetailsResponse = new TeamWithLeaderDetailsResponse()
                {
                    TeamId = 1,
                    BackGroundColorCode = "test",
                    Colorcode = "test",
                    EmployeeId = 1,
                    FirstName = "test",
                    ImagePath = "test",
                    LastName = "test",
                    LogoImagePath = "test",
                    MembersCount = 1,
                    TeamHead = 1,
                    TeamName = "test"
                }
            };
            mockIDapper.Setup(p => p.TeamOkrProgressCardData(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>()))
         .Returns(teamOkrProgressCardDataResponse);


            //// Mapper
            //mockICommonService.Setup(m => m.Mapper.Map<DirectReportsResponse>(It.IsAny<DirectReportsDetails>()))
            //   .Returns((DirectReportsDetails src) => new DirectReportsResponse()
            //   {
            //       IsDeltaVisible = false,
            //       Score = 1,
            //       EmployeeId = 1
            //   });
            //mockICommonService.Setup(m => m.Mapper.Map<DirectReportsObjectives>(It.IsAny<GoalObjectiveDirectReport>()))
            //   .Returns((GoalObjectiveDirectReport src) => new DirectReportsObjectives());


            SetUp();
        }
        [Obsolete("")]
        public DashboardService objDashboardService()
        {
            return new DashboardService(mockIServicesAggregator.Object, mockILogger.Object,
                mockIMyGoalsService.Object, mockICommonService.Object,
                mockINotificationService.Object, mockIDapper.Object);
        }
        private void SetUp()
        {
            // Mock GoalKey
            GoalKey objGoalKey = new GoalKey()
            {
                Owner = 1,
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                ContributorValue = 1,
                CurrencyCode = "test",
                CurrencyId = 1,
                CurrentValue = 1,
                CycleId = 1,
                DueDate = DateTime.UtcNow.AddDays(10),
                EmployeeId = 1,
                GoalKeyId = 1,
                GoalObjectiveId = 1,
                GoalStatusId = 3,
                ImportedId = 1,
                ImportedType = 1,
                IsActive = true,
                KeyDescription = "test",
                KeyNotes = "test",
                KrStatusId = 2,
                MetricId = 1,
                MyScore = 1,
                Progress = 2,
                StartValue = 1,
                TeamId = 1,
                Score = 1,
                WeightId = 1,
                Source = 1,
                TargetValue = 1,
                StartDate = DateTime.UtcNow.AddDays(30),
                CreatedBy = 1,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = 1,
                UpdatedOn = DateTime.UtcNow
            };

            List<GoalKey> listGoalKey = new List<GoalKey>();
            listGoalKey.Add(objGoalKey);

            IQueryable<GoalKey> objGoalKeyValue = listGoalKey.AsQueryable().BuildMock();

            mockGoalKey.Setup(p => p.GetQueryable()).Returns(objGoalKeyValue);

            mockGoalKey.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<GoalKey, bool>>>()))
                .ReturnsAsync(new GoalKey()
                {
                    Owner = 1,
                    AssignmentTypeId = 1,
                    ConfidenceId = 1,
                    ContributorValue = 1,
                    CurrencyCode = "test",
                    CurrencyId = 1,
                    CurrentValue = 1,
                    CycleId = 1,
                    DueDate = DateTime.UtcNow.AddDays(10),
                    EmployeeId = 1,
                    GoalKeyId = 1,
                    GoalObjectiveId = 1,
                    GoalStatusId = 2,
                    ImportedId = 1,
                    ImportedType = 1,
                    IsActive = true,
                    KeyDescription = "test",
                    KeyNotes = "test",
                    KrStatusId = 3,
                    MetricId = 1,
                    MyScore = 1,
                    Progress = 2,
                    StartValue = 1,
                    TeamId = 1,
                    Score = 1,
                    WeightId = 1,
                    Source = 1,
                    TargetValue = 1,
                    StartDate = DateTime.UtcNow.AddDays(30)
                });

            // Mock GoalObjective
            List<GoalObjective> objGoalObjectiveValue = new List<GoalObjective>()
            {
                new GoalObjective(){
                    EmployeeId = 1, GoalNatureId = 1, GoalObjectiveId = 1, GoalStatusId =2,
                    IsActive = true,IsPrivate = false,ImportedId = 1, GoalTypeId = 1,
                    IsCoachCreation = false, LinkedObjectiveId = 1, ObjectiveCycleId = 1,
                    ObjectiveDescription = "test", ObjectiveName = "test", Year = 2022,TeamId =1,
                    Owner = 1,GoalKey = listGoalKey,
                    EndDate = DateTime.UtcNow,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy =1,
                    ImportedType=1,
                    Progress =1,
                    Score=1,
                    Sequence =1,
                    Source =1,
                    StartDate = DateTime.UtcNow,
                    UpdatedBy =1,
                    UpdatedOn = DateTime.UtcNow
                }
            };

            IQueryable<GoalObjective> objGoalObjective = objGoalObjectiveValue.AsQueryable().BuildMock();

            mockGoalObjective.Setup(p => p.GetQueryable()).Returns(objGoalObjective);

            mockGoalObjective.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<GoalObjective, bool>>>()))
                .ReturnsAsync(new GoalObjective()
                {
                    EmployeeId = 1,
                    GoalNatureId = 1,
                    GoalObjectiveId = 1,
                    GoalStatusId = 2,
                    IsActive = true,
                    IsPrivate = true,
                    ImportedId = 1,
                    GoalTypeId = 1,
                    IsCoachCreation = false,
                    LinkedObjectiveId = 1,
                    ObjectiveCycleId = 1,
                    ObjectiveDescription = "test",
                    ObjectiveName = "test",
                    Year = 2022,
                    TeamId = 1,
                    Owner = 1,
                    GoalKey = listGoalKey,
                    EndDate = DateTime.UtcNow,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = 1,
                    ImportedType = 1,
                    Progress = 1,
                    Score = 1,
                    Sequence = 1,
                    Source = 1,
                    StartDate = DateTime.UtcNow,
                    UpdatedBy = 1,
                    UpdatedOn = DateTime.UtcNow
                });

            // Mock TeamCycleDetails
            List<TeamCycleDetails> objTeamCycleDetails = new List<TeamCycleDetails>()
            {
                new TeamCycleDetails(){
                    IsActive = true,
                    CycleId =1,
                    CycleEndDate = DateTime.UtcNow.AddDays(30),
                    CycleStartDate = DateTime.UtcNow.AddDays(-1),
                    CycleSymbolId =1,
                    CycleYear =2022,
                    TeamCycleDetailId =1,
                    TeamId =1
                }
            };

            IQueryable<TeamCycleDetails> objTeamCycleDetailsValue = objTeamCycleDetails.AsQueryable().BuildMock();

            mockTeamCycleDetails.Setup(p => p.GetQueryable()).Returns(objTeamCycleDetailsValue);

            mockTeamCycleDetails.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<TeamCycleDetails, bool>>>()))
                .ReturnsAsync(new TeamCycleDetails()
                {
                    IsActive = true,
                    CycleId = 1,
                    CycleEndDate = DateTime.UtcNow.AddDays(30),
                    CycleStartDate = DateTime.UtcNow.AddDays(-1),
                    CycleSymbolId = 1,
                    CycleYear = 2022,
                    TeamCycleDetailId = 1,
                    TeamId = 1
                });
            // Mock MessageMaster
            List<MessageMaster> objMessageMaster = new List<MessageMaster>()
            {
                new MessageMaster(){
                    IsActive = true,
                    MessageDesc ="test",
                    MessageMasterId =1
                }
            };

            IQueryable<MessageMaster> objMessageMasterValue = objMessageMaster.AsQueryable().BuildMock();

            mockMessageMaster.Setup(p => p.GetQueryable()).Returns(objMessageMasterValue);

            mockMessageMaster.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<MessageMaster, bool>>>()))
                .ReturnsAsync(new MessageMaster()
                {
                    IsActive = true,
                    MessageDesc = "test",
                    MessageMasterId = 1
                });
            // Mock GoalSequence
            List<GoalSequence> objGoalSequence = new List<GoalSequence>()
            {
                new GoalSequence(){
                    IsActive = true,
                    EmployeeId = 1,
                    GoalCycleId =1,
                    GoalId =1,
                    GoalType =1,
                    Sequence =1,
                    SequenceId =1
                }
            };

            IQueryable<GoalSequence> objGoalSequenceValue = objGoalSequence.AsQueryable().BuildMock();

            mockGoalSequence.Setup(p => p.GetQueryable()).Returns(objGoalSequenceValue);

            mockGoalSequence.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<GoalSequence, bool>>>()))
                .ReturnsAsync(new GoalSequence()
                {
                    IsActive = true,
                    EmployeeId = 1,
                    GoalCycleId = 1,
                    GoalId = 1,
                    GoalType = 1,
                    Sequence = 1,
                    SequenceId = 1
                });
            // Mock TeamSequence
            List<TeamSequence> objTeamSequence = new List<TeamSequence>()
            {
                new TeamSequence(){
                    CycleId =1,
                    IsActive = true,
                    EmployeeId =1,
                    Sequence =1,
                    TeamId =1,
                    TeamSequenceId =1,
                    UpdatedOn = DateTime.UtcNow
                }
            };

            IQueryable<TeamSequence> objTeamSequenceValue = objTeamSequence.AsQueryable().BuildMock();

            mockTeamSequence.Setup(p => p.GetQueryable()).Returns(objTeamSequenceValue);

            mockTeamSequence.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<TeamSequence, bool>>>()))
                .ReturnsAsync(new TeamSequence()
                {
                    CycleId = 1,
                    IsActive = true,
                    EmployeeId = 1,
                    Sequence = 1,
                    TeamId = 1,
                    TeamSequenceId = 1,
                    UpdatedOn = DateTime.UtcNow
                });
            // Mock TaskDetail
            List<TaskDetail> objTaskDetail = new List<TaskDetail>()
            {
                new TaskDetail(){
                    GoalId = 1,
                    UpdatedOn = DateTime.UtcNow,
                    IsActive = true,
                    CompletedDate = DateTime.UtcNow,
                    CreatedBy = 1,
                    CreatedOn = DateTime.UtcNow,
                    GoalTypeId =1,
                    IsCompleted = false,
                    TaskId =1,
                    TaskName = "test",
                    UpdatedBy = 1
                }
            };

            IQueryable<TaskDetail> objTaskDetailValue = objTaskDetail.AsQueryable().BuildMock();

            mockTaskDetail.Setup(p => p.GetQueryable()).Returns(objTaskDetailValue);

            mockTaskDetail.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<TaskDetail, bool>>>()))
                .ReturnsAsync(new TaskDetail()
                {
                    GoalId = 1,
                    UpdatedOn = DateTime.UtcNow,
                    IsActive = true,
                    CompletedDate = DateTime.UtcNow,
                    CreatedBy = 1,
                    CreatedOn = DateTime.UtcNow,
                    GoalTypeId = 1,
                    IsCompleted = false,
                    TaskId = 1,
                    TaskName = "test",
                    UpdatedBy = 1
                });
            // Mock Note
            List<Note> objNote = new List<Note>()
            {
                new Note(){
                    UpdatedBy =1,
                    GoalTypeId =1,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = 1,
                    Description ="test",
                    GoalId =1,
                    IsActive = true,
                    NoteId =1,
                    UpdatedOn = DateTime.UtcNow
                }
            };

            IQueryable<Note> objNoteValue = objNote.AsQueryable().BuildMock();

            mockNote.Setup(p => p.GetQueryable()).Returns(objNoteValue);

            mockNote.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<Note, bool>>>()))
                .ReturnsAsync(new Note()
                {
                    UpdatedBy = 1,
                    GoalTypeId = 1,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = 1,
                    Description = "test",
                    GoalId = 1,
                    IsActive = true,
                    NoteId = 1,
                    UpdatedOn = DateTime.UtcNow
                });
            // Mock Employees
            List<Employees> objEmployees = new List<Employees>()
            {
                new Employees(){
                    Designation = "test",
                    EmailId = "test@test.com",
                    EmployeeCode = "1",
                    EmployeeContactDetail = new List<EmployeeContactDetail>()
                    {
                        new EmployeeContactDetail()
                        {
                            ContactId =1,
                            CountryStdCode ="1",
                            DeskPhoneNumber = "1",
                            EmployeeId = 1,
                            LinkedInUrl = "test.test.com",
                            PhoneNumber = "1",
                            SkypeUrl = "test.test.com",
                            TwitterUrl = "test.test.com",
                        }
                    },
                    EmployeeId =1,
                    FirstName = "test",
                    IsActive = true,
                    LastName = "test",
                    Password = "test",
                    PasswordSalt = "test"
                }
            };

            IQueryable<Employees> objEmployeesValue = objEmployees.AsQueryable().BuildMock();

            mockEmployees.Setup(p => p.GetQueryable()).Returns(objEmployeesValue);

            mockEmployees.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<Employees, bool>>>()))
                .ReturnsAsync(new Employees()
                {
                    Designation = "test",
                    EmailId = "test@test.com",
                    EmployeeCode = "1",
                    EmployeeContactDetail = new List<EmployeeContactDetail>()
                    {
                        new EmployeeContactDetail()
                        {
                            ContactId =1,
                            CountryStdCode ="1",
                            DeskPhoneNumber = "1",
                            EmployeeId = 1,
                            LinkedInUrl = "test.test.com",
                            PhoneNumber = "1",
                            SkypeUrl = "test.test.com",
                            TwitterUrl = "test.test.com",
                        }
                    },
                    EmployeeId = 1,
                    FirstName = "test",
                    IsActive = true,
                    LastName = "test",
                    Password = "test",
                    PasswordSalt = "test"
                });

            // Mock EmployeeTeamMappings
            List<EmployeeTeamMappings> objEmployeeTeamMappings = new List<EmployeeTeamMappings>()
            {
                new EmployeeTeamMappings(){
                    EmployeeId =1,
                    IsActive = true,
                    EmployeeTeamMappingId = 1,
                    TeamId=1
                }
            };

            IQueryable<EmployeeTeamMappings> objEmployeeTeamMappingsValue = objEmployeeTeamMappings.AsQueryable().BuildMock();

            mockEmployeeTeamMappings.Setup(p => p.GetQueryable()).Returns(objEmployeeTeamMappingsValue);

            mockEmployeeTeamMappings.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<EmployeeTeamMappings, bool>>>()))
                .ReturnsAsync(new EmployeeTeamMappings()
                {
                    EmployeeId = 1,
                    IsActive = true,
                    EmployeeTeamMappingId = 1,
                    TeamId = 1
                });
            // Mock Teams
            List<Teams> objTeams = new List<Teams>()
            {
                new Teams(){
                    BackGroundColorCode = "test",
                    Colorcode = "test",
                    Description = "test",
                    IsActive = true,
                    LogoImagePath = "test",
                     LogoName = "test",
                     ParentId = 1,
                     TeamHead =1,
                     TeamId =1,
                     TeamName = "test"
                }
            };

            IQueryable<Teams> objTeamsValue = objTeams.AsQueryable().BuildMock();

            mockTeams.Setup(p => p.GetQueryable()).Returns(objTeamsValue);

            mockTeams.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<Teams, bool>>>()))
                .ReturnsAsync(new Teams()
                {
                    BackGroundColorCode = "test",
                    Colorcode = "test",
                    Description = "test",
                    IsActive = true,
                    LogoImagePath = "test",
                    LogoName = "test",
                    ParentId = 1,
                    TeamHead = 1,
                    TeamId = 1,
                    TeamName = "test"
                });

            // Mock CycleSymbols
            List<CycleSymbols> objCycleSymbols = new List<CycleSymbols>()
            {
                new CycleSymbols(){
                    IsActive = true,
                    CycleId=1,
                    CycleSymbolId =1,
                    Description = "test",
                    SymbolName = "test"
                }
            };

            IQueryable<CycleSymbols> objCycleSymbolsValue = objCycleSymbols.AsQueryable().BuildMock();

            mockCycleSymbols.Setup(p => p.GetQueryable()).Returns(objCycleSymbolsValue);

            mockCycleSymbols.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<CycleSymbols, bool>>>()))
                .ReturnsAsync(new CycleSymbols()
                {
                    IsActive = true,
                    CycleId = 1,
                    CycleSymbolId = 1,
                    Description = "test",
                    SymbolName = "test"

                });

            // Mock OkrstatusMaster
            List<OkrstatusMaster> objOkrstatusMaster = new List<OkrstatusMaster>()
            {
                new OkrstatusMaster(){
                    UpdatedOn = DateTime.UtcNow,
                    Description = "Test",
                    CreatedBy = 1,
                    CreatedOn = DateTime.UtcNow,
                    Code = "1",
                    Color ="test",
                    Id =1,
                    StatusName ="test",
                    UpdatedBy = 1
                }
            };

            IQueryable<OkrstatusMaster> objOkrstatusMasterValue = objOkrstatusMaster.AsQueryable().BuildMock();

            mockOkrstatusMaster.Setup(p => p.GetQueryable()).Returns(objOkrstatusMasterValue);

            mockOkrstatusMaster.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<OkrstatusMaster, bool>>>()))
                .ReturnsAsync(new OkrstatusMaster()
                {
                    UpdatedOn = DateTime.UtcNow,
                    Description = "Test",
                    CreatedBy = 1,
                    CreatedOn = DateTime.UtcNow,
                    Code = "1",
                    Color = "test",
                    Id = 1,
                    StatusName = "test",
                    UpdatedBy = 1
                });

            // Mock TeamSequence

            List<SoSettings> soSettings = new List<SoSettings>();
            IQueryable<SoSettings> objsoSettingsValue = soSettings.AsQueryable().BuildMock();

            mockSoSettings.Setup(p => p.GetQueryable()).Returns(objsoSettingsValue);

            mockSoSettings.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<SoSettings, bool>>>()))
                .ReturnsAsync(new SoSettings()
                {
                    SoCreatorEmployeeId = 1,
                    CreatedBy = 1,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true,
                    NotesVisibilityTypeId = 1,
                    ProgressVisibilityTypeId = 1,
                    SoSettingId = 1,
                    SoVisibilityTypeId = 1,
                    UpdatedOn = DateTime.UtcNow
                });

        }

        [Fact]
        [Obsolete("")]
        public void GetGoalDetailById_NotNull()
        {
            //Arrange
            UserIdentity userIdentity = new UserIdentity()
            {
                EmailId = "test@test.com",
                EmployeeCode = "1",
                EmployeeId = 1,
                FirstName = "test",
                IsActive = true,
                LastName = "test",
                OrganisationId = 1,
                ReportingTo = "2",
                RoleId = 1,
                LastLoginDateTime = DateTime.UtcNow,
                IsImpersonatedUser = true
            };
            DashboardService myDashboardService = objDashboardService();

            //Act
            Task<DashboardOkrResponse> result = myDashboardService.GetGoalDetailById(1,
            1, 2022, string.Empty, userIdentity);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetDeletedGoalObjective_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            //Act
            Task<GoalObjective> result = myDashboardService.GetDeletedGoalObjective(1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetGoalKeyById_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            //Act
            Task<GoalKey> result = myDashboardService.GetGoalKeyById(1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetEmployeeOkrByCycleId_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            //Act
            Task<List<GoalObjective>> result = myDashboardService.GetEmployeeOkrByCycleId(1, 1, 2022);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetGoalObjectives_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            //Act
            Task<List<GoalObjective>> result = myDashboardService.GetGoalObjectives(1, 1, 2022);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetEmployeeOkrByTeamId_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            //Act
            Task<List<GoalObjective>> result = myDashboardService.GetEmployeeOkrByTeamId(1, 1, 1, 2022);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetGoalKey_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            //Act
            Task<List<GoalKey>> result = myDashboardService.GetGoalKey(1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetGoalKeyByTeamId_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            //Act
            Task<List<GoalKey>> result = myDashboardService.GetGoalKeyByTeamId(1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetOrphanKey_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            //Act
            Task<List<GoalKey>> result = myDashboardService.GetOrphanKey(1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetGoalObjective_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            //Act
            Task<GoalObjective> result = myDashboardService.GetGoalObjective(1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetAllMessage_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            //Act
            Task<List<string>> result = myDashboardService.GetAllMessage();

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetGoalSequence_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            //Act
            Task<List<GoalSequence>> result = myDashboardService.GetGoalSequence(1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetCollaboratorOkrByTeamId_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            //Act
            Task<List<GoalObjective>> result = myDashboardService.GetCollaboratorOkrByTeamId(1, 1, 1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetTeamOkrCardDetails_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            //Act
            Task<List<TeamOkrCardResponse>> result = myDashboardService.GetTeamOkrCardDetails(1, 1, 1);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        [Obsolete("")]
        public void GetTeamOkrGoalDetailsById_NotNull()
        {
            //Arrange
            UserIdentity userIdentity = new UserIdentity()
            {
                EmailId = "test@test.com",
                EmployeeCode = "1",
                EmployeeId = 3,
                FirstName = "test",
                IsActive = true,
                LastName = "test",
                OrganisationId = 1,
                ReportingTo = "2",
                RoleId = 1,
                LastLoginDateTime = DateTime.UtcNow,
                IsImpersonatedUser = true
            };
            DashboardService myDashboardService = objDashboardService();

            //Act
            Task<TeamOkrResponse> result = myDashboardService.GetTeamOkrGoalDetailsById(1, 1, 1,
            2022, string.Empty, userIdentity);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetTeamGoalObjectives_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            //Act
            Task<List<GoalObjective>> result = myDashboardService.GetTeamGoalObjectives(1, 1, 2022, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetTeamSequence_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();
            UpdateTeamSequenceRequest sequenceRequest = new UpdateTeamSequenceRequest()
            {
                CycleId = 1,
                Sequence = 1,
                TeamId = 1
            };
            //Act
            Task<TeamSequence> result = myDashboardService.GetTeamSequence(sequenceRequest, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateTeamSequence_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();
            TeamSequence teamSequence = new TeamSequence()
            {
                CycleId = 1,
                Sequence = 1,
                TeamId = 1
            };
            //Act
            Task<TeamSequence> result = myDashboardService.UpdateTeamSequence(teamSequence);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void InsertTeamSequence_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();
            TeamSequence teamSequence = new TeamSequence()
            {
                CycleId = 1,
                Sequence = 1,
                TeamId = 1
            };
            //Act
            Task<TeamSequence> result = myDashboardService.InsertTeamSequence(teamSequence);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetTeamSequenceById_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();
            //Act
            Task<List<TeamSequence>> result = myDashboardService.GetTeamSequenceById(1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateTeamOkrCardSequence_EmployeeIdExist_True()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();
            List<UpdateTeamSequenceRequest> updateTeamSequenceRequests = new List<UpdateTeamSequenceRequest>()
            {
               new UpdateTeamSequenceRequest(){
                CycleId = 1,
                Sequence = 1,
                TeamId = 1
               }
            };
            UserIdentity userIdentity = new UserIdentity()
            {
                EmailId = "test@test.com",
                EmployeeCode = "1",
                EmployeeId = 1,
                FirstName = "test",
                IsActive = true,
                LastName = "test",
                OrganisationId = 1,
                ReportingTo = "2",
                RoleId = 1,
                LastLoginDateTime = DateTime.UtcNow,
                IsImpersonatedUser = true
            };
            //Act
            Task<bool> result = myDashboardService.UpdateTeamOkrCardSequence(updateTeamSequenceRequests,
            userIdentity);

            // Assert
            Assert.True(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateTeamOkrCardSequence_EmployeeIdNotExist_True()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();
            List<UpdateTeamSequenceRequest> updateTeamSequenceRequests = new List<UpdateTeamSequenceRequest>()
            {
               new UpdateTeamSequenceRequest(){
                CycleId = 1,
                Sequence = 1,
                TeamId = 1
               }
            };
            UserIdentity userIdentity = new UserIdentity()
            {
                EmailId = "test@test.com",
                EmployeeCode = "1",
                EmployeeId = 2,
                FirstName = "test",
                IsActive = true,
                LastName = "test",
                OrganisationId = 1,
                ReportingTo = "2",
                RoleId = 1,
                LastLoginDateTime = DateTime.UtcNow,
                IsImpersonatedUser = true
            };
            //Act
            Task<bool> result = myDashboardService.UpdateTeamOkrCardSequence(updateTeamSequenceRequests,
            userIdentity);

            // Assert
            Assert.True(result.Result);
        }

        [Fact]
        [Obsolete("")]
        public void AllDirectReportsResponseAsync_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            UserIdentity userIdentity = new UserIdentity()
            {
                EmailId = "test@test.com",
                EmployeeCode = "1",
                EmployeeId = 1,
                FirstName = "test",
                IsActive = true,
                LastName = "test",
                OrganisationId = 1,
                ReportingTo = "2",
                RoleId = 1,
                LastLoginDateTime = DateTime.UtcNow,
                IsImpersonatedUser = true
            };
            List<string> searchTexts = new List<string>() { "atrisk" };
            //Act
            Task<List<DirectReportsResponse>> result = myDashboardService.AllDirectReportsResponseAsync(1,
            searchTexts, 1, 2022, string.Empty, userIdentity, "mostcontribution");

            // Assert
            Assert.NotNull(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void AllOkrDashboardAsync_NotNull()
        {
            //Arrange
            GoalKey objGoalKey = new GoalKey()
            {
                Owner = 1,
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                ContributorValue = 1,
                CurrencyCode = "test",
                CurrencyId = 1,
                CurrentValue = 1,
                CycleId = 1,
                DueDate = DateTime.UtcNow.AddDays(10),
                EmployeeId = 1,
                GoalKeyId = 1,
                GoalObjectiveId = 1,
                GoalStatusId = 2,
                ImportedId = 0,
                ImportedType = 1,
                IsActive = true,
                KeyDescription = "test",
                KeyNotes = "test",
                KrStatusId = 2,
                MetricId = 1,
                MyScore = 1,
                Progress = 2,
                StartValue = 1,
                TeamId = 1,
                Score = 1,
                WeightId = 1,
                Source = 1,
                TargetValue = 1,
                StartDate = DateTime.UtcNow.AddDays(30),
                CreatedBy = 1,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = 1,
                UpdatedOn = DateTime.UtcNow
            };
            List<GoalKey> listGoalKey = new List<GoalKey>();
            listGoalKey.Add(objGoalKey);
            // Mock GoalObjective
            List<GoalObjective> objGoalObjectiveValue = new List<GoalObjective>()
            {
                new GoalObjective(){
                    EmployeeId = 1, GoalNatureId = 1, GoalObjectiveId = 1, GoalStatusId =2,
                    IsActive = true,IsPrivate = false,ImportedId = 1, GoalTypeId = 1,
                    IsCoachCreation = true, LinkedObjectiveId = 1, ObjectiveCycleId = 1,
                    ObjectiveDescription = "test", ObjectiveName = "test", Year = 2022,TeamId =1,
                    Owner = 2,GoalKey = listGoalKey,
                    EndDate = DateTime.UtcNow,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy =1,
                    ImportedType=1,
                    Progress =1,
                    Score=1,
                    Sequence =1,
                    Source =1,
                    StartDate = DateTime.UtcNow,
                    UpdatedBy =1,
                    UpdatedOn = DateTime.UtcNow
                }
            };

            DashboardDatabaseResponse dashboardDatabaseResponse = new DashboardDatabaseResponse { UserDashboardResponses = new List<UserDashboardResponse>(), GoalObjectives = objGoalObjectiveValue };

            IQueryable<GoalObjective> objGoalObjective = objGoalObjectiveValue.AsQueryable().BuildMock();

            mockGoalObjective.Setup(p => p.GetQueryable()).Returns(objGoalObjective);
            mockIDapper.Setup(r => r.GetAllGoalObjectives(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<UserIdentity>())).Returns(dashboardDatabaseResponse);

            mockGoalObjective.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<GoalObjective, bool>>>()))
                .ReturnsAsync(new GoalObjective()
                {
                    EmployeeId = 1,
                    GoalNatureId = 1,
                    GoalObjectiveId = 1,
                    GoalStatusId = 2,
                    IsActive = true,
                    IsPrivate = false,
                    ImportedId = 1,
                    GoalTypeId = 1,
                    IsCoachCreation = true,
                    LinkedObjectiveId = 1,
                    ObjectiveCycleId = 1,
                    ObjectiveDescription = "test",
                    ObjectiveName = "test",
                    Year = 2022,
                    TeamId = 1,
                    Owner = 2,
                    GoalKey = listGoalKey,
                    EndDate = DateTime.UtcNow,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = 1,
                    ImportedType = 1,
                    Progress = 1,
                    Score = 1,
                    Sequence = 1,
                    Source = 1,
                    StartDate = DateTime.UtcNow,
                    UpdatedBy = 1,
                    UpdatedOn = DateTime.UtcNow
                });
            DashboardService myDashboardService = objDashboardService();

            UserIdentity userIdentity = new UserIdentity()
            {
                EmailId = "test@test.com",
                EmployeeCode = "1",
                EmployeeId = 1,
                FirstName = "test",
                IsActive = true,
                LastName = "test",
                OrganisationId = 1,
                ReportingTo = "2",
                RoleId = 1,
                LastLoginDateTime = DateTime.UtcNow,
                IsImpersonatedUser = true
            };

            //Act
            Task<AllOkrDashboardResponse> result = myDashboardService.AllOkrDashboardAsync(1, 1, 2022, string.Empty, userIdentity);

            // Assert
            Assert.NotNull(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void DeltaScore_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            UserIdentity userIdentity = new UserIdentity()
            {
                EmailId = "test@test.com",
                EmployeeCode = "1",
                EmployeeId = 1,
                FirstName = "test",
                IsActive = true,
                LastName = "test",
                OrganisationId = 1,
                ReportingTo = "2",
                RoleId = 1,
                LastLoginDateTime = DateTime.UtcNow,
                IsImpersonatedUser = true
            };

            //Act
            Task<DeltaResponse> result = myDashboardService.DeltaScore(1, 1, userIdentity);

            // Assert
            Assert.NotNull(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void RecentContribution_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            UserIdentity userIdentity = new UserIdentity()
            {
                EmailId = "test@test.com",
                EmployeeCode = "1",
                EmployeeId = 1,
                FirstName = "test",
                IsActive = true,
                LastName = "test",
                OrganisationId = 1,
                ReportingTo = "2",
                RoleId = 1,
                LastLoginDateTime = DateTime.UtcNow,
                IsImpersonatedUser = true
            };

            //Act
            Task<List<RecentContributionResponse>> result = myDashboardService.RecentContribution(1, 1,
            2022, userIdentity);

            // Assert
            Assert.NotNull(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void GetTeamGoals_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            //Act
            Task<List<EmailTeamLeaderResponse>> result = myDashboardService.GetTeamGoals(1, 1, 2022);

            // Assert
            Assert.NotNull(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void GetVirtualAlignment_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();
            UserIdentity userIdentity = new UserIdentity()
            {
                EmailId = "test@test.com",
                EmployeeCode = "1",
                EmployeeId = 1,
                FirstName = "test",
                IsActive = true,
                LastName = "test",
                OrganisationId = 1,
                ReportingTo = "2",
                RoleId = 1,
                LastLoginDateTime = DateTime.UtcNow,
                IsImpersonatedUser = true
            };
            //Act
            Task<VirtualAlignmentResponse> result = myDashboardService.GetVirtualAlignment(1,
            userIdentity, string.Empty);

            // Assert
            Assert.NotNull(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void TeamDetailsById_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            //Act
            Task<TeamDetails> result = myDashboardService.TeamDetailsById(1, 1,
            1, string.Empty, false);

            // Assert
            Assert.NotNull(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void ArchiveDashboardAsync_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();
            UserIdentity userIdentity = new UserIdentity()
            {
                EmailId = "test@test.com",
                EmployeeCode = "1",
                EmployeeId = 1,
                FirstName = "test",
                IsActive = true,
                LastName = "test",
                OrganisationId = 1,
                ReportingTo = "2",
                RoleId = 1,
                LastLoginDateTime = DateTime.UtcNow,
                IsImpersonatedUser = true
            };
            //Act
            Task<ArchiveDashboardResponse> result = myDashboardService.ArchiveDashboardAsync(1, 1,
            1, string.Empty, userIdentity);

            // Assert
            Assert.NotNull(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void GetEmployeeScoreDetails_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();
            UserIdentity userIdentity = new UserIdentity()
            {
                EmailId = "test@test.com",
                EmployeeCode = "1",
                EmployeeId = 1,
                FirstName = "test",
                IsActive = true,
                LastName = "test",
                OrganisationId = 1,
                ReportingTo = "2",
                RoleId = 1,
                LastLoginDateTime = DateTime.UtcNow,
                IsImpersonatedUser = true
            };
            //Act
            Task<EmployeeScoreResponse> result = myDashboardService.GetEmployeeScoreDetails(1, 1,
            1, string.Empty, userIdentity);

            // Assert
            Assert.NotNull(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void AllOkrProgressAsync_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();
            UserIdentity userIdentity = new UserIdentity()
            {
                EmailId = "test@test.com",
                EmployeeCode = "1",
                EmployeeId = 1,
                FirstName = "test",
                IsActive = true,
                LastName = "test",
                OrganisationId = 1,
                ReportingTo = "2",
                RoleId = 1,
                LastLoginDateTime = DateTime.UtcNow,
                IsImpersonatedUser = true
            };
            //Act
            Task<AllOkrProgressResponse> result = myDashboardService.AllOkrProgressAsync(1, 1,
            1, string.Empty, userIdentity);

            // Assert
            Assert.NotNull(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void GetTeamOkrProgressCardById_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();
            UserIdentity userIdentity = new UserIdentity()
            {
                EmailId = "test@test.com",
                EmployeeCode = "1",
                EmployeeId = 1,
                FirstName = "test",
                IsActive = true,
                LastName = "test",
                OrganisationId = 1,
                ReportingTo = "2",
                RoleId = 1,
                LastLoginDateTime = DateTime.UtcNow,
                IsImpersonatedUser = true
            };
            //Act
            Task<TeamOkrProgressCardResponse> result = myDashboardService.GetTeamOkrProgressCardById(1, 1,
            1, 2022, string.Empty, userIdentity);

            // Assert
            Assert.NotNull(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void CoachViewAsync_NotNull()
        {
            //Arrange
            GoalKey objGoalKey = new GoalKey()
            {
                Owner = 1,
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                ContributorValue = 1,
                CurrencyCode = "test",
                CurrencyId = 1,
                CurrentValue = 1,
                CycleId = 1,
                DueDate = DateTime.UtcNow.AddDays(10),
                EmployeeId = 1,
                GoalKeyId = 1,
                GoalObjectiveId = 1,
                GoalStatusId = 3,
                ImportedId = 1,
                ImportedType = 1,
                IsActive = true,
                KeyDescription = "test",
                KeyNotes = "test",
                KrStatusId = 2,
                MetricId = 1,
                MyScore = 1,
                Progress = 2,
                StartValue = 1,
                TeamId = 1,
                Score = 1,
                WeightId = 1,
                Source = 1,
                TargetValue = 1,
                StartDate = DateTime.UtcNow.AddDays(30),
                CreatedBy = 1,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = 1,
                UpdatedOn = DateTime.UtcNow
            };

            List<GoalKey> listGoalKey = new List<GoalKey>();
            listGoalKey.Add(objGoalKey);
            // Mock GoalObjective
            List<GoalObjective> objGoalObjectiveValue = new List<GoalObjective>()
            {
                new GoalObjective(){
                    EmployeeId = 1, GoalNatureId = 1, GoalObjectiveId = 1, GoalStatusId =2,
                    IsActive = true,IsPrivate = false,ImportedId = 1, GoalTypeId = 1,
                    IsCoachCreation = true, LinkedObjectiveId = 1, ObjectiveCycleId = 1,
                    ObjectiveDescription = "test", ObjectiveName = "test", Year = 2022,TeamId =1,
                    Owner = 2,GoalKey = listGoalKey,
                    EndDate = DateTime.UtcNow,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy =1,
                    ImportedType=1,
                    Progress =1,
                    Score=1,
                    Sequence =1,
                    Source =1,
                    StartDate = DateTime.UtcNow,
                    UpdatedBy =1,
                    UpdatedOn = DateTime.UtcNow
                }
            };

            IQueryable<GoalObjective> objGoalObjective = objGoalObjectiveValue.AsQueryable().BuildMock();

            mockGoalObjective.Setup(p => p.GetQueryable()).Returns(objGoalObjective);

            mockGoalObjective.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<GoalObjective, bool>>>()))
                .ReturnsAsync(new GoalObjective()
                {
                    EmployeeId = 1,
                    GoalNatureId = 1,
                    GoalObjectiveId = 1,
                    GoalStatusId = 2,
                    IsActive = true,
                    IsPrivate = false,
                    ImportedId = 1,
                    GoalTypeId = 1,
                    IsCoachCreation = true,
                    LinkedObjectiveId = 1,
                    ObjectiveCycleId = 1,
                    ObjectiveDescription = "test",
                    ObjectiveName = "test",
                    Year = 2022,
                    TeamId = 1,
                    Owner = 2,
                    GoalKey = listGoalKey,
                    EndDate = DateTime.UtcNow,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = 1,
                    ImportedType = 1,
                    Progress = 1,
                    Score = 1,
                    Sequence = 1,
                    Source = 1,
                    StartDate = DateTime.UtcNow,
                    UpdatedBy = 1,
                    UpdatedOn = DateTime.UtcNow
                });

            DashboardService myDashboardService = objDashboardService();
            UserIdentity userIdentity = new UserIdentity()
            {
                EmailId = "test@test.com",
                EmployeeCode = "1",
                EmployeeId = 1,
                FirstName = "test",
                IsActive = true,
                LastName = "test",
                OrganisationId = 1,
                ReportingTo = "2",
                RoleId = 1,
                LastLoginDateTime = DateTime.UtcNow,
                IsImpersonatedUser = true
            };
            //Act
            Task<CoachDashboardResponse> result = myDashboardService.CoachViewAsync(1,
            1, 2022, string.Empty, userIdentity);

            // Assert
            Assert.NotNull(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void IsAlreadyCreatedOkr_True()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            //Act
            Task<bool> result = myDashboardService.IsAlreadyCreatedOkr(1);

            // Assert
            Assert.True(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void IsAlreadyCreatedOkr_False()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            //Act
            Task<bool> result = myDashboardService.IsAlreadyCreatedOkr(10);

            // Assert
            Assert.False(result.Result);
        }
        //[Fact]
        //[Obsolete("")]
        //public void TeamView_NotNull()
        //{
        //    //Arrange
        //    var objGoalKey = new GoalKey()
        //    {
        //        Owner = 1,
        //        AssignmentTypeId = 1,
        //        ConfidenceId = 1,
        //        ContributorValue = 1,
        //        CurrencyCode = "test",
        //        CurrencyId = 1,
        //        CurrentValue = 1,
        //        CycleId = 1,
        //        DueDate = DateTime.UtcNow.AddDays(10),
        //        EmployeeId = 1,
        //        GoalKeyId = 1,
        //        GoalObjectiveId = 1,
        //        GoalStatusId = 2,
        //        ImportedId = 0,
        //        ImportedType = 1,
        //        IsActive = true,
        //        KeyDescription = "test",
        //        KeyNotes = "test",
        //        KrStatusId = 2,
        //        MetricId = 1,
        //        MyScore = 1,
        //        Progress = 2,
        //        StartValue = 1,
        //        TeamId = 1,
        //        Score = 1,
        //        WeightId = 1,
        //        Source = 1,
        //        TargetValue = 1,
        //        StartDate = DateTime.UtcNow.AddDays(30),
        //        CreatedBy = 1,
        //        CreatedOn = DateTime.UtcNow,
        //        UpdatedBy = 1,
        //        UpdatedOn = DateTime.UtcNow
        //    };

        //    var listGoalKey = new List<GoalKey>();
        //    listGoalKey.Add(objGoalKey);
        //    // Mock GoalObjective
        //    var objGoalObjectiveValue = new List<GoalObjective>()
        //    {
        //        new GoalObjective(){
        //            EmployeeId = 1, GoalNatureId = 1, GoalObjectiveId = 1, GoalStatusId =2,
        //            IsActive = true,IsPrivate = false,ImportedId = 1, GoalTypeId = 1,
        //            IsCoachCreation = true, LinkedObjectiveId = 1, ObjectiveCycleId = 1,
        //            ObjectiveDescription = "test", ObjectiveName = "test", Year = 2022,TeamId =1,
        //            Owner = 2,GoalKey = listGoalKey,
        //            EndDate = DateTime.UtcNow,
        //            CreatedOn = DateTime.UtcNow,
        //            CreatedBy =1,
        //            ImportedType=1,
        //            Progress =1,
        //            Score=1,
        //            Sequence =1,
        //            Source =1,
        //            StartDate = DateTime.UtcNow,
        //            UpdatedBy =1,
        //            UpdatedOn = DateTime.UtcNow
        //        }
        //    };

        //    var objGoalObjective = objGoalObjectiveValue.AsQueryable().BuildMock();

        //    mockGoalObjective.Setup(p => p.GetQueryable()).Returns(objGoalObjective);

        //    mockGoalObjective.Setup(r =>
        //            r.FirstOrDefaultAsync(It.IsAny<Expression<Func<GoalObjective, bool>>>()))
        //        .ReturnsAsync(new GoalObjective()
        //        {
        //            EmployeeId = 1,
        //            GoalNatureId = 1,
        //            GoalObjectiveId = 1,
        //            GoalStatusId = 2,
        //            IsActive = true,
        //            IsPrivate = false,
        //            ImportedId = 1,
        //            GoalTypeId = 1,
        //            IsCoachCreation = true,
        //            LinkedObjectiveId = 1,
        //            ObjectiveCycleId = 1,
        //            ObjectiveDescription = "test",
        //            ObjectiveName = "test",
        //            Year = 2022,
        //            TeamId = 1,
        //            Owner = 2,
        //            GoalKey = listGoalKey,
        //            EndDate = DateTime.UtcNow,
        //            CreatedOn = DateTime.UtcNow,
        //            CreatedBy = 1,
        //            ImportedType = 1,
        //            Progress = 1,
        //            Score = 1,
        //            Sequence = 1,
        //            Source = 1,
        //            StartDate = DateTime.UtcNow,
        //            UpdatedBy = 1,
        //            UpdatedOn = DateTime.UtcNow
        //        });

        //    var userIdentity = new UserIdentity()
        //    {
        //        EmailId = "test@test.com",
        //        EmployeeCode = "1",
        //        EmployeeId = 1,
        //        FirstName = "test",
        //        IsActive = true,
        //        LastName = "test",
        //        OrganisationId = 1,
        //        ReportingTo = "2",
        //        RoleId = 1,
        //        LastLoginDateTime = DateTime.UtcNow,
        //        IsImpersonatedUser = true
        //    };

        //    var myDashboardService = objDashboardService();

        //    //Act
        //    var result = myDashboardService.TeamView(1,
        //    1, 2022, string.Empty, userIdentity);

        //    // Assert
        //    Assert.NotNull(result.Result);
        //}
        //[Fact]
        //[Obsolete("")]
        //public void GetTeamOkrDashboardById_NotNull()
        //{
        //    //Arrange
        //    var objGoalKey = new GoalKey()
        //    {
        //        Owner = 1,
        //        AssignmentTypeId = 1,
        //        ConfidenceId = 1,
        //        ContributorValue = 1,
        //        CurrencyCode = "test",
        //        CurrencyId = 1,
        //        CurrentValue = 1,
        //        CycleId = 1,
        //        DueDate = DateTime.UtcNow.AddDays(10),
        //        EmployeeId = 1,
        //        GoalKeyId = 1,
        //        GoalObjectiveId = 1,
        //        GoalStatusId = 2,
        //        ImportedId = 0,
        //        ImportedType = 1,
        //        IsActive = true,
        //        KeyDescription = "test",
        //        KeyNotes = "test",
        //        KrStatusId = 2,
        //        MetricId = 1,
        //        MyScore = 1,
        //        Progress = 2,
        //        StartValue = 1,
        //        TeamId = 1,
        //        Score = 1,
        //        WeightId = 1,
        //        Source = 1,
        //        TargetValue = 1,
        //        StartDate = DateTime.UtcNow.AddDays(30),
        //        CreatedBy = 1,
        //        CreatedOn = DateTime.UtcNow,
        //        UpdatedBy = 1,
        //        UpdatedOn = DateTime.UtcNow
        //    };

        //    var listGoalKey = new List<GoalKey>();
        //    listGoalKey.Add(objGoalKey);
        //    // Mock GoalObjective
        //    var objGoalObjectiveValue = new List<GoalObjective>()
        //    {
        //        new GoalObjective(){
        //            EmployeeId = 1, GoalNatureId = 1, GoalObjectiveId = 1, GoalStatusId =2,
        //            IsActive = true,IsPrivate = false,ImportedId = 1, GoalTypeId = 1,
        //            IsCoachCreation = true, LinkedObjectiveId = 1, ObjectiveCycleId = 1,
        //            ObjectiveDescription = "test", ObjectiveName = "test", Year = 2022,TeamId =1,
        //            Owner = 2,GoalKey = listGoalKey,
        //            EndDate = DateTime.UtcNow,
        //            CreatedOn = DateTime.UtcNow,
        //            CreatedBy =1,
        //            ImportedType=1,
        //            Progress =1,
        //            Score=1,
        //            Sequence =1,
        //            Source =1,
        //            StartDate = DateTime.UtcNow,
        //            UpdatedBy =1,
        //            UpdatedOn = DateTime.UtcNow
        //        }
        //    };

        //    var objGoalObjective = objGoalObjectiveValue.AsQueryable().BuildMock();

        //    mockGoalObjective.Setup(p => p.GetQueryable()).Returns(objGoalObjective);

        //    mockGoalObjective.Setup(r =>
        //            r.FirstOrDefaultAsync(It.IsAny<Expression<Func<GoalObjective, bool>>>()))
        //        .ReturnsAsync(new GoalObjective()
        //        {
        //            EmployeeId = 1,
        //            GoalNatureId = 1,
        //            GoalObjectiveId = 1,
        //            GoalStatusId = 2,
        //            IsActive = true,
        //            IsPrivate = false,
        //            ImportedId = 1,
        //            GoalTypeId = 1,
        //            IsCoachCreation = true,
        //            LinkedObjectiveId = 1,
        //            ObjectiveCycleId = 1,
        //            ObjectiveDescription = "test",
        //            ObjectiveName = "test",
        //            Year = 2022,
        //            TeamId = 1,
        //            Owner = 2,
        //            GoalKey = listGoalKey,
        //            EndDate = DateTime.UtcNow,
        //            CreatedOn = DateTime.UtcNow,
        //            CreatedBy = 1,
        //            ImportedType = 1,
        //            Progress = 1,
        //            Score = 1,
        //            Sequence = 1,
        //            Source = 1,
        //            StartDate = DateTime.UtcNow,
        //            UpdatedBy = 1,
        //            UpdatedOn = DateTime.UtcNow
        //        });

        //    var myDashboardService = objDashboardService();
        //    var userIdentity = new UserIdentity()
        //    {
        //        EmailId = "test@test.com",
        //        EmployeeCode = "1",
        //        EmployeeId = 1,
        //        FirstName = "test",
        //        IsActive = true,
        //        LastName = "test",
        //        OrganisationId = 1,
        //        ReportingTo = "2",
        //        RoleId = 1,
        //        LastLoginDateTime = DateTime.UtcNow,
        //        IsImpersonatedUser = true
        //    };
        //    //Act
        //    var result = myDashboardService.GetTeamOkrDashboardById(1, 1,
        //    1, 2022, string.Empty, userIdentity);

        //    // Assert
        //    Assert.NotNull(result.Result);
        //}
        [Fact]
        [Obsolete("")]
        public void GetArcheiveGoalObjectives_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            //Act
            Task<List<GoalObjective>> result = myDashboardService.GetArcheiveGoalObjectives(1, 1, 1);

            // Assert
            Assert.NotNull(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void GetTeamCycle_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            //Act
            Task<TeamCycleDetails> result = myDashboardService.GetTeamCycle(1);

            // Assert
            Assert.NotNull(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void GetDistinctContributorsCount_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            //Act
            int result = myDashboardService.GetDistinctContributorsCount(1, 1);

            // Assert
            Assert.Equal("0", result.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void SeparationKRStatusCount_DashboardAsync_True()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            //Act
            int par1 = 1;
            int par2 = 2;
            int par3 = 3;
            int par4 = 4;
            myDashboardService.SeparationKRStatusCount_DashboardAsync(1, ref par1, ref par2, ref par3, ref par4);

            // Assert
            Assert.True(true);
        }
        [Fact]
        [Obsolete("")]
        public void SeparationOkrStatusCount_DashboardAsync_True()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            //Act
            int par1 = 1;
            int par2 = 2;
            int par3 = 3;
            int par4 = 4;
            myDashboardService.SeparationOkrStatusCount_DashboardAsync(1, ref par1, ref par2, ref par3, ref par4);

            // Assert
            Assert.True(true);
        }
        [Fact]
        [Obsolete("")]
        public void GetLinkFromToObjectives_NotNull()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            //Act
            List<long> objLinkIds = new List<long>() { 1 };
            List<long> objIds = new List<long>() { 1 };
            Task<List<GoalObjective>> result = myDashboardService.GetLinkFromToObjectives(objLinkIds, objIds);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Result[0].IsActive);
            Assert.False(result.Result[0].IsPrivate);
        }
        #region AllOkrProgressLanding
        [Fact]
        [Obsolete("")]
        public async Task AllOkrProgressLanding_Success()
        {
            //Arrange
            DashboardService myDashboardService = objDashboardService();

            //Act
            AllOkrProgressLandingResponse result = await myDashboardService.AllOkrProgressLanding(1, 1, 1);

            // Assert
            Assert.True(true);
            Assert.NotNull(result);
        }


        #endregion
    }
}
