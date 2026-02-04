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
    public class ConfidenceServiceTest
    {
        private readonly Mock<IServicesAggregator> mockIServicesAggregator;

        private readonly Mock<ICommonService> mockICommonService;
        private readonly Mock<ILogger<DashboardService>> mockILogger;

        private readonly Mock<IRepositoryAsync<GoalKey>> mockGoalKey;
        private readonly Mock<IRepositoryAsync<ConfidenceAudit>> mockConfidenceAudit;
        private readonly Mock<IRepositoryAsync<Constant>> mockConstant;
        private readonly Mock<IRepositoryAsync<TeamCycleDetails>> mockTeamCycleDetails;

        public ConfidenceServiceTest()
        {
            mockGoalKey = new Mock<IRepositoryAsync<GoalKey>>();
            mockConfidenceAudit = new Mock<IRepositoryAsync<ConfidenceAudit>>();
            mockConstant = new Mock<IRepositoryAsync<Constant>>();
            mockTeamCycleDetails = new Mock<IRepositoryAsync<TeamCycleDetails>>();

            mockIServicesAggregator = new Mock<IServicesAggregator>();

            mockICommonService = new Mock<ICommonService>();
            mockILogger = new Mock<ILogger<DashboardService>>();

            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalKey>())
              .Returns(mockGoalKey.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<ConfidenceAudit>())
                .Returns(mockConfidenceAudit.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<Constant>())
                .Returns(mockConstant.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<TeamCycleDetails>())
               .Returns(mockTeamCycleDetails.Object);

            AlignStatusResponse alignStatusResponse = new AlignStatusResponse()
            {
                AlignStatus = 1,
                IsAligned = false
            };
            mockICommonService.Setup(p => p.GetGoalKeySource(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<bool>()))
                .ReturnsAsync(alignStatusResponse);

            List<KrContributors> listKrContributors = new List<KrContributors>() {
                new KrContributors(){
                    AssignmentTypeId = 1,
                    ConfidenceId =1,
                     ContributorValue =2,
                     CurrencyCode ="1",
                     CurrencyId =1,
                     CurrentValue =1,
                     EmployeeId =1,
                     GoalObjectiveId =1,
                     GoalId =1,
                     GoalStatusId =1,
                     ImportedId =1,
                     ImportedType =1,
                     IsActive = true,
                     KeyDescription = "test",
                     CycleId =1,
                     KeyNotes = "test",
                     KrStatusId =1,
                     MetricId =1,
                     Owner =1,
                     Progress =1,
                     Score =1,
                     Source =1,
                     TargetValue =1,
                     TeamId =1,
                     StartValue =0,
                     WeightId =1,
                     StartDate = DateTime.UtcNow.AddDays(-30),
                     DueDate = DateTime.UtcNow
                }
            };
            mockICommonService.Setup(p => p.GetAllLevelKrContributors(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<long>()))
               .Returns(listKrContributors);

            List<CycleDetails> listCycleDetails = new List<CycleDetails>() {
            new CycleDetails()
                {
                    IsCurrentYear = true,
                    QuarterDetails = new List<QuarterDetails>(){
                        new QuarterDetails(){
                            EndDate = DateTime.UtcNow.AddDays(20),
                            IsCurrentQuarter = true,
                            OrganisationCycleId = 1,
                            StartDate = DateTime.UtcNow,
                            Symbol = "1"
                        }
                    },
                    Year = "2022"
                }
            };
            mockICommonService.Setup(p => p.GetOrganisationCycleDetail(It.IsAny<long>(), It.IsAny<string>()))
              .Returns(listCycleDetails);

            CycleLockDate cycleLockDate = new CycleLockDate()
            {
                GoalSubmitDate = DateTime.UtcNow,
                IsGaolLocked = false,
                IsScoreLocked = false
            };

            mockICommonService.Setup(p => p.IsOkrLocked(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<long>()
                , It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()))
              .ReturnsAsync(cycleLockDate);

            GoalKeyAudit goalKeyAudit = new GoalKeyAudit()
            {
                GoalKeyAuditId = 1,
                NewValue = "1",
                OldValue = "0",
                UpdatedColumn = "1",
                UpdatedGoalKeyId = 1,
                UpdatedBy = 1,
                UpdatedOn = DateTime.UtcNow
            };
            mockICommonService.Setup(p => p.LatestUpdateGoalKey(It.IsAny<long>()))
             .Returns(goalKeyAudit);

            List<ContributorsResponse> listContributorResponse = new List<ContributorsResponse>() {
                new ContributorsResponse(){
                    AssignmentTypeId =1,
                     BackGroundColorCode = "test"
                }
            };

            mockICommonService.Setup(p => p.GetContributor(It.IsAny<int>(), It.IsAny<long>(),
                It.IsAny<List<UserResponse>>(), It.IsAny<UserIdentity>(), It.IsAny<decimal>()))
             .Returns(listContributorResponse);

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

            mockICommonService.Setup(p => p.GetGoalObjectiveSource(It.IsAny<long>(), It.IsAny<long>()))
             .ReturnsAsync(alignStatusResponse);

            OrganisationCycleDetails organisationCycleDetails = new OrganisationCycleDetails()
            {
                CycleDetails = new List<CycleDetails>() {
                    new CycleDetails(){
                        Year = "2022",
                        IsCurrentYear = true,
                        QuarterDetails = new List<QuarterDetails>(){
                            new QuarterDetails(){
                                IsCurrentQuarter = true,
                                OrganisationCycleId =1,
                                EndDate = DateTime.UtcNow.AddDays(12),
                                StartDate = DateTime.UtcNow,
                                Symbol = "1"
                            }
                        }
                    }
                },
                CycleDuration = "1",
                CycleDurationId = 1,
                OrganisationId = "1",
                OrganisationName = "test"
            };
            mockICommonService.Setup(p => p.GetOrganisationCycleDurationId(It.IsAny<long>(), It.IsAny<string>()))
             .Returns(organisationCycleDetails);
            List<AllLevelObjectiveResponse> listAllLevelObjectiveResponse = new List<AllLevelObjectiveResponse>() {
                new AllLevelObjectiveResponse(){
                    Year = 2022,
                    TeamId =1,
                    StartDate = DateTime.UtcNow,
                    Score = 1,
                    Progress =1,
                    Owner =1,
                    EmployeeId =1,
                    EndDate = DateTime.UtcNow.AddDays(30),
                    GoalId =1,
                    GoalImportedId =1,
                    GoalStatusId =1,
                    GoalTypeId =1,
                    ImportedId =1,
                    ImportedType =1,
                    IsActive = true,
                    IsCoachCreation = true,
                    LinkedObjectiveId =1,
                    ObjectiveCycleId =1,
                    ObjectiveDescription = "test",
                    ObjectiveName = "test",
                    ObjLevel =1,
                    Sequence =1,
                    Source =1
                }
            };
            mockICommonService.Setup(p => p.GetObjectiveSubCascading(It.IsAny<long>()))
             .Returns(listAllLevelObjectiveResponse);
            List<TeamDetails> listTeamDetails = new List<TeamDetails>() {
                new TeamDetails(){
                    OrganisationName = "test",
                    OrganisationId =1,
                    BackGroundColorCode ="test",
                    ColorCode ="test",
                    ImagePath ="test",
                    LeaderDesignation ="test",
                    LeaderFirstName = "test",
                    LeaderLastName ="test",
                    MembersCount = 1,
                    OrganisationHead = 1,
                    ParentId =1,
                    TeamEmployees = new List<TeamEmployeeDetails>(){
                        new TeamEmployeeDetails(){
                            BackGroundColorCode = "test",
                            ColorCode = "test",
                            Designation ="test",
                            EmployeeCode = "1",
                            EmployeeId =1,
                            FirstName = "test",
                            ImagePath = "test",
                            IsAlreadyAligned =false,
                            LastName ="test",
                            OrganisationId =1,
                            TeamId =1
                        }
                    }
                }
            };
            mockICommonService.Setup(p => p.GetTeamEmployees())
            .ReturnsAsync(listTeamDetails);
            // Mapper Mock
            //mockICommonService.Setup(m => m.Mapper.Map<GoalObjective>(It.IsAny<MyGoalsRequest>()))
            //   .Returns((MyGoalsRequest src) => new GoalObjective());

            //mockICommonService.Setup(m => m.Mapper.Map<List<GoalKeyDetails>>(It.IsAny<List<GoalKey>>()))
            //   .Returns((List<GoalKey> src) => new List<GoalKeyDetails>());

            //mockICommonService.Setup(m => m.Mapper.Map<GoalKey>(It.IsAny<ContributorDetailRequest>()))
            //   .Returns((ContributorDetailRequest src) => new GoalKey());

            SetUp();
        }
        [Obsolete("")]
        public ConfidenceService objConfidenceService()
        {
            return new ConfidenceService(mockIServicesAggregator.Object, mockICommonService.Object,
                 mockILogger.Object);
        }
        private void SetUp()
        {
            // Mock ConfidenceAudit
            List<ConfidenceAudit> objConfidenceAuditValue = new List<ConfidenceAudit>()
            {
                new ConfidenceAudit(){
                    EmployeeId = 1,
                    ImportedId = 1,
                    GoalKeyId =1,
                    CycleId =1,
                    ConfidenceId =1,
                    ConfidenceAuditId =1,
                    ContributorAverage =1,
                    UpdatedBy =1,
                    UpdatedOn = DateTime.UtcNow
                }
            };

            IQueryable<ConfidenceAudit> objConfidenceAudit = objConfidenceAuditValue.AsQueryable().BuildMock();

            mockConfidenceAudit.Setup(p => p.GetQueryable()).Returns(objConfidenceAudit);

            mockConfidenceAudit.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<ConfidenceAudit, bool>>>()))
                .ReturnsAsync(new ConfidenceAudit()
                {
                    EmployeeId = 1,
                    ImportedId = 1,
                    GoalKeyId = 1,
                    CycleId = 1,
                    ConfidenceId = 1,
                    ConfidenceAuditId = 1,
                    ContributorAverage = 1,
                    UpdatedBy = 1,
                    UpdatedOn = DateTime.UtcNow
                });

            // Mock Constant
            List<Constant> objConstant = new List<Constant>()
            {
                new Constant(){
                    IsActive = true,
                    ConstantDescription = "test",
                    ConstantId =1,
                    ConstantName = "ConfidenceAlertDays",
                    ConstantValue = "1"
                }
            };

            IQueryable<Constant> objConstantValue = objConstant.AsQueryable().BuildMock();

            mockConstant.Setup(p => p.GetQueryable()).Returns(objConstantValue);

            mockConstant.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<Constant, bool>>>()))
                .ReturnsAsync(new Constant()
                {
                    IsActive = true,
                    ConstantDescription = "test",
                    ConstantId = 1,
                    ConstantName = "ConfidenceAlertDays",
                    ConstantValue = "1"
                });

            // Mock GoalKey
            List<GoalKey> objGoalKey = new List<GoalKey>()
            {
                new GoalKey(){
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
                        GoalKeyId =1,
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
                        Score = 1,
                        WeightId =1,
                        Source =1,
                        TargetValue =1,
                        StartDate = DateTime.UtcNow.AddDays(30)
                }
            };

            IQueryable<GoalKey> objGoalKeyValue = objGoalKey.AsQueryable().BuildMock();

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
                    KrStatusId = 1,
                    MetricId = 1,
                    MyScore = 1,
                    Progress = 1,
                    StartValue = 1,
                    TeamId = 1,
                    Score = 1,
                    WeightId = 1,
                    Source = 1,
                    TargetValue = 1,
                    StartDate = DateTime.UtcNow.AddDays(30)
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
        }

        [Fact]
        [Obsolete("")]
        public void Audit_ConfidenceAuditNotNull_True()
        {
            //Arrange
            ConfidenceService myConfidenceService = objConfidenceService();
            ConfidenceAuditRequest confidenceAuditRequest = new ConfidenceAuditRequest()
            {
                ConfidenceId = 1,
                CycleId = 1,
                EmployeeId = 1,
                GoalKeyId = 1,
                ImportedId = 1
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
            System.Threading.Tasks.Task<bool> result = myConfidenceService.Audit(confidenceAuditRequest, userIdentity);
            // Assert
            Assert.True(result.Result);
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void Audit_ConfidenceAuditNull_True()
        {
            //Arrange
            ConfidenceService myConfidenceService = objConfidenceService();
            ConfidenceAuditRequest confidenceAuditRequest = new ConfidenceAuditRequest()
            {
                ConfidenceId = 1,
                CycleId = 1,
                EmployeeId = 1,
                GoalKeyId = 2,
                ImportedId = 1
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
            System.Threading.Tasks.Task<bool> result = myConfidenceService.Audit(confidenceAuditRequest, userIdentity);
            // Assert
            Assert.True(result.Result);
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateConfidence_True()
        {
            //Arrange
            ConfidenceService myConfidenceService = objConfidenceService();
            ConfidenceRequest confidenceRequest = new ConfidenceRequest()
            {
                ConfidenceId = 1,
                GoalKeyId = 1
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
            System.Threading.Tasks.Task<bool> result = myConfidenceService.UpdateConfidence(confidenceRequest, userIdentity);
            // Assert
            Assert.True(result.Result);
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetConfidenceAlert_NotNull()
        {
            //Arrange
            ConfidenceService myConfidenceService = objConfidenceService();
            // Mock GoalKey
            List<GoalKey> objGoalKey = new List<GoalKey>()
            {
                new GoalKey(){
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
                        GoalKeyId =1,
                        GoalObjectiveId = 1,
                        GoalStatusId =2,
                        ImportedId =1,
                        ImportedType = 1,
                        IsActive = true,
                        KeyDescription = "test",
                        KeyNotes = "test",
                        KrStatusId = 2,
                        MetricId = 1,
                        MyScore = 1,
                        Progress =1 ,
                        StartValue =1,
                        TeamId =1,
                        Score = 1,
                        WeightId =1,
                        Source =1,
                        TargetValue =1,
                        StartDate = DateTime.UtcNow.AddDays(30)
                }
            };

            IQueryable<GoalKey> objGoalKeyValue = objGoalKey.AsQueryable().BuildMock();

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
                    KrStatusId = 2,
                    MetricId = 1,
                    MyScore = 1,
                    Progress = 1,
                    StartValue = 1,
                    TeamId = 1,
                    Score = 1,
                    WeightId = 1,
                    Source = 1,
                    TargetValue = 1,
                    StartDate = DateTime.UtcNow.AddDays(30)
                });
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
            System.Threading.Tasks.Task<ConfidenceAlertResponse> result = myConfidenceService.GetConfidenceAlert(userIdentity, 1);
            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateKeyResults_NotNull()
        {
            //Arrange
            ConfidenceService myConfidenceService = objConfidenceService();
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
                Progress = 1,
                StartValue = 1,
                TeamId = 1,
                Score = 1,
                WeightId = 1,
                Source = 1,
                TargetValue = 1,
                StartDate = DateTime.UtcNow.AddDays(30)
            };

            System.Threading.Tasks.Task result = myConfidenceService.UpdateKeyResults(objGoalKey);
            // Assert
            Assert.NotNull(result);
        }
    }
}
