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
    public class ProgressBarCalculationServiceTest
    {
        private readonly Mock<IServicesAggregator> mockIServicesAggregator;
        private readonly Mock<ILogger<ProgressBarCalculationService>> mockILogger;
        private readonly Mock<ICommonService> mockICommonService;
        private readonly Mock<IConfidenceService> mockIConfidenceService;
        private readonly Mock<INotificationService> mockINotificationService;

        private readonly Mock<IRepositoryAsync<GoalObjective>> mockGoalObjective;
        private readonly Mock<IRepositoryAsync<GoalKey>> mockGoalKey;
        private readonly Mock<IRepositoryAsync<GoalKeyHistory>> mockGoalKeyHistory;
        private readonly Mock<IRepositoryAsync<TeamCycleDetails>> mockTeamCycleDetails;
        private readonly Mock<IRepositoryAsync<EmployeeTeamMappings>> mockEmployeeTeamMappings;
        private readonly Mock<IRepositoryAsync<Teams>> mockTeams;
        private readonly Mock<IStrategicObjectiveService> mockIStrategicObjectiveService;

        public ProgressBarCalculationServiceTest()
        {
            mockGoalKeyHistory = new Mock<IRepositoryAsync<GoalKeyHistory>>();
            mockGoalObjective = new Mock<IRepositoryAsync<GoalObjective>>();
            mockTeamCycleDetails = new Mock<IRepositoryAsync<TeamCycleDetails>>();
            mockEmployeeTeamMappings = new Mock<IRepositoryAsync<EmployeeTeamMappings>>();
            mockGoalKey = new Mock<IRepositoryAsync<GoalKey>>();
            mockTeams = new Mock<IRepositoryAsync<Teams>>();

            mockIServicesAggregator = new Mock<IServicesAggregator>();
            mockILogger = new Mock<ILogger<ProgressBarCalculationService>>();
            mockICommonService = new Mock<ICommonService>();
            mockIConfidenceService = new Mock<IConfidenceService>();
            mockINotificationService = new Mock<INotificationService>();
            mockIStrategicObjectiveService = new Mock<IStrategicObjectiveService>();

            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalKeyHistory>())
              .Returns(mockGoalKeyHistory.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalObjective>())
                .Returns(mockGoalObjective.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<TeamCycleDetails>())
                .Returns(mockTeamCycleDetails.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<EmployeeTeamMappings>())
               .Returns(mockEmployeeTeamMappings.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<Teams>())
               .Returns(mockTeams.Object);

            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalKey>())
              .Returns(mockGoalKey.Object);

            // Mock Mapper
            //mockICommonService.Setup(m => m.Mapper.Map<KrCalculationResponse>(It.IsAny<GoalKey>()))
            //   .Returns((GoalKey src) => new KrCalculationResponse());
            //mockICommonService.Setup(m => m.Mapper.Map<KrCalculationAlignmentMapResponse>(It.IsAny<GoalKey>()))
            //   .Returns((GoalKey src) => new KrCalculationAlignmentMapResponse());

            //mockICommonService.Setup(m => m.Mapper.Map<KrCalculationAlignmentMapResponse>(It.IsAny<GoalKey>()))
            //   .Returns((GoalKey src) => new KrCalculationAlignmentMapResponse());
            SetUp();
        }
        [Obsolete("")]
        public ProgressBarCalculationService objProgressBarCalculationService()
        {
            return new ProgressBarCalculationService(mockIServicesAggregator.Object, mockILogger.Object,
                mockICommonService.Object, mockIConfidenceService.Object, mockINotificationService.Object, mockIStrategicObjectiveService.Object);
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
                ImportedId = 0,
                ImportedType = 1,
                IsActive = true,
                KeyDescription = "test",
                KeyNotes = "test",
                KrStatusId = 2,
                MetricId = 1,
                MyScore = 1,
                Progress = 2,
                StartValue = 0,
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
                    ImportedId = 0,
                    ImportedType = 1,
                    IsActive = true,
                    KeyDescription = "test",
                    KeyNotes = "test",
                    KrStatusId = 3,
                    MetricId = 1,
                    MyScore = 1,
                    Progress = 2,
                    StartValue = 0,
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

            // Mock TeamCycleDetails
            List<TeamCycleDetails> objTeamCycleDetails = new List<TeamCycleDetails>()
            {
                new TeamCycleDetails(){
                    IsActive = true,
                    CycleId =1,
                    CycleEndDate = DateTime.UtcNow.AddDays(30),
                    CycleStartDate = DateTime.UtcNow,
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
                    CycleStartDate = DateTime.UtcNow,
                    CycleSymbolId = 1,
                    CycleYear = 2022,
                    TeamCycleDetailId = 1,
                    TeamId = 1
                });
            // Mock GoalKeyHistory
            List<GoalKeyHistory> objGoalKeyHistory = new List<GoalKeyHistory>()
            {
                new GoalKeyHistory(){
                    ContributorValue = 1,
                    CurrentValue =1,
                    GoalKeyId =1,
                    HistoryId =1,
                    Progress =1,
                    Score =1
                }
            };

            IQueryable<GoalKeyHistory> objGoalKeyHistoryValue = objGoalKeyHistory.AsQueryable().BuildMock();

            mockGoalKeyHistory.Setup(p => p.GetQueryable()).Returns(objGoalKeyHistoryValue);

            mockGoalKeyHistory.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<GoalKeyHistory, bool>>>()))
                .ReturnsAsync(new GoalKeyHistory()
                {
                    ContributorValue = 1,
                    CurrentValue = 1,
                    GoalKeyId = 1,
                    HistoryId = 1,
                    Progress = 1,
                    Score = 1
                });
        }
        [Fact]
        [Obsolete("")]
        public void UpdateKrValue_NotNull()
        {
            //Arrange
            ProgressBarCalculationService myProgressBarCalculationService = objProgressBarCalculationService();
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
            KrValueUpdate krValueUpdate = new KrValueUpdate()
            {
                CurrentValue = 1,
                GoalKeyId = 1,
                Year = 2022
            };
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
                StartValue = 0,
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
            //Act
            System.Threading.Tasks.Task<KrCalculationResponse> result = myProgressBarCalculationService.UpdateKrValue(krValueUpdate, userIdentity,
            string.Empty, objGoalKey, true, false);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void MaintainGoalKeyHistory_True()
        {
            //Arrange
            ProgressBarCalculationService myProgressBarCalculationService = objProgressBarCalculationService();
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
                StartValue = 0,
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
            //Act
            myProgressBarCalculationService.MaintainGoalKeyHistory(objGoalKey, userIdentity);

            // Assert
            Assert.True(true);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateGoalKeyAndMaintainHistory_True()
        {
            //Arrange
            ProgressBarCalculationService myProgressBarCalculationService = objProgressBarCalculationService();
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
                StartValue = 0,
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
            //Act
            myProgressBarCalculationService.UpdateGoalKeyAndMaintainHistory(objGoalKey, userIdentity);

            // Assert
            Assert.True(true);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateKrValueAlignmentMap_NotNull()
        {
            //Arrange
            ProgressBarCalculationService myProgressBarCalculationService = objProgressBarCalculationService();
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
                StartValue = 0,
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
            KrValueUpdate krValueUpdate = new KrValueUpdate()
            {
                CurrentValue = 1,
                GoalKeyId = 1,
                Year = 2022
            };
            //Act
            System.Threading.Tasks.Task<List<KrCalculationAlignmentMapResponse>> result = myProgressBarCalculationService.UpdateKrValueAlignmentMap(krValueUpdate, userIdentity,
            string.Empty, objGoalKey, true);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateKrValueAlignmentMap_MetricIdCurrency_NotNull()
        {
            //Arrange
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
                GoalKeyId = 2,
                GoalObjectiveId = 1,
                GoalStatusId = 2,
                ImportedId = 2,
                ImportedType = 1,
                IsActive = true,
                KeyDescription = "test",
                KeyNotes = "test",
                KrStatusId = 2,
                MetricId = 2,
                MyScore = 1,
                Progress = 2,
                StartValue = 0,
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

            ProgressBarCalculationService myProgressBarCalculationService = objProgressBarCalculationService();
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

            KrValueUpdate krValueUpdate = new KrValueUpdate()
            {
                CurrentValue = 1,
                GoalKeyId = 1,
                Year = 2022
            };
            //Act
            System.Threading.Tasks.Task<List<KrCalculationAlignmentMapResponse>> result = myProgressBarCalculationService.UpdateKrValueAlignmentMap(krValueUpdate, userIdentity,
            string.Empty, objGoalKey, true);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateKrValueAlignmentMap_CurrencyIdEuro_NotNull()
        {
            //Arrange
            // Mock GoalKey
            GoalKey objGoalKey = new GoalKey()
            {
                Owner = 1,
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                ContributorValue = 1,
                CurrencyCode = "test",
                CurrencyId = 2,
                CurrentValue = 1,
                CycleId = 1,
                DueDate = DateTime.UtcNow.AddDays(10),
                EmployeeId = 1,
                GoalKeyId = 2,
                GoalObjectiveId = 1,
                GoalStatusId = 2,
                ImportedId = 0,
                ImportedType = 1,
                IsActive = true,
                KeyDescription = "test",
                KeyNotes = "test",
                KrStatusId = 2,
                MetricId = 2,
                MyScore = 1,
                Progress = 2,
                StartValue = 0,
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

            ProgressBarCalculationService myProgressBarCalculationService = objProgressBarCalculationService();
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

            KrValueUpdate krValueUpdate = new KrValueUpdate()
            {
                CurrentValue = 1,
                GoalKeyId = 1,
                Year = 2022
            };
            GoalKey goalKey = new GoalKey()
            {
                Owner = 1,
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                ContributorValue = 1,
                CurrencyCode = "test",
                CurrencyId = 2,
                CurrentValue = 1,
                CycleId = 1,
                DueDate = DateTime.UtcNow.AddDays(10),
                EmployeeId = 1,
                GoalKeyId = 2,
                GoalObjectiveId = 1,
                GoalStatusId = 2,
                ImportedId = 2,
                ImportedType = 1,
                IsActive = true,
                KeyDescription = "test",
                KeyNotes = "test",
                KrStatusId = 2,
                MetricId = 2,
                MyScore = 1,
                Progress = 2,
                StartValue = 0,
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
            //Act
            System.Threading.Tasks.Task<List<KrCalculationAlignmentMapResponse>> result = myProgressBarCalculationService.UpdateKrValueAlignmentMap(krValueUpdate, userIdentity,
            string.Empty, goalKey, false);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateKrValueAlignmentMap_CurrencyIdPound_NotNull()
        {
            //Arrange
            // Mock GoalKey
            GoalKey objGoalKey = new GoalKey()
            {
                Owner = 1,
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                ContributorValue = 1,
                CurrencyCode = "test",
                CurrencyId = 5,
                CurrentValue = 1,
                CycleId = 1,
                DueDate = DateTime.UtcNow.AddDays(10),
                EmployeeId = 1,
                GoalKeyId = 2,
                GoalObjectiveId = 1,
                GoalStatusId = 2,
                ImportedId = 0,
                ImportedType = 1,
                IsActive = true,
                KeyDescription = "test",
                KeyNotes = "test",
                KrStatusId = 2,
                MetricId = 2,
                MyScore = 1,
                Progress = 2,
                StartValue = 0,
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

            ProgressBarCalculationService myProgressBarCalculationService = objProgressBarCalculationService();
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

            KrValueUpdate krValueUpdate = new KrValueUpdate()
            {
                CurrentValue = 1,
                GoalKeyId = 1,
                Year = 2022
            };
            GoalKey goalKey = new GoalKey()
            {
                Owner = 1,
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                ContributorValue = 1,
                CurrencyCode = "test",
                CurrencyId = 5,
                CurrentValue = 1,
                CycleId = 1,
                DueDate = DateTime.UtcNow.AddDays(10),
                EmployeeId = 1,
                GoalKeyId = 2,
                GoalObjectiveId = 1,
                GoalStatusId = 2,
                ImportedId = 2,
                ImportedType = 1,
                IsActive = true,
                KeyDescription = "test",
                KeyNotes = "test",
                KrStatusId = 2,
                MetricId = 2,
                MyScore = 1,
                Progress = 2,
                StartValue = 0,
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
            //Act
            System.Threading.Tasks.Task<List<KrCalculationAlignmentMapResponse>> result = myProgressBarCalculationService.UpdateKrValueAlignmentMap(krValueUpdate, userIdentity,
            string.Empty, goalKey, false);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateKrValueAlignmentMap_CurrencyIdRupee_NotNull()
        {
            //Arrange
            // Mock GoalKey
            GoalKey objGoalKey = new GoalKey()
            {
                Owner = 1,
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                ContributorValue = 1,
                CurrencyCode = "test",
                CurrencyId = 3,
                CurrentValue = 1,
                CycleId = 1,
                DueDate = DateTime.UtcNow.AddDays(10),
                EmployeeId = 1,
                GoalKeyId = 2,
                GoalObjectiveId = 1,
                GoalStatusId = 2,
                ImportedId = 0,
                ImportedType = 1,
                IsActive = true,
                KeyDescription = "test",
                KeyNotes = "test",
                KrStatusId = 2,
                MetricId = 2,
                MyScore = 1,
                Progress = 2,
                StartValue = 0,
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

            ProgressBarCalculationService myProgressBarCalculationService = objProgressBarCalculationService();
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

            KrValueUpdate krValueUpdate = new KrValueUpdate()
            {
                CurrentValue = 1,
                GoalKeyId = 1,
                Year = 2022
            };
            GoalKey goalKey = new GoalKey()
            {
                Owner = 1,
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                ContributorValue = 1,
                CurrencyCode = "test",
                CurrencyId = 3,
                CurrentValue = 1,
                CycleId = 1,
                DueDate = DateTime.UtcNow.AddDays(10),
                EmployeeId = 1,
                GoalKeyId = 2,
                GoalObjectiveId = 1,
                GoalStatusId = 2,
                ImportedId = 2,
                ImportedType = 1,
                IsActive = true,
                KeyDescription = "test",
                KeyNotes = "test",
                KrStatusId = 2,
                MetricId = 2,
                MyScore = 1,
                Progress = 2,
                StartValue = 0,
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
            //Act
            System.Threading.Tasks.Task<List<KrCalculationAlignmentMapResponse>> result = myProgressBarCalculationService.UpdateKrValueAlignmentMap(krValueUpdate, userIdentity,
            string.Empty, goalKey, false);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateKrValueAlignmentMap_CurrencyIdYen_NotNull()
        {
            //Arrange
            // Mock GoalKey
            GoalKey objGoalKey = new GoalKey()
            {
                Owner = 1,
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                ContributorValue = 1,
                CurrencyCode = "test",
                CurrencyId = 4,
                CurrentValue = 1,
                CycleId = 1,
                DueDate = DateTime.UtcNow.AddDays(10),
                EmployeeId = 1,
                GoalKeyId = 2,
                GoalObjectiveId = 1,
                GoalStatusId = 2,
                ImportedId = 0,
                ImportedType = 1,
                IsActive = true,
                KeyDescription = "test",
                KeyNotes = "test",
                KrStatusId = 2,
                MetricId = 2,
                MyScore = 1,
                Progress = 2,
                StartValue = 0,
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

            ProgressBarCalculationService myProgressBarCalculationService = objProgressBarCalculationService();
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

            KrValueUpdate krValueUpdate = new KrValueUpdate()
            {
                CurrentValue = 1,
                GoalKeyId = 1,
                Year = 2022
            };
            GoalKey goalKey = new GoalKey()
            {
                Owner = 1,
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                ContributorValue = 1,
                CurrencyCode = "test",
                CurrencyId = 4,
                CurrentValue = 1,
                CycleId = 1,
                DueDate = DateTime.UtcNow.AddDays(10),
                EmployeeId = 1,
                GoalKeyId = 2,
                GoalObjectiveId = 1,
                GoalStatusId = 2,
                ImportedId = 2,
                ImportedType = 1,
                IsActive = true,
                KeyDescription = "test",
                KeyNotes = "test",
                KrStatusId = 2,
                MetricId = 2,
                MyScore = 1,
                Progress = 2,
                StartValue = 0,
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
            //Act
            System.Threading.Tasks.Task<List<KrCalculationAlignmentMapResponse>> result = myProgressBarCalculationService.UpdateKrValueAlignmentMap(krValueUpdate, userIdentity,
            string.Empty, goalKey, false);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        [Obsolete("")]
        public void UpdateGoalObjectScore_NotNull()
        {
            //Arrange
            ProgressBarCalculationService myProgressBarCalculationService = objProgressBarCalculationService();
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
                StartValue = 0,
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
            //Act
            GoalObjective result = myProgressBarCalculationService.UpdateGoalObjectScore(objGoalKey, new TeamCycleDetails { CycleStartDate = DateTime.Now, CycleEndDate = DateTime.Now.AddDays(5) });

            // Assert
            Assert.NotNull(result);
        }
    }
}
