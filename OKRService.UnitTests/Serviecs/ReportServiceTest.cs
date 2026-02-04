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
    public class ReportServiceTest
    {
        private readonly Mock<IServicesAggregator> mockIServicesAggregator;
        private readonly Mock<IMyGoalsService> mockIMyGoalsService;

        private readonly Mock<IDapper> mockIDapper;

        private readonly Mock<ICommonService> mockICommonService;
        private readonly Mock<ILogger<ReportService>> mockILogger;

        private readonly Mock<IRepositoryAsync<GoalObjective>> mockGoalObjective;
        private readonly Mock<IRepositoryAsync<GoalKey>> mockGoalKey;
        private readonly Mock<IRepositoryAsync<GoalKeyHistory>> mockGoalKeyHistory;
        private readonly Mock<IRepositoryAsync<Employees>> mockEmployees;
        private readonly Mock<IRepositoryAsync<Constant>> mockConstant;
        private readonly Mock<IRepositoryAsync<GoalKeyAudit>> mockGoalKeyAudit;
        private readonly Mock<IRepositoryAsync<UnlockSupportTeam>> mockUnlockSupportTeam;

        public ReportServiceTest()
        {
            mockGoalObjective = new Mock<IRepositoryAsync<GoalObjective>>();
            mockGoalKey = new Mock<IRepositoryAsync<GoalKey>>();
            mockGoalKeyHistory = new Mock<IRepositoryAsync<GoalKeyHistory>>();
            mockEmployees = new Mock<IRepositoryAsync<Employees>>();

            mockConstant = new Mock<IRepositoryAsync<Constant>>();
            mockGoalKeyAudit = new Mock<IRepositoryAsync<GoalKeyAudit>>();
            mockUnlockSupportTeam = new Mock<IRepositoryAsync<UnlockSupportTeam>>();

            mockIServicesAggregator = new Mock<IServicesAggregator>();
            mockIMyGoalsService = new Mock<IMyGoalsService>();
            mockIDapper = new Mock<IDapper>();
            mockICommonService = new Mock<ICommonService>();
            mockILogger = new Mock<ILogger<ReportService>>();

            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<Constant>())
                .Returns(mockConstant.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalObjective>())
                .Returns(mockGoalObjective.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalKey>())
               .Returns(mockGoalKey.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalKeyAudit>())
               .Returns(mockGoalKeyAudit.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<UnlockSupportTeam>())
               .Returns(mockUnlockSupportTeam.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalKeyHistory>())
               .Returns(mockGoalKeyHistory.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<Employees>())
               .Returns(mockEmployees.Object);
            // Mock Common 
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

            EmployeeResult employeeResult = new EmployeeResult()
            {
                Results = new List<UserResponse>() {
                    new UserResponse {
                        EmployeeId = 106,
                        Designation = "test"
                    } }
            };

            mockICommonService.Setup(e => e.GetAllUserFromUsers(It.IsAny<string>())).Returns(employeeResult);

            List<ContributorsDotResponse> listContributorsDotResponse = new List<ContributorsDotResponse>() {
                new ContributorsDotResponse(){
                    Designation = "test",
                    DueDate = DateTime.UtcNow,
                    EmployeeId = 1,
                    FirstName  = "test",
                    GoalObjectiveId = 1,
                    ImagePath = "test",
                    KrCount = 1,
                    LastName = "test",
                    ObjCount = 1,
                    ObjectiveDescription = "test",
                    ObjectiveName = "test",
                    OrganisationId =1,
                    Progress = 1,
                    Score =1,
                    ScoreRange = "1"
                }
            };
            mockICommonService.Setup(e => e.GetContributors(It.IsAny<int>(), It.IsAny<long>(),
                It.IsAny<List<UserResponse>>(), It.IsAny<long>())).Returns(listContributorsDotResponse);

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

            // Mock mockIMyGoalsService
            List<GoalObjective> objGoalObjectiveValue = new List<GoalObjective>()
            {
                new GoalObjective(){
                    EmployeeId = 1, GoalNatureId = 1, GoalObjectiveId = 1, GoalStatusId =2,
                    IsActive = true,IsPrivate = false,ImportedId = 1, GoalTypeId = 1,
                    IsCoachCreation = false, LinkedObjectiveId = 1, ObjectiveCycleId = 1,
                    ObjectiveDescription = "test", ObjectiveName = "test", Year = 2022,TeamId =1,
                    Owner = 1
                }
            };
            mockIMyGoalsService.Setup(p => p.GetEmployeeOkrByCycleId(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>()))
              .Returns(objGoalObjectiveValue);
            // Mock Dapper
            List<ProgressReportResponse> listProgressReportResponse = new List<ProgressReportResponse>() {
                new ProgressReportResponse(){
                    EmailId = "test@test.com",
                    EmployeeID ="1",
                    FirstName = "test",
                    KrCount =1,
                    LastName = "test",
                    ObjectiveCount =1,
                    ProgressScore =1
                }
            };
            mockIDapper.Setup(p => p.ProgressReportData(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<long>()))
             .Returns(listProgressReportResponse);

            List<QuarterReportResponse> listQuarterReportResponse = new List<QuarterReportResponse>() {
                new QuarterReportResponse(){
                    EmailId = "test@test.com",
                    FirstName = "test",
                    LastName = "test",
                    EmployeeId ="1",
                    KeyDescription = "test",
                    KeyDueDate = DateTime.UtcNow,
                    KeyScore = 1,
                    KeyStartDate = DateTime.UtcNow,
                    ObjectiveName = "test",
                    ObjectiveScore =1,
                    ReportingToFirstName = "test",
                    ReportingToLastName = "test"
                }
            };
            mockIDapper.Setup(p => p.QuarterReportData(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<long>()))
            .Returns(listQuarterReportResponse);

            WeeklyTrendDataFromDbResponse weeklyTrendDataFromDbResponse = new WeeklyTrendDataFromDbResponse()
            {
                WeeklyTrendConfidenceAuditResponses = new List<WeeklyTrendConfidenceAuditResponse>() {
                    new WeeklyTrendConfidenceAuditResponse(){
                        AverageConfidence = "1",
                        AverageConfidenceId =1,
                        MyConfidence= "1",
                        MyConfidenceId = 1,
                        UpdatedOn = DateTime.UtcNow
                    }
                },
                WeeklyTrendContributorsResponses = new List<WeeklyTrendContributorsResponse>() {
                    new WeeklyTrendContributorsResponse(){
                        ConfidenceId =1,
                        EmployeeId =1,
                        FirstName= "test",
                        FullName = "test",
                        ImagePath = "test",
                        IsOwner = 1,
                        LastName = "test",
                        Progress = 1
                    }
                },
                WeeklyTrendDate = new WeeklyTrendDate()
                {
                    WeeklyTrendEndDate = DateTime.UtcNow.AddDays(30),
                    WeeklyTrendStartDate = DateTime.UtcNow
                },
                WeeklyTrendProgressAuditResponses = new List<WeeklyTrendProgressAuditResponse>() {
                    new WeeklyTrendProgressAuditResponse(){
                        ContributorAverage = "1",
                        Score = "1",
                        UpdatedOn = DateTime.UtcNow
                    }
                }
            };
            mockIDapper.Setup(p => p.GetWeeklyTrendFromDB(It.IsAny<long>(), It.IsAny<long>()))
            .Returns(weeklyTrendDataFromDbResponse);

            //// Mapper Mock
            //mockICommonService.Setup(m => m.Mapper.Map<GoalObjective>(It.IsAny<MyGoalsRequest>()))
            //   .Returns((MyGoalsRequest src) => new GoalObjective());

            //mockICommonService.Setup(m => m.Mapper.Map<List<GoalKeyDetails>>(It.IsAny<List<GoalKey>>()))
            //   .Returns((List<GoalKey> src) => new List<GoalKeyDetails>());

            //mockICommonService.Setup(m => m.Mapper.Map<GoalKey>(It.IsAny<ContributorDetailRequest>()))
            //   .Returns((ContributorDetailRequest src) => new GoalKey());

            SetUp();
        }
        [Obsolete("")]
        public ReportService objReportService()
        {
            return new ReportService(mockIServicesAggregator.Object, mockILogger.Object,
                mockIMyGoalsService.Object,
                mockICommonService.Object, mockIDapper.Object);
        }
        private void SetUp()
        {
            // Mock GoalObjective
            List<GoalObjective> objGoalObjectiveValue = new List<GoalObjective>()
            {
                new GoalObjective(){
                    EmployeeId = 1, GoalNatureId = 1, GoalObjectiveId = 1, GoalStatusId =2,
                    IsActive = true,IsPrivate = false,ImportedId = 1, GoalTypeId = 1,
                    IsCoachCreation = false, LinkedObjectiveId = 1, ObjectiveCycleId = 1,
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
                },
                new Employees(){
                    Designation = "test",
                    EmailId = "test1@test.com",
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

            // Mock UnlockSupportTeam
            List<UnlockSupportTeam> objUnlockSupportTeam = new List<UnlockSupportTeam>()
            {
                new UnlockSupportTeam(){
                   EmailId = "test@test.com",
                   FullName = "test",
                   Id =1
                }
            };

            IQueryable<UnlockSupportTeam> objUnlockSupportTeamValue = objUnlockSupportTeam.AsQueryable().BuildMock();

            mockUnlockSupportTeam.Setup(p => p.GetQueryable()).Returns(objUnlockSupportTeamValue);

            mockUnlockSupportTeam.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<UnlockSupportTeam, bool>>>()))
                .ReturnsAsync(new UnlockSupportTeam()
                {
                    EmailId = "test@test.com",
                    FullName = "test",
                    Id = 1
                });
            // Mock GoalKeyAudit
            List<GoalKeyAudit> objGoalKeyAudit = new List<GoalKeyAudit>()
            {
                new GoalKeyAudit(){
                    GoalKeyAuditId = 1,
                    NewValue = "4",
                    OldValue ="1",
                    UpdatedBy = 1,
                    UpdatedColumn = "Score",
                    UpdatedGoalKeyId =1,
                    UpdatedOn = DateTime.UtcNow
                }
            };

            IQueryable<GoalKeyAudit> objGoalKeyAuditValue = objGoalKeyAudit.AsQueryable().BuildMock();

            mockGoalKeyAudit.Setup(p => p.GetQueryable()).Returns(objGoalKeyAuditValue);

            mockGoalKeyAudit.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<GoalKeyAudit, bool>>>()))
                .ReturnsAsync(new GoalKeyAudit()
                {
                    GoalKeyAuditId = 1,
                    NewValue = "4",
                    OldValue = "1",
                    UpdatedBy = 1,
                    UpdatedColumn = "Score",
                    UpdatedGoalKeyId = 1,
                    UpdatedOn = DateTime.UtcNow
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
        }

        [Fact]
        [Obsolete("")]
        public void GetContributorsByObj_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();
            List<UserResponse> allEmployee = new List<UserResponse>() {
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
            };

            List<ReportContributorsWithScore> result = myReportService.GetContributorsByObj(1, 1,
             allEmployee);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void ReportMostLeastObjective_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();

            List<ReportMostLeastObjective> result = myReportService.ReportMostLeastObjective(1, 1, 2022,
            1, string.Empty);

            // Assert
            Assert.NotNull(result);
            Assert.False(result[0].IsPrivate);
        }
        [Fact]
        [Obsolete("")]
        public void TeamPerformance_NotNull()
        {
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
            // Mock Constant
            List<Constant> objConstant = new List<Constant>()
            {
                new Constant(){
                    IsActive = true,
                    ConstantDescription = "test",
                    ConstantId =1,
                    ConstantName = "Minimum Organisational Threshold",
                    ConstantValue = "1"
                }
            };

            IQueryable<Constant> objConstantValue = objConstant.AsQueryable().BuildMock();

            mockConstant.Setup(p => p.GetQueryable()).Returns(objConstantValue);


            //Arrange
            ReportService myReportService = objReportService();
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
            System.Threading.Tasks.Task<TeamPerformanceResponse> result = myReportService.TeamPerformance(1, 1, 2022,
            string.Empty, userIdentity);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetAvgOkrScoreReport_NotNull()
        {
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
            // Mock Constant
            List<Constant> objConstant = new List<Constant>()
            {
                new Constant(){
                    IsActive = true,
                    ConstantDescription = "test",
                    ConstantId =1,
                    ConstantName = "Minimum Organisational Threshold",
                    ConstantValue = "1"
                }
            };

            IQueryable<Constant> objConstantValue = objConstant.AsQueryable().BuildMock();

            mockConstant.Setup(p => p.GetQueryable()).Returns(objConstantValue);


            //Arrange
            ReportService myReportService = objReportService();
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

            System.Threading.Tasks.Task<AvgOkrScoreResponse> result = myReportService.GetAvgOkrScoreReport(1, 1, 2022,
            string.Empty, userIdentity);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void ReportMostLeastObjectiveKeyResult_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();

            List<ReportMostLeastObjectiveKeyResult> result = myReportService.ReportMostLeastObjectiveKeyResult(1, 1, 2022, 1,
            string.Empty);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetWeeklyKrUpdatesReport_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();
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
            System.Threading.Tasks.Task<List<UserGoalKeyResponse>> result = myReportService.GetWeeklyKrUpdatesReport(1, 1, 2022,
            string.Empty, userIdentity);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void WeeklyReportResponse_CycleDurationIdOne_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();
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
            System.Threading.Tasks.Task<WeeklyReportResponse> result = myReportService.WeeklyReportResponse(1, 1, 2022,
            string.Empty, userIdentity);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void WeeklyReportResponse_CycleDurationIdTwo_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();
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
                CycleDurationId = 2,
                OrganisationId = "1",
                OrganisationName = "test"
            };
            mockICommonService.Setup(p => p.GetOrganisationCycleDurationId(It.IsAny<long>(), It.IsAny<string>()))
             .Returns(organisationCycleDetails);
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
            System.Threading.Tasks.Task<WeeklyReportResponse> result = myReportService.WeeklyReportResponse(1, 1, 2022,
            string.Empty, userIdentity);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void WeeklyReportResponse_CycleDurationIdThree_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();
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
                CycleDurationId = 3,
                OrganisationId = "1",
                OrganisationName = "test"
            };
            mockICommonService.Setup(p => p.GetOrganisationCycleDurationId(It.IsAny<long>(), It.IsAny<string>()))
             .Returns(organisationCycleDetails);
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
            System.Threading.Tasks.Task<WeeklyReportResponse> result = myReportService.WeeklyReportResponse(1, 1, 2022,
            string.Empty, userIdentity);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void WeeklyReportResponse_CycleDurationIdFour_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();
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
                CycleDurationId = 4,
                OrganisationId = "1",
                OrganisationName = "test"
            };
            mockICommonService.Setup(p => p.GetOrganisationCycleDurationId(It.IsAny<long>(), It.IsAny<string>()))
             .Returns(organisationCycleDetails);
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
            System.Threading.Tasks.Task<WeeklyReportResponse> result = myReportService.WeeklyReportResponse(1, 1, 2022,
            string.Empty, userIdentity);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void ProgressReport_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();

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
            List<ProgressReportResponse> result = myReportService.ProgressReport(1, 2022,
            string.Empty, userIdentity, false);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void QuarterReport_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();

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
            List<QuarterReportResponse> result = myReportService.QuarterReport(1, 2022,
            string.Empty, userIdentity, false);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void StatusReport_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();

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
            List<StatusReportResponse> result = myReportService.StatusReport(1, 2022,
            string.Empty, userIdentity, false);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void NLevelContributors_GoalTypeIdOne_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();

            List<UserResponse> listUserResponse = new List<UserResponse>() {
                    new UserResponse {
                        EmployeeId = 106,
                        Designation = "test"
                    } };
            List<ReportContributorsWithScore> result = myReportService.NLevelContributors(1, 1, 1, listUserResponse);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void NLevelContributors_GoalTypeIdTwo_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();

            List<UserResponse> listUserResponse = new List<UserResponse>() {
                    new UserResponse {
                        EmployeeId = 106,
                        Designation = "test"
                    } };
            List<ReportContributorsWithScore> result = myReportService.NLevelContributors(1, 1, 2, listUserResponse);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetObjContributlorsByGolaTypeAndId_CountZero()
        {
            //Arrange
            ReportService myReportService = objReportService();
            List<ObjectiveContributors> result = myReportService.GetObjContributlorsByGolaTypeAndId(1, 1, 2);
            // Assert
            Assert.Equal("0", result.Count.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void AvgOrganisationalScore_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();


            System.Threading.Tasks.Task<decimal> result = myReportService.AvgOrganisationalScore(1, 2022);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void MinimumOrganisationThreshold_Single()
        {
            //Arrange
            ReportService myReportService = objReportService();
            // Mock Constant
            List<Constant> objConstant = new List<Constant>()
            {
                new Constant(){
                    IsActive = true,
                    ConstantDescription = "test",
                    ConstantId =1,
                    ConstantName = "Minimum Organisational Threshold",
                    ConstantValue = "1"
                }
            };

            IQueryable<Constant> objConstantValue = objConstant.AsQueryable().BuildMock();

            mockConstant.Setup(p => p.GetQueryable()).Returns(objConstantValue);
            string result = myReportService.MinimumOrganisationThreshold();

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetEmplyeeOkrByCycleId_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();

            List<GoalObjective> result = myReportService.GetEmplyeeOkrByCycleId(1, 1, 2022);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetEmplyeeOkrByCycleIdOrderbyScore_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();

            List<GoalObjective> result = myReportService.GetEmplyeeOkrByCycleIdOrderbyScore(1, 1, 2022);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetGoalKey_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();

            System.Threading.Tasks.Task<List<GoalKey>> result = myReportService.GetGoalKey(1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetKrUpdates_EqualToOne()
        {
            //Arrange
            ReportService myReportService = objReportService();

            int result = myReportService.GetKrUpdates(1);

            // Assert
            Assert.Equal("1", result.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void GetKrScoreHistory_IsContributorTrue_Equal()
        {
            //Arrange
            ReportService myReportService = objReportService();

            int result = myReportService.GetKrScoreHistory(1, 1, true);

            // Assert
            Assert.Equal("1", result.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void GetKrScoreHistory_IsContributorFalse_Equal()
        {
            //Arrange
            ReportService myReportService = objReportService();

            int result = myReportService.GetKrScoreHistory(1, 1, false);

            // Assert
            Assert.Equal("0", result.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void GetObjectiveName_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();

            string result = myReportService.GetObjectiveName(1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetObjectiveDescription_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();

            string result = myReportService.GetObjectiveDescription(1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetUpdatedScore_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();

            string result = myReportService.GetUpdatedScore(DateTime.UtcNow, DateTime.UtcNow.AddDays(30), 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetCycleStatus_StartDateSmallerDateTimeNow_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();

            int result = myReportService.GetCycleStatus(DateTime.UtcNow, DateTime.UtcNow.AddDays(30));

            // Assert
            Assert.Equal("1", result.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void GetCycleStatus_EndDateSmallerDateTimeNow_Equal()
        {
            //Arrange
            ReportService myReportService = objReportService();

            int result = myReportService.GetCycleStatus(DateTime.UtcNow, DateTime.UtcNow);

            // Assert
            Assert.Equal("0", result.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void GetCycleStatus_StartDateEndDateGreaterDateTimeNow_Equal()
        {
            //Arrange
            ReportService myReportService = objReportService();

            int result = myReportService.GetCycleStatus(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(1));

            // Assert
            Assert.Equal("2", result.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void GetGoalScoreDesc_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();

            System.Threading.Tasks.Task<List<GoalKey>> result = myReportService.GetGoalScoreDesc(1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetObjectiveByEmployee_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();

            GoalObjective result = myReportService.GetObjectiveByEmployee(1, 1, 2022);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void WeeklyTrend_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();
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
            WeeklyTrendResponse result = myReportService.WeeklyTrend(1, 1, string.Empty, userIdentity);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void SeparationQuarterly_WeeklyReportResponse_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();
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
            WeeklyReportResponse weeklyReportResponse = new WeeklyReportResponse()
            {
                Month1 = new List<KrGrowthCycleResponse>(),
                Month2 = new List<KrGrowthCycleResponse>(),
                Month3 = new List<KrGrowthCycleResponse>(),
                Month4 = new List<KrGrowthCycleResponse>(),
                Month5 = new List<KrGrowthCycleResponse>(),
                Month6 = new List<KrGrowthCycleResponse>(),
                Months1 = new List<KrGrowthCycleResponse>(),
                Months10 = new List<KrGrowthCycleResponse>(),
                Months11 = new List<KrGrowthCycleResponse>(),
                Months12 = new List<KrGrowthCycleResponse>(),
                Months2 = new List<KrGrowthCycleResponse>(),
                Months3 = new List<KrGrowthCycleResponse>(),
                Months4 = new List<KrGrowthCycleResponse>(),
                Months5 = new List<KrGrowthCycleResponse>(),
                Months6 = new List<KrGrowthCycleResponse>(),
                Months7 = new List<KrGrowthCycleResponse>(),
            };
            QuarterDetails quarterDetails = new QuarterDetails();
            List<UserResponse> allEmployee = new List<UserResponse>() {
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
            };
            GoalKey key = new GoalKey()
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
            };
            GoalObjective obj = new GoalObjective()
            {
                EmployeeId = 1,
                GoalNatureId = 1,
                GoalObjectiveId = 1,
                GoalStatusId = 2,
                IsActive = true,
                IsPrivate = false,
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
            };

            WeeklyReportResponse result = myReportService.SeparationQuarterly_WeeklyReportResponse(weeklyReportResponse,
            quarterDetails, userIdentity, allEmployee, key,
             obj);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void SeparationYearly_WeeklyReportResponse_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();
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
            WeeklyReportResponse weeklyReportResponse = new WeeklyReportResponse()
            {
                Month1 = new List<KrGrowthCycleResponse>(),
                Month2 = new List<KrGrowthCycleResponse>(),
                Month3 = new List<KrGrowthCycleResponse>(),
                Month4 = new List<KrGrowthCycleResponse>(),
                Month5 = new List<KrGrowthCycleResponse>(),
                Month6 = new List<KrGrowthCycleResponse>(),
                Months1 = new List<KrGrowthCycleResponse>(),
                Months10 = new List<KrGrowthCycleResponse>(),
                Months11 = new List<KrGrowthCycleResponse>(),
                Months12 = new List<KrGrowthCycleResponse>(),
                Months2 = new List<KrGrowthCycleResponse>(),
                Months3 = new List<KrGrowthCycleResponse>(),
                Months4 = new List<KrGrowthCycleResponse>(),
                Months5 = new List<KrGrowthCycleResponse>(),
                Months6 = new List<KrGrowthCycleResponse>(),
                Months7 = new List<KrGrowthCycleResponse>(),
            };
            QuarterDetails quarterDetails = new QuarterDetails();
            List<UserResponse> allEmployee = new List<UserResponse>() {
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
            };
            GoalKey key = new GoalKey()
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
            };
            GoalObjective obj = new GoalObjective()
            {
                EmployeeId = 1,
                GoalNatureId = 1,
                GoalObjectiveId = 1,
                GoalStatusId = 2,
                IsActive = true,
                IsPrivate = false,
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
            };

            WeeklyReportResponse result = myReportService.SeparationYearly_WeeklyReportResponse(weeklyReportResponse,
            quarterDetails, userIdentity, allEmployee, key,
             obj);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void SeparationThreeYearly_WeeklyReportResponse_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();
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
            WeeklyReportResponse weeklyReportResponse = new WeeklyReportResponse()
            {
                Month1 = new List<KrGrowthCycleResponse>(),
                Month2 = new List<KrGrowthCycleResponse>(),
                Month3 = new List<KrGrowthCycleResponse>(),
                Month4 = new List<KrGrowthCycleResponse>(),
                Month5 = new List<KrGrowthCycleResponse>(),
                Month6 = new List<KrGrowthCycleResponse>(),
                Months1 = new List<KrGrowthCycleResponse>(),
                Months10 = new List<KrGrowthCycleResponse>(),
                Months11 = new List<KrGrowthCycleResponse>(),
                Months12 = new List<KrGrowthCycleResponse>(),
                Months2 = new List<KrGrowthCycleResponse>(),
                Months3 = new List<KrGrowthCycleResponse>(),
                Months4 = new List<KrGrowthCycleResponse>(),
                Months5 = new List<KrGrowthCycleResponse>(),
                Months6 = new List<KrGrowthCycleResponse>(),
                Months7 = new List<KrGrowthCycleResponse>(),
            };
            QuarterDetails quarterDetails = new QuarterDetails();
            List<UserResponse> allEmployee = new List<UserResponse>() {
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
            };
            GoalKey key = new GoalKey()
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
            };
            GoalObjective obj = new GoalObjective()
            {
                EmployeeId = 1,
                GoalNatureId = 1,
                GoalObjectiveId = 1,
                GoalStatusId = 2,
                IsActive = true,
                IsPrivate = false,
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
            };

            WeeklyReportResponse result = myReportService.SeparationThreeYearly_WeeklyReportResponse(weeklyReportResponse,
            quarterDetails, userIdentity, allEmployee, key,
             obj);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void AlignObjectiveSeparation_NLevelContributors_GoalTypeOne_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();
            List<UserResponse> allEmployee = new List<UserResponse>() {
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
            };

            List<ReportContributorsWithScore> result = myReportService.AlignObjectiveSeparation_NLevelContributors(1, 1, allEmployee);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void AlignObjectiveSeparation_NLevelContributors_GoalTypeTwo_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();
            List<UserResponse> allEmployee = new List<UserResponse>() {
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
            };

            List<ReportContributorsWithScore> result = myReportService.AlignObjectiveSeparation_NLevelContributors(2, 1, allEmployee);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetKeyContributors_NotNull()
        {
            //Arrange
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

            ReportService myReportService = objReportService();
            List<UserResponse> allEmployee = new List<UserResponse>() {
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
            };

            List<KeyContributorsResponse> result = myReportService.GetKeyContributors(2, 1, allEmployee, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetProgressAuditByDate_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();
            List<WeeklyTrendProgressAuditResponse> audit = new List<WeeklyTrendProgressAuditResponse>() {
                    new WeeklyTrendProgressAuditResponse(){
                        ContributorAverage = "1",
                        Score = "1",
                        UpdatedOn = DateTime.UtcNow
                    }
                };
            WeeklyTrendProgressAuditResponse result = myReportService.GetProgressAuditByDate(DateTime.UtcNow,
             audit);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetConfidenceAuditByDate_NotNull()
        {
            //Arrange
            ReportService myReportService = objReportService();
            List<WeeklyTrendConfidenceAuditResponse> audit = new List<WeeklyTrendConfidenceAuditResponse>() {
                    new WeeklyTrendConfidenceAuditResponse(){
                        AverageConfidence = "1",
                        AverageConfidenceId =1,
                        MyConfidence ="1",
                        MyConfidenceId =1,
                        UpdatedOn = DateTime.UtcNow
                    }
                };
            WeeklyTrendConfidenceAuditResponse result = myReportService.GetConfidenceAuditByDate(DateTime.UtcNow,
             audit);

            // Assert
            Assert.NotNull(result);
        }
    }
}
