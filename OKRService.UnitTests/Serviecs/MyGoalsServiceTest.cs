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
    public class MyGoalsServiceTest
    {
        private readonly Mock<IServicesAggregator> mockIServicesAggregator;
        private readonly Mock<INotificationService> mockINotificationService;
        private readonly Mock<IConfidenceService> mockIConfidenceService;
        private readonly Mock<IProgressBarCalculationService> mockIProgressBarCalculationService;

        private readonly Mock<ICommonService> mockICommonService;
        private readonly Mock<ILogger<BaseService>> mockILogger;

        private readonly Mock<IRepositoryAsync<GoalObjective>> mockGoalObjective;
        private readonly Mock<IRepositoryAsync<TypeOfGoalCreation>> mockTypeOfGoalCreation;

        private readonly Mock<IRepositoryAsync<GoalKey>> mockGoalKey;
        private readonly Mock<IRepositoryAsync<UnLockLog>> mockUnLockLog;

        private readonly Mock<IRepositoryAsync<GoalSequence>> mockGoalSequence;
        private readonly Mock<IRepositoryAsync<GoalKeyHistory>> mockGoalKeyHistory;
        private readonly Mock<IRepositoryAsync<Teams>> mockTeams;
        private readonly Mock<IRepositoryAsync<TeamCycleDetails>> mockTeamCycleDetails;
        private readonly Mock<IRepositoryAsync<CycleSymbols>> mockCycleSymbols;
        private readonly Mock<IRepositoryAsync<Employees>> mockEmployees;
        private readonly Mock<IRepositoryAsync<EmployeeTeamMappings>> mockEmployeeTeamMappings;
        private readonly Mock<IRepositoryAsync<TaskDetail>> mockTaskDetail;
        private readonly Mock<IDapper> mockIDapperService;
        private readonly Mock<IStrategicObjectiveService> mockIStrategicObjectiveService;
        private readonly Mock<ISystemService> mockISystemService;


        public MyGoalsServiceTest()
        {
            mockGoalObjective = new Mock<IRepositoryAsync<GoalObjective>>();
            mockTypeOfGoalCreation = new Mock<IRepositoryAsync<TypeOfGoalCreation>>();

            mockGoalKey = new Mock<IRepositoryAsync<GoalKey>>();
            mockUnLockLog = new Mock<IRepositoryAsync<UnLockLog>>();
            mockGoalSequence = new Mock<IRepositoryAsync<GoalSequence>>();
            mockGoalKeyHistory = new Mock<IRepositoryAsync<GoalKeyHistory>>();
            mockTeams = new Mock<IRepositoryAsync<Teams>>();
            mockTeamCycleDetails = new Mock<IRepositoryAsync<TeamCycleDetails>>();
            mockCycleSymbols = new Mock<IRepositoryAsync<CycleSymbols>>();
            mockEmployees = new Mock<IRepositoryAsync<Employees>>();
            mockEmployeeTeamMappings = new Mock<IRepositoryAsync<EmployeeTeamMappings>>();
            mockTaskDetail = new Mock<IRepositoryAsync<TaskDetail>>();

            mockIServicesAggregator = new Mock<IServicesAggregator>();
            mockINotificationService = new Mock<INotificationService>();
            mockIConfidenceService = new Mock<IConfidenceService>();
            mockIProgressBarCalculationService = new Mock<IProgressBarCalculationService>();
            mockICommonService = new Mock<ICommonService>();
            mockILogger = new Mock<ILogger<BaseService>>();
            mockIDapperService = new Mock<IDapper>();
            mockIStrategicObjectiveService = new Mock<IStrategicObjectiveService>();
            mockISystemService = new Mock<ISystemService>();


            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<TypeOfGoalCreation>())
                .Returns(mockTypeOfGoalCreation.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalObjective>())
                .Returns(mockGoalObjective.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalKey>())
               .Returns(mockGoalKey.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<UnLockLog>())
               .Returns(mockUnLockLog.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalSequence>())
               .Returns(mockGoalSequence.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalKeyHistory>())
               .Returns(mockGoalKeyHistory.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<Teams>())
               .Returns(mockTeams.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<TeamCycleDetails>())
               .Returns(mockTeamCycleDetails.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<CycleSymbols>())
               .Returns(mockCycleSymbols.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<Employees>())
               .Returns(mockEmployees.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<EmployeeTeamMappings>())
               .Returns(mockEmployeeTeamMappings.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<TaskDetail>())
              .Returns(mockTaskDetail.Object);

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
        public MyGoalsService objMyGoalsService()
        {
            return new MyGoalsService(mockIServicesAggregator.Object, mockILogger.Object, mockINotificationService.Object,
                mockICommonService.Object, mockIProgressBarCalculationService.Object, mockIConfidenceService.Object, mockIDapperService.Object, mockIStrategicObjectiveService.Object, mockISystemService.Object);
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

            // Mock TypeOfGoalCreation
            List<TypeOfGoalCreation> objTypeOfGoalCreation = new List<TypeOfGoalCreation>()
            {
                new TypeOfGoalCreation(){
                    IsActive = true,
                    PrimaryText = "test",
                    SecondaryText ="test",
                    TypeOfGoalCreationId =1
                }
            };

            IQueryable<TypeOfGoalCreation> objTypeOfGoalCreationValue = objTypeOfGoalCreation.AsQueryable().BuildMock();

            mockTypeOfGoalCreation.Setup(p => p.GetQueryable()).Returns(objTypeOfGoalCreationValue);

            mockTypeOfGoalCreation.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<TypeOfGoalCreation, bool>>>()))
                .ReturnsAsync(new TypeOfGoalCreation()
                {
                    IsActive = true,
                    PrimaryText = "test",
                    SecondaryText = "test",
                    TypeOfGoalCreationId = 1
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

            // Mock UnLockLog
            List<UnLockLog> objUnLockLog = new List<UnLockLog>()
            {
                new UnLockLog(){
                    EmployeeId = 1,
                    IsActive = true,
                    Year = 2022,
                    Cycle = 1,
                    Status = 1,
                    UnLockLogId =1,
                    LockedTill = DateTime.UtcNow.AddDays(30)
                }
            };

            IQueryable<UnLockLog> objUnLockLogValue = objUnLockLog.AsQueryable().BuildMock();

            mockUnLockLog.Setup(p => p.GetQueryable()).Returns(objUnLockLogValue);

            mockUnLockLog.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<UnLockLog, bool>>>()))
                .ReturnsAsync(new UnLockLog()
                {
                    EmployeeId = 1,
                    IsActive = true,
                    Year = 2022,
                    Cycle = 1,
                    Status = 1,
                    UnLockLogId = 1,
                    LockedTill = DateTime.UtcNow.AddDays(30)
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
                    TeamId =1,
                    CycleEndDate = DateTime.UtcNow.AddDays(30),
                    CycleId=1,
                    CycleStartDate = DateTime.UtcNow,
                    CycleSymbolId =1,
                    CycleYear = 2022,
                    TeamCycleDetailId =1
                }
            };

            IQueryable<TeamCycleDetails> objTeamCycleDetailsValue = objTeamCycleDetails.AsQueryable().BuildMock();

            mockTeamCycleDetails.Setup(p => p.GetQueryable()).Returns(objTeamCycleDetailsValue);

            mockTeamCycleDetails.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<TeamCycleDetails, bool>>>()))
                .ReturnsAsync(new TeamCycleDetails()
                {
                    IsActive = true,
                    TeamId = 1,
                    CycleEndDate = DateTime.UtcNow.AddDays(30),
                    CycleId = 1,
                    CycleStartDate = DateTime.UtcNow,
                    CycleSymbolId = 1,
                    CycleYear = 2022,
                    TeamCycleDetailId = 1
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

            // Mock TaskDetails
            List<TaskDetail> taskDetailsValue = new List<TaskDetail>()
            {
                new TaskDetail(){
                   TaskId=1,TaskName ="Test", TaskType = 1, DueDate = DateTime.Now
                }
            };

            IQueryable<TaskDetail> objTaskDetails = taskDetailsValue.AsQueryable().BuildMock();

            mockTaskDetail.Setup(p => p.GetQueryable()).Returns(objTaskDetails);
        }

        [Fact]
        [Obsolete("")]
        public void GetTypeOfGoalCreations_True()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
            List<TypeOfGoalCreation> result = myGoalsService.GetTypeOfGoalCreations();

            // Assert
            Assert.True(result[0].IsActive);
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateObjective_True()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();

            MyGoalsRequest myGoalsRequests = new MyGoalsRequest()
            {
                GoalTypeId = 1,
                GoalStatusId = 1,
                GoalObjectiveId = 1,
                GoalNatureId = 1,
                ImportedId = 1,
                IsCoach = true,
                IsSavedAsDraft = true,
                EmployeeId = 1,
                ImportedType = 1,
                LinkedObjectiveId = 1,
                ObjectiveCycleId = 1,
                ObjectiveDescription = "test",
                ObjectiveName = "test",
                MyGoalsDetails = new List<MyGoalsDetails>()
                {
                    new MyGoalsDetails() {
                        GoalKeyId = 1,
                        ImportedType = 1,
                        AssignmentTypeId = 1,
                        ConfidenceId = 1,
                        ContributorValue = 1,
                        Contributors = new List<ContributorDetails>() {
                            new ContributorDetails() {
                                AssignmentTypeId = 1,
                                CurrentValue = 1,
                                CycleId = 1,
                                EmployeeId = 1,
                                GoalStatusId = 1,
                                IsTeamSelected = true,
                                KrStatusId = 1,
                                KrAssignerMessage = "test",
                                ObjectiveName = "test",
                                Score = 1,
                                TeamId = 1,
                                Year = 2022,
                                KeyResult = "test",
                                TargetValue = 1
                            }
                        },
                        Owner = 1,
                        CurrencyId = 1,
                        MetricId = 1,
                        TargetValue = 1,
                        Score = 1,
                        CurrencyCode = "test",
                        CurrentValue = 1,
                        KrStatusId = 1
                    }
                },
                TeamOkrRequests = new List<TeamOkrRequest>()
                {
                    new TeamOkrRequest()
                    {
                        GoalObjectiveId = 1,
                        TeamEmployees = new List<TeamEmployee>()
                        {
                            new TeamEmployee()
                            {
                               EmployeeId =1,
                               GoalObjectiveId =1
                            }
                        },
                        TeamId = 1
                    }
                }
            };
            UserIdentity loginUser = new UserIdentity()
            {
                IsImpersonatedUser = true
            };
            string jwtToken = "";


            System.Threading.Tasks.Task<MyGoalsRequest> result = myGoalsService.UpdateObjective(myGoalsRequests, loginUser, jwtToken);

            // Assert
            Assert.True(result.Result.IsCoach);
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateObjective_GoalTypeId2_True()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();

            MyGoalsRequest myGoalsRequests = new MyGoalsRequest()
            {
                GoalTypeId = 2,
                GoalStatusId = 1,
                GoalObjectiveId = 1,
                GoalNatureId = 1,
                ImportedId = 1,
                IsCoach = true,
                IsSavedAsDraft = true,
                EmployeeId = 1,
                ImportedType = 1,
                LinkedObjectiveId = 1,
                ObjectiveCycleId = 2,
                ObjectiveDescription = "test",
                ObjectiveName = "test",
                MyGoalsDetails = new List<MyGoalsDetails>()
                {
                    new MyGoalsDetails() {
                        GoalKeyId = 1,
                        ImportedType = 1,
                        AssignmentTypeId = 1,
                        ConfidenceId = 1,
                        ContributorValue = 1,
                        Contributors = new List<ContributorDetails>() {
                            new ContributorDetails() {
                                AssignmentTypeId = 2,
                                CurrentValue = 1,
                                CycleId = 1,
                                EmployeeId = 1,
                                GoalStatusId = 2,
                                IsTeamSelected = true,
                                KrStatusId = 1,
                                KrAssignerMessage = "test",
                                ObjectiveName = "test",
                                Score = 1,
                                TeamId = 1,
                                Year = 2022,
                                KeyResult = "test",
                                TargetValue = 1
                            }
                        },
                        Owner = 1,
                        CurrencyId = 1,
                        MetricId = 1,
                        TargetValue = 1,
                        Score = 1,
                        CurrencyCode = "test",
                        CurrentValue = 1,
                        KrStatusId = 1
                    }
                },
                TeamOkrRequests = new List<TeamOkrRequest>()
                {
                    new TeamOkrRequest()
                    {
                        GoalObjectiveId = 1,
                        TeamEmployees = new List<TeamEmployee>()
                        {
                            new TeamEmployee()
                            {
                               EmployeeId =1,
                               GoalObjectiveId =1
                            }
                        },
                        TeamId = 1
                    }
                }
            };
            UserIdentity loginUser = new UserIdentity();
            string jwtToken = "";


            System.Threading.Tasks.Task<MyGoalsRequest> result = myGoalsService.UpdateObjective(myGoalsRequests, loginUser, jwtToken);

            // Assert
            Assert.True(result.Result.IsCoach);
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateObjective_IsActive_True()
        {
            //Arrange
            GoalObjective goalObjective = new GoalObjective()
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
            MyGoalsService myGoalsService = objMyGoalsService();
            GoalObjective result = myGoalsService.UpdateObjective(goalObjective);

            // Assert
            Assert.True(result.IsActive);
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateGoalAttributes_ContributorDetailsTeamIdOne_True()
        {
            //Arrange
            MyGoalsDetails data = new MyGoalsDetails()
            {
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                Contributors = new List<ContributorDetails>() {
                            new ContributorDetails() {
                                AssignmentTypeId = 2,
                                CurrentValue = 1,
                                CycleId = 1,
                                EmployeeId = 2,
                                GoalStatusId = 2,
                                IsTeamSelected = true,
                                KrStatusId = 1,
                                KrAssignerMessage = "test",
                                ObjectiveName = "test",
                                Score = 1,
                                TeamId = 1,
                                Year = 2022,
                                KeyResult = "test",
                                TargetValue = 1,
                            }
                        },
                CurrencyCode = "1",
                CurrencyId = 1,
                CurrentValue = 1,
                GoalKeyId = 1,
                GoalStatusId = 1,
                ImportedId = 1,
                ImportedType = 1,
                IsMetricChanged = true,
                KeyDescription = "test",
                KeyNotes = "test",
                KrStatusId = 1,
                MetricId = 1,
                Owner = 1,
                Progress = 1,
                Score = 1,
                Source = 1,
                TargetValue = 1,
                WeightId = 1,
                StartValue = 0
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
            MyGoalsService myGoalsService = objMyGoalsService();
            System.Threading.Tasks.Task<long> result = myGoalsService.UpdateGoalAttributes(data, userIdentity, string.Empty);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("1", result.Result.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void UpdateGoalAttributes_ContributorDetailsTeamIdZero_True()
        {
            //Arrange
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
                        TeamId =0,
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
                    TeamId = 0,
                    Score = 1,
                    WeightId = 1,
                    Source = 1,
                    TargetValue = 1,
                    StartDate = DateTime.UtcNow.AddDays(30)
                });
            MyGoalsDetails data = new MyGoalsDetails()
            {
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                Contributors = new List<ContributorDetails>() {
                            new ContributorDetails() {
                                AssignmentTypeId = 2,
                                CurrentValue = 1,
                                CycleId = 1,
                                EmployeeId = 2,
                                GoalStatusId = 2,
                                IsTeamSelected = true,
                                KrStatusId = 1,
                                KrAssignerMessage = "test",
                                ObjectiveName = "test",
                                Score = 1,
                                TeamId = 0,
                                Year = 2022,
                                KeyResult = "test",
                                TargetValue = 1,
                            }
                        },
                CurrencyCode = "1",
                CurrencyId = 1,
                CurrentValue = 1,
                GoalKeyId = 1,
                GoalStatusId = 1,
                ImportedId = 1,
                ImportedType = 1,
                IsMetricChanged = true,
                KeyDescription = "test",
                KeyNotes = "test",
                KrStatusId = 1,
                MetricId = 1,
                Owner = 1,
                Progress = 1,
                Score = 1,
                Source = 1,
                TargetValue = 1,
                WeightId = 1,
                StartValue = 0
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
            MyGoalsService myGoalsService = objMyGoalsService();
            System.Threading.Tasks.Task<long> result = myGoalsService.UpdateGoalAttributes(data, userIdentity, string.Empty);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("1", result.Result.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void BecomeContributor_IsObjectiveImported_True()
        {
            //Arrange
            //AddContributorRequest addContributorRequest, UserIdentity loginUser, string jwtToken
            AddContributorRequest addContributorRequest = new AddContributorRequest()
            {
                AssignmentTypeId = 2,
                ConfidenceId = 1,
                Contributors = new List<ContributorDetails>() {
                            new ContributorDetails() {
                                AssignmentTypeId = 2,
                                CurrentValue = 1,
                                CycleId = 1,
                                EmployeeId = 2,
                                GoalStatusId = 2,
                                IsTeamSelected = true,
                                KrStatusId = 1,
                                KrAssignerMessage = "test",
                                ObjectiveName = "test",
                                Score = 1,
                                TeamId = 0,
                                Year = 2022,
                                KeyResult = "test",
                                TargetValue = 1,
                            }
                        },
                CurrencyId = 1,
                CurrentValue = 1,
                GoalKeyId = 1,
                GoalStatusId = 1,
                KeyDescription = "test",
                KrStatusId = 1,
                MetricId = 1,
                Score = 1,
                TargetValue = 1,
                StartValue = 0,
                EmployeeId = 1,
                GoalObjectiveId = 1,
                DueDate = DateTime.UtcNow.AddDays(30),
                GoalTypeId = 1,
                IsSelf = true,
                KrAssignerMessage = "test",
                ObjectiveCycleId = 1,
                ObjectiveName = "test",
                StartDate = DateTime.UtcNow,
                TeamId = 1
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
            MyGoalsService myGoalsService = objMyGoalsService();

            System.Threading.Tasks.Task<long> result = myGoalsService.BecomeContributor(addContributorRequest, userIdentity, string.Empty);

            // Assert
            Assert.Equal("1", result.Result.ToString());
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void BecomeContributor_IsObjectiveImported_False()
        {
            //Arrange
            // Mock GoalObjective
            List<GoalObjective> objGoalObjectiveValue = new List<GoalObjective>()
            {
                new GoalObjective(){
                    EmployeeId = 1, GoalNatureId = 1, GoalObjectiveId = 2, GoalStatusId =2,
                    IsActive = true,IsPrivate = true,ImportedId = 1, GoalTypeId = 1,
                    IsCoachCreation = false, LinkedObjectiveId = 1, ObjectiveCycleId = 1,
                    ObjectiveDescription = "test", ObjectiveName = "test", Year = 2022,TeamId =0,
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
                    TeamId = 0,
                    Owner = 1
                });

            AddContributorRequest addContributorRequest = new AddContributorRequest()
            {
                AssignmentTypeId = 2,
                ConfidenceId = 1,
                Contributors = new List<ContributorDetails>() {
                            new ContributorDetails() {
                                AssignmentTypeId = 3,
                                CurrentValue = 1,
                                CycleId = 1,
                                EmployeeId = 2,
                                GoalStatusId = 2,
                                IsTeamSelected = true,
                                KrStatusId = 1,
                                KrAssignerMessage = "test",
                                ObjectiveName = "test",
                                Score = 1,
                                TeamId = 0,
                                Year = 2022,
                                KeyResult = "test",
                                TargetValue = 1,
                            }
                        },
                CurrencyId = 1,
                CurrentValue = 1,
                GoalKeyId = 1,
                GoalStatusId = 1,
                KeyDescription = "test",
                KrStatusId = 1,
                MetricId = 1,
                Score = 1,
                TargetValue = 1,
                StartValue = 0,
                EmployeeId = 1,
                GoalObjectiveId = 2,
                DueDate = DateTime.UtcNow.AddDays(30),
                GoalTypeId = 1,
                IsSelf = true,
                KrAssignerMessage = "test",
                ObjectiveCycleId = 1,
                ObjectiveName = "test",
                StartDate = DateTime.UtcNow,
                TeamId = 1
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
            MyGoalsService myGoalsService = objMyGoalsService();

            System.Threading.Tasks.Task<long> result = myGoalsService.BecomeContributor(addContributorRequest, userIdentity, string.Empty);

            // Assert
            Assert.Equal("1", result.Result.ToString());
            Assert.NotNull(result);
        }

        [Fact]
        [Obsolete("")]
        public void GetKeyContributor_IsActive_True()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
            GoalKey result = myGoalsService.GetKeyContributor(1, 1, 1);

            // Assert
            Assert.True(result.IsActive);
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateObjectiveAsync_IsActive_True()
        {
            //Arrange
            GoalObjective goalObjective = new GoalObjective()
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
            MyGoalsService myGoalsService = objMyGoalsService();
            System.Threading.Tasks.Task<GoalObjective> result = myGoalsService.UpdateObjectiveAsync(goalObjective);

            // Assert
            Assert.True(result.Result.IsActive);
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void MyGoal_IsLocked_false()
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
            MyGoalsService myGoalsService = objMyGoalsService();
            System.Threading.Tasks.Task<MyGoalResponse> result = myGoalsService.MyGoal(1, 1, 2022, string.Empty, userIdentity);

            // Assert
            Assert.False(result.Result.IsLocked);
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void AlignObjective_IsLocked_false()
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
            MyGoalsService myGoalsService = objMyGoalsService();
            System.Threading.Tasks.Task<AlignResponse> result = myGoalsService.AlignObjective(1, 1, 2022, string.Empty, userIdentity);

            // Assert
            Assert.False(result.Result.MyGoalOkrResponses[0].IsObjectiveDisabled);
            Assert.NotNull(result);
        }

        [Fact]
        [Obsolete("")]
        public void DeleteContributors_IsLocked_false()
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
            MyGoalsService myGoalsService = objMyGoalsService();
            System.Threading.Tasks.Task<string> result = myGoalsService.DeleteContributors(1, 3, 1, userIdentity, string.Empty);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        [Obsolete("")]
        public void IsAnyOkr_IsActive_True()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
            System.Threading.Tasks.Task<bool> result = myGoalsService.IsAnyOkr(1);

            // Assert
            Assert.True(result.Result);
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void DeleteOkr_GoalKeyIDGreaterThenZero_True()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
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
            System.Threading.Tasks.Task<string> result = myGoalsService.DeleteOkr(1, 1, userIdentity);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void DeleteOkr_GoalKeyIDZero_True()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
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
            System.Threading.Tasks.Task<string> result = myGoalsService.DeleteOkr(0, 1, userIdentity);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void DeleteOkr_True()
        {
            //Arrange
            // Mock GoalObjective
            List<GoalObjective> objGoalObjectiveValue = new List<GoalObjective>()
            {
                new GoalObjective(){
                    EmployeeId = 1, GoalNatureId = 1, GoalObjectiveId = 2, GoalStatusId =2,
                    IsActive = true,IsPrivate = true,ImportedId = 1, GoalTypeId = 1,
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
                    Owner = 1
                });

            MyGoalsService myGoalsService = objMyGoalsService();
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
            System.Threading.Tasks.Task<long> result = myGoalsService.DeleteOkr(1, 2, 1, userIdentity, string.Empty);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void DeleteOkrKr_True()
        {
            //Arrange
            // Mock GoalObjective
            List<GoalObjective> objGoalObjectiveValue = new List<GoalObjective>()
            {
                new GoalObjective(){
                    EmployeeId = 1, GoalNatureId = 1, GoalObjectiveId = 2, GoalStatusId =2,
                    IsActive = true,IsPrivate = true,ImportedId = 1, GoalTypeId = 1,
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
                    Owner = 1
                });

            MyGoalsService myGoalsService = objMyGoalsService();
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
            System.Threading.Tasks.Task<bool> result = myGoalsService.DeleteOkrKr(1, 2, 1, userIdentity, string.Empty, true);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void GetContributorsByGoalTypeAndId_False()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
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
            List<ContributorsResponse> result = myGoalsService.GetContributorsByGoalTypeAndId(1, 2, string.Empty, userIdentity);

            // Assert
            Assert.NotNull(result);
            Assert.False(result[0].IsAlreadyAligned);
        }
        [Fact]
        [Obsolete("")]
        public void InsertGoalObjective_GoalTypeIdOne_ExpectedTrue()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();

            //mockICommonService.Setup(m => m.Mapper.Map<GoalObjective>(It.IsAny<MyGoalsRequest>()))
            //   .Returns((MyGoalsRequest src) => new GoalObjective());

            List<MyGoalsRequest> listMyGoalsRequest = new List<MyGoalsRequest>() {
                new MyGoalsRequest()
                {
                    Owner =2,
                    GoalTypeId = 1,
                    GoalStatusId = 2,
                    GoalObjectiveId = 1,
                    GoalNatureId = 1,
                    ImportedId = 1,
                    IsCoach = true,
                    IsSavedAsDraft = true,
                    EmployeeId = 1,
                    ImportedType = 1,
                    LinkedObjectiveId = 1,
                    ObjectiveCycleId = 1,
                    ObjectiveDescription = "test",
                    ObjectiveName = "test",
                    MyGoalsDetails = new List<MyGoalsDetails>()
                    {
                        new MyGoalsDetails() {
                            GoalKeyId = 1,
                            ImportedType = 1,
                            AssignmentTypeId = 1,
                            ConfidenceId = 1,
                            ContributorValue = 1,
                            Contributors = new List<ContributorDetails>() {
                                new ContributorDetails() {
                                    AssignmentTypeId = 1,
                                    CurrentValue = 1,
                                    CycleId = 1,
                                    EmployeeId = 1,
                                    GoalStatusId = 1,
                                    IsTeamSelected = true,
                                    KrStatusId = 1,
                                    KrAssignerMessage = "test",
                                    ObjectiveName = "test",
                                    Score = 1,
                                    TeamId = 1,
                                    Year = 2022,
                                    KeyResult = "test",
                                    TargetValue = 1
                                }
                            },
                            Owner = 1,
                            CurrencyId = 1,
                            MetricId = 1,
                            TargetValue = 1,
                            Score = 1,
                            CurrencyCode = "test",
                            CurrentValue = 1,
                            KrStatusId = 1
                        }
                    },
                    TeamOkrRequests = new List<TeamOkrRequest>()
                    {
                        new TeamOkrRequest()
                        {
                            GoalObjectiveId = 1,
                            TeamEmployees = new List<TeamEmployee>()
                            {
                                new TeamEmployee()
                                {
                                   EmployeeId =1,
                                   GoalObjectiveId =1
                                }
                            },
                            TeamId = 1
                        }
                    }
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
            System.Threading.Tasks.Task<List<MyGoalsRequest>> result = myGoalsService.InsertGoalObjective(listMyGoalsRequest, userIdentity, string.Empty);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void InsertGoalObjective_GoalTypeIdTwo_ExpectedTrue()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();

            //mockICommonService.Setup(m => m.Mapper.Map<GoalObjective>(It.IsAny<MyGoalsRequest>()))
            //   .Returns((MyGoalsRequest src) => new GoalObjective());

            List<MyGoalsRequest> listMyGoalsRequest = new List<MyGoalsRequest>() {
                new MyGoalsRequest()
                {
                    Owner =2,
                    GoalTypeId = 2,
                    GoalStatusId = 2,
                    GoalObjectiveId = 1,
                    GoalNatureId = 1,
                    ImportedId = 1,
                    IsCoach = true,
                    IsSavedAsDraft = true,
                    EmployeeId = 1,
                    ImportedType = 1,
                    LinkedObjectiveId = 1,
                    ObjectiveCycleId = 1,
                    ObjectiveDescription = "test",
                    ObjectiveName = "test",
                    MyGoalsDetails = new List<MyGoalsDetails>()
                    {
                        new MyGoalsDetails() {
                            GoalKeyId = 1,
                            ImportedType = 1,
                            AssignmentTypeId = 1,
                            ConfidenceId = 1,
                            ContributorValue = 1,
                            Contributors = new List<ContributorDetails>() {
                                new ContributorDetails() {
                                    AssignmentTypeId = 1,
                                    CurrentValue = 1,
                                    CycleId = 1,
                                    EmployeeId = 1,
                                    GoalStatusId = 1,
                                    IsTeamSelected = true,
                                    KrStatusId = 1,
                                    KrAssignerMessage = "test",
                                    ObjectiveName = "test",
                                    Score = 1,
                                    TeamId = 1,
                                    Year = 2022,
                                    KeyResult = "test",
                                    TargetValue = 1
                                }
                            },
                            Owner = 1,
                            CurrencyId = 1,
                            MetricId = 1,
                            TargetValue = 1,
                            Score = 1,
                            CurrencyCode = "test",
                            CurrentValue = 1,
                            KrStatusId = 1
                        }
                    },
                    TeamOkrRequests = new List<TeamOkrRequest>()
                    {
                        new TeamOkrRequest()
                        {
                            GoalObjectiveId = 1,
                            TeamEmployees = new List<TeamEmployee>()
                            {
                                new TeamEmployee()
                                {
                                   EmployeeId =1,
                                   GoalObjectiveId =1
                                }
                            },
                            TeamId = 1
                        }
                    }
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
            System.Threading.Tasks.Task<List<MyGoalsRequest>> result = myGoalsService.InsertGoalObjective(listMyGoalsRequest, userIdentity, string.Empty);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void IsKrAlreadyAligned_ExpectedTrue()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();



            bool result = myGoalsService.IsKrAlreadyAligned(1, 1);

            // Assert
            Assert.False(result);
        }
        [Fact]
        [Obsolete("")]
        public void LockGoals_ExpectedTrue()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
            UnLockRequest unLockRequest = new UnLockRequest()
            {
                Cycle = 1,
                EmployeeId = 1,
                Year = 2022
            };
            System.Threading.Tasks.Task<string> result = myGoalsService.LockGoals(unLockRequest, string.Empty);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void IsAlreadyRequestedAsync_ExpectedTrue()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
            UnLockRequest unLockRequest = new UnLockRequest()
            {
                Cycle = 1,
                EmployeeId = 1,
                Year = 2022
            };

            System.Threading.Tasks.Task<bool> result = myGoalsService.IsAlreadyRequestedAsync(unLockRequest);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Result);
        }

        [Fact]
        [Obsolete("")]
        public void MyGoalDetailResponse_TypeOne_ExpectedTrue()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();

            MyGoalDetailResponse result = myGoalsService.MyGoalDetailResponse(1, 1, string.Empty);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("1", result.EmployeeId.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void MyGoalDetailResponse_TypeTwo_ExpectedTrue()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();

            MyGoalDetailResponse result = myGoalsService.MyGoalDetailResponse(2, 1, string.Empty);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("1", result.EmployeeId.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void UnLockGoal_EmployeeExist_ExpectedTrue()
        {
            //Arrange
            UnLockRequest unLockRequest = new UnLockRequest()
            {
                Cycle = 1,
                EmployeeId = 1,
                Year = 2022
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


            MyGoalsService myGoalsService = objMyGoalsService();

            System.Threading.Tasks.Task<UnLockLog> result = myGoalsService.UnLockGoal(unLockRequest, userIdentity);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("2022", result.Result.Year.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void UnLockGoal_EmployeeNotExist_ExpectedTrue()
        {
            //Arrange
            UnLockRequest unLockRequest = new UnLockRequest()
            {
                Cycle = 1,
                EmployeeId = 2,
                Year = 2022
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


            MyGoalsService myGoalsService = objMyGoalsService();

            System.Threading.Tasks.Task<UnLockLog> result = myGoalsService.UnLockGoal(unLockRequest, userIdentity);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("2022", result.Result.Year.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void UnLockGoal_NotNull()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();

            List<UnLockLog> result = myGoalsService.UnlockLog();

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void BulkUnlockApprove_NotNull()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();

            List<UnLockRequest> unLockRequest = new List<UnLockRequest>() {
                new UnLockRequest()
                {
                    Cycle = 1,
                    EmployeeId = 2,
                    Year = 2022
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
            System.Threading.Tasks.Task<long> result = myGoalsService.BulkUnlockApprove(unLockRequest, userIdentity, string.Empty);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void BulkUnlockApprove_Exist_NotNull()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();

            List<UnLockRequest> unLockRequest = new List<UnLockRequest>() {
                new UnLockRequest()
                {
                    Cycle = 1,
                    EmployeeId = 1,
                    Year = 2022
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
            System.Threading.Tasks.Task<long> result = myGoalsService.BulkUnlockApprove(unLockRequest, userIdentity, string.Empty);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void AlignStatus_SourceTypeOne_NotNull()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();

            AlignStatusResponse result = myGoalsService.AlignStatus(1, 1, 1, false);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void AlignStatus_SourceTypeTwo_NotNull()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();

            AlignStatusResponse result = myGoalsService.AlignStatus(1, 2, 1, false);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void DownloadPDf_NotNull()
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
            MyGoalsService myGoalsService = objMyGoalsService();

            System.Threading.Tasks.Task<MyGoalsPdfResponse> result = myGoalsService.DownloadPDf(1, 1, 2022, string.Empty, userIdentity);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("test", result.Result.Designation);
        }
        [Fact]
        [Obsolete("")]
        public void GetGoalObjective_NotNull()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
            GoalObjective result = myGoalsService.GetGoalObjective(1);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsActive);
        }

        [Fact]
        [Obsolete("")]
        public void GetAllGoalObjectiveForContributors_NotNull()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
            List<GoalObjective> result = myGoalsService.GetAllGoalObjectiveForContributors(1);

            // Assert
            Assert.NotNull(result);
            Assert.True(result[0].IsActive);
        }

        [Fact]
        [Obsolete("")]
        public void GetObjectiveContributor_NotNull()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
            List<GoalObjective> result = myGoalsService.GetObjectiveContributor(1, 1);

            // Assert
            Assert.Null(result);
        }
        [Fact]
        [Obsolete("")]
        public void InsertObjective_NotNull()
        {
            //Arrange
            GoalObjective goalObjective = new GoalObjective()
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

            MyGoalsService myGoalsService = objMyGoalsService();
            System.Threading.Tasks.Task<GoalObjective> result = myGoalsService.InsertObjective(goalObjective);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Result.IsActive);
        }

        [Fact]
        [Obsolete("")]
        public void InsertObjectiveNonAsync_NotNull()
        {
            //Arrange
            GoalObjective goalObjective = new GoalObjective()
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

            MyGoalsService myGoalsService = objMyGoalsService();
            GoalObjective result = myGoalsService.InsertObjectiveNonAsync(goalObjective);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsActive);
        }
        [Fact]
        [Obsolete("")]
        public void InsertKeyResults_NotNull()
        {
            //Arrange
            GoalKey goalKey = new GoalKey()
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

            MyGoalsService myGoalsService = objMyGoalsService();
            System.Threading.Tasks.Task<GoalKey> result = myGoalsService.InsertKeyResults(goalKey);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Result.IsActive);
        }
        [Fact]
        [Obsolete("")]
        public void InsertKeyResultNonAsync_NotNull()
        {
            //Arrange
            GoalKey goalKey = new GoalKey()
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

            MyGoalsService myGoalsService = objMyGoalsService();
            GoalKey result = myGoalsService.InsertKeyResultNonAsync(goalKey);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsActive);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateKeyResults_NotNull()
        {
            //Arrange
            GoalKey goalKey = new GoalKey()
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

            MyGoalsService myGoalsService = objMyGoalsService();
            System.Threading.Tasks.Task<GoalKey> result = myGoalsService.UpdateKeyResults(goalKey);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Result.IsActive);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateKeyResultNonAsync_NotNull()
        {
            //Arrange
            GoalKey goalKey = new GoalKey()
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

            MyGoalsService myGoalsService = objMyGoalsService();
            GoalKey result = myGoalsService.UpdateKeyResultNonAsync(goalKey);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsActive);
        }
        [Fact]
        [Obsolete("")]
        public void GetGoalKeyByObjectiveId_IsActive_True()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
            GoalKey result = myGoalsService.GetGoalKeyByObjectiveId(1);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsActive);
        }
        [Fact]
        [Obsolete("")]
        public void GetKeyFromKeyId_IsActive_True()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
            GoalKey result = myGoalsService.GetKeyFromKeyId(1);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsActive);
        }
        [Fact]
        [Obsolete("")]
        public void GetKeyDesc_NotNull()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
            string result = myGoalsService.GetKeyDesc(1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetEmployeeOkrByCycleId_NotNull()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
            List<GoalObjective> result = myGoalsService.GetEmployeeOkrByCycleId(1, 1, 2022);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetEmployeeOkrByCycleIdForDownloadPdf_NotNull()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
            List<GoalObjective> result = myGoalsService.GetEmployeeOkrByCycleIdForDownloadPdf(1, 1, 2022);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetGoalKeyDetails_NotNull()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
            GoalKey result = myGoalsService.GetGoalKeyDetails(1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetGoalKey_NotNull()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
            List<GoalKey> result = myGoalsService.GetGoalKey(1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetKeyCount_NotNull()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
            int result = myGoalsService.GetKeyCount(1);

            // Assert

            Assert.Equal("1", result.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void GetChildObjective_Null()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
            GoalObjective result = myGoalsService.GetChildObjective(1, 1);

            // Assert
            Assert.Null(result);
        }
        [Fact]
        [Obsolete("")]
        public void IsKeyImported_False()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
            bool result = myGoalsService.IsKeyImported(1, 1);

            // Assert
            Assert.False(result);
        }
        [Fact]
        [Obsolete("")]
        public void IsObjectiveImported_False()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
            bool result = myGoalsService.IsObjectiveImported(1, 1);

            // Assert
            Assert.False(result);
        }
        [Fact]
        [Obsolete("")]
        public void IsKeyImportedGoal_False()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
            bool result = myGoalsService.IsKeyImportedGoal(1, 1);

            // Assert
            Assert.False(result);
        }
        [Fact]
        [Obsolete("")]
        public void DeleteGoalObjective_Null()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
            GoalObjective result = myGoalsService.DeleteGoalObjective(1, 1, 1);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        [Obsolete("")]
        public void GetAssignedObjectiveByGoalObjectiveId_NotNull()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
            List<GoalObjective> result = myGoalsService.GetAssignedObjectiveByGoalObjectiveId(1, 1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetAssignedObjectiveByImportId_NotNull()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
            List<GoalObjective> result = myGoalsService.GetAssignedObjectiveByImportId(1, 1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetAssignedAlignedObjective_NotNull()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
            List<GoalObjective> result = myGoalsService.GetAssignedAlignedObjective(1, 1, 1, true);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetAssignedAlignedObjective_False()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
            List<GoalObjective> result = myGoalsService.GetAssignedAlignedObjective(1, 1, 1, false);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void SaveUnlockLog_False()
        {
            //Arrange
            UnLockLog unlockLog = new UnLockLog()
            {
                EmployeeId = 1,
                IsActive = true,
                Year = 2022,
                Cycle = 1,
                Status = 1,
                UnLockLogId = 1,
                LockedTill = DateTime.UtcNow.AddDays(30)
            };
            MyGoalsService myGoalsService = objMyGoalsService();
            System.Threading.Tasks.Task<UnLockLog> result = myGoalsService.SaveUnlockLog(unlockLog);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateUnlockLog_False()
        {
            //Arrange
            UnLockLog unlockLog = new UnLockLog()
            {
                EmployeeId = 1,
                IsActive = true,
                Year = 2022,
                Cycle = 1,
                Status = 1,
                UnLockLogId = 1,
                LockedTill = DateTime.UtcNow.AddDays(30)
            };
            MyGoalsService myGoalsService = objMyGoalsService();
            System.Threading.Tasks.Task<UnLockLog> result = myGoalsService.UpdateUnlockLog(unlockLog);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetUnLockLogAsync_NotNull()
        {
            //Arrange
            UnLockRequest unLockRequest = new UnLockRequest()
            {
                Cycle = 1,
                EmployeeId = 1,
                Year = 2022
            };
            MyGoalsService myGoalsService = objMyGoalsService();
            System.Threading.Tasks.Task<UnLockLog> result = myGoalsService.GetUnLockLogAsync(unLockRequest);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetImportedKey_NotNull()
        {
            //Arrange

            MyGoalsService myGoalsService = objMyGoalsService();
            GoalKey result = myGoalsService.GetImportedKey(1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetUnLockLogDetails_Null()
        {
            //Arrange

            MyGoalsService myGoalsService = objMyGoalsService();
            UnLockLog result = myGoalsService.GetUnLockLogDetails(1, 1, 2022);

            // Assert
            Assert.Null(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetObjectiveSource_NotNull()
        {
            //Arrange

            MyGoalsService myGoalsService = objMyGoalsService();
            List<GoalObjective> result = myGoalsService.GetObjectiveSource(1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetGoalObjectiveByImportedId_Null()
        {
            //Arrange

            MyGoalsService myGoalsService = objMyGoalsService();
            GoalObjective result = myGoalsService.GetGoalObjectiveByImportedId(1, 1);

            // Assert
            Assert.Null(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetCountOfKeyResult_NotNull()
        {
            //Arrange

            MyGoalsService myGoalsService = objMyGoalsService();
            int result = myGoalsService.GetCountOfKeyResult(1);

            // Assert

            Assert.Equal("0", result.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void GetCount_NotNull()
        {
            //Arrange

            MyGoalsService myGoalsService = objMyGoalsService();
            int result = myGoalsService.GetCount(1);

            // Assert
            Assert.Equal("1", result.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void UpdateOkrSequence_NotNull()
        {
            //Arrange
            List<UpdateSequenceRequest> updateSequenceRequests = new List<UpdateSequenceRequest>()
            {
                new UpdateSequenceRequest(){
                    GoalCycleId =1,
                    GoalId =1,
                    GoalType =1,
                    Sequence =1
                }
            };
            UserIdentity loginUser = new UserIdentity();
            MyGoalsService myGoalsService = objMyGoalsService();
            System.Threading.Tasks.Task<bool> result = myGoalsService.UpdateOkrSequence(updateSequenceRequests, loginUser);

            // Assert
            Assert.True(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateOkrSequence_CaseIf_NotNull()
        {
            //Arrange
            List<UpdateSequenceRequest> updateSequenceRequests = new List<UpdateSequenceRequest>()
            {
                new UpdateSequenceRequest(){
                    GoalCycleId =1,
                    GoalId =1,
                    GoalType =1,
                    Sequence =1
                }
            };
            UserIdentity loginUser = new UserIdentity()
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
            MyGoalsService myGoalsService = objMyGoalsService();
            System.Threading.Tasks.Task<bool> result = myGoalsService.UpdateOkrSequence(updateSequenceRequests, loginUser);

            // Assert
            Assert.True(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void GetKrStatusContributors_Null()
        {
            //Arrange

            MyGoalsService myGoalsService = objMyGoalsService();
            List<KrStatusContributorResponse> result = myGoalsService.GetKrStatusContributors(1, 1, string.Empty);

            // Assert
            Assert.Null(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetGoalByGoalObjectiveId_NotNull()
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
            MyGoalsService myGoalsService = objMyGoalsService();
            System.Threading.Tasks.Task<GoalObjectiveResponse> result = myGoalsService.GetGoalByGoalObjectiveId(1, string.Empty, userIdentity);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateGoalObjective_NotNull()
        {
            //Arrange
            UpdateGoalRequest updateGoalRequest = new UpdateGoalRequest()
            {
                EndDate = DateTime.UtcNow.AddDays(30),
                GoalNatureId = 1,
                GoalObjectiveId = 1,
                GoalTypeId = 1,
                IsCoach = false,
                LinkedObjectiveId = 1,
                ObjectiveCycleId = 1,
                ObjectiveDescription = "test",
                ObjectiveName = "test",
                Owner = 1,
                Progress = 1,
                Score = 1,
                StartDate = DateTime.UtcNow,
                TeamId = 1,
                Year = 2022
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
            MyGoalsService myGoalsService = objMyGoalsService();
            System.Threading.Tasks.Task<long> result = myGoalsService.UpdateGoalObjective(updateGoalRequest, userIdentity, string.Empty);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateDueDateAlignment_GoalTypeOne_NotNull()
        {
            //Arrange
            UpdateDueDateRequest updateDueDateRequest = new UpdateDueDateRequest()
            {
                EndDate = DateTime.UtcNow.AddDays(30),
                ObjectiveCycleId = 1,
                StartDate = DateTime.UtcNow,
                Year = 2022,
                GoalId = 1,
                GoalType = 1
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
            MyGoalsService myGoalsService = objMyGoalsService();
            System.Threading.Tasks.Task<List<DueDateResponse>> result = myGoalsService.UpdateDueDateAlignment(updateDueDateRequest, userIdentity, string.Empty, false);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateDueDateAlignment_GoalTypeTwo_NotNull()
        {
            //Arrange
            UpdateDueDateRequest updateDueDateRequest = new UpdateDueDateRequest()
            {
                EndDate = DateTime.UtcNow.AddDays(30),
                ObjectiveCycleId = 1,
                StartDate = DateTime.UtcNow,
                Year = 2022,
                GoalId = 1,
                GoalType = 2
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
            MyGoalsService myGoalsService = objMyGoalsService();
            System.Threading.Tasks.Task<List<DueDateResponse>> result = myGoalsService.UpdateDueDateAlignment(updateDueDateRequest, userIdentity, string.Empty, false);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetKeyDetails_GoalTypeTwo_NotNull()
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
            MyGoalsService myGoalsService = objMyGoalsService();
            System.Threading.Tasks.Task<KeyDetailsResponse> result = myGoalsService.GetKeyDetails(1, string.Empty, userIdentity);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void AddContributor_AssignmentTypeOne_NotNull()
        {
            //Arrange
            // Mock GoalObjective
            List<GoalObjective> objGoalObjectiveValue = new List<GoalObjective>()
            {
                new GoalObjective(){
                    EmployeeId = 1, GoalNatureId = 1, GoalObjectiveId = 2, GoalStatusId =2,
                    IsActive = true,IsPrivate = false,ImportedId = 0, GoalTypeId = 1,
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
                    GoalObjectiveId = 2,
                    GoalStatusId = 2,
                    IsActive = true,
                    IsPrivate = true,
                    ImportedId = 0,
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
                        GoalKeyId =2,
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
                    GoalKeyId = 2,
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


            ContributorDetailRequest contributorDetailRequest = new ContributorDetailRequest()
            {
                KrAssignerMessage = "test",
                Source = 1,
                AssignmentTypeId = 1,
                CurrencyCode = "1",
                CurrentValue = 1,
                CycleId = 1,
                DueDate = DateTime.UtcNow,
                EmployeeId = 1,
                GoalStatusId = 1,
                ImportedId = 2,
                ImportedType = 1,
                KeyDescription = "test",
                KrStatusId = 1,
                MetricId = 1,
                ObjectiveName = "test",
                StartDate = DateTime.UtcNow,
                StartValue = 0,
                TargetValue = 1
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
            MyGoalsService myGoalsService = objMyGoalsService();
            System.Threading.Tasks.Task<ContributorDetailRequest> result = myGoalsService.AddContributor(contributorDetailRequest, userIdentity, string.Empty);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void AddContributor_AssignmentTypeTwo_NotNull()
        {
            //Arrange
            // Mock GoalObjective
            List<GoalObjective> objGoalObjectiveValue = new List<GoalObjective>()
            {
                new GoalObjective(){
                    EmployeeId = 1, GoalNatureId = 1, GoalObjectiveId = 2, GoalStatusId =2,
                    IsActive = true,IsPrivate = false,ImportedId = 0, GoalTypeId = 1,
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
                    GoalObjectiveId = 2,
                    GoalStatusId = 2,
                    IsActive = true,
                    IsPrivate = true,
                    ImportedId = 0,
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
                        GoalKeyId =2,
                        GoalObjectiveId = 2,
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
                    GoalKeyId = 2,
                    GoalObjectiveId = 2,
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


            ContributorDetailRequest contributorDetailRequest = new ContributorDetailRequest()
            {
                KrAssignerMessage = "test",
                Source = 1,
                AssignmentTypeId = 2,
                CurrencyCode = "1",
                CurrentValue = 1,
                CycleId = 1,
                DueDate = DateTime.UtcNow,
                EmployeeId = 1,
                GoalStatusId = 1,
                ImportedId = 2,
                ImportedType = 1,
                KeyDescription = "test",
                KrStatusId = 1,
                MetricId = 1,
                ObjectiveName = "test",
                StartDate = DateTime.UtcNow,
                StartValue = 0,
                TargetValue = 1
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
            MyGoalsService myGoalsService = objMyGoalsService();



            System.Threading.Tasks.Task<ContributorDetailRequest> result = myGoalsService.AddContributor(contributorDetailRequest, userIdentity, string.Empty);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetGoalSequence_NotNull()
        {
            //Arrange
            UpdateSequenceRequest updateSequenceRequest = new UpdateSequenceRequest()
            {
                GoalCycleId = 1,
                GoalId = 1,
                GoalType = 1,
                Sequence = 1

            };
            MyGoalsService myGoalsService = objMyGoalsService();

            GoalSequence result = myGoalsService.GetGoalSequence(updateSequenceRequest, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateGoalSequence_NotNull()
        {
            //Arrange

            GoalSequence goalSequence = new GoalSequence()
            {
                GoalCycleId = 1,
                GoalId = 1,
                GoalType = 1,
                Sequence = 1
            };
            MyGoalsService myGoalsService = objMyGoalsService();

            System.Threading.Tasks.Task<GoalSequence> result = myGoalsService.UpdateGoalSequence(goalSequence);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void InsertGoalSequence_NotNull()
        {
            //Arrange

            GoalSequence goalSequence = new GoalSequence()
            {
                GoalCycleId = 1,
                GoalId = 1,
                GoalType = 1,
                Sequence = 1
            };
            MyGoalsService myGoalsService = objMyGoalsService();

            System.Threading.Tasks.Task<GoalSequence> result = myGoalsService.InsertGoalSequence(goalSequence);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateGoalDescription_GoalTypeOne_NotNull()
        {
            //Arrange

            UpdateGoalDescriptionRequest updateGoalDescriptionRequest = new UpdateGoalDescriptionRequest()
            {
                GoalId = 1,
                GoalType = 1,
                DueDate = DateTime.UtcNow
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
            MyGoalsService myGoalsService = objMyGoalsService();

            System.Threading.Tasks.Task<bool> result = myGoalsService.UpdateGoalDescription(updateGoalDescriptionRequest,
            userIdentity, string.Empty);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateGoalDescriptionGoalTypeTwo_NotNull()
        {
            //Arrange

            UpdateGoalDescriptionRequest updateGoalDescriptionRequest = new UpdateGoalDescriptionRequest()
            {
                GoalId = 1,
                GoalType = 2,
                Description = "test",
                DueDate = DateTime.UtcNow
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
            MyGoalsService myGoalsService = objMyGoalsService();

            System.Threading.Tasks.Task<bool> result = myGoalsService.UpdateGoalDescription(updateGoalDescriptionRequest,
            userIdentity, string.Empty);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        [Obsolete("")]
        public void GetSourceId_ImportedTypeOne_NotNull()
        {
            //Arrange
            // Mock GoalObjective
            List<GoalObjective> objGoalObjectiveValue = new List<GoalObjective>()
            {
                new GoalObjective(){
                    EmployeeId = 1, GoalNatureId = 1, GoalObjectiveId = 2, GoalStatusId =2,
                    IsActive = true,IsPrivate = false,ImportedId = 0, GoalTypeId = 1,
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
                    GoalObjectiveId = 2,
                    GoalStatusId = 2,
                    IsActive = true,
                    IsPrivate = true,
                    ImportedId = 0,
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
            MyGoalsService myGoalsService = objMyGoalsService();

            long result = myGoalsService.GetSourceId(2, 1);

            // Assert
            Assert.Equal("2", result.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void GetSourceId_ImportedTypeTwo_NotNull()
        {
            //Arrange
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
                        GoalKeyId =2,
                        GoalObjectiveId = 2,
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
                    GoalKeyId = 2,
                    GoalObjectiveId = 2,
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

            MyGoalsService myGoalsService = objMyGoalsService();

            long result = myGoalsService.GetSourceId(2, 2);

            // Assert
            Assert.Equal("2", result.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void GetKeyContributorAsync_NotNull()
        {
            //Arrange

            MyGoalsService myGoalsService = objMyGoalsService();

            System.Threading.Tasks.Task<List<GoalKey>> result = myGoalsService.GetKeyContributorAsync(2, 2);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void DeleteOkrKrTeam_NotNull()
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

            MyGoalsService myGoalsService = objMyGoalsService();

            System.Threading.Tasks.Task<bool> result = myGoalsService.DeleteOkrKrTeam(1, 1, 1,
            1, userIdentity, string.Empty);

            // Assert
            Assert.False(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void LinkObjectivesAsync_SearchEmployeeIdZero_NotNull()
        {
            //Arrange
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

            MyGoalsService myGoalsService = objMyGoalsService();

            System.Threading.Tasks.Task<List<LinkedObjectiveResponse>> result = myGoalsService.LinkObjectivesAsync(0, 1, string.Empty, userIdentity);

            // Assert
            Assert.NotNull(result.Result);
        }

        [Fact]
        [Obsolete("")]
        public void LinkObjectivesAsync_SearchEmployeeIdOne_NotNull()
        {
            //Arrange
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
            // Mock GoalObjective
            List<GoalObjective> objGoalObjectiveValue = new List<GoalObjective>()
            {
                new GoalObjective(){
                    EmployeeId = 2, GoalNatureId = 1, GoalObjectiveId = 2, GoalStatusId =2,
                    IsActive = true,IsPrivate = false,ImportedId = 0, GoalTypeId = 1,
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
                    EmployeeId = 2,
                    GoalNatureId = 1,
                    GoalObjectiveId = 2,
                    GoalStatusId = 2,
                    IsActive = true,
                    IsPrivate = true,
                    ImportedId = 0,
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
                        GoalKeyId =2,
                        GoalObjectiveId = 2,
                        GoalStatusId = 2,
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
                    GoalKeyId = 2,
                    GoalObjectiveId = 2,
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
            MyGoalsService myGoalsService = objMyGoalsService();

            System.Threading.Tasks.Task<List<LinkedObjectiveResponse>> result = myGoalsService.LinkObjectivesAsync(2, 1, string.Empty, userIdentity);

            // Assert
            Assert.NotNull(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void ChangeOwner_True()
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
            // Mock GoalObjective
            List<GoalObjective> objGoalObjectiveValue = new List<GoalObjective>()
            {
                new GoalObjective(){
                    EmployeeId = 1, GoalNatureId = 1, GoalObjectiveId = 2, GoalStatusId =2,
                    IsActive = true,IsPrivate = false,ImportedId = 0, GoalTypeId = 1,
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
                    GoalObjectiveId = 2,
                    GoalStatusId = 2,
                    IsActive = true,
                    IsPrivate = true,
                    ImportedId = 0,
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
            MyGoalsService myGoalsService = objMyGoalsService();

            System.Threading.Tasks.Task<bool> result = myGoalsService.ChangeOwner(userIdentity, 2, 1, string.Empty);

            // Assert
            Assert.True(result.Result);
        }

        [Fact]
        [Obsolete("")]
        public void GetSubCascading_NotNull()
        {
            //Arrange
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
                        GoalKeyId =2,
                        GoalObjectiveId = 2,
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
                    GoalKeyId = 2,
                    GoalObjectiveId = 2,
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

            MyGoalsService myGoalsService = objMyGoalsService();

            List<CteResponse> result = myGoalsService.GetSubCascading(1);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        [Obsolete("")]
        public void TraverseSubs_NotNull()
        {
            //Arrange

            List<CteResponse> listCteResponse = new List<CteResponse>() {
                new CteResponse(){
                    ContributorValue = 1,
                    CurrentValue = 1,
                    GoalKeyId = 2,
                    GoalObjectiveId = 1,
                    ImportedId = 1,
                    IsActive = true,
                    Score = 1,
                    Source = 1,
                    StartValue = 0,
                    TargetValue = 1,
                    Year = 2022
                }
            };

            MyGoalsService myGoalsService = objMyGoalsService();

            List<CteResponse> result = myGoalsService.TraverseSubs(listCteResponse);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void ResetOkr_NotNull()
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
                        GoalKeyId =2,
                        GoalObjectiveId = 2,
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
                    GoalKeyId = 2,
                    GoalObjectiveId = 2,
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
            MyGoalsService myGoalsService = objMyGoalsService();

            System.Threading.Tasks.Task<bool> result = myGoalsService.ResetOkr(1, 1, 1,
            userIdentity, string.Empty);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateTeamLeaderOkr_OldLeaderOne_NotNull()
        {
            //Arrange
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

            UpdateTeamLeaderOkrRequest teamLeaderOkrRequest = new UpdateTeamLeaderOkrRequest()
            {
                NewLeader = 2,
                OldLeader = 1,
                TeamId = 1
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

            MyGoalsService myGoalsService = objMyGoalsService();

            System.Threading.Tasks.Task<bool> result = myGoalsService.UpdateTeamLeaderOkr(teamLeaderOkrRequest,
            userIdentity, string.Empty);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateTeamLeaderOkr_OwnerDifferent_NotNull()
        {
            //Arrange
            // Mock GoalObjective
            List<GoalObjective> objGoalObjectiveValue = new List<GoalObjective>()
            {
                new GoalObjective(){
                    EmployeeId = 2, GoalNatureId = 1, GoalObjectiveId = 1, GoalStatusId =2,
                    IsActive = true,IsPrivate = false,ImportedId = 1, GoalTypeId = 1,
                    IsCoachCreation = false, LinkedObjectiveId = 1, ObjectiveCycleId = 1,
                    ObjectiveDescription = "test", ObjectiveName = "test", Year = 2022,TeamId =1,
                    Owner = 3
                }
            };

            IQueryable<GoalObjective> objGoalObjective = objGoalObjectiveValue.AsQueryable().BuildMock();

            mockGoalObjective.Setup(p => p.GetQueryable()).Returns(objGoalObjective);

            mockGoalObjective.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<GoalObjective, bool>>>()))
                .ReturnsAsync(new GoalObjective()
                {
                    EmployeeId = 2,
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
                    Owner = 3
                });

            UpdateTeamLeaderOkrRequest teamLeaderOkrRequest = new UpdateTeamLeaderOkrRequest()
            {
                NewLeader = 1,
                OldLeader = 2,
                TeamId = 1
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

            MyGoalsService myGoalsService = objMyGoalsService();

            System.Threading.Tasks.Task<bool> result = myGoalsService.UpdateTeamLeaderOkr(teamLeaderOkrRequest,
            userIdentity, string.Empty);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void IsTeamObjectiveImported_False()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();

            bool result = myGoalsService.IsTeamObjectiveImported(1,
            1, 1);

            // Assert
            Assert.False(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetTeamGoalObjectiveByImportedId_Null()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();

            GoalObjective result = myGoalsService.GetTeamGoalObjectiveByImportedId(1,
            1, 1);

            // Assert
            Assert.Null(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetObjectiveDetailsAsync_NotNull()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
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
            System.Threading.Tasks.Task<ObjectiveDetailsResponse> result = myGoalsService.GetObjectiveDetailsAsync(1,
            1, userIdentity, string.Empty);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("test", result.Result.ObjectiveName);
        }
        [Fact]
        [Obsolete("")]
        public void IsAnyTeamOkr_NotNull()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();

            System.Threading.Tasks.Task<bool> result = myGoalsService.IsAnyTeamOkr(1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void DeleteNewOwnerFromContributor_GoalKeyNotExist_NotNull()
        {
            //Arrange
            // Mock GoalObjective
            List<GoalObjective> objGoalObjectiveValue = new List<GoalObjective>()
            {
                new GoalObjective(){
                    EmployeeId = 2, GoalNatureId = 1, GoalObjectiveId = 2, GoalStatusId =2,
                    IsActive = true,IsPrivate = false,ImportedId = 2, GoalTypeId = 1,
                    IsCoachCreation = false, LinkedObjectiveId = 1, ObjectiveCycleId = 1,
                    ObjectiveDescription = "test", ObjectiveName = "test", Year = 2022,TeamId =1,
                    Owner = 3
                }
            };

            IQueryable<GoalObjective> objGoalObjective = objGoalObjectiveValue.AsQueryable().BuildMock();

            mockGoalObjective.Setup(p => p.GetQueryable()).Returns(objGoalObjective);

            mockGoalObjective.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<GoalObjective, bool>>>()))
                .ReturnsAsync(new GoalObjective()
                {
                    EmployeeId = 2,
                    GoalNatureId = 1,
                    GoalObjectiveId = 2,
                    GoalStatusId = 2,
                    IsActive = true,
                    IsPrivate = true,
                    ImportedId = 2,
                    GoalTypeId = 1,
                    IsCoachCreation = false,
                    LinkedObjectiveId = 1,
                    ObjectiveCycleId = 1,
                    ObjectiveDescription = "test",
                    ObjectiveName = "test",
                    Year = 2022,
                    TeamId = 1,
                    Owner = 3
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
            MyGoalsService myGoalsService = objMyGoalsService();

            System.Threading.Tasks.Task<List<GoalKey>> result = myGoalsService.DeleteNewOwnerFromContributor(userIdentity,
            2, 2, string.Empty);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void DeleteNewOwnerFromContributor_StartValueGreaterThenTargetValue_NotNull()
        {
            //Arrange
            // Mock GoalObjective
            List<GoalObjective> objGoalObjectiveValue = new List<GoalObjective>()
            {
                new GoalObjective(){
                    EmployeeId = 2, GoalNatureId = 1, GoalObjectiveId = 2, GoalStatusId =2,
                    IsActive = true,IsPrivate = false,ImportedId = 2, GoalTypeId = 1,
                    IsCoachCreation = false, LinkedObjectiveId = 1, ObjectiveCycleId = 1,
                    ObjectiveDescription = "test", ObjectiveName = "test", Year = 2022,TeamId =1,
                    Owner = 3
                }
            };

            IQueryable<GoalObjective> objGoalObjective = objGoalObjectiveValue.AsQueryable().BuildMock();

            mockGoalObjective.Setup(p => p.GetQueryable()).Returns(objGoalObjective);

            mockGoalObjective.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<GoalObjective, bool>>>()))
                .ReturnsAsync(new GoalObjective()
                {
                    EmployeeId = 2,
                    GoalNatureId = 1,
                    GoalObjectiveId = 2,
                    GoalStatusId = 2,
                    IsActive = true,
                    IsPrivate = true,
                    ImportedId = 2,
                    GoalTypeId = 1,
                    IsCoachCreation = false,
                    LinkedObjectiveId = 1,
                    ObjectiveCycleId = 1,
                    ObjectiveDescription = "test",
                    ObjectiveName = "test",
                    Year = 2022,
                    TeamId = 1,
                    Owner = 3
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
                        GoalKeyId =2,
                        GoalObjectiveId = 2,
                        GoalStatusId =2,
                        ImportedId =2,
                        ImportedType = 1,
                        IsActive = true,
                        KeyDescription = "test",
                        KeyNotes = "test",
                        KrStatusId = 1,
                        MetricId = 3,
                        MyScore = 1,
                        Progress =1 ,
                        StartValue =2,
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
                    GoalKeyId = 2,
                    GoalObjectiveId = 2,
                    GoalStatusId = 2,
                    ImportedId = 2,
                    ImportedType = 1,
                    IsActive = true,
                    KeyDescription = "test",
                    KeyNotes = "test",
                    KrStatusId = 1,
                    MetricId = 3,
                    MyScore = 1,
                    Progress = 1,
                    StartValue = 2,
                    TeamId = 1,
                    Score = 1,
                    WeightId = 1,
                    Source = 1,
                    TargetValue = 1,
                    StartDate = DateTime.UtcNow.AddDays(30)
                });
            MyGoalsService myGoalsService = objMyGoalsService();

            System.Threading.Tasks.Task<List<GoalKey>> result = myGoalsService.DeleteNewOwnerFromContributor(userIdentity,
            2, 2, string.Empty);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateOwnerInKeyContributor_NotNull()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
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
            System.Threading.Tasks.Task result = myGoalsService.UpdateOwnerInKeyContributor(userIdentity, 1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void SeparationAlignKeyResponse_AlignObjective_NotNull()
        {
            //Arrange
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
            MyGoalsService myGoalsService = objMyGoalsService();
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
            System.Threading.Tasks.Task<List<AlignKeyResponse>> result = myGoalsService.SeparationAlignKeyResponse_AlignObjective(1, allEmployee, userIdentity);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void SeparationAddObjForContributor_InsertGoalObjective_NotNull()
        {
            //Arrange
            GoalObjective goalObjective = new GoalObjective()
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
            List<GoalObjective> ObjectiveImported = new List<GoalObjective>();
            ObjectiveImported.Add(goalObjective);

            List<ContributorDetails> contributorDetails = new List<ContributorDetails>() {
                new ContributorDetails(){
                                AssignmentTypeId = 2,
                                CurrentValue = 1,
                                CycleId = 1,
                                EmployeeId = 1,
                                GoalStatusId = 1,
                                IsTeamSelected = true,
                                KrStatusId = 1,
                                KrAssignerMessage = "test",
                                ObjectiveName = "test",
                                Score = 1,
                                TeamId = 1,
                                Year = 2022,
                                KeyResult = "test",
                                TargetValue = 1
                }
            };
            MyGoalsService myGoalsService = objMyGoalsService();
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
            System.Threading.Tasks.Task result = myGoalsService
                .SeparationAddObjForContributor_InsertGoalObjective
                (contributorDetails, goalObjective,
            userIdentity, string.Empty, ObjectiveImported);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void InsertGoal_NotNull()
        {
            //Arrange
            GoalObjective goalObjective = new GoalObjective()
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
            List<GoalObjective> ObjectiveImported = new List<GoalObjective>();
            ObjectiveImported.Add(goalObjective);

            ContributorDetails contributorDetails = new ContributorDetails()
            {
                AssignmentTypeId = 2,
                CurrentValue = 1,
                CycleId = 1,
                EmployeeId = 1,
                GoalStatusId = 1,
                IsTeamSelected = true,
                KrStatusId = 1,
                KrAssignerMessage = "test",
                ObjectiveName = "test",
                Score = 1,
                TeamId = 1,
                Year = 2022,
                KeyResult = "test",
                TargetValue = 1
            };

            MyGoalsService myGoalsService = objMyGoalsService();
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
            System.Threading.Tasks.Task<GoalObjective> result = myGoalsService
                .InsertGoal
                (goalObjective,
            contributorDetails, userIdentity, 1, string.Empty);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void SeparationAddKeyForContributor_InsertGoalObjective_NotNull()
        {
            //Arrange
            GoalObjective goalObjective = new GoalObjective()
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

            List<ContributorDetails> contributorDetails = new List<ContributorDetails>() {
                new ContributorDetails(){
                                AssignmentTypeId = 2,
                                CurrentValue = 1,
                                CycleId = 1,
                                EmployeeId = 1,
                                GoalStatusId = 1,
                                IsTeamSelected = true,
                                KrStatusId = 1,
                                KrAssignerMessage = "test",
                                ObjectiveName = "test",
                                Score = 1,
                                TeamId = 1,
                                Year = 2022,
                                KeyResult = "test",
                                TargetValue = 1
                }
            };
            MyGoalsService myGoalsService = objMyGoalsService();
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
            GoalKey goalKey = new GoalKey()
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
            System.Threading.Tasks.Task result = myGoalsService
                .SeparationAddKeyForContributor_InsertGoalObjective
                (contributorDetails, goalObjective, goalKey,
            userIdentity, string.Empty);

            // Assert
            Assert.NotNull(result);
        }
        //[Fact]
        //[Obsolete("")]
        //public void DeleteScoreAndContributorDownwards_True()
        //{
        //    //Arrange
        //    // Mock GoalObjective
        //    var objGoalObjectiveValue = new List<GoalObjective>()
        //    {
        //        new GoalObjective(){
        //            EmployeeId = 1, GoalNatureId = 1, GoalObjectiveId = 2, GoalStatusId =2,
        //            IsActive = true,IsPrivate = false,ImportedId = 1, GoalTypeId = 1,
        //            IsCoachCreation = false, LinkedObjectiveId = 1, ObjectiveCycleId = 1,
        //            ObjectiveDescription = "test", ObjectiveName = "test", Year = 2022,TeamId =1,
        //            Owner = 1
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
        //            TeamId = 1,
        //            Owner = 1
        //        });
        //    var myGoalsService = objMyGoalsService();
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
        //    var result = myGoalsService
        //        .DeleteScoreAndContributorDownwards
        //        (2,
        //    DateTime.UtcNow, DateTime.UtcNow.AddDays(30), 1, userIdentity);

        //    // Assert
        //    Assert.True(result.Result);
        //}

        [Fact]
        [Obsolete("")]
        public void UpdateKrDueDate_isAlignmentFalse_NotNull()
        {
            //Arrange
            UpdateDueDateRequest updateDueDateRequest = new UpdateDueDateRequest()
            {
                EndDate = DateTime.UtcNow.AddDays(30),
                ObjectiveCycleId = 1,
                StartDate = DateTime.UtcNow,
                Year = 2022,
                GoalId = 1,
                GoalType = 1
            };
            List<long> contributorId = new List<long>() { 1 };

            MyGoalsService myGoalsService = objMyGoalsService();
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

            System.Threading.Tasks.Task<List<DueDateResponse>> result = myGoalsService
                .UpdateKrDueDate
                (updateDueDateRequest, userIdentity, string.Empty, true, contributorId,
            false, DateTime.UtcNow, DateTime.UtcNow.AddDays(30));

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateKrDueDate_isAlignmentTrue_NotNull()
        {
            //Arrange
            UpdateDueDateRequest updateDueDateRequest = new UpdateDueDateRequest()
            {
                EndDate = DateTime.UtcNow.AddDays(30),
                ObjectiveCycleId = 10,
                StartDate = DateTime.UtcNow,
                Year = 2022,
                GoalId = 1,
                GoalType = 1
            };
            List<long> contributorId = new List<long>() { 1 };

            MyGoalsService myGoalsService = objMyGoalsService();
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

            System.Threading.Tasks.Task<List<DueDateResponse>> result = myGoalsService
                .UpdateKrDueDate
                (updateDueDateRequest, userIdentity, string.Empty, true, contributorId,
            true, DateTime.UtcNow, DateTime.UtcNow.AddDays(30));

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateTeamOkr_TeamCountOne_NotNull()
        {
            //Arrange
            MyGoalsRequest myGoalsRequest = new MyGoalsRequest()
            {
                GoalTypeId = 1,
                GoalStatusId = 1,
                GoalObjectiveId = 1,
                GoalNatureId = 1,
                ImportedId = 1,
                IsCoach = true,
                IsSavedAsDraft = true,
                EmployeeId = 1,
                ImportedType = 1,
                LinkedObjectiveId = 1,
                ObjectiveCycleId = 1,
                ObjectiveDescription = "test",
                ObjectiveName = "test",
                MyGoalsDetails = new List<MyGoalsDetails>()
                {
                    new MyGoalsDetails() {
                        GoalKeyId = 1,
                        ImportedType = 1,
                        AssignmentTypeId = 1,
                        ConfidenceId = 1,
                        ContributorValue = 1,
                        Contributors = new List<ContributorDetails>() {
                            new ContributorDetails() {
                                AssignmentTypeId = 1,
                                CurrentValue = 1,
                                CycleId = 1,
                                EmployeeId = 1,
                                GoalStatusId = 1,
                                IsTeamSelected = true,
                                KrStatusId = 1,
                                KrAssignerMessage = "test",
                                ObjectiveName = "test",
                                Score = 1,
                                TeamId = 1,
                                Year = 2022,
                                KeyResult = "test",
                                TargetValue = 1
                            }
                        },
                        Owner = 1,
                        CurrencyId = 1,
                        MetricId = 1,
                        TargetValue = 1,
                        Score = 1,
                        CurrencyCode = "test",
                        CurrentValue = 1,
                        KrStatusId = 1
                    }
                },
                TeamOkrRequests = new List<TeamOkrRequest>()
                {
                    new TeamOkrRequest()
                    {
                        GoalObjectiveId = 1,
                        TeamEmployees = new List<TeamEmployee>()
                        {
                            new TeamEmployee()
                            {
                               EmployeeId =1,
                               GoalObjectiveId =1
                            }
                        },
                        TeamId = 1
                    }
                }
            };


            MyGoalsService myGoalsService = objMyGoalsService();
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

            System.Threading.Tasks.Task<long> result = myGoalsService
                .UpdateTeamOkr
                (myGoalsRequest, userIdentity, string.Empty);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        [Obsolete("")]
        public void InsertTeamOkr_One()
        {
            //Arrange
            MyGoalsRequest myGoalsRequest = new MyGoalsRequest()
            {
                Owner = 1,
                GoalTypeId = 1,
                GoalStatusId = 2,
                GoalObjectiveId = 1,
                GoalNatureId = 1,
                ImportedId = 1,
                IsCoach = true,
                IsSavedAsDraft = true,
                EmployeeId = 1,
                ImportedType = 1,
                LinkedObjectiveId = 1,
                ObjectiveCycleId = 1,
                ObjectiveDescription = "test",
                ObjectiveName = "test",
                MyGoalsDetails = new List<MyGoalsDetails>()
                {
                    new MyGoalsDetails() {
                        GoalKeyId = 1,
                        ImportedType = 1,
                        AssignmentTypeId = 1,
                        ConfidenceId = 1,
                        ContributorValue = 1,
                        Contributors = new List<ContributorDetails>() {
                            new ContributorDetails() {
                                AssignmentTypeId = 1,
                                CurrentValue = 1,
                                CycleId = 1,
                                EmployeeId = 1,
                                GoalStatusId = 1,
                                IsTeamSelected = true,
                                KrStatusId = 1,
                                KrAssignerMessage = "test",
                                ObjectiveName = "test",
                                Score = 1,
                                TeamId = 1,
                                Year = 2022,
                                KeyResult = "test",
                                TargetValue = 1
                            }
                        },
                        Owner = 1,
                        CurrencyId = 1,
                        MetricId = 1,
                        TargetValue = 1,
                        Score = 1,
                        CurrencyCode = "test",
                        CurrentValue = 1,
                        KrStatusId = 1
                    }
                },
                TeamOkrRequests = new List<TeamOkrRequest>()
                {
                    new TeamOkrRequest()
                    {
                        GoalObjectiveId = 1,
                        TeamEmployees = new List<TeamEmployee>()
                        {
                            new TeamEmployee()
                            {
                               EmployeeId =1,
                               GoalObjectiveId =1
                            }
                        },
                        TeamId = 1
                    }
                }
            };

            MyGoalsService myGoalsService = objMyGoalsService();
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


            System.Threading.Tasks.Task<long> result = myGoalsService
                .InsertTeamOkr
                (myGoalsRequest, userIdentity, string.Empty);

            // Assert
            Assert.Equal("1", result.Result.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void CreateAndUpdateTeamKr_NewTeamOkrFalse_One()
        {
            //Arrange
            GoalObjective objGoalObjectiveValue = new GoalObjective()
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
            List<MyGoalsDetails> myGoalsDetails = new List<MyGoalsDetails>()
                {
                    new MyGoalsDetails() {
                        GoalKeyId = 1,
                        ImportedType = 1,
                        AssignmentTypeId = 1,
                        ConfidenceId = 1,
                        ContributorValue = 1,
                        Contributors = new List<ContributorDetails>() {
                            new ContributorDetails() {
                                AssignmentTypeId = 1,
                                CurrentValue = 1,
                                CycleId = 1,
                                EmployeeId = 1,
                                GoalStatusId = 1,
                                IsTeamSelected = true,
                                KrStatusId = 1,
                                KrAssignerMessage = "test",
                                ObjectiveName = "test",
                                Score = 1,
                                TeamId = 1,
                                Year = 2022,
                                KeyResult = "test",
                                TargetValue = 1
                            }
                        },
                        Owner = 1,
                        CurrencyId = 1,
                        MetricId = 1,
                        TargetValue = 1,
                        Score = 1,
                        CurrencyCode = "test",
                        CurrentValue = 1,
                        KrStatusId = 1
                    }
                };
            MyGoalsService myGoalsService = objMyGoalsService();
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


            System.Threading.Tasks.Task<long> result = myGoalsService
                .CreateAndUpdateTeamKr
                (objGoalObjectiveValue, myGoalsDetails,
            userIdentity, string.Empty, false);

            // Assert
            Assert.Equal("1", result.Result.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void CreateAndUpdateTeamKr_NewTeamOkrTrue_One()
        {
            //Arrange
            GoalObjective objGoalObjectiveValue = new GoalObjective()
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
            List<MyGoalsDetails> myGoalsDetails = new List<MyGoalsDetails>()
                {
                    new MyGoalsDetails() {
                        GoalKeyId = 1,
                        ImportedType = 1,
                        AssignmentTypeId = 1,
                        ConfidenceId = 1,
                        ContributorValue = 1,
                        Contributors = new List<ContributorDetails>() {
                            new ContributorDetails() {
                                AssignmentTypeId = 1,
                                CurrentValue = 1,
                                CycleId = 1,
                                EmployeeId = 2,
                                GoalStatusId = 1,
                                IsTeamSelected = true,
                                KrStatusId = 1,
                                KrAssignerMessage = "test",
                                ObjectiveName = "test",
                                Score = 1,
                                TeamId = 1,
                                Year = 2022,
                                KeyResult = "test",
                                TargetValue = 1
                            }
                        },
                        Owner = 1,
                        CurrencyId = 1,
                        MetricId = 1,
                        TargetValue = 1,
                        Score = 1,
                        CurrencyCode = "test",
                        CurrentValue = 1,
                        KrStatusId = 1
                    }
                };
            MyGoalsService myGoalsService = objMyGoalsService();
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


            System.Threading.Tasks.Task<long> result = myGoalsService
                .CreateAndUpdateTeamKr
                (objGoalObjectiveValue, myGoalsDetails,
            userIdentity, string.Empty, true);

            // Assert
            Assert.Equal("1", result.Result.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void BecomeContributorWithTeam_IsObjectiveImportedFalse_One()
        {
            //Arrange
            AddContributorRequest addContributorRequest = new AddContributorRequest()
            {
                AssignmentTypeId = 2,
                ConfidenceId = 1,
                Contributors = new List<ContributorDetails>() {
                            new ContributorDetails() {
                                AssignmentTypeId = 2,
                                CurrentValue = 1,
                                CycleId = 1,
                                EmployeeId = 2,
                                GoalStatusId = 2,
                                IsTeamSelected = true,
                                KrStatusId = 1,
                                KrAssignerMessage = "test",
                                ObjectiveName = "test",
                                Score = 1,
                                TeamId = 0,
                                Year = 2022,
                                KeyResult = "test",
                                TargetValue = 1,
                            }
                        },
                CurrencyId = 1,
                CurrentValue = 1,
                GoalKeyId = 1,
                GoalStatusId = 1,
                KeyDescription = "test",
                KrStatusId = 1,
                MetricId = 1,
                Score = 1,
                TargetValue = 1,
                StartValue = 0,
                EmployeeId = 1,
                GoalObjectiveId = 1,
                DueDate = DateTime.UtcNow.AddDays(30),
                GoalTypeId = 1,
                IsSelf = true,
                KrAssignerMessage = "test",
                ObjectiveCycleId = 1,
                ObjectiveName = "test",
                StartDate = DateTime.UtcNow,
                TeamId = 2
            };
            GoalKey goalKey = new GoalKey()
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
            MyGoalsService myGoalsService = objMyGoalsService();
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


            System.Threading.Tasks.Task<long> result = myGoalsService
                .BecomeContributorWithTeam(addContributorRequest, userIdentity, string.Empty, goalKey);

            // Assert
            Assert.Equal("1", result.Result.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void BecomeContributorWithTeam_IsObjectiveImportedTrue_One()
        {
            //Arrange
            AddContributorRequest addContributorRequest = new AddContributorRequest()
            {
                AssignmentTypeId = 2,
                ConfidenceId = 1,
                Contributors = new List<ContributorDetails>() {
                            new ContributorDetails() {
                                AssignmentTypeId = 2,
                                CurrentValue = 1,
                                CycleId = 1,
                                EmployeeId = 2,
                                GoalStatusId = 2,
                                IsTeamSelected = true,
                                KrStatusId = 1,
                                KrAssignerMessage = "test",
                                ObjectiveName = "test",
                                Score = 1,
                                TeamId = 0,
                                Year = 2022,
                                KeyResult = "test",
                                TargetValue = 1,
                            }
                        },
                CurrencyId = 1,
                CurrentValue = 1,
                GoalKeyId = 1,
                GoalStatusId = 1,
                KeyDescription = "test",
                KrStatusId = 1,
                MetricId = 1,
                Score = 1,
                TargetValue = 1,
                StartValue = 0,
                EmployeeId = 1,
                GoalObjectiveId = 1,
                DueDate = DateTime.UtcNow.AddDays(30),
                GoalTypeId = 1,
                IsSelf = true,
                KrAssignerMessage = "test",
                ObjectiveCycleId = 1,
                ObjectiveName = "test",
                StartDate = DateTime.UtcNow,
                TeamId = 1
            };
            GoalKey goalKey = new GoalKey()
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
            MyGoalsService myGoalsService = objMyGoalsService();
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


            System.Threading.Tasks.Task<long> result = myGoalsService
                .BecomeContributorWithTeam(addContributorRequest, userIdentity, string.Empty, goalKey);

            // Assert
            Assert.Equal("1", result.Result.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void BecomeContributorWithTeamKrUpdate_One()
        {
            //Arrange
            AddContributorRequest addContributorRequest = new AddContributorRequest()
            {
                AssignmentTypeId = 2,
                ConfidenceId = 1,
                Contributors = new List<ContributorDetails>() {
                            new ContributorDetails() {
                                AssignmentTypeId = 2,
                                CurrentValue = 1,
                                CycleId = 1,
                                EmployeeId = 2,
                                GoalStatusId = 2,
                                IsTeamSelected = true,
                                KrStatusId = 1,
                                KrAssignerMessage = "test",
                                ObjectiveName = "test",
                                Score = 1,
                                TeamId = 0,
                                Year = 2022,
                                KeyResult = "test",
                                TargetValue = 1,
                            }
                        },
                CurrencyId = 1,
                CurrentValue = 1,
                GoalKeyId = 1,
                GoalStatusId = 1,
                KeyDescription = "test",
                KrStatusId = 1,
                MetricId = 1,
                Score = 1,
                TargetValue = 1,
                StartValue = 0,
                EmployeeId = 1,
                GoalObjectiveId = 1,
                DueDate = DateTime.UtcNow.AddDays(30),
                GoalTypeId = 1,
                IsSelf = true,
                KrAssignerMessage = "test",
                ObjectiveCycleId = 1,
                ObjectiveName = "test",
                StartDate = DateTime.UtcNow,
                TeamId = 1
            };
            GoalKey goalKey = new GoalKey()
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
            MyGoalsService myGoalsService = objMyGoalsService();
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
            GoalObjective objGoalObjectiveValue = new GoalObjective()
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
            List<GoalObjective> listGoalObjective = new List<GoalObjective>();
            listGoalObjective.Add(objGoalObjectiveValue);

            System.Threading.Tasks.Task<long> result = myGoalsService
                .BecomeContributorWithTeamKrUpdate(objGoalObjectiveValue,
            addContributorRequest, userIdentity, string.Empty, goalKey,
            listGoalObjective);

            // Assert
            Assert.Equal("1", result.Result.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void DeleteAllDownwardContributor_One()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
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
            System.Threading.Tasks.Task<bool> result = myGoalsService
                .DeleteAllDownwardContributor(1, userIdentity, string.Empty, true, true, new MyGoalsDetails());

            // Assert
            Assert.True(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void DeleteContributorsOnMetricIdChanged_NotNull()
        {
            //Arrange
            // Mock GoalObjective
            List<GoalObjective> objGoalObjectiveValue = new List<GoalObjective>()
            {
                new GoalObjective(){
                    EmployeeId = 1, GoalNatureId = 1, GoalObjectiveId = 2, GoalStatusId =2,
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
                    Owner = 1
                });
            MyGoalsService myGoalsService = objMyGoalsService();
            GoalKey goalKey = new GoalKey()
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
                KrStatusId = 1,
                MetricId = 5,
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
            System.Threading.Tasks.Task<string> result = myGoalsService
                .DeleteContributorsOnMetricIdChanged(2, 2,
            2, userIdentity, string.Empty, goalKey, true, true, new MyGoalsDetails());

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateWeightOnAllContributors_True()
        {
            //Arrange
            MyGoalsService myGoalsService = objMyGoalsService();
            GoalKey goalKey = new GoalKey()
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
                KrStatusId = 1,
                MetricId = 5,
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
            System.Threading.Tasks.Task<bool> result = myGoalsService
                .UpdateWeightOnAllContributors(goalKey, 1, userIdentity, string.Empty, false);

            // Assert
            Assert.True(result.Result);
        }

        [Fact]
        [Obsolete("")]
        public void CheckInDetails_NotNull()
        {
            //Arrange
            // Mock GoalObjective
            List<GoalKey> goals = new List<GoalKey>()
            {
                new GoalKey(){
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
                KrStatusId = 1,
                MetricId = 5,
                MyScore = 1,
                Progress = 1,
                StartValue = 1,
                TeamId = 1,
                Score = 1,
                WeightId = 1,
                Source = 1,
                TargetValue = 1,
                StartDate = DateTime.UtcNow.AddDays(30)
                }
            };

            IQueryable<GoalKey> keyGoal = goals.AsQueryable().BuildMock();

            mockGoalKey.Setup(p => p.GetQueryable()).Returns(keyGoal);

            List<Teams> teams = new List<Teams>()
            {
                new Teams
                {
                    TeamId = 1,
                    TeamName = "abc",
                    BackGroundColorCode ="abc"
                }
            };

            IQueryable<Teams> teamDetails = teams.AsQueryable().BuildMock();

            mockTeams.Setup(p => p.GetQueryable()).Returns(teamDetails);

            int empId = 10;

            MyGoalsService myGoalsService = objMyGoalsService();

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
            System.Threading.Tasks.Task<List<CheckInKeyResultResponse>> result = myGoalsService
                .GetCheckInKeyResult(empId);

            // Assert
            Assert.NotNull(result);
        }
    }
}


