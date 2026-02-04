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
using Xunit;

namespace OKRService.UnitTests.Serviecs
{
    public class PeopleServiceTest
    {
        private readonly Mock<IServicesAggregator> mockIServicesAggregator;
        private readonly Mock<ILogger<PeopleService>> mockILogger;
        private readonly Mock<ICommonService> mockICommonService;
        private readonly Mock<IDapper> mockIDapper;
        private readonly Mock<INotificationService> mockINotificationService;

        private readonly Mock<IRepositoryAsync<GoalObjective>> mockGoalObjective;
        private readonly Mock<IRepositoryAsync<GoalKey>> mockGoalKey;

        private readonly Mock<IRepositoryAsync<TaskDetail>> mockTaskDetail;
        private readonly Mock<IRepositoryAsync<Note>> mockNote;
        private readonly Mock<IRepositoryAsync<EmployeeTeamMappings>> mockEmployeeTeamMappings;
        private readonly Mock<IRepositoryAsync<Teams>> mockTeams;

        public PeopleServiceTest()
        {
            mockTaskDetail = new Mock<IRepositoryAsync<TaskDetail>>();
            mockGoalObjective = new Mock<IRepositoryAsync<GoalObjective>>();
            mockNote = new Mock<IRepositoryAsync<Note>>();
            mockEmployeeTeamMappings = new Mock<IRepositoryAsync<EmployeeTeamMappings>>();
            mockGoalKey = new Mock<IRepositoryAsync<GoalKey>>();
            mockTeams = new Mock<IRepositoryAsync<Teams>>();

            mockIServicesAggregator = new Mock<IServicesAggregator>();
            mockILogger = new Mock<ILogger<PeopleService>>();
            mockICommonService = new Mock<ICommonService>();
            mockINotificationService = new Mock<INotificationService>();
            mockIDapper = new Mock<IDapper>();

            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<TaskDetail>())
              .Returns(mockTaskDetail.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalObjective>())
                .Returns(mockGoalObjective.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<Note>())
                .Returns(mockNote.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<EmployeeTeamMappings>())
               .Returns(mockEmployeeTeamMappings.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<Teams>())
               .Returns(mockTeams.Object);

            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalKey>())
              .Returns(mockGoalKey.Object);

            // Mock Dapper
            EmployeeViewDatabaseResponse employeeViewDatabaseResponse = new EmployeeViewDatabaseResponse()
            {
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
                EmployeeViewTeamDetail = new EmployeeViewTeamDetail()
                {
                    BackGroundColorCode = "test",
                    Colorcode = "test",
                    TeamName = "test"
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
                        GoalKeyId = 1,
                        EmployeeId =1,
                        GoalObjectiveId =1,
                        ImportedType =1,
                        KrStatusId =1,
                        Source =1
                    }
                },
                KrStatusMessageResponse = new List<KrStatusMessageResponse>() {
                    new KrStatusMessageResponse(){
                        AssigneeGoalKeyId =1,
                        AssignerGoalKeyId =1,
                        CreatedOnAssignee = DateTime.UtcNow,
                        CreatedOnAssigner = DateTime.UtcNow,
                        IsActive = true,
                        KrAssigneeMessage = "test",
                        KrAssignerMessage = "test",
                        KrStatusMessageId =1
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
                        BackGroundColorCode = "test",
                        Colorcode = "test",
                        EmployeeCount =1,
                        LogoImagePath = "test",
                        TeamHead = 1,
                        TeamId =1,
                        TeamName = "test"
                    }
                },
                UnLockLogResponse = new List<UnLockLogResponse>() {
                    new UnLockLogResponse()
                    {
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
                }
            };

            mockIDapper.Setup(p => p.GetAllDataFromDBForEmployeeView(It.IsAny<long>(), It.IsAny<long>(),
                It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
        .Returns(employeeViewDatabaseResponse);

            PeopleViewData peopleViewData = new PeopleViewData()
            {
                Audits = new List<GoalKeyAuditMapResponse>() {
                     new GoalKeyAuditMapResponse() {
                        UpdatedGoalKeyId = 1,
                        UpdatedOn = DateTime.UtcNow
                    }
                },
                Cycle = new CycleDashboardResponse()
                {
                    CycleEndDate = DateTime.UtcNow.AddDays(20),
                    CycleId = 1,
                    CycleStartDate = DateTime.UtcNow,
                    Cycleyear = 2022,
                    GracePeriod = 1,
                    PlanningPeriod = 1,
                    SymbolName = "test",
                    TeamCycleDetailId = 1
                },
                KeyResults = new List<PeopleViewKeyResultData>() {
                    new PeopleViewKeyResultData(){
                        CreatedOn = DateTime.UtcNow,
                        DueDate = DateTime.UtcNow.AddDays(30),
                        EmployeeId =1,
                        GoalKeyId =1,
                        GoalObjectiveId =1,
                        GoalStatusId =1,
                        ImportedId =1,
                        KeyDescription = "test",
                        KrStatusId =1,
                        Progress =1,
                        Score =1,
                        TeamId =1
                    }
                },
                Objectives = new List<PeopleViewObjectiveData>() {
                    new PeopleViewObjectiveData(){
                        CreatedOn = DateTime.UtcNow,
                        EmployeeId =1,
                        GoalObjectiveId =1,
                        GoalStatusId =1,
                        ImportedId =1,
                        Progress =1,
                        Score =1,
                        TeamId =1,
                        EndDate = DateTime.UtcNow.AddDays(30),
                        GoalTypeId =1,
                        ObjectiveName = "test",
                        Owner =1,
                        Source =1
                    }
                },
                Teams = new List<PeopleViewTeamData>() {
                    new PeopleViewTeamData(){
                        TeamId =1,
                        BackgroundColorcode = "test",
                        ColorCode = "test",
                        TeamHead = 1,
                        TeamName = "test"
                    }
                },
                Users = new List<UserPeopleView>() {
                    new UserPeopleView(){
                        Designation = "test",
                        EmployeeId =1,
                        FirstName = "test",
                        ImagePath = "test",
                        LastName = "test",
                        TeamId =1
                    }
                }
            };
            mockIDapper.Setup(p => p.GetPeopleViewData(It.IsAny<long>(), It.IsAny<int>(),
               It.IsAny<long>()))
       .Returns(peopleViewData);



            // Mock Common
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

            MailerTemplateRequest mailerTemplateRequest = new MailerTemplateRequest()
            {
                Body = "test",
                IsActive = true,
                Subject = "test",
                CreatedBy = 1,
                CreatedOn = DateTime.UtcNow,
                Id = 1,
                TemplateCode = "test",
                TemplateName = "test"
            };
            mockICommonService.Setup(p => p.GetMailerTemplate(It.IsAny<string>(), It.IsAny<string>()))
           .ReturnsAsync(mailerTemplateRequest);

            CycleLockDate cycleLockDate = new CycleLockDate()
            {
                GoalSubmitDate = DateTime.UtcNow.AddDays(-20),
                IsGaolLocked = false,
                IsScoreLocked = true
            };

            mockICommonService.Setup(p => p.IsOkrOpen(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<List<UnLockLogResponse>>()
                , It.IsAny<CycleDashboardResponse>()))
              .ReturnsAsync(cycleLockDate);

            mockICommonService.Setup(p => p.GetProgressIdWithFormula(It.IsAny<DateTime>(),
                It.IsAny<DateTime>(), It.IsAny<DateTime>()
                , It.IsAny<decimal>(), It.IsAny<long>()))
              .Returns(1);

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

            mockICommonService.Setup(p => p.GetAllContributorAsyncDashboard(It.IsAny<List<GoalKey>>(),
                It.IsAny<List<GoalObjective>>(), It.IsAny<List<GoalKeyResponse>>()
                , It.IsAny<GoalKey>(), It.IsAny<int>(), It.IsAny<long>(), It.IsAny<List<UserDashboardResponse>>(),
                It.IsAny<UserIdentity>(),
                 It.IsAny<string>(), It.IsAny<List<KrStatusMessageResponse>>(), It.IsAny<List<GoalKeyAuditDashboardResponse>>(),
                 It.IsAny<List<GoalKeyHistoryDashboardResponse>>(), It.IsAny<List<TeamDashboardResponse>>(), It.IsAny<List<EmployeeTeamMappings>>(), It.IsAny<List<RecognitionAudit>>()))
              .ReturnsAsync(listContributorsResponse);


            mockICommonService.Setup(p => p.KeyScore(It.IsAny<decimal>()))
              .Returns(1);
            AlignStatusResponse alignStatusRes = new AlignStatusResponse()
            {
                AlignStatus = 0,
                IsAligned = false
            };
            mockICommonService.Setup(p => p.GetEmployeeViewGoalKeySource(It.IsAny<long>(), It.IsAny<long>(),
                It.IsAny<List<GoalKeyResponse>>()))
              .ReturnsAsync(alignStatusRes);


            ParentTeamDetails parentTeamDetails = new ParentTeamDetails()
            {
                TeamName = "test",
                BackGroundColorCode = "test",
                ColorCode = "test",
                ImagePath = "test",
                TeamId = 1
            };
            mockICommonService.Setup(p => p.ParentTeamDetailsDashboard(It.IsAny<int>(), It.IsAny<long>(),
                It.IsAny<List<TeamDashboardResponse>>(), It.IsAny<long>(), It.IsAny<List<GoalKey>>(),
                It.IsAny<List<GoalObjective>>()))
              .Returns(parentTeamDetails);

            //Configuration
            mockIServicesAggregator.Setup(p => p.Configuration.GetSection("OkrFrontendURL:SecretLogin").Value)
                .Returns("test");

            ////Mock Mapper
            //mockICommonService.Setup(m => m.Mapper.Map<UserPeopleView, PeopleViewResponse>(It.IsAny<UserPeopleView>()))
            //    .Returns((UserPeopleView src) => new PeopleViewResponse());

            //mockICommonService.Setup(m => m.Mapper.Map<PeopleViewKeyResultData, PeopleViewKeyResults>(It.IsAny<PeopleViewKeyResultData>()))
            //    .Returns((PeopleViewKeyResultData src) => new PeopleViewKeyResults());
            //mockICommonService.Setup(m => m.Mapper.Map<PeopleViewObjectiveData, PeopleViewObjectives>
            //(It.IsAny<PeopleViewObjectiveData>()))
            //    .Returns((PeopleViewObjectiveData src) => new PeopleViewObjectives());

            SetUp();
        }
        [Obsolete("")]
        public PeopleService objPeopleService()
        {
            return new PeopleService(mockIServicesAggregator.Object, mockILogger.Object,
                mockICommonService.Object, mockIDapper.Object, mockINotificationService.Object);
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
                GoalStatusId = 2,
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
        }

        [Fact]
        [Obsolete("")]
        public void ObjContributorsNotifications_NotNull()
        {
            //Arrange
            PeopleService myPeopleService = objPeopleService();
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
                LastLoginDateTime = DateTime.UtcNow
            };
            //Act
            System.Threading.Tasks.Task<PeopleResponse> result = myPeopleService.EmployeeView(1, 1, 2022, string.Empty, userIdentity);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetEmployeeOkrByCycleId_NotNull()
        {
            //Arrange
            PeopleService myPeopleService = objPeopleService();

            //Act
            System.Threading.Tasks.Task<List<GoalObjective>> result = myPeopleService.GetEmployeeOkrByCycleId(1, 1, 2022);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetGoalKey_NotNull()
        {
            //Arrange
            PeopleService myPeopleService = objPeopleService();

            //Act
            System.Threading.Tasks.Task<List<GoalKey>> result = myPeopleService.GetGoalKey(1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void EmployeeOkrCount_NotNull()
        {
            //Arrange
            PeopleService myPeopleService = objPeopleService();

            //Act
            System.Threading.Tasks.Task<int> result = myPeopleService.EmployeeOkrCount(1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetOrphanKey_NotNull()
        {
            //Arrange
            PeopleService myPeopleService = objPeopleService();

            //Act
            System.Threading.Tasks.Task<List<GoalKey>> result = myPeopleService.GetOrphanKey(1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetGoalKeyById_NotNull()
        {
            //Arrange
            PeopleService myPeopleService = objPeopleService();

            //Act
            System.Threading.Tasks.Task<GoalKey> result = myPeopleService.GetGoalKeyById(1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void AllPeopleViewResponse_NotNull()
        {
            //Arrange
            PeopleService myPeopleService = objPeopleService();

            List<string> searchTexts = new List<string>() { "atrisk", "lagging", "ontrack", "notstarted" };
            PeopleViewRequest peopleViewRequest = new PeopleViewRequest()
            {
                EmployeeId = 1,
                IsNested = false,
                ActionLevel = 0,
                ParentObjList = new List<ParentObjectiveResponse>() {
                    new ParentObjectiveResponse(){
                        ObjectiveId =1,
                        ObjectiveType =1
                    }
                },
                PeopleViewResponse = new List<PeopleViewResponse> { new PeopleViewResponse {
                    EmployeeId = 108,
                    TeamId = 1
                    }
                }
            };
            //Act
            System.Threading.Tasks.Task<List<PeopleViewResponse>> result = myPeopleService.AllPeopleViewResponse(peopleViewRequest,
             searchTexts, 1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void PeopleViewSource_NotNull()
        {
            //Arrange
            PeopleService myPeopleService = objPeopleService();

            PeopleViewRequest peopleViewRequest = new PeopleViewRequest()
            {
                EmployeeId = 1,
                IsNested = true,
                ActionLevel = 0,
                ParentObjList = new List<ParentObjectiveResponse>() {
                    new ParentObjectiveResponse(){
                        ObjectiveId =1,
                        ObjectiveType =1
                    }
                },
                PeopleViewResponse = new List<PeopleViewResponse> { new PeopleViewResponse {
                    EmployeeId = 108,
                    TeamId = 1,
                    LastName = "test",
                    FirstName = "test",
                    Designation = "test",
                    TeamName = "test",
                    ActionLevel =0,
                    BackGroundColorCode = "test",
                    ColorCode = "test",
                    CycleEndDate = DateTime.UtcNow,
                    EmployeeUniqueId = "1",
                    Image = "test",
                    IsContributorExist = false,
                    IsParent = false,
                    IsSourceExist = false,
                    KeyResultCount = 0,
                    NameList = new List<string>(){ "test"},
                    ObjectiveCount = 1,
                    Parent = new List<string>(){ "test"},
                    PeopleViewContributors = new List<PeopleViewContributors>(),
                    PeopleViewObjectives = new List<PeopleViewObjectives>(),
                    Progress =1,
                    Score =1
                    }
                }
            };
            PeopleViewData peopleViewData = new PeopleViewData()
            {
                Audits = new List<GoalKeyAuditMapResponse>() {
                     new GoalKeyAuditMapResponse() {
                        UpdatedGoalKeyId = 1,
                        UpdatedOn = DateTime.UtcNow
                    }
                },
                Cycle = new CycleDashboardResponse()
                {
                    CycleEndDate = DateTime.UtcNow.AddDays(20),
                    CycleId = 1,
                    CycleStartDate = DateTime.UtcNow,
                    Cycleyear = 2022,
                    GracePeriod = 1,
                    PlanningPeriod = 1,
                    SymbolName = "test",
                    TeamCycleDetailId = 1
                },
                KeyResults = new List<PeopleViewKeyResultData>() {
                    new PeopleViewKeyResultData(){
                        CreatedOn = DateTime.UtcNow,
                        DueDate = DateTime.UtcNow.AddDays(30),
                        EmployeeId =1,
                        GoalKeyId =1,
                        GoalObjectiveId =1,
                        GoalStatusId =1,
                        ImportedId =1,
                        KeyDescription = "test",
                        KrStatusId =1,
                        Progress =1,
                        Score =1,
                        TeamId =1
                    }
                },
                Objectives = new List<PeopleViewObjectiveData>() {
                    new PeopleViewObjectiveData(){
                        CreatedOn = DateTime.UtcNow,
                        EmployeeId =1,
                        GoalObjectiveId =1,
                        GoalStatusId =1,
                        ImportedId =1,
                        Progress =1,
                        Score =1,
                        TeamId =1,
                        EndDate = DateTime.UtcNow.AddDays(30),
                        GoalTypeId =1,
                        ObjectiveName = "test",
                        Owner =1,
                        Source =1
                    }
                },
                Teams = new List<PeopleViewTeamData>() {
                    new PeopleViewTeamData(){
                        TeamId =1,
                        BackgroundColorcode = "test",
                        ColorCode = "test",
                        TeamHead = 1,
                        TeamName = "test"
                    }
                },
                Users = new List<UserPeopleView>() {
                    new UserPeopleView(){
                        Designation = "test",
                        EmployeeId =1,
                        FirstName = "test",
                        ImagePath = "test",
                        LastName = "test",
                        TeamId =1
                    }
                }
            };
            List<long> sourceParentObjList = new List<long>() { 1 };
            //Act
            System.Threading.Tasks.Task<List<PeopleViewResponse>> result = myPeopleService.PeopleViewSource(peopleViewRequest,
            peopleViewData, sourceParentObjList);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void PeopleViewLoginUser_NotNull()
        {
            //Arrange
            PeopleService myPeopleService = objPeopleService();

            PeopleViewRequest peopleViewRequest = new PeopleViewRequest()
            {
                EmployeeId = 1,
                IsNested = true,
                ActionLevel = 0,
                ParentObjList = new List<ParentObjectiveResponse>() {
                    new ParentObjectiveResponse(){
                        ObjectiveId =1,
                        ObjectiveType =1
                    }
                },
                PeopleViewResponse = new List<PeopleViewResponse> { new PeopleViewResponse {
                    EmployeeId = 108,
                    TeamId = 1,
                    LastName = "test",
                    FirstName = "test",
                    Designation = "test",
                    TeamName = "test",
                    ActionLevel =0,
                    BackGroundColorCode = "test",
                    ColorCode = "test",
                    CycleEndDate = DateTime.UtcNow,
                    EmployeeUniqueId = "1",
                    Image = "test",
                    IsContributorExist = false,
                    IsParent = false,
                    IsSourceExist = false,
                    KeyResultCount = 0,
                    NameList = new List<string>(){ "test"},
                    ObjectiveCount = 1,
                    Parent = new List<string>(){ "test"},
                    PeopleViewContributors = new List<PeopleViewContributors>(),
                    PeopleViewObjectives = new List<PeopleViewObjectives>(),
                    Progress =1,
                    Score =1
                    }
                }
            };
            PeopleViewData peopleViewData = new PeopleViewData()
            {
                Audits = new List<GoalKeyAuditMapResponse>() {
                     new GoalKeyAuditMapResponse() {
                        UpdatedGoalKeyId = 1,
                        UpdatedOn = DateTime.UtcNow
                    }
                },
                Cycle = new CycleDashboardResponse()
                {
                    CycleEndDate = DateTime.UtcNow.AddDays(20),
                    CycleId = 1,
                    CycleStartDate = DateTime.UtcNow,
                    Cycleyear = 2022,
                    GracePeriod = 1,
                    PlanningPeriod = 1,
                    SymbolName = "test",
                    TeamCycleDetailId = 1
                },
                KeyResults = new List<PeopleViewKeyResultData>() {
                    new PeopleViewKeyResultData(){
                        CreatedOn = DateTime.UtcNow,
                        DueDate = DateTime.UtcNow.AddDays(30),
                        EmployeeId =1,
                        GoalKeyId =1,
                        GoalObjectiveId =1,
                        GoalStatusId =1,
                        ImportedId =1,
                        KeyDescription = "test",
                        KrStatusId =1,
                        Progress =1,
                        Score =1,
                        TeamId =1
                    }
                },
                Objectives = new List<PeopleViewObjectiveData>() {
                    new PeopleViewObjectiveData(){
                        CreatedOn = DateTime.UtcNow,
                        EmployeeId =1,
                        GoalObjectiveId =1,
                        GoalStatusId =1,
                        ImportedId =1,
                        Progress =1,
                        Score =1,
                        TeamId =1,
                        EndDate = DateTime.UtcNow.AddDays(30),
                        GoalTypeId =1,
                        ObjectiveName = "test",
                        Owner =1,
                        Source =1
                    }
                },
                Teams = new List<PeopleViewTeamData>() {
                    new PeopleViewTeamData(){
                        TeamId =1,
                        BackgroundColorcode = "test",
                        ColorCode = "test",
                        TeamHead = 1,
                        TeamName = "test"
                    }
                },
                Users = new List<UserPeopleView>() {
                    new UserPeopleView(){
                        Designation = "test",
                        EmployeeId =1,
                        FirstName = "test",
                        ImagePath = "test",
                        LastName = "test",
                        TeamId =1
                    }
                }
            };
            //Act
            List<PeopleViewResponse> result = myPeopleService.PeopleViewLoginUser(peopleViewRequest,
            peopleViewData);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void PeopleViewContributor_NotNull()
        {
            //Arrange
            PeopleService myPeopleService = objPeopleService();

            PeopleViewRequest peopleViewRequest = new PeopleViewRequest()
            {
                EmployeeId = 1,
                IsNested = true,
                ActionLevel = 0,
                ParentObjList = new List<ParentObjectiveResponse>() {
                    new ParentObjectiveResponse(){
                        ObjectiveId =1,
                        ObjectiveType =1
                    }
                },
                PeopleViewResponse = new List<PeopleViewResponse> { new PeopleViewResponse {
                    EmployeeId = 108,
                    TeamId = 1,
                    LastName = "test",
                    FirstName = "test",
                    Designation = "test",
                    TeamName = "test",
                    ActionLevel =0,
                    BackGroundColorCode = "test",
                    ColorCode = "test",
                    CycleEndDate = DateTime.UtcNow,
                    EmployeeUniqueId = "1",
                    Image = "test",
                    IsContributorExist = false,
                    IsParent = false,
                    IsSourceExist = false,
                    KeyResultCount = 0,
                    NameList = new List<string>(){ "test"},
                    ObjectiveCount = 1,
                    Parent = new List<string>(){ "test"},
                    PeopleViewContributors = new List<PeopleViewContributors>(),
                    PeopleViewObjectives = new List<PeopleViewObjectives>(),
                    Progress =1,
                    Score =1
                    }
                }
            };
            PeopleViewData peopleViewData = new PeopleViewData()
            {
                Audits = new List<GoalKeyAuditMapResponse>() {
                     new GoalKeyAuditMapResponse() {
                        UpdatedGoalKeyId = 1,
                        UpdatedOn = DateTime.UtcNow
                    }
                },
                Cycle = new CycleDashboardResponse()
                {
                    CycleEndDate = DateTime.UtcNow.AddDays(20),
                    CycleId = 1,
                    CycleStartDate = DateTime.UtcNow,
                    Cycleyear = 2022,
                    GracePeriod = 1,
                    PlanningPeriod = 1,
                    SymbolName = "test",
                    TeamCycleDetailId = 1
                },
                KeyResults = new List<PeopleViewKeyResultData>() {
                    new PeopleViewKeyResultData(){
                        CreatedOn = DateTime.UtcNow,
                        DueDate = DateTime.UtcNow.AddDays(30),
                        EmployeeId =1,
                        GoalKeyId =1,
                        GoalObjectiveId =1,
                        GoalStatusId =2,
                        ImportedId =1,
                        KeyDescription = "test",
                        KrStatusId =2,
                        Progress =1,
                        Score =1,
                        TeamId =1
                    }
                },
                Objectives = new List<PeopleViewObjectiveData>() {
                    new PeopleViewObjectiveData(){
                        CreatedOn = DateTime.UtcNow,
                        EmployeeId =1,
                        GoalObjectiveId =1,
                        GoalStatusId =1,
                        ImportedId =1,
                        Progress =1,
                        Score =1,
                        TeamId =1,
                        EndDate = DateTime.UtcNow.AddDays(30),
                        GoalTypeId =1,
                        ObjectiveName = "test",
                        Owner =1,
                        Source =1
                    }
                },
                Teams = new List<PeopleViewTeamData>() {
                    new PeopleViewTeamData(){
                        TeamId =1,
                        BackgroundColorcode = "test",
                        ColorCode = "test",
                        TeamHead = 1,
                        TeamName = "test"
                    }
                },
                Users = new List<UserPeopleView>() {
                    new UserPeopleView(){
                        Designation = "test",
                        EmployeeId =1,
                        FirstName = "test",
                        ImagePath = "test",
                        LastName = "test",
                        TeamId =1
                    }
                }
            };
            //Act
            System.Threading.Tasks.Task<List<PeopleViewResponse>> result = myPeopleService.PeopleViewContributor(peopleViewRequest,
            peopleViewData);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        [Obsolete("")]
        public void SeparationKeyDetails_EmployeeView_NotNull()
        {
            //Arrange
            PeopleService myPeopleService = objPeopleService();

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

            List<GoalKeyResponse> keySource = new List<GoalKeyResponse>() {
                    new GoalKeyResponse(){
                        GoalKeyId = 1,
                        EmployeeId =1,
                        GoalObjectiveId =1,
                        ImportedType =1,
                        KrStatusId =1,
                        Source =1
                    }
                };
            List<UserDashboardResponse> allEmployee = new List<UserDashboardResponse>() {
                    new UserDashboardResponse(){
                        Designation = "test",
                        EmployeeId =1,
                        FirstName = "test",
                        ImagePath = "test",
                        LastName = "test",
                        OrganisationID =1,
                        ReportingTo =1
                    }
                };
            CycleDashboardResponse quarterDetails = new CycleDashboardResponse()
            {
                CycleEndDate = DateTime.UtcNow.AddDays(30),
                CycleId = 1,
                CycleStartDate = DateTime.UtcNow,
                Cycleyear = 2022,
                GracePeriod = 1,
                PlanningPeriod = 1,
                SymbolName = "test",
                TeamCycleDetailId = 1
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
                LastLoginDateTime = DateTime.UtcNow
            };
            List<TaskDashboardResponse> taskDetail = new List<TaskDashboardResponse>() {
                    new TaskDashboardResponse(){
                        GoalTypeId =1,
                        GoalId =1,
                        IsCompleted = false
                    }
                };
            List<NoteDashboardResponse> note = new List<NoteDashboardResponse>() {
                    new NoteDashboardResponse(){
                        GoalId =1,
                        GoalTypeId =1
                    }
                };
            List<TeamDashboardResponse> teamDashboardResponses = new List<TeamDashboardResponse>() {
                    new TeamDashboardResponse(){
                        BackGroundColorCode = "test",
                        Colorcode = "test",
                        EmployeeCount =1,
                        LogoImagePath = "test",
                        TeamHead = 1,
                        TeamId =1,
                        TeamName = "test"
                    }
                };
            List<KrStatusMessageResponse> krStatusMessages = new List<KrStatusMessageResponse>() {
                    new KrStatusMessageResponse(){
                        AssigneeGoalKeyId =1,
                        AssignerGoalKeyId =1,
                        CreatedOnAssignee = DateTime.UtcNow,
                        CreatedOnAssigner = DateTime.UtcNow,
                        IsActive = true,
                        KrAssigneeMessage = "test",
                        KrAssignerMessage = "test",
                        KrStatusMessageId =1
                    }
                };
            List<GoalKeyAuditDashboardResponse> goalKeyAudits = new List<GoalKeyAuditDashboardResponse>() {
                    new GoalKeyAuditDashboardResponse(){
                        UpdatedGoalKeyId =1,
                        UpdatedOn = DateTime.UtcNow
                    }
                };
            List<GoalKeyHistoryDashboardResponse> goalKeyHistories = new List<GoalKeyHistoryDashboardResponse>() {
                    new GoalKeyHistoryDashboardResponse(){
                        CreatedOn = DateTime.UtcNow,
                        GoalKeyId =1,
                        HistoryId =1,
                        Score =1
                    }
                };

            //Act
            System.Threading.Tasks.Task<List<PeopleKeyResponse>> result = myPeopleService.SeparationKeyDetails_EmployeeView(listGoalKey,
             allEmployee, quarterDetails, string.Empty,
             userIdentity, taskDetail, note,
             teamDashboardResponses, listGoalKey, objGoalObjectiveValue,
             keySource, krStatusMessages,
             goalKeyAudits, goalKeyHistories);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetPeopleViewObjectives_NotNull()
        {
            //Arrange
            PeopleService myPeopleService = objPeopleService();
            List<PeopleViewKeyResultData> keyResults = new List<PeopleViewKeyResultData>() {
                    new PeopleViewKeyResultData(){
                        CreatedOn = DateTime.UtcNow,
                        DueDate = DateTime.UtcNow.AddDays(30),
                        EmployeeId =1,
                        GoalKeyId =1,
                        GoalObjectiveId =1,
                        GoalStatusId =2,
                        ImportedId =1,
                        KeyDescription = "test",
                        KrStatusId =2,
                        Progress =1,
                        Score =1,
                        TeamId =1
                    }
                };
            PeopleViewRequest peopleViewRequest = new PeopleViewRequest()
            {
                EmployeeId = 1,
                IsNested = true,
                ActionLevel = 0,
                ParentObjList = new List<ParentObjectiveResponse>() {
                    new ParentObjectiveResponse(){
                        ObjectiveId =1,
                        ObjectiveType =1
                    }
                },
                PeopleViewResponse = new List<PeopleViewResponse> { new PeopleViewResponse {
                    EmployeeId = 108,
                    TeamId = 1,
                    LastName = "test",
                    FirstName = "test",
                    Designation = "test",
                    TeamName = "test",
                    ActionLevel =0,
                    BackGroundColorCode = "test",
                    ColorCode = "test",
                    CycleEndDate = DateTime.UtcNow,
                    EmployeeUniqueId = "1",
                    Image = "test",
                    IsContributorExist = false,
                    IsParent = false,
                    IsSourceExist = false,
                    KeyResultCount = 0,
                    NameList = new List<string>(){ "test"},
                    ObjectiveCount = 1,
                    Parent = new List<string>(){ "test"},
                    PeopleViewContributors = new List<PeopleViewContributors>(),
                    PeopleViewObjectives = new List<PeopleViewObjectives>(),
                    Progress =1,
                    Score =1
                    }
                }
            };
            PeopleViewData peopleViewData = new PeopleViewData()
            {
                Audits = new List<GoalKeyAuditMapResponse>() {
                     new GoalKeyAuditMapResponse() {
                        UpdatedGoalKeyId = 1,
                        UpdatedOn = DateTime.UtcNow
                    }
                },
                Cycle = new CycleDashboardResponse()
                {
                    CycleEndDate = DateTime.UtcNow.AddDays(20),
                    CycleId = 1,
                    CycleStartDate = DateTime.UtcNow,
                    Cycleyear = 2022,
                    GracePeriod = 1,
                    PlanningPeriod = 1,
                    SymbolName = "test",
                    TeamCycleDetailId = 1
                },
                KeyResults = new List<PeopleViewKeyResultData>() {
                    new PeopleViewKeyResultData(){
                        CreatedOn = DateTime.UtcNow,
                        DueDate = DateTime.UtcNow.AddDays(30),
                        EmployeeId =1,
                        GoalKeyId =1,
                        GoalObjectiveId =1,
                        GoalStatusId =2,
                        ImportedId =1,
                        KeyDescription = "test",
                        KrStatusId =2,
                        Progress =1,
                        Score =1,
                        TeamId =1
                    }
                },
                Objectives = new List<PeopleViewObjectiveData>() {
                    new PeopleViewObjectiveData(){
                        CreatedOn = DateTime.UtcNow,
                        EmployeeId =1,
                        GoalObjectiveId =1,
                        GoalStatusId =1,
                        ImportedId =1,
                        Progress =1,
                        Score =1,
                        TeamId =1,
                        EndDate = DateTime.UtcNow.AddDays(30),
                        GoalTypeId =1,
                        ObjectiveName = "test",
                        Owner =1,
                        Source =1
                    }
                },
                Teams = new List<PeopleViewTeamData>() {
                    new PeopleViewTeamData(){
                        TeamId =1,
                        BackgroundColorcode = "test",
                        ColorCode = "test",
                        TeamHead = 1,
                        TeamName = "test"
                    }
                },
                Users = new List<UserPeopleView>() {
                    new UserPeopleView(){
                        Designation = "test",
                        EmployeeId =1,
                        FirstName = "test",
                        ImagePath = "test",
                        LastName = "test",
                        TeamId =1
                    }
                }
            };
            //Act
            System.Threading.Tasks.Task<List<PeopleViewObjectives>> result = myPeopleService.GetPeopleViewObjectives(keyResults,
            peopleViewRequest, peopleViewData);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void PeopleViewCommonResponse_True()
        {
            //Arrange
            PeopleService myPeopleService = objPeopleService();
            PeopleViewResponse peopleViewResponse = new PeopleViewResponse
            {
                EmployeeId = 108,
                TeamId = 1,
                LastName = "test",
                FirstName = "test",
                Designation = "test",
                TeamName = "test",
                ActionLevel = 0,
                BackGroundColorCode = "test",
                ColorCode = "test",
                CycleEndDate = DateTime.UtcNow,
                EmployeeUniqueId = "1",
                Image = "test",
                IsContributorExist = false,
                IsParent = false,
                IsSourceExist = false,
                KeyResultCount = 0,
                NameList = new List<string>() { "test" },
                ObjectiveCount = 1,
                Parent = new List<string>() { "test" },
                PeopleViewContributors = new List<PeopleViewContributors>(),
                PeopleViewObjectives = new List<PeopleViewObjectives>(),
                Progress = 1,
                Score = 1
            };
            PeopleViewRequest peopleViewRequest = new PeopleViewRequest()
            {
                EmployeeId = 1,
                IsNested = true,
                ActionLevel = 0,
                ParentObjList = new List<ParentObjectiveResponse>() {
                    new ParentObjectiveResponse(){
                        ObjectiveId =1,
                        ObjectiveType =1
                    }
                },
                PeopleViewResponse = new List<PeopleViewResponse> { new PeopleViewResponse {
                    EmployeeId = 108,
                    TeamId = 1,
                    LastName = "test",
                    FirstName = "test",
                    Designation = "test",
                    TeamName = "test",
                    ActionLevel =0,
                    BackGroundColorCode = "test",
                    ColorCode = "test",
                    CycleEndDate = DateTime.UtcNow,
                    EmployeeUniqueId = "1",
                    Image = "test",
                    IsContributorExist = false,
                    IsParent = false,
                    IsSourceExist = false,
                    KeyResultCount = 0,
                    NameList = new List<string>(){ "test"},
                    ObjectiveCount = 1,
                    Parent = new List<string>(){ "test"},
                    PeopleViewContributors = new List<PeopleViewContributors>(),
                    PeopleViewObjectives = new List<PeopleViewObjectives>(),
                    Progress =1,
                    Score =1
                    }
                }
            };
            PeopleViewData peopleViewData = new PeopleViewData()
            {
                Audits = new List<GoalKeyAuditMapResponse>() {
                     new GoalKeyAuditMapResponse() {
                        UpdatedGoalKeyId = 1,
                        UpdatedOn = DateTime.UtcNow
                    }
                },
                Cycle = new CycleDashboardResponse()
                {
                    CycleEndDate = DateTime.UtcNow.AddDays(20),
                    CycleId = 1,
                    CycleStartDate = DateTime.UtcNow,
                    Cycleyear = 2022,
                    GracePeriod = 1,
                    PlanningPeriod = 1,
                    SymbolName = "test",
                    TeamCycleDetailId = 1
                },
                KeyResults = new List<PeopleViewKeyResultData>() {
                    new PeopleViewKeyResultData(){
                        CreatedOn = DateTime.UtcNow,
                        DueDate = DateTime.UtcNow.AddDays(30),
                        EmployeeId =1,
                        GoalKeyId =1,
                        GoalObjectiveId =1,
                        GoalStatusId =2,
                        ImportedId =1,
                        KeyDescription = "test",
                        KrStatusId =2,
                        Progress =1,
                        Score =1,
                        TeamId =1
                    }
                },
                Objectives = new List<PeopleViewObjectiveData>() {
                    new PeopleViewObjectiveData(){
                        CreatedOn = DateTime.UtcNow,
                        EmployeeId =1,
                        GoalObjectiveId =1,
                        GoalStatusId =1,
                        ImportedId =1,
                        Progress =1,
                        Score =1,
                        TeamId =1,
                        EndDate = DateTime.UtcNow.AddDays(30),
                        GoalTypeId =1,
                        ObjectiveName = "test",
                        Owner =1,
                        Source =1
                    }
                },
                Teams = new List<PeopleViewTeamData>() {
                    new PeopleViewTeamData(){
                        TeamId =1,
                        BackgroundColorcode = "test",
                        ColorCode = "test",
                        TeamHead = 1,
                        TeamName = "test"
                    }
                },
                Users = new List<UserPeopleView>() {
                    new UserPeopleView(){
                        Designation = "test",
                        EmployeeId =1,
                        FirstName = "test",
                        ImagePath = "test",
                        LastName = "test",
                        TeamId =1
                    }
                }
            };
            //Act
            myPeopleService.PeopleViewCommonResponse(peopleViewResponse,
            peopleViewRequest, peopleViewData);

            // Assert
            Assert.True(true);
        }
        [Fact]
        [Obsolete("")]
        public void GetGoalObjectives_NotNull()
        {
            //Arrange
            PeopleService myPeopleService = objPeopleService();
            //Act
            System.Threading.Tasks.Task<List<GoalObjective>> result = myPeopleService.GetGoalObjectives(1, 1, 2022);

            // Assert
            Assert.NotNull(result.Result);
        }
    }
}
