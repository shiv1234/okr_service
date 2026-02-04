using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using MockQueryable.Moq;
using Moq;
using Moq.Protected;
using Newtonsoft.Json;
using OKRService.Common;
using OKRService.EF;
using OKRService.Service;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace OKRService.UnitTests.Serviecs
{
    public class CommonServiceTest
    {
        private readonly Mock<IServicesAggregator> mockIServicesAggregator;
        private readonly Mock<IDistributedCache> mockIDistributedCache;
        private readonly Mock<ISystemService> mockISystemService;

        private readonly Mock<ILogger<CommonService>> mockILogger;

        private readonly Mock<IRepositoryAsync<GoalObjective>> mockGoalObjective;
        private readonly Mock<IRepositoryAsync<GoalKey>> mockGoalKey;
        private readonly Mock<IRepositoryAsync<GoalKeyHistory>> mockGoalKeyHistory;
        private readonly Mock<IRepositoryAsync<Employees>> mockEmployees;
        private readonly Mock<IRepositoryAsync<Constant>> mockConstant;

        private readonly Mock<IRepositoryAsync<ErrorLog>> mockErrorLog;
        private readonly Mock<IRepositoryAsync<UnLockLog>> mockUnLockLog;
        private readonly Mock<IRepositoryAsync<EmployeeTeamMappings>> mockEmployeeTeamMappings;
        private readonly Mock<IRepositoryAsync<Teams>> mockTeams;
        private readonly Mock<IRepositoryAsync<ProgressAudit>> mockProgressAudit;
        private readonly Mock<IRepositoryAsync<GoalKeyAudit>> mockGoalKeyAudit;

        public CommonServiceTest()
        {
            mockGoalObjective = new Mock<IRepositoryAsync<GoalObjective>>();
            mockGoalKey = new Mock<IRepositoryAsync<GoalKey>>();
            mockGoalKeyHistory = new Mock<IRepositoryAsync<GoalKeyHistory>>();
            mockEmployees = new Mock<IRepositoryAsync<Employees>>();
            mockConstant = new Mock<IRepositoryAsync<Constant>>();
            mockGoalKeyAudit = new Mock<IRepositoryAsync<GoalKeyAudit>>();

            mockErrorLog = new Mock<IRepositoryAsync<ErrorLog>>();
            mockUnLockLog = new Mock<IRepositoryAsync<UnLockLog>>();
            mockEmployeeTeamMappings = new Mock<IRepositoryAsync<EmployeeTeamMappings>>();
            mockTeams = new Mock<IRepositoryAsync<Teams>>();
            mockProgressAudit = new Mock<IRepositoryAsync<ProgressAudit>>();

            mockIServicesAggregator = new Mock<IServicesAggregator>();
            mockIDistributedCache = new Mock<IDistributedCache>();
            mockISystemService = new Mock<ISystemService>();
            mockILogger = new Mock<ILogger<CommonService>>();

            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<Constant>())
                .Returns(mockConstant.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalObjective>())
                .Returns(mockGoalObjective.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalKey>())
               .Returns(mockGoalKey.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalKeyAudit>())
               .Returns(mockGoalKeyAudit.Object);

            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<ErrorLog>())
               .Returns(mockErrorLog.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<UnLockLog>())
               .Returns(mockUnLockLog.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<EmployeeTeamMappings>())
               .Returns(mockEmployeeTeamMappings.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<Teams>())
               .Returns(mockTeams.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<ProgressAudit>())
               .Returns(mockProgressAudit.Object);

            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalKeyHistory>())
               .Returns(mockGoalKeyHistory.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<Employees>())
               .Returns(mockEmployees.Object);

            mockIServicesAggregator.Setup(p => p.Configuration.GetSection("User:BaseUrl").Value)
                .Returns("https://unlockokr-apim-dev.azure-api.net/admin/");
            mockIServicesAggregator.Setup(p => p.Configuration.GetSection("OkrUser:BaseUrl").Value)
                .Returns("https://unlockokr-apim-dev.azure-api.net/user/");




            mockISystemService.Setup(p => p.SystemUri(It.IsAny<string>())).Returns(new Uri("https://unlockokr-apim-dev.azure-api.net/team/"));

            DefaultHttpContext httpContext = new DefaultHttpContext();
            string token = "Bearer eyJ0eXAiOiJKV1QiLCJHTD6h_C6gVpcb10FYj8ZvkEzBO73ZVhE0pplxf";
            httpContext.Request.Headers["Token"] = token;
            httpContext.Request.Headers["TenantId"] = "6+XUkhjhXDVjBiCqODikcVJrho0PY3FwijTIdAdbywQlayt+AbCpwj9WwbVSXPpG";
            httpContext.Request.Headers["OriginHost"] = "https:localhost:9000.com";
            httpContext.Request.Headers["UserIdentity"] = "Fi/6LK7FVqDlghpMFjX/tpZI3NuVR1Z3iTO971LN2kGC1tXIF4gVobrkByQZtQaigi6zBZIjLlPCQ5+0E3Vt2EHpEAYwQGNjTOzjvBpLM2HYqLEf5eLDlVPhBLqaIBbR9+Id3JCBZ0GTJsf5XVDFg4ZVlgU1hYYHSzXnjtWaCKXPWymiTCypAAvTyS8B6mT9qWK2/PbeyAW6PMdfl6zuuNTnOt5jP/vAfDluTa/cIw8a2wd5uGI0LlSq3GcGhZ5quVsTSE8Vj0lUL+QOYAbJ97FDSLa8cioBQpFEnvyQnyb5kX8Vf295igOQNo/RqPehqX9yYDemFXquVdOn7jeHYM72fMKxR7YVc9+UaXfwTYYOVouY+7QELHY4RGv0NFv/fbVCsldJV3BGEcF+7xFW5R83PFSJa/Octn/t+FIHsg1gfTXswC99Rcnk9fH5WzQT";
            mockISystemService.Setup(c => c.HttpContext).Returns(httpContext);
            mockISystemService.Setup(c => c.SystemHttpClient()).Returns(new HttpClient { });

            SetUp();
        }
        [Obsolete("")]
        public CommonService objCommonService()
        {
            return new CommonService(mockIServicesAggregator.Object, mockILogger.Object,
                mockIDistributedCache.Object,
                mockISystemService.Object);
        }
        private void SetUp()
        {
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
                    r.FindOneAsync(It.IsAny<Expression<Func<GoalKey, bool>>>()))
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
            // Mock ErrorLog
            List<ErrorLog> objErrorLog = new List<ErrorLog>()
            {
                new ErrorLog(){
                    ApplicationName = "test",
                    CreatedOn = DateTime.UtcNow,
                    ErrorDetail = "test",
                    FunctionName = "test",
                    LogId = 1,
                    PageName ="test"
                }
            };

            IQueryable<ErrorLog> objErrorLogValue = objErrorLog.AsQueryable().BuildMock();

            mockErrorLog.Setup(p => p.GetQueryable()).Returns(objErrorLogValue);

            mockErrorLog.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<ErrorLog, bool>>>()))
                .ReturnsAsync(new ErrorLog()
                {
                    ApplicationName = "test",
                    CreatedOn = DateTime.UtcNow,
                    ErrorDetail = "test",
                    FunctionName = "test",
                    LogId = 1,
                    PageName = "test"
                });
            // Mock ProgressAudit
            List<ProgressAudit> objProgressAudit = new List<ProgressAudit>()
            {
                new ProgressAudit(){
                    EmployeeId =1,
                    ContributorAverage = 1,
                    ContributorValue =1,
                    CurrentValue =0,
                    CycleId =1,
                    GoalKeyId =1,
                    ImportedId =1,
                    ProgressAuditId =1,
                    Score =1,
                    UpdatedBy =1,
                    UpdatedOn = DateTime.UtcNow
                }
            };

            IQueryable<ProgressAudit> objProgressAuditValue = objProgressAudit.AsQueryable().BuildMock();

            mockProgressAudit.Setup(p => p.GetQueryable()).Returns(objProgressAuditValue);

            mockProgressAudit.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<ProgressAudit, bool>>>()))
                .ReturnsAsync(new ProgressAudit()
                {
                    EmployeeId = 1,
                    ContributorAverage = 1,
                    ContributorValue = 1,
                    CurrentValue = 0,
                    CycleId = 1,
                    GoalKeyId = 1,
                    ImportedId = 1,
                    ProgressAuditId = 1,
                    Score = 1,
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




            // Mock Constant
            List<Constant> objConstant = new List<Constant>()
            {
                new Constant(){
                    IsActive = true,
                    ConstantDescription = "Minimum Organisational Threshold",
                    ConstantId =1,
                    ConstantName = "Minimum Organisational Threshold",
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
                    ConstantDescription = "Minimum Organisational Threshold",
                    ConstantId = 1,
                    ConstantName = "Minimum Organisational Threshold",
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




        }

        [Fact]
        [Obsolete("")]
        public void GetAllUserFromUsers_NotNull()
        {
            //Arrange
            PayloadCustomList<PageResults<UserResponse>> data = new PayloadCustomList<PageResults<UserResponse>>()
            {
                Entity = new PageResults<UserResponse>()
                {
                    HeaderCode = 1,
                    PageIndex = 1,
                    PageSize = 1,
                    Records = new List<UserResponse>() {
                        new UserResponse(){
                            Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                        }
                    },
                    Results = new List<UserResponse>() {
                        new UserResponse(){
                            Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                        }
                    },
                    TotalPages = 1,
                    TotalRecords = 1
                }
            };
            Mock<HttpMessageHandler> mockHttpMessageHandler = new Mock<HttpMessageHandler>();
            // Setup Protected method on HttpMessageHandler mock.
            mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync((HttpRequestMessage request, CancellationToken token) =>
                {
                    HttpResponseMessage response = new HttpResponseMessage();
                    response.StatusCode = System.Net.HttpStatusCode.OK;//Setting statuscode    
                    response.Content = new StringContent(JsonConvert.SerializeObject(data)); // configure your response here    
                    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json"); //Setting media type for the response    
                    return response;
                });

            HttpClient httpClient = new HttpClient(mockHttpMessageHandler.Object);
            mockISystemService.Setup(p => p.SystemHttpClient()).Returns(httpClient);

            CommonService myCommonService = objCommonService();
            EmployeeResult result = myCommonService.GetAllUserFromUsers("test");

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        [Obsolete("")]
        public void GetAllDashboardUsers_NotNull()
        {
            //Arrange
            PayloadCustomList<UserDashboardResponse> data = new PayloadCustomList<UserDashboardResponse>()
            {
                EntityList = new List<UserDashboardResponse>() {
                    new UserDashboardResponse() {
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
            Mock<HttpMessageHandler> mockHttpMessageHandler = new Mock<HttpMessageHandler>();
            // Setup Protected method on HttpMessageHandler mock.
            mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync((HttpRequestMessage request, CancellationToken token) =>
                {
                    HttpResponseMessage response = new HttpResponseMessage();
                    response.StatusCode = System.Net.HttpStatusCode.OK;//Setting statuscode    
                    response.Content = new StringContent(JsonConvert.SerializeObject(data)); // configure your response here    
                    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json"); //Setting media type for the response    
                    return response;
                });

            HttpClient httpClient = new HttpClient(mockHttpMessageHandler.Object);

            mockISystemService.Setup(p => p.SystemHttpClient()).Returns(httpClient);

            CommonService myCommonService = objCommonService();
            Task<List<UserDashboardResponse>> result = myCommonService.GetAllDashboardUsers("test", new List<long>() { 1 });

            // Assert
            Assert.NotNull(result.Result);
        }

        [Fact]
        [Obsolete("")]
        public void GetUserIdentity_NotNull()
        {
            //Arrange
            CommonService myCommonService = objCommonService();
            Task<UserIdentity> result = myCommonService.GetUserIdentity();

            // Assert
            Assert.NotNull(result.Result);
        }

        [Fact]
        [Obsolete("")]
        public void GetUserIdentity_WithString_NotNull()
        {
            //Arrange
            PayloadCustomList<UserIdentity> data = new PayloadCustomList<UserIdentity>()
            {
                Entity = new UserIdentity()
                {
                    EmailId = "test@test.com"
                }
            };
            Mock<HttpMessageHandler> mockHttpMessageHandler = new Mock<HttpMessageHandler>();
            // Setup Protected method on HttpMessageHandler mock.
            mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync((HttpRequestMessage request, CancellationToken token) =>
                {
                    HttpResponseMessage response = new HttpResponseMessage();
                    response.StatusCode = System.Net.HttpStatusCode.OK;//Setting statuscode    
                    response.Content = new StringContent(JsonConvert.SerializeObject(data)); // configure your response here    
                    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json"); //Setting media type for the response    
                    return response;
                });

            HttpClient httpClient = new HttpClient(mockHttpMessageHandler.Object);

            mockISystemService.Setup(p => p.SystemHttpClient()).Returns(httpClient);

            CommonService myCommonService = objCommonService();
            Task<UserIdentity> result = myCommonService.GetUserIdentity("test");

            // Assert
            Assert.NotNull(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void GetOrganisationCycleDetail_NotNull()
        {
            //Arrange
            PayloadCustomList<OrganisationCycleDetails> data = new PayloadCustomList<OrganisationCycleDetails>()
            {
                Entity = new OrganisationCycleDetails()
                {
                    CycleDetails = new List<CycleDetails>() {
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
                }
            };
            Mock<HttpMessageHandler> mockHttpMessageHandler = new Mock<HttpMessageHandler>();
            // Setup Protected method on HttpMessageHandler mock.
            mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync((HttpRequestMessage request, CancellationToken token) =>
                {
                    HttpResponseMessage response = new HttpResponseMessage();
                    response.StatusCode = System.Net.HttpStatusCode.OK;//Setting statuscode    
                    response.Content = new StringContent(JsonConvert.SerializeObject(data)); // configure your response here    
                    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json"); //Setting media type for the response    
                    return response;
                });

            HttpClient httpClient = new HttpClient(mockHttpMessageHandler.Object);

            mockISystemService.Setup(p => p.SystemHttpClient()).Returns(httpClient);

            CommonService myCommonService = objCommonService();
            List<CycleDetails> result = myCommonService.GetOrganisationCycleDetail(1, "test");

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        [Obsolete("")]
        public void GetContributors_NotNull()
        {
            //Arrange
            List<UserResponse> allEmployee = new List<UserResponse>() {
                        new UserResponse(){
                            Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                        }
                    };

            CommonService myCommonService = objCommonService();
            List<ContributorsDotResponse> result = myCommonService.GetContributors(1, 1,
            allEmployee, 1);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        [Obsolete("")]
        public void GetKeyContributors_NotNull()
        {
            //Arrange
            List<UserResponse> allEmployee = new List<UserResponse>() {
                        new UserResponse(){
                            Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                        }
                    };

            CommonService myCommonService = objCommonService();
            List<KeyContributorsResponse> result = myCommonService.GetKeyContributors(1, 1,
            allEmployee, 1);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        [Obsolete("")]
        public void GetContributeKrUpdates_Equal()
        {
            //Arrange
            CommonService myCommonService = objCommonService();
            int result = myCommonService.GetContributeKrUpdates(1, 1);

            // Assert
            Assert.Equal("1", result.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void GetObjectiveContributor_ThreeParameters_NotNull()
        {
            //Arrange
            List<UserResponse> allEmployee = new List<UserResponse>() {
                        new UserResponse(){
                            Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                        }
                    };

            CommonService myCommonService = objCommonService();
            List<ContributorsResponse> result = myCommonService.GetObjectiveContributor(1, 1,
            allEmployee);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetObjectiveContributor_NotNull()
        {
            //Arrange
            CommonService myCommonService = objCommonService();
            List<GoalObjective> result = myCommonService.GetObjectiveContributor(1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetObjectiveContributorForPdf_NotNull()
        {
            //Arrange
            List<UserResponse> allEmployee = new List<UserResponse>() {
                        new UserResponse(){
                            Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                        }
                    };
            CommonService myCommonService = objCommonService();
            List<ContributorPdfResponse> result = myCommonService.GetObjectiveContributorForPdf(1, 1, allEmployee);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetObjectiveContributorAsync_ThreeParameters_NotNull()
        {
            //Arrange
            List<UserResponse> allEmployee = new List<UserResponse>() {
                        new UserResponse(){
                            Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                        }
                    };
            CommonService myCommonService = objCommonService();
            Task<List<ContributorsResponse>> result = myCommonService.GetObjectiveContributorAsync(1, 1, allEmployee);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetObjectiveContributorAsync_NotNull()
        {
            //Arrange
            CommonService myCommonService = objCommonService();
            Task<List<GoalObjective>> result = myCommonService.GetObjectiveContributorAsync(1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetKRContributor_NotNull()
        {
            //Arrange
            CommonService myCommonService = objCommonService();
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
            List<UserResponse> allEmployee = new List<UserResponse>() {
                        new UserResponse(){
                            Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                        }
                    };
            List<ContributorsResponse> result = myCommonService.GetKRContributor(1, 1, allEmployee, userIdentity, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetKrStatusContributor_NotNull()
        {
            //Arrange
            CommonService myCommonService = objCommonService();

            List<UserResponse> allEmployee = new List<UserResponse>() {
                        new UserResponse(){
                            Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                        }
                    };
            List<KrStatusContributorResponse> result = myCommonService.GetKrStatusContributor(1, 1, allEmployee);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetKrContributor_NotNull()
        {
            //Arrange
            CommonService myCommonService = objCommonService();

            List<UserResponse> allEmployee = new List<UserResponse>() {
                        new UserResponse(){
                            Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                        }
                    };
            List<KrContributorResponse> result = myCommonService.GetKrContributor(1, 1, allEmployee);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetGoalObjective_NotNull()
        {
            //Arrange
            CommonService myCommonService = objCommonService();

            GoalObjective result = myCommonService.GetGoalObjective(1);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        [Obsolete("")]
        public void GetKRContributor_TwoParameters_NotNull()
        {
            //Arrange
            CommonService myCommonService = objCommonService();

            List<GoalKey> result = myCommonService.GetKRContributor(1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetKRContributorForPdf_NotNull()
        {
            //Arrange
            CommonService myCommonService = objCommonService();
            List<UserResponse> allEmployee = new List<UserResponse>() {
                        new UserResponse(){
                            Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                        }
                    };
            List<ContributorPdfResponse> result = myCommonService.GetKRContributorForPdf(1, 1, allEmployee);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetKRContributorAsync_NotNull()
        {
            //Arrange
            CommonService myCommonService = objCommonService();
            List<UserResponse> allEmployee = new List<UserResponse>() {
                        new UserResponse(){
                            Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                        }
                    };
            Task<List<ContributorsResponse>> result = myCommonService.GetKRContributorAsync(1, 1, allEmployee, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetAllContributorAsync_NotNull()
        {
            //Arrange
            CommonService myCommonService = objCommonService();
            List<UserResponse> allEmployee = new List<UserResponse>() {
                        new UserResponse(){
                            Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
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
            PayloadCustom<TeamDetails> data = new PayloadCustom<TeamDetails>()
            {
                Entity = new TeamDetails()
                {
                    BackGroundColorCode = "test",
                    OrganisationName = "test"
                }
            };
            Mock<HttpMessageHandler> mockHttpMessageHandler = new Mock<HttpMessageHandler>();
            // Setup Protected method on HttpMessageHandler mock.
            mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync((HttpRequestMessage request, CancellationToken token) =>
                {
                    HttpResponseMessage response = new HttpResponseMessage();
                    response.StatusCode = System.Net.HttpStatusCode.OK;//Setting statuscode    
                    response.Content = new StringContent(JsonConvert.SerializeObject(data)); // configure your response here    
                    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json"); //Setting media type for the response    
                    return response;
                });

            HttpClient httpClient = new HttpClient(mockHttpMessageHandler.Object);

            mockISystemService.Setup(p => p.SystemHttpClient()).Returns(httpClient);
            mockGoalKey.Setup(r =>
                    r.FindOneAsync(It.IsAny<Expression<Func<GoalKey, bool>>>()))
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
                    StartValue = 1,
                    TeamId = 1,
                    Score = 1,
                    WeightId = 1,
                    Source = 1,
                    TargetValue = 1,
                    StartDate = DateTime.UtcNow.AddDays(30)
                });
            Task<List<ContributorsResponse>> result = myCommonService.GetAllContributorAsync(2, 1, allEmployee, userIdentity, string.Empty);

            // Assert
            Assert.NotNull(result);
        }

        #region "GetContributorAsync"
        [Fact]
        [Obsolete("")]
        public void GetContributorAsync_WithGoalObjectiveNotNull()
        {
            //Arrange
            CommonService myCommonService = objCommonService();
            List<UserResponse> allEmployee = new List<UserResponse>() {
                        new UserResponse(){
                            Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                        }
                    };
            Task<List<ContributorsResponse>> result = myCommonService.GetContributorAsync(1, 1, allEmployee, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetContributorAsync_WithGoalKeyNotNull()
        {
            //Arrange
            CommonService myCommonService = objCommonService();
            List<UserResponse> allEmployee = new List<UserResponse>() {
                        new UserResponse(){
                            Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                        }
                    };
            Task<List<ContributorsResponse>> result = myCommonService.GetContributorAsync(2, 1, allEmployee, 1);

            // Assert
            Assert.NotNull(result);
        }
        #endregion


        #region "GetContributorForPdf"

        [Fact]
        [Obsolete("")]
        public void GetContributorForPdf_TypeGoalObjective_NotNull()
        {
            //Arrange
            CommonService myCommonService = objCommonService();
            List<UserResponse> allEmployee = new List<UserResponse>() {
                        new UserResponse(){
                            Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                        }
                    };
            List<ContributorPdfResponse> result = myCommonService.GetContributorForPdf((int)GoalType.GoalObjective, 1, allEmployee);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetContributorForPdf_TypeGoalGoalKey_NotNull()
        {
            //Arrange
            CommonService myCommonService = objCommonService();
            List<UserResponse> allEmployee = new List<UserResponse>() {
                        new UserResponse(){
                            Designation = "test", EmployeeId =1,FirstName = "test",LastName = "test"
                        }
                    };
            List<ContributorPdfResponse> result = myCommonService.GetContributorForPdf((int)GoalType.GoalKey, 1, allEmployee);

            // Assert
            Assert.NotNull(result);
        }
        #endregion

        #region "IsOkrLocked"
        //[Fact]
        //[Obsolete("")]
        //public async Task IsOkrLocked_UtcNowLessThan_NotNull()
        //{
        //    //Arrange
        //    var myCommonService = objCommonService();
        //    DateTime startDate = DateTime.Now; DateTime dueDate = DateTime.Now;
        //    long empId = 1; int cycleId = 1; int year = 2022;
        //    string jwtToken = "TEST_JWT_TOKEN_FOR_UNIT_TESTING";

        //    var mockUserIdentity = new OrganizationDetailsResponse()
        //    {
        //        CycleId = 1
        //    };
        //    var mockPayloadUserIdentity = new Payload<OrganizationDetailsResponse>()
        //    {
        //        Entity = mockUserIdentity,
        //        IsSuccess = true,

        //    };
        //    var mockPayloadCustom = new PayloadCustom<OrganizationDetailsResponse> { IsSuccess = true, Entity = mockUserIdentity };

        //    var mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        //    // Setup Protected method on HttpMessageHandler mock.
        //    mockHttpMessageHandler.Protected()
        //        .Setup<Task<HttpResponseMessage>>(
        //            "SendAsync",
        //            ItExpr.IsAny<HttpRequestMessage>(),
        //            ItExpr.IsAny<CancellationToken>()
        //        )
        //        .ReturnsAsync((HttpRequestMessage request, CancellationToken token) =>
        //        {
        //            HttpResponseMessage response = new HttpResponseMessage();
        //            response.StatusCode = System.Net.HttpStatusCode.OK;//Setting statuscode    
        //            response.Content = new StringContent(JsonConvert.SerializeObject(mockPayloadUserIdentity)); // configure your response here    
        //            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json"); //Setting media type for the response    
        //            return response;
        //        });
        //    HttpResponseMessage response = new HttpResponseMessage();
        //    response.StatusCode = System.Net.HttpStatusCode.OK;//Setting statuscode
        //    var data = JsonConvert.SerializeObject(mockPayloadCustom);
        //    response.Content = new StringContent(data); // configure your response here    
        //    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

        //    var result = await myCommonService.IsOkrLocked(startDate, dueDate, empId, cycleId, year, jwtToken);

        //    // Assert
        //    Assert.NotNull(result);
        //}
        //[Fact]
        //[Obsolete("")]
        //public async Task IsOkrLocked_UtcNowGreaterThan_NotNull()
        //{
        //    //Arrange
        //    var myCommonService = objCommonService();
        //    DateTime startDate = DateTime.Now.AddDays(-7); DateTime dueDate = DateTime.Now;
        //    long empId = 1; int cycleId = 1; int year = 2022;
        //    string jwtToken = "TEST_JWT_TOKEN_FOR_UNIT_TESTING";

        //    var mockUserIdentity = new OrganizationDetailsResponse()
        //    {
        //        CycleId = 1
        //    };
        //    var mockPayloadUserIdentity = new Payload<OrganizationDetailsResponse>()
        //    {
        //        Entity = mockUserIdentity,
        //        IsSuccess = true,

        //    };
        //    var mockPayloadCustom = new PayloadCustom<OrganizationDetailsResponse> { IsSuccess = true, Entity = mockUserIdentity };

        //    var mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        //    // Setup Protected method on HttpMessageHandler mock.
        //    mockHttpMessageHandler.Protected()
        //        .Setup<Task<HttpResponseMessage>>(
        //            "SendAsync",
        //            ItExpr.IsAny<HttpRequestMessage>(),
        //            ItExpr.IsAny<CancellationToken>()
        //        )
        //        .ReturnsAsync((HttpRequestMessage request, CancellationToken token) =>
        //        {
        //            HttpResponseMessage response = new HttpResponseMessage();
        //            response.StatusCode = System.Net.HttpStatusCode.OK;//Setting statuscode    
        //            response.Content = new StringContent(JsonConvert.SerializeObject(mockPayloadUserIdentity)); // configure your response here    
        //            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json"); //Setting media type for the response    
        //            return response;
        //        });
        //    var httpClient = new HttpClient(mockHttpMessageHandler.Object);
        //    //_mockISystemService.Setup(p => p.SystemHttpClient()).Returns(httpClient);

        //    // _mockSystemService.Setup(p => p.SystemUri(It.IsAny<string>())).Returns(new Uri("https://test.com"));
        //    HttpResponseMessage response = new HttpResponseMessage();
        //    response.StatusCode = System.Net.HttpStatusCode.OK;//Setting statuscode
        //    var data = JsonConvert.SerializeObject(mockPayloadCustom);
        //    response.Content = new StringContent(data); // configure your response here    
        //    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

        //    var result = await myCommonService.IsOkrLocked(startDate, dueDate, empId, cycleId, year, jwtToken);

        //    // Assert
        //    Assert.NotNull(result);
        //}
        //[Fact]
        //[Obsolete("")]
        //public async Task IsOkrLocked_UtcNowLessThan_UnLockLog_NotNull()
        //{
        //    //Arrange
        //    List<UnLockLog> unLockLogs = new List<UnLockLog> { new UnLockLog { Cycle = 1, IsActive = true }, new UnLockLog { Cycle = 2, IsActive = true } };
        //    var myCommonService = objCommonService();
        //    DateTime startDate = DateTime.Now; DateTime dueDate = DateTime.Now;
        //    long empId = 1; int cycleId = 1; int year = 2022;
        //    string jwtToken = "TEST_JWT_TOKEN_FOR_UNIT_TESTING";

        //    var mockUserIdentity = new OrganizationDetailsResponse()
        //    {
        //        CycleId = 1
        //    };
        //    var mockPayloadUserIdentity = new Payload<OrganizationDetailsResponse>()
        //    {
        //        Entity = mockUserIdentity,
        //        IsSuccess = true,

        //    };
        //    var mockPayloadCustom = new PayloadCustom<OrganizationDetailsResponse> { IsSuccess = true, Entity = mockUserIdentity };

        //    var mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        //    // Setup Protected method on HttpMessageHandler mock.
        //    mockHttpMessageHandler.Protected()
        //        .Setup<Task<HttpResponseMessage>>(
        //            "SendAsync",
        //            ItExpr.IsAny<HttpRequestMessage>(),
        //            ItExpr.IsAny<CancellationToken>()
        //        )
        //        .ReturnsAsync((HttpRequestMessage request, CancellationToken token) =>
        //        {
        //            HttpResponseMessage response = new HttpResponseMessage();
        //            response.StatusCode = System.Net.HttpStatusCode.OK;//Setting statuscode    
        //            response.Content = new StringContent(JsonConvert.SerializeObject(mockPayloadUserIdentity)); // configure your response here    
        //            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json"); //Setting media type for the response    
        //            return response;
        //        });
        //    var httpClient = new HttpClient(mockHttpMessageHandler.Object);
        //    //_mockISystemService.Setup(p => p.SystemHttpClient()).Returns(httpClient);

        //    // _mockSystemService.Setup(p => p.SystemUri(It.IsAny<string>())).Returns(new Uri("https://test.com"));
        //    HttpResponseMessage response = new HttpResponseMessage();
        //    response.StatusCode = System.Net.HttpStatusCode.OK;//Setting statuscode
        //    var data = JsonConvert.SerializeObject(mockPayloadCustom);
        //    response.Content = new StringContent(data); // configure your response here    
        //    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

        //    var result = await myCommonService.IsOkrLocked(startDate, dueDate, empId, cycleId, year, jwtToken, unLockLogs);

        //    // Assert
        //    Assert.NotNull(result);
        //}
        //[Fact]
        //[Obsolete("")]
        //public async Task IsOkrLocked_UtcNowGreaterThan_UnLockLog_NotNull()
        //{
        //    //Arrange
        //    List<UnLockLog> unLockLogs = new List<UnLockLog> { new UnLockLog { Cycle = 1, IsActive = true }, new UnLockLog { Cycle = 2, IsActive = true } };
        //    var myCommonService = objCommonService();
        //    DateTime startDate = DateTime.Now.AddDays(-7); DateTime dueDate = DateTime.Now;
        //    long empId = 1; int cycleId = 1; int year = 2022;
        //    string jwtToken = "TEST_JWT_TOKEN_FOR_UNIT_TESTING";

        //    var mockUserIdentity = new OrganizationDetailsResponse()
        //    {
        //        CycleId = 1
        //    };
        //    var mockPayloadUserIdentity = new Payload<OrganizationDetailsResponse>()
        //    {
        //        Entity = mockUserIdentity,
        //        IsSuccess = true,

        //    };
        //    var mockPayloadCustom = new PayloadCustom<OrganizationDetailsResponse> { IsSuccess = true, Entity = mockUserIdentity };

        //    var mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        //    // Setup Protected method on HttpMessageHandler mock.
        //    mockHttpMessageHandler.Protected()
        //        .Setup<Task<HttpResponseMessage>>(
        //            "SendAsync",
        //            ItExpr.IsAny<HttpRequestMessage>(),
        //            ItExpr.IsAny<CancellationToken>()
        //        )
        //        .ReturnsAsync((HttpRequestMessage request, CancellationToken token) =>
        //        {
        //            HttpResponseMessage response = new HttpResponseMessage();
        //            response.StatusCode = System.Net.HttpStatusCode.OK;//Setting statuscode    
        //            response.Content = new StringContent(JsonConvert.SerializeObject(mockPayloadUserIdentity)); // configure your response here    
        //            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json"); //Setting media type for the response    
        //            return response;
        //        });
        //    var httpClient = new HttpClient(mockHttpMessageHandler.Object);
        //    //_mockISystemService.Setup(p => p.SystemHttpClient()).Returns(httpClient);

        //    // _mockSystemService.Setup(p => p.SystemUri(It.IsAny<string>())).Returns(new Uri("https://test.com"));
        //    HttpResponseMessage response = new HttpResponseMessage();
        //    response.StatusCode = System.Net.HttpStatusCode.OK;//Setting statuscode
        //    var data = JsonConvert.SerializeObject(mockPayloadCustom);
        //    response.Content = new StringContent(data); // configure your response here    
        //    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

        //    var result = await myCommonService.IsOkrLocked(startDate, dueDate, empId, cycleId, year, jwtToken, unLockLogs);

        //    // Assert
        //    Assert.NotNull(result);
        //}
        #endregion

        [Fact]
        [Obsolete("")]
        public void IsOkrOpen_NotNull()
        {
            //Arrange
            CommonService myCommonService = objCommonService();
            long empId = 1; int cycleId = 1;
            List<UnLockLogResponse> unLockLogs = new List<UnLockLogResponse> { };
            CycleDashboardResponse cycleDashboardResponse = new CycleDashboardResponse { };
            Task<CycleLockDate> result = myCommonService.IsOkrOpen(empId, cycleId, unLockLogs, cycleDashboardResponse);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetApproveUnlockLog_NotNull()
        {
            //Arrange
            CommonService myCommonService = objCommonService();
            long empId = 1; int cycleId = 1, year = 2022, status = 1;
            UnLockLog result = myCommonService.GetApproveUnlockLog(empId, cycleId, year, status);

            // Assert
            Assert.Null(result);
        }
        [Fact]
        [Obsolete("")]
        public void SaveLog_NotNull()
        {
            //Arrange
            CommonService myCommonService = objCommonService();

            myCommonService.SaveLog("", "", "");

            // Assert
            Assert.True(true);
        }

        //[Fact]
        //[Obsolete("")]
        //public void GetAllPassportUsers_NotNull()
        //{
        //    //Arrange
        //    List<UnLockLog> unLockLogs = new List<UnLockLog> { new UnLockLog { Cycle = 1, IsActive = true }, new UnLockLog { Cycle = 2, IsActive = true } };
        //    var myCommonService = objCommonService();

        //    string jwtToken = "TEST_JWT_TOKEN_FOR_UNIT_TESTING";

        //    mockISystemService.Setup(c => c.UserToken).Returns("6+XUkhjhXDVjBiCqODikcVJrho0PY3FwijTIdAdbywQlayt+AbCpwj9WwbVSXPpG");
        //    var mockUserIdentity = new PassportEmployeeResponse()
        //    {
        //        EMP_ID = 1,
        //        Address = ""
        //    };
        //    var mockPayloadUserIdentity = new Payload<PassportEmployeeResponse>()
        //    {
        //        Entity = mockUserIdentity,
        //        IsSuccess = true,

        //    };
        //    var mockPayloadCustom = new PayloadCustom<PassportEmployeeResponse> { IsSuccess = true, Entity = mockUserIdentity };

        //    var mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        //    // Setup Protected method on HttpMessageHandler mock.
        //    mockHttpMessageHandler.Protected()
        //        .Setup<Task<HttpResponseMessage>>(
        //            "SendAsync",
        //            ItExpr.IsAny<HttpRequestMessage>(),
        //            ItExpr.IsAny<CancellationToken>()
        //        )
        //        .ReturnsAsync((HttpRequestMessage request, CancellationToken token) =>
        //        {
        //            HttpResponseMessage response = new HttpResponseMessage();
        //            response.StatusCode = System.Net.HttpStatusCode.OK;//Setting statuscode    
        //            response.Content = new StringContent(JsonConvert.SerializeObject(mockPayloadUserIdentity)); // configure your response here    
        //            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json"); //Setting media type for the response    
        //            return response;
        //        });
        //    var httpClient = new HttpClient(mockHttpMessageHandler.Object);

        //    HttpResponseMessage response = new HttpResponseMessage();
        //    response.StatusCode = System.Net.HttpStatusCode.OK;//Setting statuscode
        //    var data = JsonConvert.SerializeObject(mockPayloadCustom);
        //    response.Content = new StringContent(data); // configure your response here    
        //    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

        //    var result = myCommonService.GetAllPassportUsers();

        //    // Assert
        //    Assert.NotNull(result);
        //}

        [Fact]
        public void EngagementReport()
        {
            //Arrange
            CommonService myCommonService = objCommonService();
            long empId = 1; int type = 1; List<EmployeeTeamMappings> employeeTeamMappings = new List<EmployeeTeamMappings>
            {
                new EmployeeTeamMappings
                {
                    EmployeeId = 1,
                    TeamId = 2
                }
            };
            List<Teams> teams = new List<Teams>
            {
                new Teams
                {
                    TeamId = 2,
                    TeamHead = 1
                }
            };

            IQueryable<EmployeeTeamMappings> objEmpTeamsMapping = employeeTeamMappings.AsQueryable().BuildMock();
            mockEmployeeTeamMappings.Setup(p => p.GetQueryable()).Returns(objEmpTeamsMapping);

            IQueryable<Teams> objTeams = teams.AsQueryable().BuildMock();
            mockTeams.Setup(p => p.GetQueryable()).Returns(objTeams);

            mockISystemService.Setup(c => c.KeyVaultService.GetSettingsAndUrls()).ReturnsAsync(new ServiceSettingUrlResponse { AzureConnectionString = "Endpoint = sb://test/;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=test" });

            Task result = myCommonService.AuditEngagementReport(new CreateEngagementReportRequest { EmployeeId = empId, EngagementTypeId = type });

            // Assert
            Assert.NotNull(result);
        }
    }
}
