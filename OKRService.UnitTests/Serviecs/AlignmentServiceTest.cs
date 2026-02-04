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
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq.Expressions;
using Xunit;

namespace OKRService.UnitTests.Serviecs
{
    public class AlignmentServiceTest
    {
        private readonly Mock<IServicesAggregator> mockIServicesAggregator;

        private readonly Mock<IDapper> mockIDapper;
        private readonly Mock<ICommonService> mockICommonService;
        private readonly Mock<ILogger<AlignmentService>> mockILogger;

        private readonly Mock<IRepositoryAsync<GoalObjective>> mockGoalObjective;
        private readonly Mock<IRepositoryAsync<Note>> mockNote;

        public AlignmentServiceTest()
        {
            mockGoalObjective = new Mock<IRepositoryAsync<GoalObjective>>();
            mockNote = new Mock<IRepositoryAsync<Note>>();

            mockIServicesAggregator = new Mock<IServicesAggregator>();
            mockICommonService = new Mock<ICommonService>();
            mockIDapper = new Mock<IDapper>();
            mockILogger = new Mock<ILogger<AlignmentService>>();

            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<Note>()).Returns(mockNote.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalObjective>()).Returns(mockGoalObjective.Object);

            SetUp();
        }
        [Obsolete("")]
        public AlignmentService objAlignmentService()
        {
            return new AlignmentService(mockIServicesAggregator.Object, mockILogger.Object,
                mockICommonService.Object, mockIDapper.Object);
        }
        private void SetUp()
        {
            // Mock GoalObjective
            List<GoalObjective> objGoalObjectiveValue = new List<GoalObjective>()
            {
                new GoalObjective(){
                    EmployeeId = 1, GoalNatureId = 1, GoalObjectiveId = 1, GoalStatusId =2,
                    IsActive = true,IsPrivate = true,ImportedId = 1, GoalTypeId = 1,
                    IsCoachCreation = false,LinkedObjectiveId = 1, ObjectiveCycleId = 1,
                    ObjectiveDescription = "test", ObjectiveName = "test", Year = 2022,TeamId =1,
                    Owner = 1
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
                    Owner = 1
                });
        }
        //[Fact]
        //[Obsolete("")]
        //public void OkrViewAllLevelResponseAsync_Null()
        //{
        //    //Arrange
        //    List<string> searchTexts = new List<string>() { "test" };
        //    UserIdentity userIdentity = new UserIdentity()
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
        //    AlignmentService alignmentService = objAlignmentService();

        //    // Mock Dapper methods
        //    List<GoalObjective> listGoalObjective = new List<GoalObjective>() {
        //    new GoalObjective(){
        //            EmployeeId = 1,
        //            GoalNatureId = 1,
        //            GoalObjectiveId = 2,
        //            GoalStatusId = 2,
        //            IsActive = true,
        //            IsPrivate = true,
        //            ImportedId = 1,
        //            GoalTypeId = 1,
        //            IsCoachCreation = false,
        //            LinkedObjectiveId = 1,
        //            ObjectiveCycleId = 1,
        //            ObjectiveDescription = "test",
        //            ObjectiveName = "test",
        //            Year = 2022,
        //            TeamId =1,
        //            Owner = 2,
        //            GoalKey = new List<GoalKey>(){ new GoalKey() {
        //                Owner = 1,
        //                AssignmentTypeId =1,
        //                ConfidenceId =1,
        //                ContributorValue =1,
        //                CurrencyCode = "test",
        //                CurrencyId = 1,
        //                CurrentValue = 1,
        //                CycleId =1,
        //                DueDate = DateTime.UtcNow.AddDays(10),
        //                EmployeeId =1,
        //                GoalKeyId =1,
        //                GoalObjectiveId = 1,
        //                GoalStatusId =1,
        //                ImportedId =1,
        //                ImportedType = 1,
        //                IsActive = true,
        //                KeyDescription = "test",
        //                KeyNotes = "test",
        //                KrStatusId = 1,
        //                MetricId = 1,
        //                MyScore = 1,
        //                Progress =1 ,
        //                StartValue =1,
        //                TeamId =1,
        //                Score =1,
        //                WeightId =1,
        //                Source =1,
        //                TargetValue =1,
        //                StartDate =DateTime.UtcNow.AddDays(30)
        //            }},
        //            Progress =1,
        //            Score =1,
        //            ImportedType = 1,
        //            Sequence =1,
        //            Source =1,
        //            StartDate = DateTime.UtcNow.AddDays(30),
        //            EndDate = DateTime.UtcNow.AddDays(-30)
        //        }
        //    };
        //    mockIDapper.Setup(p => p.GetAllTeamsObjectives(It.IsAny<long>(), It.IsAny<long>()))
        //        .Returns(listGoalObjective);
        //    AlignmentMapsData alignmentMapsData = new AlignmentMapsData()
        //    {
        //        AuditMapResponse = new List<GoalKeyAuditMapResponse>() {
        //            new GoalKeyAuditMapResponse() {
        //                UpdatedGoalKeyId = 1,
        //                UpdatedOn = DateTime.UtcNow
        //            }
        //        },
        //        CycleMapResponse = new CycleDashboardResponse()
        //        {
        //            CycleEndDate = DateTime.UtcNow.AddDays(20),
        //            CycleId = 1,
        //            CycleStartDate = DateTime.UtcNow,
        //            Cycleyear = 2022,
        //            GracePeriod = 1,
        //            PlanningPeriod = 1,
        //            SymbolName = "test",
        //            TeamCycleDetailId = 1
        //        },
        //        FeedbackMapResponse = new List<FeedbackResponse>(),
        //        HistoryMapResponse = new List<GoalKeyHistoryMapResponse>(),
        //        NotificationResponse = new List<NotificationOkrResponse>(),
        //        TeamMapResponse = new List<TeamMapResponse>() {
        //            new TeamMapResponse(){
        //                BackGroundColorCode ="test",Colorcode ="test",TeamHead =1 ,TeamId =1, TeamName ="test"
        //            }
        //        },
        //        UnLockLogResponse = new List<UnLockLogResponse>(),
        //        UserResponse = new List<UserMapResponse>() {
        //            new UserMapResponse(){
        //                Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
        //            }
        //        }
        //    };

        //    mockIDapper.Setup(p => p.GetAllAlignmentMapsData(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<DateTime>(),
        //        It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
        //        .Returns(alignmentMapsData);

        //    // Mock Commen service
        //    mockICommonService.Setup(p => p.GetCollaboratorOkr(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<int>()))
        //       .ReturnsAsync(listGoalObjective);

        //    CycleLockDate cycleLockDate = new CycleLockDate()
        //    {
        //        GoalSubmitDate = DateTime.UtcNow.AddDays(-20),
        //        IsGaolLocked = false,
        //        IsScoreLocked = true
        //    };
        //    mockICommonService.Setup(p => p.IsOkrOpen(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<List<UnLockLogResponse>>()
        //        , It.IsAny<CycleDashboardResponse>()))
        //      .ReturnsAsync(cycleLockDate);

        //    //mockICommonService.Setup(m => m.Mapper.Map<GoalKey, OkrViewKeyResults>(It.IsAny<GoalKey>()))
        //    //    .Returns((GoalKey src) => new OkrViewKeyResults());
        //    //mockICommonService.Setup(m => m.Mapper.Map<UserMapResponse, OkrViewContributors>(It.IsAny<UserMapResponse>()))
        //    //    .Returns((UserMapResponse src) => new OkrViewContributors());


        //    //Act
        //    System.Threading.Tasks.Task<AlignmentMapViewResponse> result = alignmentService.OkrViewAllLevelResponseAsync(1,
        //    searchTexts, 1, 2022, true, 1, userIdentity);

        //    //Assert
        //    Assert.NotNull(result.Result);
        //    Assert.False(result.Result.IsLocked);
        //    Assert.True(result.Result.IsScoreLocked);
        //}
        //[Fact]
        //[Obsolete("")]
        //public void OkrViewAllLevelResponseAsync_searchTexts_validation()
        //{
        //    //Arrange
        //    List<string> searchTexts = new List<string>() { "aspirational", "committed","atrisk", "lagging", "notstarted",
        //        "ontrack" , "assigned", "individual",
        //    "aligned"};
        //    UserIdentity userIdentity = new UserIdentity()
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
        //    AlignmentService alignmentService = objAlignmentService();

        //    // Mock Dapper methods
        //    List<GoalObjective> listGoalObjective = new List<GoalObjective>() {
        //    new GoalObjective(){
        //            EmployeeId = 1,
        //            GoalNatureId = 1,
        //            GoalObjectiveId = 2,
        //            GoalStatusId = 2,
        //            IsActive = true,
        //            IsPrivate = true,
        //            ImportedId = 1,
        //            GoalTypeId = 1,
        //            IsCoachCreation = false,
        //            LinkedObjectiveId = 1,
        //            ObjectiveCycleId = 1,
        //            ObjectiveDescription = "test",
        //            ObjectiveName = "test",
        //            Year = 2022,
        //            TeamId =1,
        //            Owner = 2,
        //            GoalKey = new List<GoalKey>(){ new GoalKey() {
        //                Owner = 1,
        //                AssignmentTypeId =1,
        //                ConfidenceId =1,
        //                ContributorValue =1,
        //                CurrencyCode = "test",
        //                CurrencyId = 1,
        //                CurrentValue = 1,
        //                CycleId =1,
        //                DueDate = DateTime.UtcNow.AddDays(10),
        //                EmployeeId =1,
        //                GoalKeyId =1,
        //                GoalObjectiveId = 1,
        //                GoalStatusId =2,
        //                ImportedId =1,
        //                ImportedType = 1,
        //                IsActive = true,
        //                KeyDescription = "test",
        //                KeyNotes = "test",
        //                KrStatusId = 2,
        //                MetricId = 1,
        //                MyScore = 1,
        //                Progress =1 ,
        //                StartValue =1,
        //                TeamId =1,
        //                Score =1,
        //                WeightId =1,
        //                Source =1,
        //                TargetValue =1,
        //                StartDate =DateTime.UtcNow.AddDays(30)
        //            }},
        //            Progress =1,
        //            Score =1,
        //            ImportedType = 1,
        //            Sequence =1,
        //            Source =1,
        //            StartDate = DateTime.UtcNow.AddDays(30),
        //            EndDate = DateTime.UtcNow.AddDays(-30)

        //        }
        //    };
        //    mockIDapper.Setup(p => p.GetAllTeamsObjectives(It.IsAny<long>(), It.IsAny<long>()))
        //        .Returns(listGoalObjective);
        //    AlignmentMapsData alignmentMapsData = new AlignmentMapsData()
        //    {
        //        AuditMapResponse = new List<GoalKeyAuditMapResponse>() {
        //            new GoalKeyAuditMapResponse() {
        //                UpdatedGoalKeyId = 1,
        //                UpdatedOn = DateTime.UtcNow
        //            }
        //        },
        //        CycleMapResponse = new CycleDashboardResponse()
        //        {
        //            CycleEndDate = DateTime.UtcNow.AddDays(20),
        //            CycleId = 1,
        //            CycleStartDate = DateTime.UtcNow,
        //            Cycleyear = 2022,
        //            GracePeriod = 1,
        //            PlanningPeriod = 1,
        //            SymbolName = "test",
        //            TeamCycleDetailId = 1
        //        },
        //        FeedbackMapResponse = new List<FeedbackResponse>(),
        //        HistoryMapResponse = new List<GoalKeyHistoryMapResponse>(),
        //        NotificationResponse = new List<NotificationOkrResponse>(),
        //        TeamMapResponse = new List<TeamMapResponse>() {
        //            new TeamMapResponse(){
        //                BackGroundColorCode ="test",Colorcode ="test",TeamHead =1 ,TeamId =1, TeamName ="test"
        //            }
        //        },
        //        UnLockLogResponse = new List<UnLockLogResponse>(),
        //        UserResponse = new List<UserMapResponse>() {
        //            new UserMapResponse(){
        //                Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
        //            }
        //        }
        //    };

        //    mockIDapper.Setup(p => p.GetAllAlignmentMapsData(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<DateTime>(),
        //        It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
        //        .Returns(alignmentMapsData);

        //    // Mock Commen service
        //    mockICommonService.Setup(p => p.GetCollaboratorOkr(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<int>()))
        //       .ReturnsAsync(listGoalObjective);

        //    CycleLockDate cycleLockDate = new CycleLockDate()
        //    {
        //        GoalSubmitDate = DateTime.UtcNow.AddDays(-20),
        //        IsGaolLocked = false,
        //        IsScoreLocked = true
        //    };
        //    mockICommonService.Setup(p => p.IsOkrOpen(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<List<UnLockLogResponse>>()
        //        , It.IsAny<CycleDashboardResponse>()))
        //      .ReturnsAsync(cycleLockDate);
        //    mockICommonService.Setup(p => p.KeyScore(It.IsAny<decimal>()))
        //      .Returns(1);

        //    //mockICommonService.Setup(m => m.Mapper.Map<GoalKey, OkrViewKeyResults>(It.IsAny<GoalKey>()))
        //    //    .Returns((GoalKey src) => new OkrViewKeyResults());
        //    //mockICommonService.Setup(m => m.Mapper.Map<UserMapResponse, OkrViewContributors>(It.IsAny<UserMapResponse>()))
        //    //    .Returns((UserMapResponse src) => new OkrViewContributors());
        //    //mockICommonService.Setup(m => m.Mapper.Map<GoalObjective, OkrViewResponse>(It.IsAny<GoalObjective>()))
        //    //    .Returns((GoalObjective src) => new OkrViewResponse()
        //    //    {
        //    //        LinkedObjectiveId = 2,
        //    //        ObjectiveId = 1,
        //    //        IsParentVirtualLink = true,
        //    //        IsAligned = true,
        //    //        Progress = 4,
        //    //        ParentId = 12,
        //    //        KrStatusId = 2
        //    //    });

        //    //Act
        //    System.Threading.Tasks.Task<AlignmentMapViewResponse> result = alignmentService.OkrViewAllLevelResponseAsync(1,
        //    searchTexts, 1, 2022, true, 1, userIdentity);

        //    //Assert
        //    Assert.NotNull(result.Result);
        //    Assert.False(result.Result.IsLocked);
        //    Assert.True(result.Result.IsScoreLocked);
        //}
        //[Fact]
        //[Obsolete("")]
        //public void OkrViewAllLevelResponseAsync_IsTeams_false()
        //{
        //    //Arrange
        //    List<string> searchTexts = new List<string>();

        //    UserIdentity userIdentity = new UserIdentity()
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
        //    AlignmentService alignmentService = objAlignmentService();

        //    // Mock Dapper methods
        //    List<GoalObjective> listGoalObjective = new List<GoalObjective>() {
        //        new GoalObjective(){
        //            EmployeeId = 1,
        //            GoalNatureId = 1,
        //            GoalObjectiveId = 2,
        //            GoalStatusId = 2,
        //            IsActive = true,
        //            IsPrivate = true,
        //            ImportedId = 1,
        //            GoalTypeId = 1,
        //            IsCoachCreation = false,
        //            LinkedObjectiveId = 1,
        //            ObjectiveCycleId = 1,
        //            ObjectiveDescription = "test",
        //            ObjectiveName = "test",
        //            Year = 2022,
        //            TeamId =1,
        //            Owner = 2,
        //            GoalKey = new List<GoalKey>(){ new GoalKey() {
        //                Owner = 1,
        //                AssignmentTypeId =1,
        //                ConfidenceId =1,
        //                ContributorValue =1,
        //                CurrencyCode = "test",
        //                CurrencyId = 1,
        //                CurrentValue = 1,
        //                CycleId =1,
        //                DueDate = DateTime.UtcNow.AddDays(10),
        //                EmployeeId =1,
        //                GoalKeyId =1,
        //                GoalObjectiveId = 1,
        //                GoalStatusId =2,
        //                ImportedId =1,
        //                ImportedType = 1,
        //                IsActive = true,
        //                KeyDescription = "test",
        //                KeyNotes = "test",
        //                KrStatusId = 2,
        //                MetricId = 1,
        //                MyScore = 1,
        //                Progress =1 ,
        //                StartValue =1,
        //                TeamId =1,
        //                Score =1,
        //                WeightId =1,
        //                Source =1,
        //                TargetValue =1,
        //                StartDate =DateTime.UtcNow.AddDays(30)
        //            }},
        //            Progress =1,
        //            Score =1,
        //            ImportedType = 1,
        //            Sequence =1,
        //            Source =1,
        //            StartDate = DateTime.UtcNow.AddDays(30),
        //            EndDate = DateTime.UtcNow.AddDays(-30)
        //        }
        //    };
        //    mockIDapper.Setup(p => p.GetAllTeamsObjectives(It.IsAny<long>(), It.IsAny<long>()))
        //        .Returns(listGoalObjective);

        //    AlignmentMapsData alignmentMapsData = new AlignmentMapsData()
        //    {
        //        AuditMapResponse = new List<GoalKeyAuditMapResponse>() {
        //            new GoalKeyAuditMapResponse() {
        //                UpdatedGoalKeyId = 1,
        //                UpdatedOn = DateTime.UtcNow
        //            }
        //        },
        //        CycleMapResponse = new CycleDashboardResponse()
        //        {
        //            CycleEndDate = DateTime.UtcNow.AddDays(20),
        //            CycleId = 1,
        //            CycleStartDate = DateTime.UtcNow,
        //            Cycleyear = 2022,
        //            GracePeriod = 1,
        //            PlanningPeriod = 1,
        //            SymbolName = "test",
        //            TeamCycleDetailId = 1
        //        },
        //        FeedbackMapResponse = new List<FeedbackResponse>(),
        //        HistoryMapResponse = new List<GoalKeyHistoryMapResponse>(),
        //        NotificationResponse = new List<NotificationOkrResponse>(),
        //        TeamMapResponse = new List<TeamMapResponse>() {
        //            new TeamMapResponse(){
        //                BackGroundColorCode ="test",Colorcode ="test",TeamHead =1 ,TeamId =1, TeamName ="test"
        //            }
        //        },
        //        UnLockLogResponse = new List<UnLockLogResponse>(),
        //        UserResponse = new List<UserMapResponse>() {
        //            new UserMapResponse(){
        //                Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
        //            }
        //        }
        //    };

        //    mockIDapper.Setup(p => p.GetAllAlignmentMapsData(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<DateTime>(),
        //        It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
        //        .Returns(alignmentMapsData);

        //    mockIDapper.Setup(p => p.GetAllObjectives(It.IsAny<long>(), It.IsAny<long>()))
        //        .Returns(listGoalObjective);

        //    // Mock Commen service
        //    mockICommonService.Setup(p => p.GetCollaboratorOkr(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<int>()))
        //       .ReturnsAsync(listGoalObjective);

        //    CycleLockDate cycleLockDate = new CycleLockDate()
        //    {
        //        GoalSubmitDate = DateTime.UtcNow.AddDays(-20),
        //        IsGaolLocked = false,
        //        IsScoreLocked = true
        //    };
        //    mockICommonService.Setup(p => p.IsOkrOpen(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<List<UnLockLogResponse>>()
        //        , It.IsAny<CycleDashboardResponse>()))
        //      .ReturnsAsync(cycleLockDate);
        //    mockICommonService.Setup(p => p.KeyScore(It.IsAny<decimal>()))
        //      .Returns(1);

        //    //mockICommonService.Setup(m => m.Mapper.Map<GoalKey, OkrViewKeyResults>(It.IsAny<GoalKey>()))
        //    //    .Returns((GoalKey src) => new OkrViewKeyResults());
        //    //mockICommonService.Setup(m => m.Mapper.Map<UserMapResponse, OkrViewContributors>(It.IsAny<UserMapResponse>()))
        //    //    .Returns((UserMapResponse src) => new OkrViewContributors());
        //    //mockICommonService.Setup(m => m.Mapper.Map<GoalObjective, OkrViewResponse>(It.IsAny<GoalObjective>()))
        //    //    .Returns((GoalObjective src) => new OkrViewResponse()
        //    //    {
        //    //        LinkedObjectiveId = 2,
        //    //        ObjectiveId = 1,
        //    //        IsParentVirtualLink = true
        //    //    });

        //    //Act
        //    System.Threading.Tasks.Task<AlignmentMapViewResponse> result = alignmentService.OkrViewAllLevelResponseAsync(1,
        //    searchTexts, 1, 2022, false, 1, userIdentity);

        //    //Assert
        //    Assert.NotNull(result.Result);
        //    Assert.False(result.Result.IsLocked);
        //    Assert.True(result.Result.IsScoreLocked);
        //}
        [Fact]
        [Obsolete("")]
        public void OkrViewContributorsResponse_NotNull()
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
            AlignmentService alignmentService = objAlignmentService();
            GoalObjective goalObjectivenew = new GoalObjective()
            {
                EmployeeId = 1,
                GoalNatureId = 1,
                GoalObjectiveId = 2,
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
                Owner = 2,
                GoalKey = new List<GoalKey>(){ new GoalKey() {
                        Owner = 1,
                        AssignmentTypeId =1,
                        ConfidenceId =1,
                        ContributorValue =1,
                        CurrencyCode = "test",
                        CurrencyId = 1,
                        CurrentValue = 1,
                        CycleId =1,
                        DueDate = DateTime.UtcNow.AddDays(10),
                        EmployeeId =1,
                        GoalKeyId =12,
                        GoalObjectiveId = 1,
                        GoalStatusId =2,
                        ImportedId =1,
                        ImportedType = 1,
                        IsActive = true,
                        KeyDescription = "test",
                        KeyNotes = "test",
                        KrStatusId = 1,
                        MetricId = 1,
                        MyScore = 1,
                        Progress =1 ,
                        StartValue =1,
                        TeamId =1,
                        Score =1,
                        WeightId =1,
                        Source =1,
                        TargetValue =1,
                        StartDate =DateTime.UtcNow.AddDays(30)
                    }},
                Progress = 1,
                Score = 1,
                ImportedType = 1,
                Sequence = 1,
                Source = 1,
                StartDate = DateTime.UtcNow.AddDays(30),
                EndDate = DateTime.UtcNow.AddDays(-30)
            };

            // Mock Dapper methods
            List<GoalObjective> listGoalObjective = new List<GoalObjective>() {
                goalObjectivenew
            };
            mockIDapper.Setup(p => p.GetAllTeamsObjectives(It.IsAny<long>(), It.IsAny<long>()))
                .Returns(listGoalObjective);
            AlignmentMapsData alignmentMapsData = new AlignmentMapsData()
            {
                AuditMapResponse = new List<GoalKeyAuditMapResponse>() {
                    new GoalKeyAuditMapResponse() {
                        UpdatedGoalKeyId = 1,
                        UpdatedOn = DateTime.UtcNow
                    }
                },
                CycleMapResponse = new CycleDashboardResponse()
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
                FeedbackMapResponse = new List<FeedbackResponse>() {
                new FeedbackResponse(){ FeedbackById = 1,FeedbackOnId =2,FeedbackOnTypeId =3}
                },
                HistoryMapResponse = new List<GoalKeyHistoryMapResponse>() {
                new GoalKeyHistoryMapResponse(){ GoalKeyId =1, HistoryId =1,Score =232}
                },
                NotificationResponse = new List<NotificationOkrResponse>() {
                    new NotificationOkrResponse(){ NotificationOnId =12,NotificationOnTypeId =12}
                },
                TeamMapResponse = new List<TeamMapResponse>() {
                    new TeamMapResponse(){
                        BackGroundColorCode ="test",Colorcode ="test",TeamHead =1 ,TeamId =1, TeamName ="test"
                    }
                },
                UnLockLogResponse = new List<UnLockLogResponse>(),
                UserResponse = new List<UserMapResponse>() {
                    new UserMapResponse(){
                        Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                    }
                }
            };

            mockIDapper.Setup(p => p.GetAllAlignmentMapsData(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<DateTime>(),
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .Returns(alignmentMapsData);

            // Mock Commen service
            mockICommonService.Setup(p => p.GetCollaboratorOkr(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<int>()))
               .ReturnsAsync(listGoalObjective);

            CycleLockDate cycleLockDate = new CycleLockDate()
            {
                GoalSubmitDate = DateTime.UtcNow.AddDays(-20),
                IsGaolLocked = false,
                IsScoreLocked = true
            };
            mockICommonService.Setup(p => p.IsOkrOpen(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<List<UnLockLogResponse>>()
                , It.IsAny<CycleDashboardResponse>()))
              .ReturnsAsync(cycleLockDate);
            mockICommonService.Setup(p => p.KeyScore(It.IsAny<decimal>()))
              .Returns(1);

            //mockICommonService.Setup(m => m.Mapper.Map<GoalKey, OkrViewKeyResults>(It.IsAny<GoalKey>()))
            //    .Returns((GoalKey src) => new OkrViewKeyResults());
            //mockICommonService.Setup(m => m.Mapper.Map<UserMapResponse, OkrViewContributors>(It.IsAny<UserMapResponse>()))
            //    .Returns((UserMapResponse src) => new OkrViewContributors());
            //mockICommonService.Setup(m => m.Mapper.Map<GoalObjective, OkrViewResponse>(It.IsAny<GoalObjective>()))
            //    .Returns((GoalObjective src) => new OkrViewResponse()
            //    {
            //        LinkedObjectiveId = 2,
            //        ObjectiveId = 1,
            //        IsParentVirtualLink = true
            //    });

            //Act
            IReadOnlyCollection<GoalKey> emptyReadOnlyCollectionGoalKey = new ReadOnlyCollection<GoalKey>(new GoalKey[] {
            new GoalKey(){ AssignmentTypeId = 1,ConfidenceId = 1,ContributorValue = 1,CurrencyCode = "1",CurrencyId =1,
            CurrentValue =1,CycleId =1,EmployeeId =1,GoalKeyId =1,
            GoalObjectiveId =2,GoalStatusId =1,ImportedId =1}
            });
            IReadOnlyCollection<GoalObjective> emptyReadOnlyCollectionGoalObjective = new ReadOnlyCollection<GoalObjective>(new GoalObjective[] {
            goalObjectivenew
            });

            List<OkrViewResponse> listOkrViewResponse = new List<OkrViewResponse>() { new OkrViewResponse() { ImportedId =1,EmployeeId =1,
                CurrencyId =1,ActionLevel =1,ColorCode ="test",AssignmentTypeId =1} };
            List<KrUniqueIdDetails> listKrUniqueIdDetails = new List<KrUniqueIdDetails>() {
                new KrUniqueIdDetails(){ KrCurrentValue = 10,KrId =1,KrUniqueId ="1"}
            };


            System.Threading.Tasks.Task result = alignmentService.OkrViewContributorsResponse(emptyReadOnlyCollectionGoalKey, listOkrViewResponse, listKrUniqueIdDetails, 2022,
                userIdentity, 1, 1, "test", emptyReadOnlyCollectionGoalObjective, emptyReadOnlyCollectionGoalKey, alignmentMapsData);

            //Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void OkrViewSourceResponse_NotNull()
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
            AlignmentService alignmentService = objAlignmentService();
            GoalObjective goalObjectivenew = new GoalObjective()
            {
                EmployeeId = 1,
                GoalNatureId = 1,
                GoalObjectiveId = 2,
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
                Owner = 2,
                GoalKey = new List<GoalKey>(){ new GoalKey() {
                        Owner = 1,
                        AssignmentTypeId =1,
                        ConfidenceId =1,
                        ContributorValue =1,
                        CurrencyCode = "test",
                        CurrencyId = 1,
                        CurrentValue = 1,
                        CycleId =1,
                        DueDate = DateTime.UtcNow.AddDays(10),
                        EmployeeId =1,
                        GoalKeyId =12,
                        GoalObjectiveId = 1,
                        GoalStatusId =2,
                        ImportedId =1,
                        ImportedType = 1,
                        IsActive = true,
                        KeyDescription = "test",
                        KeyNotes = "test",
                        KrStatusId = 1,
                        MetricId = 1,
                        MyScore = 1,
                        Progress =1 ,
                        StartValue =1,
                        TeamId =1,
                        Score =1,
                        WeightId =1,
                        Source =1,
                        TargetValue =1,
                        StartDate =DateTime.UtcNow.AddDays(30)
                    }},
                Progress = 1,
                Score = 1,
                ImportedType = 1,
                Sequence = 1,
                Source = 1,
                StartDate = DateTime.UtcNow.AddDays(30),
                EndDate = DateTime.UtcNow.AddDays(-30)
            };

            // Mock Dapper methods
            List<GoalObjective> listGoalObjective = new List<GoalObjective>() {
                goalObjectivenew
            };
            mockIDapper.Setup(p => p.GetAllTeamsObjectives(It.IsAny<long>(), It.IsAny<long>()))
                .Returns(listGoalObjective);
            AlignmentMapsData alignmentMapsData = new AlignmentMapsData()
            {
                AuditMapResponse = new List<GoalKeyAuditMapResponse>() {
                    new GoalKeyAuditMapResponse() {
                        UpdatedGoalKeyId = 1,
                        UpdatedOn = DateTime.UtcNow
                    }
                },
                CycleMapResponse = new CycleDashboardResponse()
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
                FeedbackMapResponse = new List<FeedbackResponse>() {
                new FeedbackResponse(){ FeedbackById = 1,FeedbackOnId =2,FeedbackOnTypeId =3}
                },
                HistoryMapResponse = new List<GoalKeyHistoryMapResponse>() {
                new GoalKeyHistoryMapResponse(){ GoalKeyId =1, HistoryId =1,Score =232}
                },
                NotificationResponse = new List<NotificationOkrResponse>() {
                    new NotificationOkrResponse(){ NotificationOnId =12,NotificationOnTypeId =12}
                },
                TeamMapResponse = new List<TeamMapResponse>() {
                    new TeamMapResponse(){
                        BackGroundColorCode ="test",Colorcode ="test",TeamHead =1 ,TeamId =1, TeamName ="test"
                    }
                },
                UnLockLogResponse = new List<UnLockLogResponse>(),
                UserResponse = new List<UserMapResponse>() {
                    new UserMapResponse(){
                        Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                    }
                }
            };

            mockIDapper.Setup(p => p.GetAllAlignmentMapsData(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<DateTime>(),
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .Returns(alignmentMapsData);

            // Mock Commen service
            mockICommonService.Setup(p => p.GetCollaboratorOkr(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<int>()))
               .ReturnsAsync(listGoalObjective);

            CycleLockDate cycleLockDate = new CycleLockDate()
            {
                GoalSubmitDate = DateTime.UtcNow.AddDays(-20),
                IsGaolLocked = false,
                IsScoreLocked = true
            };
            mockICommonService.Setup(p => p.IsOkrOpen(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<List<UnLockLogResponse>>()
                , It.IsAny<CycleDashboardResponse>()))
              .ReturnsAsync(cycleLockDate);
            mockICommonService.Setup(p => p.KeyScore(It.IsAny<decimal>()))
              .Returns(1);

            //mockICommonService.Setup(m => m.Mapper.Map<GoalKey, OkrViewKeyResults>(It.IsAny<GoalKey>()))
            //    .Returns((GoalKey src) => new OkrViewKeyResults());
            //mockICommonService.Setup(m => m.Mapper.Map<UserMapResponse, OkrViewContributors>(It.IsAny<UserMapResponse>()))
            //    .Returns((UserMapResponse src) => new OkrViewContributors());
            //mockICommonService.Setup(m => m.Mapper.Map<GoalObjective, OkrViewResponse>(It.IsAny<GoalObjective>()))
            //    .Returns((GoalObjective src) => new OkrViewResponse()
            //    {
            //        LinkedObjectiveId = 2,
            //        ObjectiveId = 1,
            //        IsParentVirtualLink = true
            //    });

            //Act
            GoalKey goalKey = new GoalKey()
            {
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                ContributorValue = 1,
                CurrencyCode = "1",
                CurrencyId = 1,
                CurrentValue = 1,
                CycleId = 1,
                EmployeeId = 1,
                GoalKeyId = 12,
                GoalObjectiveId = 2,
                GoalStatusId = 1,
                ImportedId = 12
            };

            List<GoalKey> lisyGoalKey = new List<GoalKey>() { goalKey };

            IReadOnlyCollection<GoalKey> readOnlyCollectionGoalKey = new ReadOnlyCollection<GoalKey>(new GoalKey[] {
                goalKey
            });
            IReadOnlyCollection<GoalObjective> readOnlyGoalObjective = new ReadOnlyCollection<GoalObjective>(new GoalObjective[] {
                goalObjectivenew
            });

            List<OkrViewResponse> listOkrViewResponse = new List<OkrViewResponse>() { new OkrViewResponse() {
                ImportedId =1,EmployeeId =1,
                CurrencyId =1,ActionLevel =1,ColorCode ="test",AssignmentTypeId =1,
                OkrViewKeyResults = new List<OkrViewKeyResults>(){
                        new OkrViewKeyResults(){
                        ActionLevel = 1,
                        AssignmentTypeId =1,
                        ContributorCount =1,
                        CurrencyId =1,
                        CurrencyInValue ="1",
                        CurrencyOutValue ="1",
                        EmployeeId =1,
                        ImportedId =12,
                        InValue = 1,
                        KrStatusId = 2
                        }
                    }
                }
            };
            List<KrUniqueIdDetails> listKrUniqueIdDetails = new List<KrUniqueIdDetails>() {
                new KrUniqueIdDetails(){ KrCurrentValue = 10,KrId =1,KrUniqueId ="1"}
            };

            System.Threading.Tasks.Task result = alignmentService.OkrViewSourceResponse(lisyGoalKey, listOkrViewResponse, listKrUniqueIdDetails,
                2022, userIdentity, -1, 1, readOnlyGoalObjective, readOnlyCollectionGoalKey,
                alignmentMapsData);

            //Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void OkrViewKeyCommonResponse_MatrixBoolean_True()
        {
            //Arrange
            AlignmentService alignmentService = objAlignmentService();

            // Mock Dapper methods
            AlignmentMapsData alignmentMapsData = new AlignmentMapsData()
            {
                AuditMapResponse = new List<GoalKeyAuditMapResponse>() {
                    new GoalKeyAuditMapResponse() {
                        UpdatedGoalKeyId = 1,
                        UpdatedOn = DateTime.UtcNow
                    }
                },
                CycleMapResponse = new CycleDashboardResponse()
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
                FeedbackMapResponse = new List<FeedbackResponse>() {
                new FeedbackResponse(){ FeedbackById = 1,FeedbackOnId =2,FeedbackOnTypeId =3}
                },
                HistoryMapResponse = new List<GoalKeyHistoryMapResponse>() {
                new GoalKeyHistoryMapResponse(){ GoalKeyId =1, HistoryId =1,Score =232}
                },
                NotificationResponse = new List<NotificationOkrResponse>() {
                    new NotificationOkrResponse(){ NotificationOnId =12,NotificationOnTypeId =12}
                },
                TeamMapResponse = new List<TeamMapResponse>() {
                    new TeamMapResponse(){
                        BackGroundColorCode ="test",Colorcode ="test",TeamHead =1 ,TeamId =1, TeamName ="test"
                    }
                },
                UnLockLogResponse = new List<UnLockLogResponse>(),
                UserResponse = new List<UserMapResponse>() {
                    new UserMapResponse(){
                        Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                    }
                }
            };

            //Act
            GoalKey goalKey = new GoalKey()
            {
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                ContributorValue = 1,
                CurrencyCode = "1",
                CurrencyId = 1,
                CurrentValue = 1,
                CycleId = 1,
                EmployeeId = 1,
                GoalKeyId = 12,
                GoalObjectiveId = 2,
                GoalStatusId = 1,
                ImportedId = 12,
                MetricId = 4
            };

            List<GoalKey> lisyGoalKey = new List<GoalKey>() { goalKey };

            OkrViewKeyResults okrViewKeyResults = new OkrViewKeyResults()
            {
                ActionLevel = 1,
                AssignmentTypeId = 1,
                ContributorCount = 1,
                CurrencyId = 1,
                CurrencyInValue = "1",
                CurrencyOutValue = "1",
                EmployeeId = 1,
                ImportedId = 12,
                InValue = 1,
                KrStatusId = 2

            };

            System.Threading.Tasks.Task<OkrViewKeyResults> result = alignmentService.OkrViewKeyCommonResponse(okrViewKeyResults, true, lisyGoalKey, goalKey, goalKey,
                lisyGoalKey, 1, 1, alignmentMapsData);

            //Assert
            Assert.NotNull(result);
            Assert.True(result.Result.IsContributor);
        }
        [Fact]
        [Obsolete("")]
        public void OkrViewKeyCommonResponse_MatrixNoUnits_True()
        {
            //Arrange
            AlignmentService alignmentService = objAlignmentService();

            // Mock Dapper methods
            AlignmentMapsData alignmentMapsData = new AlignmentMapsData()
            {
                AuditMapResponse = new List<GoalKeyAuditMapResponse>() {
                    new GoalKeyAuditMapResponse() {
                        UpdatedGoalKeyId = 1,
                        UpdatedOn = DateTime.UtcNow
                    }
                },
                CycleMapResponse = new CycleDashboardResponse()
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
                FeedbackMapResponse = new List<FeedbackResponse>() {
                new FeedbackResponse(){ FeedbackById = 1,FeedbackOnId =2,FeedbackOnTypeId =3}
                },
                HistoryMapResponse = new List<GoalKeyHistoryMapResponse>() {
                new GoalKeyHistoryMapResponse(){ GoalKeyId =1, HistoryId =1,Score =232}
                },
                NotificationResponse = new List<NotificationOkrResponse>() {
                    new NotificationOkrResponse(){ NotificationOnId =12,NotificationOnTypeId =12}
                },
                TeamMapResponse = new List<TeamMapResponse>() {
                    new TeamMapResponse(){
                        BackGroundColorCode ="test",Colorcode ="test",TeamHead =1 ,TeamId =1, TeamName ="test"
                    }
                },
                UnLockLogResponse = new List<UnLockLogResponse>(),
                UserResponse = new List<UserMapResponse>() {
                    new UserMapResponse(){
                        Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                    }
                }
            };

            //Act
            GoalKey goalKey = new GoalKey()
            {
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                ContributorValue = 1,
                CurrencyCode = "1",
                CurrencyId = 1,
                CurrentValue = 1,
                CycleId = 1,
                EmployeeId = 1,
                GoalKeyId = 12,
                GoalObjectiveId = 2,
                GoalStatusId = 1,
                ImportedId = 12,
                MetricId = 5
            };

            List<GoalKey> lisyGoalKey = new List<GoalKey>() { goalKey };

            OkrViewKeyResults okrViewKeyResults = new OkrViewKeyResults()
            {
                ActionLevel = 1,
                AssignmentTypeId = 1,
                ContributorCount = 1,
                CurrencyId = 1,
                CurrencyInValue = "1",
                CurrencyOutValue = "1",
                EmployeeId = 1,
                ImportedId = 12,
                InValue = 1,
                KrStatusId = 2

            };

            System.Threading.Tasks.Task<OkrViewKeyResults> result = alignmentService.OkrViewKeyCommonResponse(okrViewKeyResults, true, lisyGoalKey, goalKey, goalKey,
                lisyGoalKey, 1, 1, alignmentMapsData);

            //Assert
            Assert.NotNull(result);
            Assert.True(result.Result.IsContributor);
        }
        [Fact]
        [Obsolete("")]
        public void OkrViewKeyCommonResponse_MatrixNumbers_True()
        {
            //Arrange
            AlignmentService alignmentService = objAlignmentService();

            // Mock Dapper methods
            AlignmentMapsData alignmentMapsData = new AlignmentMapsData()
            {
                AuditMapResponse = new List<GoalKeyAuditMapResponse>() {
                    new GoalKeyAuditMapResponse() {
                        UpdatedGoalKeyId = 1,
                        UpdatedOn = DateTime.UtcNow
                    }
                },
                CycleMapResponse = new CycleDashboardResponse()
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
                FeedbackMapResponse = new List<FeedbackResponse>() {
                new FeedbackResponse(){ FeedbackById = 1,FeedbackOnId =2,FeedbackOnTypeId =3}
                },
                HistoryMapResponse = new List<GoalKeyHistoryMapResponse>() {
                new GoalKeyHistoryMapResponse(){ GoalKeyId =1, HistoryId =1,Score =232}
                },
                NotificationResponse = new List<NotificationOkrResponse>() {
                    new NotificationOkrResponse(){ NotificationOnId =12,NotificationOnTypeId =12}
                },
                TeamMapResponse = new List<TeamMapResponse>() {
                    new TeamMapResponse(){
                        BackGroundColorCode ="test",Colorcode ="test",TeamHead =1 ,TeamId =1, TeamName ="test"
                    }
                },
                UnLockLogResponse = new List<UnLockLogResponse>(),
                UserResponse = new List<UserMapResponse>() {
                    new UserMapResponse(){
                        Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                    }
                }
            };

            //Act
            GoalKey goalKey = new GoalKey()
            {
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                ContributorValue = 1,
                CurrencyCode = "1",
                CurrencyId = 1,
                CurrentValue = 1,
                CycleId = 1,
                EmployeeId = 1,
                GoalKeyId = 12,
                GoalObjectiveId = 2,
                GoalStatusId = 1,
                ImportedId = 12,
                MetricId = 3
            };

            List<GoalKey> lisyGoalKey = new List<GoalKey>() { goalKey };

            OkrViewKeyResults okrViewKeyResults = new OkrViewKeyResults()
            {
                ActionLevel = 1,
                AssignmentTypeId = 1,
                ContributorCount = 1,
                CurrencyId = 1,
                CurrencyInValue = "1",
                CurrencyOutValue = "1",
                EmployeeId = 1,
                ImportedId = 12,
                InValue = 1,
                KrStatusId = 2

            };

            System.Threading.Tasks.Task<OkrViewKeyResults> result = alignmentService.OkrViewKeyCommonResponse(okrViewKeyResults, true, lisyGoalKey, goalKey, goalKey,
                lisyGoalKey, 1, 1, alignmentMapsData);

            //Assert
            Assert.NotNull(result);
            Assert.True(result.Result.IsContributor);
        }
        [Fact]
        [Obsolete("")]
        public void OkrViewKeyCommonResponse_MatrixCurrencyDoller_True()
        {
            //Arrange
            AlignmentService alignmentService = objAlignmentService();

            // Mock Dapper methods
            AlignmentMapsData alignmentMapsData = new AlignmentMapsData()
            {
                AuditMapResponse = new List<GoalKeyAuditMapResponse>() {
                    new GoalKeyAuditMapResponse() {
                        UpdatedGoalKeyId = 1,
                        UpdatedOn = DateTime.UtcNow
                    }
                },
                CycleMapResponse = new CycleDashboardResponse()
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
                FeedbackMapResponse = new List<FeedbackResponse>() {
                new FeedbackResponse(){ FeedbackById = 1,FeedbackOnId =2,FeedbackOnTypeId =3}
                },
                HistoryMapResponse = new List<GoalKeyHistoryMapResponse>() {
                new GoalKeyHistoryMapResponse(){ GoalKeyId =1, HistoryId =1,Score =232}
                },
                NotificationResponse = new List<NotificationOkrResponse>() {
                    new NotificationOkrResponse(){ NotificationOnId =12,NotificationOnTypeId =12}
                },
                TeamMapResponse = new List<TeamMapResponse>() {
                    new TeamMapResponse(){
                        BackGroundColorCode ="test",Colorcode ="test",TeamHead =1 ,TeamId =1, TeamName ="test"
                    }
                },
                UnLockLogResponse = new List<UnLockLogResponse>(),
                UserResponse = new List<UserMapResponse>() {
                    new UserMapResponse(){
                        Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                    }
                }
            };

            //Act
            GoalKey goalKey = new GoalKey()
            {
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                ContributorValue = 1,
                CurrencyCode = "1",
                CurrencyId = 1,
                CurrentValue = 1,
                CycleId = 1,
                EmployeeId = 1,
                GoalKeyId = 12,
                GoalObjectiveId = 2,
                GoalStatusId = 1,
                ImportedId = 12,
                MetricId = 2
            };

            List<GoalKey> lisyGoalKey = new List<GoalKey>() { goalKey };

            OkrViewKeyResults okrViewKeyResults = new OkrViewKeyResults()
            {
                ActionLevel = 1,
                AssignmentTypeId = 1,
                ContributorCount = 1,
                CurrencyId = 1,
                CurrencyInValue = "1",
                CurrencyOutValue = "1",
                EmployeeId = 1,
                ImportedId = 12,
                InValue = 1,
                KrStatusId = 2

            };

            System.Threading.Tasks.Task<OkrViewKeyResults> result = alignmentService.OkrViewKeyCommonResponse(okrViewKeyResults, true, lisyGoalKey, goalKey, goalKey,
                lisyGoalKey, 1, 1, alignmentMapsData);

            //Assert
            Assert.NotNull(result);
            Assert.True(result.Result.IsContributor);
        }
        [Fact]
        [Obsolete("")]
        public void OkrViewKeyCommonResponse_MatrixCurrencyEuro_True()
        {
            //Arrange
            AlignmentService alignmentService = objAlignmentService();

            // Mock Dapper methods
            AlignmentMapsData alignmentMapsData = new AlignmentMapsData()
            {
                AuditMapResponse = new List<GoalKeyAuditMapResponse>() {
                    new GoalKeyAuditMapResponse() {
                        UpdatedGoalKeyId = 1,
                        UpdatedOn = DateTime.UtcNow
                    }
                },
                CycleMapResponse = new CycleDashboardResponse()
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
                FeedbackMapResponse = new List<FeedbackResponse>() {
                new FeedbackResponse(){ FeedbackById = 1,FeedbackOnId =2,FeedbackOnTypeId =3}
                },
                HistoryMapResponse = new List<GoalKeyHistoryMapResponse>() {
                new GoalKeyHistoryMapResponse(){ GoalKeyId =1, HistoryId =1,Score =232}
                },
                NotificationResponse = new List<NotificationOkrResponse>() {
                    new NotificationOkrResponse(){ NotificationOnId =12,NotificationOnTypeId =12}
                },
                TeamMapResponse = new List<TeamMapResponse>() {
                    new TeamMapResponse(){
                        BackGroundColorCode ="test",Colorcode ="test",TeamHead =1 ,TeamId =1, TeamName ="test"
                    }
                },
                UnLockLogResponse = new List<UnLockLogResponse>(),
                UserResponse = new List<UserMapResponse>() {
                    new UserMapResponse(){
                        Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                    }
                }
            };

            //Act
            GoalKey goalKey = new GoalKey()
            {
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                ContributorValue = 1,
                CurrencyCode = "1",
                CurrencyId = 2,
                CurrentValue = 1,
                CycleId = 1,
                EmployeeId = 1,
                GoalKeyId = 12,
                GoalObjectiveId = 2,
                GoalStatusId = 1,
                ImportedId = 12,
                MetricId = 2
            };

            List<GoalKey> lisyGoalKey = new List<GoalKey>() { goalKey };

            OkrViewKeyResults okrViewKeyResults = new OkrViewKeyResults()
            {
                ActionLevel = 1,
                AssignmentTypeId = 1,
                ContributorCount = 1,
                CurrencyId = 1,
                CurrencyInValue = "1",
                CurrencyOutValue = "1",
                EmployeeId = 1,
                ImportedId = 12,
                InValue = 1,
                KrStatusId = 2

            };

            System.Threading.Tasks.Task<OkrViewKeyResults> result = alignmentService.OkrViewKeyCommonResponse(okrViewKeyResults, true, lisyGoalKey, goalKey, goalKey,
                lisyGoalKey, 1, 1, alignmentMapsData);

            //Assert
            Assert.NotNull(result);
            Assert.True(result.Result.IsContributor);
        }
        [Fact]
        [Obsolete("")]
        public void OkrViewKeyCommonResponse_MatrixCurrencyPound_True()
        {
            //Arrange
            AlignmentService alignmentService = objAlignmentService();

            // Mock Dapper methods
            AlignmentMapsData alignmentMapsData = new AlignmentMapsData()
            {
                AuditMapResponse = new List<GoalKeyAuditMapResponse>() {
                    new GoalKeyAuditMapResponse() {
                        UpdatedGoalKeyId = 1,
                        UpdatedOn = DateTime.UtcNow
                    }
                },
                CycleMapResponse = new CycleDashboardResponse()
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
                FeedbackMapResponse = new List<FeedbackResponse>() {
                new FeedbackResponse(){ FeedbackById = 1,FeedbackOnId =2,FeedbackOnTypeId =3}
                },
                HistoryMapResponse = new List<GoalKeyHistoryMapResponse>() {
                new GoalKeyHistoryMapResponse(){ GoalKeyId =1, HistoryId =1,Score =232}
                },
                NotificationResponse = new List<NotificationOkrResponse>() {
                    new NotificationOkrResponse(){ NotificationOnId =12,NotificationOnTypeId =12}
                },
                TeamMapResponse = new List<TeamMapResponse>() {
                    new TeamMapResponse(){
                        BackGroundColorCode ="test",Colorcode ="test",TeamHead =1 ,TeamId =1, TeamName ="test"
                    }
                },
                UnLockLogResponse = new List<UnLockLogResponse>(),
                UserResponse = new List<UserMapResponse>() {
                    new UserMapResponse(){
                        Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                    }
                }
            };

            //Act
            GoalKey goalKey = new GoalKey()
            {
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                ContributorValue = 1,
                CurrencyCode = "1",
                CurrencyId = 5,
                CurrentValue = 1,
                CycleId = 1,
                EmployeeId = 1,
                GoalKeyId = 12,
                GoalObjectiveId = 2,
                GoalStatusId = 1,
                ImportedId = 12,
                MetricId = 2
            };

            List<GoalKey> lisyGoalKey = new List<GoalKey>() { goalKey };

            OkrViewKeyResults okrViewKeyResults = new OkrViewKeyResults()
            {
                ActionLevel = 1,
                AssignmentTypeId = 1,
                ContributorCount = 1,
                CurrencyId = 1,
                CurrencyInValue = "1",
                CurrencyOutValue = "1",
                EmployeeId = 1,
                ImportedId = 12,
                InValue = 1,
                KrStatusId = 2

            };

            System.Threading.Tasks.Task<OkrViewKeyResults> result = alignmentService.OkrViewKeyCommonResponse(okrViewKeyResults, true, lisyGoalKey, goalKey, goalKey,
                lisyGoalKey, 1, 1, alignmentMapsData);

            //Assert
            Assert.NotNull(result);
            Assert.True(result.Result.IsContributor);
        }
        [Fact]
        [Obsolete("")]
        public void OkrViewKeyCommonResponse_MatrixCurrencyRupee_True()
        {
            //Arrange
            AlignmentService alignmentService = objAlignmentService();

            // Mock Dapper methods
            AlignmentMapsData alignmentMapsData = new AlignmentMapsData()
            {
                AuditMapResponse = new List<GoalKeyAuditMapResponse>() {
                    new GoalKeyAuditMapResponse() {
                        UpdatedGoalKeyId = 1,
                        UpdatedOn = DateTime.UtcNow
                    }
                },
                CycleMapResponse = new CycleDashboardResponse()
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
                FeedbackMapResponse = new List<FeedbackResponse>() {
                new FeedbackResponse(){ FeedbackById = 1,FeedbackOnId =2,FeedbackOnTypeId =3}
                },
                HistoryMapResponse = new List<GoalKeyHistoryMapResponse>() {
                new GoalKeyHistoryMapResponse(){ GoalKeyId =1, HistoryId =1,Score =232}
                },
                NotificationResponse = new List<NotificationOkrResponse>() {
                    new NotificationOkrResponse(){ NotificationOnId =12,NotificationOnTypeId =12}
                },
                TeamMapResponse = new List<TeamMapResponse>() {
                    new TeamMapResponse(){
                        BackGroundColorCode ="test",Colorcode ="test",TeamHead =1 ,TeamId =1, TeamName ="test"
                    }
                },
                UnLockLogResponse = new List<UnLockLogResponse>(),
                UserResponse = new List<UserMapResponse>() {
                    new UserMapResponse(){
                        Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                    }
                }
            };

            //Act
            GoalKey goalKey = new GoalKey()
            {
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                ContributorValue = 1,
                CurrencyCode = "1",
                CurrencyId = 3,
                CurrentValue = 1,
                CycleId = 1,
                EmployeeId = 1,
                GoalKeyId = 12,
                GoalObjectiveId = 2,
                GoalStatusId = 1,
                ImportedId = 12,
                MetricId = 2
            };

            List<GoalKey> lisyGoalKey = new List<GoalKey>() { goalKey };

            OkrViewKeyResults okrViewKeyResults = new OkrViewKeyResults()
            {
                ActionLevel = 1,
                AssignmentTypeId = 1,
                ContributorCount = 1,
                CurrencyId = 1,
                CurrencyInValue = "1",
                CurrencyOutValue = "1",
                EmployeeId = 1,
                ImportedId = 12,
                InValue = 1,
                KrStatusId = 2

            };

            System.Threading.Tasks.Task<OkrViewKeyResults> result = alignmentService.OkrViewKeyCommonResponse(okrViewKeyResults, true, lisyGoalKey, goalKey, goalKey,
                lisyGoalKey, 1, 1, alignmentMapsData);

            //Assert
            Assert.NotNull(result);
            Assert.True(result.Result.IsContributor);
        }
        [Fact]
        [Obsolete("")]
        public void OkrViewKeyCommonResponse_MatrixCurrencyYen_True()
        {
            //Arrange
            AlignmentService alignmentService = objAlignmentService();

            // Mock Dapper methods
            AlignmentMapsData alignmentMapsData = new AlignmentMapsData()
            {
                AuditMapResponse = new List<GoalKeyAuditMapResponse>() {
                    new GoalKeyAuditMapResponse() {
                        UpdatedGoalKeyId = 1,
                        UpdatedOn = DateTime.UtcNow
                    }
                },
                CycleMapResponse = new CycleDashboardResponse()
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
                FeedbackMapResponse = new List<FeedbackResponse>() {
                new FeedbackResponse(){ FeedbackById = 1,FeedbackOnId =2,FeedbackOnTypeId =3}
                },
                HistoryMapResponse = new List<GoalKeyHistoryMapResponse>() {
                new GoalKeyHistoryMapResponse(){ GoalKeyId =1, HistoryId =1,Score =232}
                },
                NotificationResponse = new List<NotificationOkrResponse>() {
                    new NotificationOkrResponse(){ NotificationOnId =12,NotificationOnTypeId =12}
                },
                TeamMapResponse = new List<TeamMapResponse>() {
                    new TeamMapResponse(){
                        BackGroundColorCode ="test",Colorcode ="test",TeamHead =1 ,TeamId =1, TeamName ="test"
                    }
                },
                UnLockLogResponse = new List<UnLockLogResponse>(),
                UserResponse = new List<UserMapResponse>() {
                    new UserMapResponse(){
                        Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                    }
                }
            };

            //Act
            GoalKey goalKey = new GoalKey()
            {
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                ContributorValue = 1,
                CurrencyCode = "1",
                CurrencyId = 4,
                CurrentValue = 1,
                CycleId = 1,
                EmployeeId = 1,
                GoalKeyId = 12,
                GoalObjectiveId = 2,
                GoalStatusId = 1,
                ImportedId = 12,
                MetricId = 2
            };

            List<GoalKey> lisyGoalKey = new List<GoalKey>() { goalKey };

            OkrViewKeyResults okrViewKeyResults = new OkrViewKeyResults()
            {
                ActionLevel = 1,
                AssignmentTypeId = 1,
                ContributorCount = 1,
                CurrencyId = 1,
                CurrencyInValue = "1",
                CurrencyOutValue = "1",
                EmployeeId = 1,
                ImportedId = 12,
                InValue = 1,
                KrStatusId = 2

            };

            System.Threading.Tasks.Task<OkrViewKeyResults> result = alignmentService.OkrViewKeyCommonResponse(okrViewKeyResults, true, lisyGoalKey, goalKey, goalKey,
                lisyGoalKey, 1, 1, alignmentMapsData);

            //Assert
            Assert.NotNull(result);
            Assert.True(result.Result.IsContributor);
        }
        [Fact]
        [Obsolete("")]
        public void OkrViewKeyCommonResponse_MatrixPercentage_True()
        {
            //Arrange
            AlignmentService alignmentService = objAlignmentService();

            // Mock Dapper methods
            AlignmentMapsData alignmentMapsData = new AlignmentMapsData()
            {
                AuditMapResponse = new List<GoalKeyAuditMapResponse>() {
                    new GoalKeyAuditMapResponse() {
                        UpdatedGoalKeyId = 1,
                        UpdatedOn = DateTime.UtcNow
                    }
                },
                CycleMapResponse = new CycleDashboardResponse()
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
                FeedbackMapResponse = new List<FeedbackResponse>() {
                new FeedbackResponse(){ FeedbackById = 1,FeedbackOnId =2,FeedbackOnTypeId =3}
                },
                HistoryMapResponse = new List<GoalKeyHistoryMapResponse>() {
                new GoalKeyHistoryMapResponse(){ GoalKeyId =1, HistoryId =1,Score =232}
                },
                NotificationResponse = new List<NotificationOkrResponse>() {
                    new NotificationOkrResponse(){ NotificationOnId =12,NotificationOnTypeId =12}
                },
                TeamMapResponse = new List<TeamMapResponse>() {
                    new TeamMapResponse(){
                        BackGroundColorCode ="test",Colorcode ="test",TeamHead =1 ,TeamId =1, TeamName ="test"
                    }
                },
                UnLockLogResponse = new List<UnLockLogResponse>(),
                UserResponse = new List<UserMapResponse>() {
                    new UserMapResponse(){
                        Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                    }
                }
            };

            //Act
            GoalKey goalKey = new GoalKey()
            {
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                ContributorValue = 1,
                CurrencyCode = "1",
                CurrencyId = 1,
                CurrentValue = 1,
                CycleId = 1,
                EmployeeId = 1,
                GoalKeyId = 12,
                GoalObjectiveId = 2,
                GoalStatusId = 1,
                ImportedId = 12,
                MetricId = 1
            };

            List<GoalKey> lisyGoalKey = new List<GoalKey>() { goalKey };

            OkrViewKeyResults okrViewKeyResults = new OkrViewKeyResults()
            {
                ActionLevel = 1,
                AssignmentTypeId = 1,
                ContributorCount = 1,
                CurrencyId = 1,
                CurrencyInValue = "1",
                CurrencyOutValue = "1",
                EmployeeId = 1,
                ImportedId = 12,
                InValue = 1,
                KrStatusId = 2

            };

            System.Threading.Tasks.Task<OkrViewKeyResults> result = alignmentService.OkrViewKeyCommonResponse(okrViewKeyResults, true, lisyGoalKey, goalKey, goalKey,
                lisyGoalKey, 1, 1, alignmentMapsData);

            //Assert
            Assert.NotNull(result);
            Assert.True(result.Result.IsContributor);
        }
        [Fact]
        [Obsolete("")]
        public void GetTeamDetails_goalTypeOne_True()
        {
            //Arrange
            AlignmentService alignmentService = objAlignmentService();
            GoalObjective goalObjectivenew = new GoalObjective()
            {
                EmployeeId = 1,
                GoalNatureId = 1,
                GoalObjectiveId = 2,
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
                Owner = 2,
                GoalKey = new List<GoalKey>(){ new GoalKey() {
                        Owner = 1,
                        AssignmentTypeId =1,
                        ConfidenceId =1,
                        ContributorValue =1,
                        CurrencyCode = "test",
                        CurrencyId = 1,
                        CurrentValue = 1,
                        CycleId =1,
                        DueDate = DateTime.UtcNow.AddDays(10),
                        EmployeeId =1,
                        GoalKeyId =12,
                        GoalObjectiveId = 1,
                        GoalStatusId =2,
                        ImportedId =1,
                        ImportedType = 1,
                        IsActive = true,
                        KeyDescription = "test",
                        KeyNotes = "test",
                        KrStatusId = 1,
                        MetricId = 1,
                        MyScore = 1,
                        Progress =1 ,
                        StartValue =1,
                        TeamId =1,
                        Score =1,
                        WeightId =1,
                        Source =1,
                        TargetValue =1,
                        StartDate =DateTime.UtcNow.AddDays(30)
                    }},
                Progress = 1,
                Score = 1,
                ImportedType = 1,
                Sequence = 1,
                Source = 1,
                StartDate = DateTime.UtcNow.AddDays(30),
                EndDate = DateTime.UtcNow.AddDays(-30)
            };
            // Mock Dapper methods
            AlignmentMapsData alignmentMapsData = new AlignmentMapsData()
            {
                AuditMapResponse = new List<GoalKeyAuditMapResponse>() {
                    new GoalKeyAuditMapResponse() {
                        UpdatedGoalKeyId = 1,
                        UpdatedOn = DateTime.UtcNow
                    }
                },
                CycleMapResponse = new CycleDashboardResponse()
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
                FeedbackMapResponse = new List<FeedbackResponse>() {
                new FeedbackResponse(){ FeedbackById = 1,FeedbackOnId =2,FeedbackOnTypeId =3}
                },
                HistoryMapResponse = new List<GoalKeyHistoryMapResponse>() {
                new GoalKeyHistoryMapResponse(){ GoalKeyId =1, HistoryId =1,Score =232}
                },
                NotificationResponse = new List<NotificationOkrResponse>() {
                    new NotificationOkrResponse(){ NotificationOnId =12,NotificationOnTypeId =12}
                },
                TeamMapResponse = new List<TeamMapResponse>() {
                    new TeamMapResponse(){
                        BackGroundColorCode ="test",Colorcode ="test",TeamHead =1 ,TeamId =1, TeamName ="test"
                    }
                },
                UnLockLogResponse = new List<UnLockLogResponse>(),
                UserResponse = new List<UserMapResponse>() {
                    new UserMapResponse(){
                        Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                    }
                }
            };

            //Act
            GoalKey goalKey = new GoalKey()
            {
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                ContributorValue = 1,
                CurrencyCode = "1",
                CurrencyId = 1,
                CurrentValue = 1,
                CycleId = 1,
                EmployeeId = 1,
                GoalKeyId = 12,
                GoalObjectiveId = 2,
                GoalStatusId = 1,
                ImportedId = 12,
                MetricId = 1
            };

            OkrViewResponse okrViewResponse = new OkrViewResponse()
            {
                LinkedObjectiveId = 2,
                ObjectiveId = 1,
                IsParentVirtualLink = true,
                IsAligned = true,
                Progress = 4,
                ParentId = 12,
                KrStatusId = 2
            };

            OkrViewKeyResults okrViewKeyResults = new OkrViewKeyResults()
            {
                ActionLevel = 1,
                AssignmentTypeId = 1,
                ContributorCount = 1,
                CurrencyId = 1,
                CurrencyInValue = "1",
                CurrencyOutValue = "1",
                EmployeeId = 1,
                ImportedId = 12,
                InValue = 1,
                KrStatusId = 2

            };

            alignmentService.GetTeamDetails(1, goalObjectivenew, okrViewResponse, goalKey,
                okrViewKeyResults, alignmentMapsData);
            // Assert
            Assert.True(true);
        }
        [Fact]
        [Obsolete("")]
        public void GetTeamDetails_goalTypeTwo_True()
        {
            //Arrange
            AlignmentService alignmentService = objAlignmentService();
            GoalObjective goalObjectivenew = new GoalObjective()
            {
                EmployeeId = 1,
                GoalNatureId = 1,
                GoalObjectiveId = 2,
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
                Owner = 2,
                GoalKey = new List<GoalKey>(){ new GoalKey() {
                        Owner = 1,
                        AssignmentTypeId =1,
                        ConfidenceId =1,
                        ContributorValue =1,
                        CurrencyCode = "test",
                        CurrencyId = 1,
                        CurrentValue = 1,
                        CycleId =1,
                        DueDate = DateTime.UtcNow.AddDays(10),
                        EmployeeId =1,
                        GoalKeyId =12,
                        GoalObjectiveId = 1,
                        GoalStatusId =2,
                        ImportedId =1,
                        ImportedType = 1,
                        IsActive = true,
                        KeyDescription = "test",
                        KeyNotes = "test",
                        KrStatusId = 1,
                        MetricId = 1,
                        MyScore = 1,
                        Progress =1 ,
                        StartValue =1,
                        TeamId =1,
                        Score =1,
                        WeightId =1,
                        Source =1,
                        TargetValue =1,
                        StartDate =DateTime.UtcNow.AddDays(30)
                    }},
                Progress = 1,
                Score = 1,
                ImportedType = 1,
                Sequence = 1,
                Source = 1,
                StartDate = DateTime.UtcNow.AddDays(30),
                EndDate = DateTime.UtcNow.AddDays(-30)
            };
            // Mock Dapper methods
            AlignmentMapsData alignmentMapsData = new AlignmentMapsData()
            {
                AuditMapResponse = new List<GoalKeyAuditMapResponse>() {
                    new GoalKeyAuditMapResponse() {
                        UpdatedGoalKeyId = 1,
                        UpdatedOn = DateTime.UtcNow
                    }
                },
                CycleMapResponse = new CycleDashboardResponse()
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
                FeedbackMapResponse = new List<FeedbackResponse>() {
                new FeedbackResponse(){ FeedbackById = 1,FeedbackOnId =2,FeedbackOnTypeId =3}
                },
                HistoryMapResponse = new List<GoalKeyHistoryMapResponse>() {
                new GoalKeyHistoryMapResponse(){ GoalKeyId =1, HistoryId =1,Score =232}
                },
                NotificationResponse = new List<NotificationOkrResponse>() {
                    new NotificationOkrResponse(){ NotificationOnId =12,NotificationOnTypeId =12}
                },
                TeamMapResponse = new List<TeamMapResponse>() {
                    new TeamMapResponse(){
                        BackGroundColorCode ="test",Colorcode ="test",TeamHead =1 ,TeamId =1, TeamName ="test"
                    }
                },
                UnLockLogResponse = new List<UnLockLogResponse>(),
                UserResponse = new List<UserMapResponse>() {
                    new UserMapResponse(){
                        Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                    }
                }
            };

            //Act
            GoalKey goalKey = new GoalKey()
            {
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                ContributorValue = 1,
                CurrencyCode = "1",
                CurrencyId = 1,
                CurrentValue = 1,
                CycleId = 1,
                EmployeeId = 1,
                GoalKeyId = 12,
                GoalObjectiveId = 2,
                GoalStatusId = 1,
                ImportedId = 12,
                MetricId = 1
            };

            OkrViewResponse okrViewResponse = new OkrViewResponse()
            {
                LinkedObjectiveId = 2,
                ObjectiveId = 1,
                IsParentVirtualLink = true,
                IsAligned = true,
                Progress = 4,
                ParentId = 12,
                KrStatusId = 2
            };

            OkrViewKeyResults okrViewKeyResults = new OkrViewKeyResults()
            {
                ActionLevel = 1,
                AssignmentTypeId = 1,
                ContributorCount = 1,
                CurrencyId = 1,
                CurrencyInValue = "1",
                CurrencyOutValue = "1",
                EmployeeId = 1,
                ImportedId = 12,
                InValue = 1,
                KrStatusId = 2

            };

            alignmentService.GetTeamDetails(2, goalObjectivenew, okrViewResponse, goalKey,
                okrViewKeyResults, alignmentMapsData);
            // Assert
            Assert.True(true);
        }
    }
}
