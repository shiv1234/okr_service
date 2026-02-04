using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using OKRService.EF;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using OKRService.WebCore.Controllers;
using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using Xunit;

namespace OKRService.WebCoreTest.Controllers
{
    public class DashboardControllerTestCases
    {
        private readonly Mock<IDashboardService> dashboardService;
        private readonly Mock<ICommonService> commonService;
        private readonly DashboardController dashboardController;

        private readonly Mock<ILoggerFactory> mockLoggerFactory;
        public DashboardControllerTestCases()
        {
            dashboardService = new Mock<IDashboardService>();
            commonService = new Mock<ICommonService>();

            mockLoggerFactory = new Mock<ILoggerFactory>();
            Mock<ILogger<DashboardController>> mockLogger = new Mock<ILogger<DashboardController>>();
            mockLogger.Setup(
                m => m.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.IsAny<object>(),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<object, Exception, string>>()));
            mockLoggerFactory.Setup(x => x.CreateLogger(It.IsAny<string>())).Returns(() => mockLogger.Object);

            dashboardController = new DashboardController(mockLoggerFactory.Object, dashboardService.Object, commonService.Object);
            SetUserClaimsAndRequest();
        }

        [Fact]
        public async Task Archive_InvalidToken()
        {
            long empId = 108;
            int cycle = 1;
            int year = 2020;

            commonService.Setup(e => e.GetUserIdentity(It.IsAny<string>()));

            StatusCodeResult result = await dashboardController.ArchiveDashboardAsync(empId, cycle, year) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }

        [Fact]
        public async Task Archive_Error()
        {
            long empId = 0;
            int cycle = 0;
            int year = 0;
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await dashboardController.ArchiveDashboardAsync(empId, cycle, year);
            PayloadCustom<ArchiveDashboardResponse> reqData = ((PayloadCustom<ArchiveDashboardResponse>)((ObjectResult)result).Value);
            int finalData = reqData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task Archive_ValidToken()
        {
            long empId = 108;
            int cycle = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity() { EmployeeId = 108 };
            ArchiveDashboardResponse dashboardResponse = new ArchiveDashboardResponse();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.ArchiveDashboardAsync(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>())).ReturnsAsync(dashboardResponse);

            IActionResult result = await dashboardController.ArchiveDashboardAsync(empId, cycle, year);
            PayloadCustom<ArchiveDashboardResponse> reqData = ((PayloadCustom<ArchiveDashboardResponse>)((ObjectResult)result).Value);
            Assert.True(reqData.IsSuccess);
        }

        [Fact]
        public async Task Archive_NotSuccess()
        {
            long empId = 108;
            int cycle = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();
            ArchiveDashboardResponse dashboardResponse = null;

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.ArchiveDashboardAsync(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>())).ReturnsAsync(dashboardResponse);

            IActionResult result = await dashboardController.ArchiveDashboardAsync(empId, cycle, year);
            PayloadCustom<ArchiveDashboardResponse> reqData = ((PayloadCustom<ArchiveDashboardResponse>)((ObjectResult)result).Value);
            Assert.False(reqData.IsSuccess);
        }

        [Fact]
        public async Task GetGoalDetailById_InvalidToken()
        {
            long objId = 123;
            int cycle = 1;
            int year = 2020;

            commonService.Setup(e => e.GetUserIdentity(It.IsAny<string>()));

            StatusCodeResult result = await dashboardController.GetGoalDetailById(objId, cycle, year) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }

        [Fact]
        public async Task GetGoalDetailById_ValidToken()
        {
            long objId = 123;
            int cycle = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();
            DashboardOkrResponse dashboardResponse = new DashboardOkrResponse() { GoalObjectiveId = 123 };

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.GetGoalDetailById(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>())).ReturnsAsync(dashboardResponse);

            IActionResult result = await dashboardController.GetGoalDetailById(objId, cycle, year);
            PayloadCustom<DashboardOkrResponse> reqData = ((PayloadCustom<DashboardOkrResponse>)((ObjectResult)result).Value);
            Assert.True(reqData.IsSuccess);
        }

        [Fact]
        public async Task GetGoalDetailById_NotSuccess()
        {
            long objId = 123;
            int cycle = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();
            DashboardOkrResponse dashboardResponse = new DashboardOkrResponse();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.GetGoalDetailById(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>())).ReturnsAsync(dashboardResponse);

            IActionResult result = await dashboardController.GetGoalDetailById(objId, cycle, year);
            PayloadCustom<DashboardOkrResponse> reqData = ((PayloadCustom<DashboardOkrResponse>)((ObjectResult)result).Value);
            Assert.False(reqData.IsSuccess);
        }

        [Fact]
        public async Task GetGoalDetailById_Error()
        {
            long objId = 0;
            int cycle = 0;
            int year = 0;
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await dashboardController.GetGoalDetailById(objId, cycle, year);
            PayloadCustom<DashboardOkrResponse> reqData = ((PayloadCustom<DashboardOkrResponse>)((ObjectResult)result).Value);
            int finalData = reqData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task GetGoalDetailById_Forbidden()
        {
            long objId = 10;
            int cycle = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();
            GoalObjective goalObjective = new GoalObjective() { GoalObjectiveId = 10 };

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.GetDeletedGoalObjective(It.IsAny<long>())).ReturnsAsync(goalObjective);

            StatusCodeResult result = await dashboardController.GetGoalDetailById(objId, cycle, year) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Forbidden, result.StatusCode);
        }

        [Fact]
        public async Task GetTeamOkrCardDetails_InvalidToken()
        {
            long empId = 108;
            int cycle = 1;
            int year = 2020;

            commonService.Setup(e => e.GetUserIdentity(It.IsAny<string>()));

            StatusCodeResult result = await dashboardController.GetTeamOkrCardDetails(empId, cycle, year) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }

        [Fact]
        public async Task GetTeamOkrCardDetails_Error()
        {
            long empId = 0;
            int cycle = 0;
            int year = 0;
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await dashboardController.GetTeamOkrCardDetails(empId, cycle, year);
            PayloadCustom<TeamOkrCardResponse> reqData = ((PayloadCustom<TeamOkrCardResponse>)((ObjectResult)result).Value);
            int finalData = reqData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task GetTeamOkrCardDetails_ValidToken()
        {
            long empId = 108;
            int cycle = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();
            List<TeamOkrCardResponse> teamOkrCardResponse = new List<TeamOkrCardResponse>() { new TeamOkrCardResponse() { TeamId = 1 } };

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.GetTeamOkrCardDetails(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(teamOkrCardResponse);

            IActionResult result = await dashboardController.GetTeamOkrCardDetails(empId, cycle, year);
            PayloadCustom<TeamOkrCardResponse> reqData = ((PayloadCustom<TeamOkrCardResponse>)((ObjectResult)result).Value);
            Assert.True(reqData.IsSuccess);
        }

        [Fact]
        public async Task GetTeamOkrCardDetails_NotSuccess()
        {
            long empId = 108;
            int cycle = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();
            List<TeamOkrCardResponse> teamOkrCardResponse = new List<TeamOkrCardResponse>();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.GetTeamOkrCardDetails(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(teamOkrCardResponse);

            IActionResult result = await dashboardController.GetTeamOkrCardDetails(empId, cycle, year);
            PayloadCustom<TeamOkrCardResponse> requData = ((PayloadCustom<TeamOkrCardResponse>)((ObjectResult)result).Value);
            Assert.False(requData.IsSuccess);
        }

        [Fact]
        public async Task GetTeamOkrGoalDetailsById_InvalidToken()
        {
            long teamId = 1;
            long empId = 108;
            int cycle = 1;
            int year = 2020;

            commonService.Setup(e => e.GetUserIdentity(It.IsAny<string>()));

            StatusCodeResult result = await dashboardController.GetTeamOkrGoalDetailsById(teamId, empId, cycle, year) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }

        [Fact]
        public async Task GetTeamOkrGoalDetailsById_Error()
        {
            long teamId = 0;
            long empId = 0;
            int cycle = 0;
            int year = 0;
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await dashboardController.GetTeamOkrGoalDetailsById(teamId, empId, cycle, year);
            PayloadCustom<TeamOkrResponse> reqData = ((PayloadCustom<TeamOkrResponse>)((ObjectResult)result).Value);
            int finalData = reqData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task GetTeamOkrGoalDetailsById_NotSuccess()
        {
            long teamId = 1;
            long empId = 108;
            int cycle = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();
            TeamOkrResponse teamResponse = null;

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.GetTeamOkrGoalDetailsById(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>())).ReturnsAsync(teamResponse);

            IActionResult result = await dashboardController.GetTeamOkrGoalDetailsById(teamId, empId, cycle, year);
            PayloadCustom<TeamOkrResponse> reqData = ((PayloadCustom<TeamOkrResponse>)((ObjectResult)result).Value);
            Assert.False(reqData.IsSuccess);
        }

        [Fact]
        public async Task UpdateTeamOkrCardSequence_InvalidToken()
        {
            List<UpdateTeamSequenceRequest> updateTeamSequenceRequests = new List<UpdateTeamSequenceRequest>();

            commonService.Setup(e => e.GetUserIdentity(It.IsAny<string>()));

            StatusCodeResult result = await dashboardController.UpdateTeamOkrCardSequence(updateTeamSequenceRequests) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }

        [Fact]
        public async Task UpdateTeamOkrCardSequence_ValidToken()
        {
            List<UpdateTeamSequenceRequest> updateTeamSequenceRequests = new List<UpdateTeamSequenceRequest>();
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.UpdateTeamOkrCardSequence(It.IsAny<List<UpdateTeamSequenceRequest>>(), It.IsAny<UserIdentity>())).ReturnsAsync(true);

            IActionResult result = await dashboardController.UpdateTeamOkrCardSequence(updateTeamSequenceRequests);
            PayloadCustom<bool> reqData = ((PayloadCustom<bool>)((ObjectResult)result).Value);
            Assert.True(reqData.IsSuccess);
        }

        [Fact]
        public async Task UpdateTeamOkrCardSequence_NotSuccess()
        {
            List<UpdateTeamSequenceRequest> updateTeamSequenceRequests = new List<UpdateTeamSequenceRequest>();
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.UpdateTeamOkrCardSequence(It.IsAny<List<UpdateTeamSequenceRequest>>(), It.IsAny<UserIdentity>())).ReturnsAsync(false);

            IActionResult result = await dashboardController.UpdateTeamOkrCardSequence(updateTeamSequenceRequests);
            PayloadCustom<bool> reqData = ((PayloadCustom<bool>)((ObjectResult)result).Value);
            Assert.False(reqData.IsSuccess);
        }

        [Fact]
        public async Task DirectReports_InvalidToken()
        {
            long empId = 108;
            int cycle = 1;
            int year = 2020;

            dashboardService.Setup(e => e.AllDirectReportsResponseAsync(It.IsAny<long>(), new List<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>(), It.IsAny<string>()));

            StatusCodeResult result = await dashboardController.DirectReports(empId, new List<string>(), cycle, year, string.Empty) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }

        [Fact]
        public async Task Direct_ValidToken()
        {
            long empId = 79;
            int cycle = 671;
            int year = 2021;
            UserIdentity userIdentity = new UserIdentity();

            List<DirectReportsResponse> directReportsResponse = new List<DirectReportsResponse>() { new DirectReportsResponse() { EmployeeId = 795 } };

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.AllDirectReportsResponseAsync(It.IsAny<long>(), new List<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>(), It.IsAny<string>())).ReturnsAsync(directReportsResponse); ;

            IActionResult result = await dashboardController.DirectReports(empId, new List<string>(), cycle, year, string.Empty);
            PayloadCustom<DirectReportsResponse> reqData = ((PayloadCustom<DirectReportsResponse>)((ObjectResult)result).Value);
            Assert.True(reqData.IsSuccess);
        }

        [Fact]
        public async Task Direct_NotSuccess()
        {
            long empId = 0;
            int cycle = 0;
            int year = 0;
            UserIdentity userIdentity = new UserIdentity();
            List<DirectReportsResponse> directReportsResponse = new List<DirectReportsResponse>();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.AllDirectReportsResponseAsync(It.IsAny<long>(), new List<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>(), It.IsAny<string>())).ReturnsAsync(directReportsResponse); ;

            IActionResult result = await dashboardController.DirectReports(empId, new List<string>(), cycle, year, string.Empty);
            PayloadCustom<DirectReportsResponse> reqData = ((PayloadCustom<DirectReportsResponse>)((ObjectResult)result).Value);
            Assert.False(reqData.IsSuccess);
        }

        [Fact]
        public async Task AllOkrDashboardAsync_InvalidToken()
        {
            long empId = 108;
            int cycle = 1;
            int year = 2020;

            commonService.Setup(e => e.GetUserIdentity(It.IsAny<string>()));

            StatusCodeResult result = await dashboardController.AllOkrDashboardAsync(empId, cycle, year) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }

        [Fact]
        public async Task AllOkrDashboardAsync_Error()
        {
            long empId = 0;
            int cycle = 0;
            int year = 0;
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await dashboardController.AllOkrDashboardAsync(empId, cycle, year);
            PayloadCustom<AllOkrDashboardResponse> reqData = ((PayloadCustom<AllOkrDashboardResponse>)((ObjectResult)result).Value);
            int finalData = reqData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task AllOkrDashboardAsync_ValidToken()
        {
            long empId = 108;
            int cycle = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();
            AllOkrDashboardResponse dashboardResponse = new AllOkrDashboardResponse();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.AllOkrDashboardAsync(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>())).ReturnsAsync(dashboardResponse);

            IActionResult result = await dashboardController.AllOkrDashboardAsync(empId, cycle, year);
            PayloadCustom<AllOkrDashboardResponse> reqData = ((PayloadCustom<AllOkrDashboardResponse>)((ObjectResult)result).Value);
            Assert.True(reqData.IsSuccess);
        }

        [Fact]
        public async Task AllOkrDashboardAsync_NotSuccess()
        {
            long empId = 108;
            int cycle = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();
            AllOkrDashboardResponse dashboardResponse = null;

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.AllOkrDashboardAsync(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>())).ReturnsAsync(dashboardResponse);

            IActionResult result = await dashboardController.AllOkrDashboardAsync(empId, cycle, year);
            PayloadCustom<AllOkrDashboardResponse> reqData = ((PayloadCustom<AllOkrDashboardResponse>)((ObjectResult)result).Value);
            Assert.False(reqData.IsSuccess);
        }

        [Fact]
        public async Task TeamDetailsById_InvalidToken()
        {
            long teamId = 407;
            int sourceId = 123;
            int goalKeyId = 12354;

            commonService.Setup(e => e.GetUserIdentity(It.IsAny<string>()));

            StatusCodeResult result = await dashboardController.TeamDetailsById(teamId, sourceId, goalKeyId) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }
        [Fact]
        public async Task TeamDetailsById_Error()
        {
            long teamId = 407;
            int sourceId = 123;
            int goalKeyId = 12354;
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await dashboardController.TeamDetailsById(teamId, sourceId, goalKeyId);
            PayloadCustom<TeamDetails> reqData = ((PayloadCustom<TeamDetails>)((ObjectResult)result).Value);
            int finalData = reqData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }
        [Fact]
        public async Task TeamDetailsById_ValidToken()
        {
            long teamId = 407;
            int sourceId = 123;
            int goalKeyId = 12354;
            UserIdentity userIdentity = new UserIdentity();
            TeamDetails dashboardResponse = new TeamDetails();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.TeamDetailsById(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), false)).ReturnsAsync(dashboardResponse);

            IActionResult result = await dashboardController.TeamDetailsById(teamId, sourceId, goalKeyId);
            PayloadCustom<TeamDetails> reqData = ((PayloadCustom<TeamDetails>)((ObjectResult)result).Value);
            Assert.True(reqData.IsSuccess);
        }
        [Fact]
        public async Task TeamDetailsById_NotSuccess()
        {
            long teamId = 407;
            int sourceId = 123;
            int goalKeyId = 12354;
            UserIdentity userIdentity = new UserIdentity();
            TeamDetails teamDetails = null;

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.TeamDetailsById(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), false)).ReturnsAsync(teamDetails);

            IActionResult result = await dashboardController.TeamDetailsById(teamId, sourceId, goalKeyId);
            PayloadCustom<TeamDetails> reqData = ((PayloadCustom<TeamDetails>)((ObjectResult)result).Value);
            Assert.False(reqData.IsSuccess);
        }
        [Fact]
        public async Task DeltaScore_NotSuccess()
        {
            long empId = 108;
            int cycle = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();
            DeltaResponse deltaResponse = null;
            EmployeeResult employeeResult = new EmployeeResult() { Results = new List<UserResponse>() { new UserResponse { EmployeeId = 108 } } };
            OrganisationCycleDetails organisationCycleDetails = new OrganisationCycleDetails() { CycleDetails = new List<CycleDetails>() { new CycleDetails() { Year = "2020", QuarterDetails = new List<QuarterDetails>() { new QuarterDetails() { OrganisationCycleId = 1 } } } } };

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.DeltaScore(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<UserIdentity>())).ReturnsAsync(deltaResponse);

            IActionResult result = await dashboardController.DeltaScore(empId, cycle, year);
            PayloadCustom<DeltaResponse> reqData = ((PayloadCustom<DeltaResponse>)((ObjectResult)result).Value);
            Assert.False(reqData.IsSuccess);
        }

        [Fact]
        public async Task DeltaScore_Success()
        {
            long empId = 108;
            int cycle = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity() { EmployeeId = 108 };
            DeltaResponse deltaResponse = new DeltaResponse() { LastSevenDaysProgress = 10, AtRisk = 10 };
            EmployeeResult employeeResult = new EmployeeResult() { Results = new List<UserResponse>() { new UserResponse { EmployeeId = 108 } } };
            OrganisationCycleDetails organisationCycleDetails = new OrganisationCycleDetails() { CycleDetails = new List<CycleDetails>() { new CycleDetails() { Year = "2020", QuarterDetails = new List<QuarterDetails>() { new QuarterDetails() { OrganisationCycleId = 1 } } } } };

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.DeltaScore(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<UserIdentity>())).ReturnsAsync(deltaResponse);

            IActionResult result = await dashboardController.DeltaScore(empId, cycle, year);
            PayloadCustom<DeltaResponse> reqData = ((PayloadCustom<DeltaResponse>)((ObjectResult)result).Value);
            Assert.True(reqData.IsSuccess);
        }

        [Fact]
        public async Task DeltaScore_InvalidToken()
        {
            long empId = 108;
            int cycle = 1;
            int year = 2020;

            commonService.Setup(e => e.GetUserIdentity(It.IsAny<string>()));

            StatusCodeResult result = await dashboardController.DeltaScore(empId, cycle, year) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }

        [Fact]
        public async Task DeltaScore_Error()
        {
            long empId = 0;
            int cycle = 0;
            int year = 0;
            UserIdentity userIdentity = new UserIdentity();
            EmployeeResult employeeResult = new EmployeeResult() { Results = new List<UserResponse>() { new UserResponse { EmployeeId = 106 } } };
            OrganisationCycleDetails organisationCycleDetails = new OrganisationCycleDetails() { CycleDetails = new List<CycleDetails>() { new CycleDetails() { Year = "2020", QuarterDetails = new List<QuarterDetails>() { new QuarterDetails() { OrganisationCycleId = 2 } } } } };

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            commonService.Setup(e => e.GetAllUserFromUsers(It.IsAny<string>())).Returns(employeeResult);
            commonService.Setup(e => e.GetOrganisationCycleDurationId(It.IsAny<long>(), It.IsAny<string>())).Returns(organisationCycleDetails);

            IActionResult result = await dashboardController.DeltaScore(empId, cycle, year);
            PayloadCustom<DeltaResponse> reqData = ((PayloadCustom<DeltaResponse>)((ObjectResult)result).Value);
            int finalData = reqData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task DeltaScore_TokenError()
        {
            long empId = 108;
            int cycle = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity() { EmployeeId = 106 };
            EmployeeResult employeeResult = new EmployeeResult() { Results = new List<UserResponse>() { new UserResponse { EmployeeId = 108 } } };
            OrganisationCycleDetails organisationCycleDetails = new OrganisationCycleDetails() { CycleDetails = new List<CycleDetails>() { new CycleDetails() { Year = "2020", QuarterDetails = new List<QuarterDetails>() { new QuarterDetails() { OrganisationCycleId = 1 } } } } };

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            commonService.Setup(e => e.GetAllUserFromUsers(It.IsAny<string>())).Returns(employeeResult);
            commonService.Setup(e => e.GetOrganisationCycleDurationId(It.IsAny<long>(), It.IsAny<string>())).Returns(organisationCycleDetails);

            IActionResult result = await dashboardController.DeltaScore(empId, cycle, year);
            PayloadCustom<DeltaResponse> reqData = ((PayloadCustom<DeltaResponse>)((ObjectResult)result).Value);
            int finalData = reqData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task AllOkrProgressAsync_InvalidToken()
        {
            long empId = 108;
            int cycle = 1;
            int year = 2020;

            commonService.Setup(e => e.GetUserIdentity(It.IsAny<string>()));

            StatusCodeResult result = await dashboardController.AllOkrProgressAsync(empId, cycle, year) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }

        [Fact]
        public async Task AllOkrProgressAsync_Error()
        {
            long empId = 0;
            int cycle = 0;
            int year = 0;
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await dashboardController.AllOkrProgressAsync(empId, cycle, year);
            PayloadCustom<AllOkrProgressResponse> reqData = ((PayloadCustom<AllOkrProgressResponse>)((ObjectResult)result).Value);
            int finalData = reqData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task AllOkrProgressAsync_ValidToken()
        {
            long empId = 108;
            int cycle = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();
            AllOkrProgressResponse dashboardResponse = new AllOkrProgressResponse();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.AllOkrProgressAsync(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>())).ReturnsAsync(dashboardResponse);

            IActionResult result = await dashboardController.AllOkrProgressAsync(empId, cycle, year);
            PayloadCustom<AllOkrProgressResponse> reqData = ((PayloadCustom<AllOkrProgressResponse>)((ObjectResult)result).Value);
            Assert.True(reqData.IsSuccess);
        }

        [Fact]
        public async Task AllOkrProgressAsync_NotSuccess()
        {
            long empId = 108;
            int cycle = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();
            AllOkrProgressResponse dashboardResponse = null;

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.AllOkrProgressAsync(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>())).ReturnsAsync(dashboardResponse);

            IActionResult result = await dashboardController.AllOkrProgressAsync(empId, cycle, year);
            PayloadCustom<AllOkrProgressResponse> reqData = ((PayloadCustom<AllOkrProgressResponse>)((ObjectResult)result).Value);
            Assert.False(reqData.IsSuccess);
        }


        [Fact]
        public async Task GetTeamOkrProgressCardById_InvalidToken()
        {
            long teamId = 1;
            long empId = 108;
            int cycle = 1;
            int year = 2020;

            commonService.Setup(e => e.GetUserIdentity(It.IsAny<string>()));

            StatusCodeResult result = await dashboardController.GetTeamOkrProgressCardById(teamId, empId, cycle, year) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }

        [Fact]
        public async Task GetTeamOkrProgressCardById_Error()
        {
            long teamId = 0;
            long empId = 0;
            int cycle = 0;
            int year = 0;
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await dashboardController.GetTeamOkrProgressCardById(teamId, empId, cycle, year);
            PayloadCustom<TeamOkrProgressCardResponse> reqData = ((PayloadCustom<TeamOkrProgressCardResponse>)((ObjectResult)result).Value);
            int finalData = reqData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task GetTeamOkrProgressCardById_ValidToken()
        {
            long teamId = 1;
            long empId = 108;
            int cycle = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();
            TeamOkrProgressCardResponse teamResponse = new TeamOkrProgressCardResponse() { OkrCount = 1 };

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.GetTeamOkrProgressCardById(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>())).ReturnsAsync(teamResponse);

            IActionResult result = await dashboardController.GetTeamOkrProgressCardById(teamId, empId, cycle, year);
            PayloadCustom<TeamOkrProgressCardResponse> reqData = ((PayloadCustom<TeamOkrProgressCardResponse>)((ObjectResult)result).Value);
            Assert.True(reqData.IsSuccess);
        }

        [Fact]
        public async Task GetTeamOkrProgressCardById_NotSuccess()
        {
            long teamId = 1;
            long empId = 108;
            int cycle = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();
            TeamOkrProgressCardResponse teamResponse = null;

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.GetTeamOkrProgressCardById(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>())).ReturnsAsync(teamResponse);

            IActionResult result = await dashboardController.GetTeamOkrProgressCardById(teamId, empId, cycle, year);
            PayloadCustom<TeamOkrProgressCardResponse> reqData = ((PayloadCustom<TeamOkrProgressCardResponse>)((ObjectResult)result).Value);
            Assert.False(reqData.IsSuccess);
        }

        [Fact]
        public async Task CoachViewAsync_InvalidToken()
        {
            long empId = 108;
            int cycle = 1;
            int year = 2020;

            commonService.Setup(e => e.GetUserIdentity(It.IsAny<string>()));

            StatusCodeResult result = await dashboardController.CoachViewAsync(empId, cycle, year) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }

        [Fact]
        public async Task CoachViewAsync_Error()
        {
            long empId = 0;
            int cycle = 0;
            int year = 0;
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await dashboardController.CoachViewAsync(empId, cycle, year);
            PayloadCustom<CoachDashboardResponse> reqData = ((PayloadCustom<CoachDashboardResponse>)((ObjectResult)result).Value);
            int finalData = reqData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task CoachViewAsync_ValidToken()
        {
            long empId = 108;
            int cycle = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity() { EmployeeId = 108 };
            CoachDashboardResponse dashboardResponse = new CoachDashboardResponse();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.CoachViewAsync(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>())).ReturnsAsync(dashboardResponse);

            IActionResult result = await dashboardController.CoachViewAsync(empId, cycle, year);
            PayloadCustom<CoachDashboardResponse> reqData = ((PayloadCustom<CoachDashboardResponse>)((ObjectResult)result).Value);
            Assert.True(reqData.IsSuccess);
        }

        [Fact]
        public async Task CoachViewAsync_NotSuccess()
        {
            long empId = 108;
            int cycle = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();
            CoachDashboardResponse dashboardResponse = null;

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.CoachViewAsync(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>())).ReturnsAsync(dashboardResponse);

            IActionResult result = await dashboardController.CoachViewAsync(empId, cycle, year);
            PayloadCustom<CoachDashboardResponse> reqData = ((PayloadCustom<CoachDashboardResponse>)((ObjectResult)result).Value);
            Assert.False(reqData.IsSuccess);
        }


        #region RecentContribution
        [Fact]
        public async Task RecentContribution_InvalidToken()
        {

            commonService.Setup(e => e.GetUserIdentity(It.IsAny<string>()));

            StatusCodeResult result = await dashboardController.RecentContribution(1, 1, 2022) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }
        [Fact]
        public async Task RecentContribution_NotSuccess()
        {
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await dashboardController.RecentContribution(-1, 1, 2022);
            PayloadCustom<RecentContributionResponse> reqData = ((PayloadCustom<RecentContributionResponse>)((ObjectResult)result).Value);
            Assert.False(reqData.IsSuccess);
        }
        [Fact]
        public async Task RecentContribution_ValidToken()
        {
            UserIdentity userIdentity = new UserIdentity()
            {
                EmployeeId = 1,
                IsImpersonatedUser = true
            };

            List<RecentContributionResponse> recentContributionResponse = new List<RecentContributionResponse>() {
                new RecentContributionResponse() { GoalKeyId =1}};

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.RecentContribution(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UserIdentity>()))
                .ReturnsAsync(recentContributionResponse);

            IActionResult result = await dashboardController.RecentContribution(1, 1, 2022);
            PayloadCustom<RecentContributionResponse> reqData = ((PayloadCustom<RecentContributionResponse>)((ObjectResult)result).Value);
            Assert.True(reqData.IsSuccess);
        }
        #endregion

        #region TeamGoalsAsync
        [Fact]
        public async Task TeamGoalsAsync_InvalidToken()
        {

            commonService.Setup(e => e.GetUserIdentity(It.IsAny<string>()));

            StatusCodeResult result = await dashboardController.TeamGoalsAsync(1, 1, 1, 2022) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }
        [Fact]
        public async Task TeamGoalsAsync_NotSuccess()
        {
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await dashboardController.TeamGoalsAsync(0, 1, 1, 2022);
            PayloadCustom<List<EmailTeamLeaderResponse>> reqData = ((PayloadCustom<List<EmailTeamLeaderResponse>>)((ObjectResult)result).Value);
            Assert.False(reqData.IsSuccess);
        }
        [Fact]
        public async Task TeamGoalsAsync_ValidToken()
        {
            UserIdentity userIdentity = new UserIdentity()
            {
                EmployeeId = 1,
                IsImpersonatedUser = true
            };

            List<EmailTeamLeaderResponse> recentContributionResponse = new List<EmailTeamLeaderResponse>() {
                new EmailTeamLeaderResponse() { EmployeeId = 1}};

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.GetTeamGoals(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync(recentContributionResponse);

            IActionResult result = await dashboardController.TeamGoalsAsync(1, 1, 1, 2022);
            PayloadCustom<List<EmailTeamLeaderResponse>> reqData = ((PayloadCustom<List<EmailTeamLeaderResponse>>)((ObjectResult)result).Value);
            Assert.True(reqData.IsSuccess);
        }
        #endregion

        #region VirtualAlignment
        [Fact]
        public async Task VirtualAlignment_InvalidToken()
        {

            commonService.Setup(e => e.GetUserIdentity(It.IsAny<string>()));

            StatusCodeResult result = await dashboardController.VirtualAlignment(1) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }
        [Fact]
        public async Task VirtualAlignment_NotSuccess()
        {
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await dashboardController.VirtualAlignment(0);
            PayloadCustom<VirtualAlignmentResponse> reqData = ((PayloadCustom<VirtualAlignmentResponse>)((ObjectResult)result).Value);
            Assert.False(reqData.IsSuccess);
        }
        [Fact]
        public async Task VirtualAlignment_ValidToken()
        {
            UserIdentity userIdentity = new UserIdentity() { EmployeeId = 1 };

            VirtualAlignmentResponse virtualAlignmentResponse =
                new VirtualAlignmentResponse() { GoalObjectiveId = 1 };

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.GetVirtualAlignment(It.IsAny<long>(), It.IsAny<UserIdentity>(), It.IsAny<string>()))
                .ReturnsAsync(virtualAlignmentResponse);

            IActionResult result = await dashboardController.VirtualAlignment(1);
            PayloadCustom<VirtualAlignmentResponse> reqData = ((PayloadCustom<VirtualAlignmentResponse>)((ObjectResult)result).Value);
            Assert.True(reqData.IsSuccess);
        }
        #endregion

        #region IsAnyOkr
        [Fact]
        public async Task IsAnyOkr_InvalidToken()
        {

            commonService.Setup(e => e.GetUserIdentity(It.IsAny<string>()));

            StatusCodeResult result = await dashboardController.IsAnyOkr() as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }
        [Fact]
        public async Task IsAnyOkr_NotSuccess()
        {
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await dashboardController.IsAnyOkr();
            PayloadCustom<bool> reqData = ((PayloadCustom<bool>)((ObjectResult)result).Value);
            Assert.True(reqData.IsSuccess);
        }
        [Fact]
        public async Task IsAnyOkr_ValidToken()
        {
            UserIdentity userIdentity = new UserIdentity() { EmployeeId = 1 };

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.IsAlreadyCreatedOkr(It.IsAny<long>()))
                .ReturnsAsync(true);

            IActionResult result = await dashboardController.IsAnyOkr();
            PayloadCustom<bool> reqData = ((PayloadCustom<bool>)((ObjectResult)result).Value);
            Assert.True(reqData.IsSuccess);
        }
        #endregion

        #region GetEmployeeScoreDetails
        [Fact]
        public async Task GetEmployeeScoreDetails_InvalidToken()
        {

            commonService.Setup(e => e.GetUserIdentity(It.IsAny<string>()));

            StatusCodeResult result = await dashboardController.GetEmployeeScoreDetails(1, 1, 2022) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }
        [Fact]
        public async Task GetEmployeeScoreDetails_NotSuccess()
        {
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await dashboardController.GetEmployeeScoreDetails(0, 1, 2022);
            PayloadCustom<EmployeeScoreResponse> reqData = ((PayloadCustom<EmployeeScoreResponse>)((ObjectResult)result).Value);
            Assert.True(reqData.IsSuccess);
        }
        [Fact]
        public async Task GetEmployeeScoreDetails_ValidToken()
        {
            UserIdentity userIdentity = new UserIdentity() { EmployeeId = 1 };
            EmployeeScoreResponse employeeScoreResponse = new EmployeeScoreResponse()
            {
                KrCount = 1
            };
            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.GetEmployeeScoreDetails(It.IsAny<long>(), It.IsAny<int>(),
                It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>()))
                .ReturnsAsync(employeeScoreResponse);

            IActionResult result = await dashboardController.GetEmployeeScoreDetails(1, 1, 2022);
            PayloadCustom<EmployeeScoreResponse> reqData = ((PayloadCustom<EmployeeScoreResponse>)((ObjectResult)result).Value);
            Assert.True(reqData.IsSuccess);
        }
        #endregion

        #region TeamView
        [Fact]
        public async Task TeamView_InvalidToken()
        {

            commonService.Setup(e => e.GetUserIdentity(It.IsAny<string>()));

            StatusCodeResult result = await dashboardController.TeamView(1, 1, 2022) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }
        [Fact]
        public async Task TeamView_NotSuccess()
        {
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await dashboardController.TeamView(0, 1, 2022);
            PayloadCustom<TeamViewResponse> reqData = ((PayloadCustom<TeamViewResponse>)((ObjectResult)result).Value);
            Assert.True(reqData.IsSuccess);
        }
        [Fact]
        public async Task TeamView_ValidToken()
        {
            UserIdentity userIdentity = new UserIdentity() { EmployeeId = 1 };
            TeamViewResponse teamViewResponse = new TeamViewResponse()
            {
                FirstName = "test"
            };
            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            dashboardService.Setup(e => e.TeamView(It.IsAny<long>(), It.IsAny<int>(),
                It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>()))
                .ReturnsAsync(teamViewResponse);

            IActionResult result = await dashboardController.TeamView(1, 1, 2022);
            PayloadCustom<TeamViewResponse> reqData = ((PayloadCustom<TeamViewResponse>)((ObjectResult)result).Value);
            Assert.True(reqData.IsSuccess);
        }
        #endregion

        #region Private Methods

        private void SetUserClaimsAndRequest()
        {
            dashboardController.ControllerContext = new ControllerContext();

            List<Claim> claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name, "108"),
                new Claim(ClaimTypes.NameIdentifier, "108")
            };

            ClaimsIdentity identity = new ClaimsIdentity(claims, "108");
            ClaimsPrincipal claimsPrincipal = new ClaimsPrincipal(identity);

            dashboardController.ControllerContext.HttpContext = new DefaultHttpContext()
            {
                User = claimsPrincipal
            };
            string sampleAuthToken = Guid.NewGuid().ToString();
            //dashboardController.ControllerHeader = sampleAuthToken;
        }

        #endregion
    }
}
