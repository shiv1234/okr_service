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
    public class ReportControllerTestCases
    {
        private readonly Mock<IReportService> reportService;
        private readonly Mock<ICommonService> commonService;
        private readonly ReportController reportController;
        private readonly Mock<ILoggerFactory> mockLoggerFactory;
        public ReportControllerTestCases()
        {
            reportService = new Mock<IReportService>();
            commonService = new Mock<ICommonService>();
            mockLoggerFactory = new Mock<ILoggerFactory>();
            Mock<ILogger<ReportController>> mockLogger = new Mock<ILogger<ReportController>>();
            mockLogger.Setup(
                m => m.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.IsAny<object>(),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<object, Exception, string>>()));
            mockLoggerFactory.Setup(x => x.CreateLogger(It.IsAny<string>())).Returns(() => mockLogger.Object);

            reportController = new ReportController(mockLoggerFactory.Object, reportService.Object, commonService.Object);
            SetUserClaimsAndRequest();
        }

        [Fact]
        public async Task MostLeastOkrRisk_InvalidToken()
        {
            long empId = 108;
            int cycle = 1;
            long orgId = 24;
            int year = 2020;

            commonService.Setup(e => e.GetUserIdentity());

            StatusCodeResult result = await reportController.MostLeastOkrRisk(empId, cycle, orgId, year) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }

        [Fact]
        public async Task MostLeastOkrRisk_InvalidEmployeeId()
        {
            long empId = 0;
            int cycle = 1;
            long orgId = 24;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await reportController.MostLeastOkrRisk(empId, cycle, orgId, year);
            PayloadCustom<List<ReportMostLeastObjective>> requData = ((PayloadCustom<List<ReportMostLeastObjective>>)((ObjectResult)result).Value);
            int finalData = requData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task MostLeastOkrRisk_InvalidCycle()
        {
            long empId = 108;
            int cycle = 0;
            long orgId = 24;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await reportController.MostLeastOkrRisk(empId, cycle, orgId, year);
            PayloadCustom<List<ReportMostLeastObjective>> requData = ((PayloadCustom<List<ReportMostLeastObjective>>)((ObjectResult)result).Value);
            int finalData = requData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task MostLeastOkrRisk_InvalidYear()
        {
            long empId = 108;
            int cycle = 1;
            long orgId = 24;
            int year = 0;
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await reportController.MostLeastOkrRisk(empId, cycle, orgId, year);
            PayloadCustom<List<ReportMostLeastObjective>> requData = ((PayloadCustom<List<ReportMostLeastObjective>>)((ObjectResult)result).Value);
            int finalData = requData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task MostLeastOkrRisk_ValidToken()
        {
            long empId = 108;
            int cycle = 1;
            long orgId = 24;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();
            List<ReportMostLeastObjective> reportMostLeastObjective = new List<ReportMostLeastObjective>();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            reportService.Setup(e => e.ReportMostLeastObjective(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long>(), It.IsAny<string>())).Returns(reportMostLeastObjective);

            IActionResult result = await reportController.MostLeastOkrRisk(empId, cycle, orgId, year);
            PayloadCustom<List<ReportMostLeastObjective>> requData = ((PayloadCustom<List<ReportMostLeastObjective>>)((ObjectResult)result).Value);
            Assert.True(requData.IsSuccess);
        }

        [Fact]
        public async Task MostLeastOkrKeyResultRisk_InvalidToken()
        {
            long empId = 108;
            int cycle = 1;
            long orgId = 24;
            int year = 2020;

            commonService.Setup(e => e.GetUserIdentity());

            StatusCodeResult result = await reportController.MostLeastOkrKeyResultRisk(empId, cycle, orgId, year) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }

        [Fact]
        public async Task MostLeastOkrKeyResultRisk_InvalidEmployeeId()
        {
            long empId = 0;
            int cycle = 1;
            long orgId = 24;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await reportController.MostLeastOkrKeyResultRisk(empId, cycle, orgId, year);
            PayloadCustom<List<ReportMostLeastObjectiveKeyResult>> requData = ((PayloadCustom<List<ReportMostLeastObjectiveKeyResult>>)((ObjectResult)result).Value);
            int finalData = requData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task MostLeastOkrKeyResultRisk_InvalidCycle()
        {
            long empId = 108;
            int cycle = 0;
            long orgId = 24;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await reportController.MostLeastOkrKeyResultRisk(empId, cycle, orgId, year);
            PayloadCustom<List<ReportMostLeastObjectiveKeyResult>> requData = ((PayloadCustom<List<ReportMostLeastObjectiveKeyResult>>)((ObjectResult)result).Value);
            int finalData = requData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task MostLeastOkrKeyResultRisk_InvalidYear()
        {
            long empId = 108;
            int cycle = 1;
            long orgId = 24;
            int year = 0;
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await reportController.MostLeastOkrKeyResultRisk(empId, cycle, orgId, year);
            PayloadCustom<List<ReportMostLeastObjectiveKeyResult>> requData = ((PayloadCustom<List<ReportMostLeastObjectiveKeyResult>>)((ObjectResult)result).Value);
            int finalData = requData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task MostLeastOkrKeyResultRisk_ValidToken()
        {
            long empId = 108;
            int cycle = 1;
            long orgId = 24;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();
            List<ReportMostLeastObjectiveKeyResult> reportMostLeastObjective = new List<ReportMostLeastObjectiveKeyResult>();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            reportService.Setup(e => e.ReportMostLeastObjectiveKeyResult(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long>(), It.IsAny<string>())).Returns(reportMostLeastObjective);

            IActionResult result = await reportController.MostLeastOkrKeyResultRisk(empId, cycle, orgId, year);
            PayloadCustom<List<ReportMostLeastObjectiveKeyResult>> requData = ((PayloadCustom<List<ReportMostLeastObjectiveKeyResult>>)((ObjectResult)result).Value);
            Assert.True(requData.IsSuccess);
        }

        [Fact]
        public async Task GetAvgOkrScoreReport_InvalidToken()
        {
            long empId = 108;
            int cycleId = 1;
            int year = 2020;

            commonService.Setup(e => e.GetUserIdentity());

            StatusCodeResult result = await reportController.GetAvgOkrScoreReport(empId, cycleId, year) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }

        [Fact]
        public async Task GetAvgOkrScoreReport_ValidToken()
        {
            long empId = 108;
            int cycleId = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();
            AvgOkrScoreResponse avgOkrScoreResponse = new AvgOkrScoreResponse();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            reportService.Setup(e => e.GetAvgOkrScoreReport(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>())).ReturnsAsync(avgOkrScoreResponse);

            IActionResult result = await reportController.GetAvgOkrScoreReport(empId, cycleId, year);
            PayloadCustom<AvgOkrScoreResponse> requData = ((PayloadCustom<AvgOkrScoreResponse>)((ObjectResult)result).Value);
            Assert.True(requData.IsSuccess);
        }

        [Fact]
        public async Task GetWeeklyKrUpdates_InvalidToken()
        {
            long empId = 108;
            int cycleId = 1;
            int year = 2020;

            commonService.Setup(e => e.GetUserIdentity());

            StatusCodeResult result = await reportController.GetWeeklyKrUpdates(empId, cycleId, year) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }

        [Fact]
        public async Task GetWeeklyKrUpdates_ValidToken()
        {
            long empId = 108;
            int cycleId = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();
            List<UserGoalKeyResponse> userGoalKeyResponse = new List<UserGoalKeyResponse>();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            reportService.Setup(e => e.GetWeeklyKrUpdatesReport(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>())).ReturnsAsync(userGoalKeyResponse);

            IActionResult result = await reportController.GetWeeklyKrUpdates(empId, cycleId, year);
            PayloadCustom<UserGoalKeyResponse> requData = ((PayloadCustom<UserGoalKeyResponse>)((ObjectResult)result).Value);
            Assert.True(requData.IsSuccess);
        }

        [Fact]
        public async Task GetWeeklyReport_InvalidToken()
        {
            long empId = 108;
            int cycleId = 1;
            int year = 2020;

            commonService.Setup(e => e.GetUserIdentity());

            StatusCodeResult result = await reportController.GetWeeklyReport(empId, cycleId, year) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }

        [Fact]
        public async Task GetWeeklyReport_ValidToken()
        {
            long empId = 108;
            int cycleId = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();
            WeeklyReportResponse weeklyReportResponse = new WeeklyReportResponse();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            reportService.Setup(e => e.WeeklyReportResponse(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>())).ReturnsAsync(weeklyReportResponse);

            IActionResult result = await reportController.GetWeeklyReport(empId, cycleId, year);
            PayloadCustom<WeeklyReportResponse> requData = ((PayloadCustom<WeeklyReportResponse>)((ObjectResult)result).Value);
            Assert.True(requData.IsSuccess);
        }

        [Fact]
        public async Task ProgressReport_InvalidToken()
        {
            int cycle = 1;
            int year = 2020;
            bool isDownloadTeamRequired = true;
            commonService.Setup(e => e.GetUserIdentity());

            StatusCodeResult result = await reportController.ProgressReport(cycle, year, isDownloadTeamRequired) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }

        [Fact]
        public async Task ProgressReport_InvalidCycle()
        {
            int cycle = 0;
            int year = 2020;
            bool isDownloadTeamRequired = true;
            UserIdentity userIdentity = new UserIdentity();
            List<ProgressReportResponse> progressReportResponses = new List<ProgressReportResponse>() { new ProgressReportResponse() { EmployeeID = "1", FirstName = "xyz" } };

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            reportService.Setup(e => e.ProgressReport(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>(), It.IsAny<bool>())).Returns(progressReportResponses);

            IActionResult result = await reportController.ProgressReport(cycle, year, isDownloadTeamRequired);
            PayloadCustom<List<ProgressReportResponse>> requData = ((PayloadCustom<List<ProgressReportResponse>>)((ObjectResult)result).Value);
            int finalData = requData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task ProgressReport_InvalidYear()
        {
            int cycle = 1;
            int year = 0;
            bool isDownloadTeamRequired = true;
            UserIdentity userIdentity = new UserIdentity();
            List<ProgressReportResponse> progressReportResponses = new List<ProgressReportResponse>() { new ProgressReportResponse() { EmployeeID = "1", FirstName = "xyz" } };

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            reportService.Setup(e => e.ProgressReport(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>(), It.IsAny<bool>())).Returns(progressReportResponses);

            IActionResult result = await reportController.ProgressReport(cycle, year, isDownloadTeamRequired);
            PayloadCustom<List<ProgressReportResponse>> requData = ((PayloadCustom<List<ProgressReportResponse>>)((ObjectResult)result).Value);
            int finalData = requData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task ProgressReport_ValidToken()
        {
            int cycle = 1;
            int year = 2020;
            bool isDownloadTeamRequired = true;
            UserIdentity userIdentity = new UserIdentity();
            List<ProgressReportResponse> progressReportResponses = new List<ProgressReportResponse>() { new ProgressReportResponse() { EmployeeID = "1", FirstName = "xyz" } };

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            reportService.Setup(e => e.ProgressReport(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>(), It.IsAny<bool>())).Returns(progressReportResponses);

            IActionResult result = await reportController.ProgressReport(cycle, year, isDownloadTeamRequired);
            PayloadCustom<List<ProgressReportResponse>> requData = ((PayloadCustom<List<ProgressReportResponse>>)((ObjectResult)result).Value);
            Assert.True(requData.IsSuccess);
        }

        [Fact]
        public async Task QuarterReport_InvalidToken()
        {
            int cycle = 1;
            int year = 2020;
            bool isDownloadTeamRequired = true;

            commonService.Setup(e => e.GetUserIdentity());

            StatusCodeResult result = await reportController.QuarterReport(cycle, year, isDownloadTeamRequired) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }

        [Fact]
        public async Task QuarterReport_InvalidCycle()
        {
            int cycle = 0;
            int year = 2020;
            bool isDownloadTeamRequired = true;
            UserIdentity userIdentity = new UserIdentity();
            List<QuarterReportResponse> quarterReportResponses = new List<QuarterReportResponse>() { new QuarterReportResponse() { EmployeeId = "1", FirstName = "xyz" } };

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            reportService.Setup(e => e.QuarterReport(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>(), It.IsAny<bool>())).Returns(quarterReportResponses);

            IActionResult result = await reportController.QuarterReport(cycle, year, isDownloadTeamRequired);
            PayloadCustom<List<QuarterReportResponse>> requData = ((PayloadCustom<List<QuarterReportResponse>>)((ObjectResult)result).Value);
            int finalData = requData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task QuarterReport_InvalidYear()
        {
            int cycle = 1;
            int year = 0;
            bool isDownloadTeamRequired = true;
            UserIdentity userIdentity = new UserIdentity();
            List<QuarterReportResponse> quarterReportResponses = new List<QuarterReportResponse>() { new QuarterReportResponse() { EmployeeId = "1", FirstName = "xyz" } };

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            reportService.Setup(e => e.QuarterReport(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>(), It.IsAny<bool>())).Returns(quarterReportResponses);

            IActionResult result = await reportController.QuarterReport(cycle, year, isDownloadTeamRequired);
            PayloadCustom<List<QuarterReportResponse>> requData = ((PayloadCustom<List<QuarterReportResponse>>)((ObjectResult)result).Value);
            int finalData = requData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task QuarterReport_ValidToken()
        {
            int cycle = 1;
            int year = 2020;
            bool isDownloadTeamRequired = true;
            UserIdentity userIdentity = new UserIdentity();
            List<QuarterReportResponse> quarterReportResponses = new List<QuarterReportResponse>() { new QuarterReportResponse() { EmployeeId = "1", FirstName = "xyz" } };

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            reportService.Setup(e => e.QuarterReport(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>(), It.IsAny<bool>())).Returns(quarterReportResponses);

            IActionResult result = await reportController.QuarterReport(cycle, year, isDownloadTeamRequired);
            PayloadCustom<List<QuarterReportResponse>> requData = ((PayloadCustom<List<QuarterReportResponse>>)((ObjectResult)result).Value);
            Assert.True(requData.IsSuccess);
        }

        [Fact]
        public async Task StatusReport_InvalidToken()
        {
            int cycle = 1;
            int year = 2020;
            bool isDownloadTeamRequired = true;

            commonService.Setup(e => e.GetUserIdentity());

            StatusCodeResult result = await reportController.StatusReport(cycle, year, isDownloadTeamRequired) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }

        [Fact]
        public async Task StatusReport_InvalidCycle()
        {
            int cycle = 0;
            int year = 2020;
            bool isDownloadTeamRequired = true;
            UserIdentity userIdentity = new UserIdentity();
            List<StatusReportResponse> statusReportResponses = new List<StatusReportResponse>() { new StatusReportResponse() { EmployeeId = 1, FirstName = "xyz" } };

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            reportService.Setup(e => e.StatusReport(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>(), It.IsAny<bool>())).Returns(statusReportResponses);

            IActionResult result = await reportController.StatusReport(cycle, year, isDownloadTeamRequired);
            PayloadCustom<List<StatusReportResponse>> requData = ((PayloadCustom<List<StatusReportResponse>>)((ObjectResult)result).Value);
            int finalData = requData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task StatusReport_InvalidYear()
        {
            int cycle = 1;
            int year = 0;
            bool isDownloadTeamRequired = true;
            UserIdentity userIdentity = new UserIdentity();
            List<StatusReportResponse> statusReportResponses = new List<StatusReportResponse>() { new StatusReportResponse() { EmployeeId = 1, FirstName = "xyz" } };

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            reportService.Setup(e => e.StatusReport(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>(), It.IsAny<bool>())).Returns(statusReportResponses);

            IActionResult result = await reportController.StatusReport(cycle, year, isDownloadTeamRequired);
            PayloadCustom<List<StatusReportResponse>> requData = ((PayloadCustom<List<StatusReportResponse>>)((ObjectResult)result).Value);
            int finalData = requData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task StatusReport_ValidToken()
        {
            int cycle = 1;
            int year = 2020;
            bool isDownloadTeamRequired = true;
            UserIdentity userIdentity = new UserIdentity();
            List<StatusReportResponse> statusReportResponses = new List<StatusReportResponse>() { new StatusReportResponse() { EmployeeId = 1, FirstName = "xyz" } };

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            reportService.Setup(e => e.StatusReport(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>(), It.IsAny<bool>())).Returns(statusReportResponses);

            IActionResult result = await reportController.StatusReport(cycle, year, isDownloadTeamRequired);
            PayloadCustom<List<StatusReportResponse>> requData = ((PayloadCustom<List<StatusReportResponse>>)((ObjectResult)result).Value);
            Assert.True(requData.IsSuccess);
        }

        [Fact]
        public async Task TeamPerformance_InvalidToken()
        {
            long empId = 108;
            int cycleId = 1;
            int year = 2020;
            commonService.Setup(e => e.GetUserIdentity());

            StatusCodeResult result = await reportController.TeamPerformance(empId, cycleId, year) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }

        [Fact]
        public async Task TeamPerformance_ValidToken()
        {
            long empId = 108;
            int cycleId = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();
            TeamPerformanceResponse teamPerformanceResponse = new TeamPerformanceResponse();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            reportService.Setup(e => e.TeamPerformance(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>())).ReturnsAsync(teamPerformanceResponse);

            IActionResult result = await reportController.TeamPerformance(empId, cycleId, year);
            PayloadCustom<TeamPerformanceResponse> requData = ((PayloadCustom<TeamPerformanceResponse>)((ObjectResult)result).Value);
            Assert.True(requData.IsSuccess);
        }

        [Fact]
        public async Task AuditWeeklyTrend_InvalidToken()
        {
            long empId = 108;
            int cycleId = 1;
            commonService.Setup(e => e.GetUserIdentity());

            StatusCodeResult result = await reportController.AuditWeeklyTrend(empId, cycleId) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }

        [Fact]
        public async Task AuditWeeklyTrend_ValidToken()
        {
            long empId = 108;
            int cycleId = 1;
            UserIdentity userIdentity = new UserIdentity();
            WeeklyTrendResponse weeklyTrendResponse = new WeeklyTrendResponse();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            reportService.Setup(e => e.WeeklyTrend(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>()))
                .Returns(weeklyTrendResponse);

            IActionResult result = await reportController.AuditWeeklyTrend(empId, cycleId);
            PayloadCustom<WeeklyTrendResponse> requData = ((PayloadCustom<WeeklyTrendResponse>)((ObjectResult)result).Value);
            Assert.True(requData.IsSuccess);
        }

        #region Private Methods

        private void SetUserClaimsAndRequest()
        {
            reportController.ControllerContext = new ControllerContext();

            List<Claim> claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name, "108"),
                new Claim(ClaimTypes.NameIdentifier, "108")
            };

            ClaimsIdentity identity = new ClaimsIdentity(claims, "108");
            ClaimsPrincipal claimsPrincipal = new ClaimsPrincipal(identity);

            reportController.ControllerContext.HttpContext = new DefaultHttpContext()
            {
                User = claimsPrincipal
            };
            string sampleAuthToken = Guid.NewGuid().ToString();
            //reportController.ControllerHeader = sampleAuthToken;
        }

        #endregion
    }
}
