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
    public class AlignmentControllerTestCases
    {
        private readonly Mock<IAlignmentService> alignmentService;
        private readonly Mock<ICommonService> commonService;
        private readonly AlignmentController alignmentController;
        private readonly Mock<ILoggerFactory> mockLoggerFactory;
        public AlignmentControllerTestCases()
        {
            alignmentService = new Mock<IAlignmentService>();
            commonService = new Mock<ICommonService>();
            mockLoggerFactory = new Mock<ILoggerFactory>();

            Mock<ILogger<AlignmentController>> mockLogger = new Mock<ILogger<AlignmentController>>();
            mockLogger.Setup(
                m => m.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.IsAny<object>(),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<object, Exception, string>>()));
            mockLoggerFactory.Setup(x => x.CreateLogger(It.IsAny<string>())).Returns(() => mockLogger.Object);

            alignmentController = new AlignmentController(mockLoggerFactory.Object, alignmentService.Object, commonService.Object);
            SetUserClaimsAndRequest();
        }

        [Fact]
        public async Task AllOkrViewResponse_InvalidToken()
        {
            long empId = 108;
            int cycle = 1;
            bool isTeams = false;
            long teamId = 1;
            int year = 2020;

            commonService.Setup(e => e.GetUserIdentity());

            StatusCodeResult result = await alignmentController.OkrView(empId, new List<string>(), cycle, year, isTeams, teamId) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }

        [Fact]
        public async Task AllOkrViewResponse_InvalidEmployeeId()
        {
            long empId = 0;
            int cycle = 1;
            bool isTeams = false;
            long teamId = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            AllOkrViewResponse allOkrViewResponse = new AllOkrViewResponse();

            IActionResult result = await alignmentController.OkrView(empId, new List<string>(), cycle, year, isTeams, teamId);
            PayloadCustom<AlignmentMapViewResponse> requData = ((PayloadCustom<AlignmentMapViewResponse>)((ObjectResult)result).Value);
            int finalData = requData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task AllOkrViewResponse_InvalidCycle()
        {
            long empId = 108;
            int cycle = 0;
            bool isTeams = false;
            long teamId = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            AllOkrViewResponse allOkrViewResponse = new AllOkrViewResponse();

            IActionResult result = await alignmentController.OkrView(empId, new List<string>(), cycle, year, isTeams, teamId);
            PayloadCustom<AlignmentMapViewResponse> requData = ((PayloadCustom<AlignmentMapViewResponse>)((ObjectResult)result).Value);
            int finalData = requData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task AllOkrViewResponse_InvalidYear()
        {
            long empId = 108;
            int cycle = 1;
            bool isTeams = false;
            long teamId = 1;
            int year = 0;
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await alignmentController.OkrView(empId, new List<string>(), cycle, year, isTeams, teamId);
            PayloadCustom<AlignmentMapViewResponse> requData = ((PayloadCustom<AlignmentMapViewResponse>)((ObjectResult)result).Value);
            int finalData = requData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task AllOkrViewResponse_ValidToken()
        {
            long empId = 108;
            int cycle = 1;
            int year = 2021;
            bool isTeams = false;
            long teamId = 1;
            UserIdentity userIdentity = new UserIdentity();

            List<OkrViewResponse> OkrViewResponses = new List<OkrViewResponse>
                {
                   new OkrViewResponse
                   {
                       TeamId = 1,
                       EmployeeId = 108

                   }
                };

            AlignmentMapViewResponse alignmentMapResponse = new AlignmentMapViewResponse
            {
                IsLocked = false,
                OkrViewResponses = OkrViewResponses
            };



            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            alignmentService.Setup(e => e.OkrViewAllLevelResponseAsync(It.IsAny<long>(), new List<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<long>(), It.IsAny<UserIdentity>())).ReturnsAsync(alignmentMapResponse);

            IActionResult result = await alignmentController.OkrView(empId, new List<string>(), cycle, year, isTeams, teamId);
            PayloadCustom<AlignmentMapViewResponse> requData = ((PayloadCustom<AlignmentMapViewResponse>)((ObjectResult)result).Value);
            Assert.True(requData.IsSuccess);
        }

        [Fact]
        public async Task AllLevelOkrViewResponse_InvalidToken()
        {
            long empId = 1;
            int cycle = 1;
            bool isTeams = false;
            int year = 2020;
            long teamId = 1;

            commonService.Setup(e => e.GetUserIdentity(It.IsAny<string>()));

            StatusCodeResult result = await alignmentController.OkrView(empId, new List<string>(), cycle, year, isTeams, teamId) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }

        [Fact]
        public async Task AllLevelOkrViewResponse_InvalidEmpId()
        {
            long empId = 0;
            int cycle = 1;
            bool isTeams = false;
            int year = 2020;
            long teamId = 1;

            UserIdentity userIdentity = new UserIdentity();
            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            IActionResult result = await alignmentController.OkrView(empId, new List<string>(), cycle, year, isTeams, teamId);
            PayloadCustom<AlignmentMapViewResponse> requData = ((PayloadCustom<AlignmentMapViewResponse>)((ObjectResult)result).Value);
            int finalData = requData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task AllLevelOkrViewResponse_InvalidCycle()
        {
            long empId = 1;
            int cycle = 0;
            bool isTeams = false;
            int year = 2020;
            long teamId = 1;
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await alignmentController.OkrView(empId, new List<string>(), cycle, year, isTeams, teamId);
            PayloadCustom<AlignmentMapViewResponse> requData = ((PayloadCustom<AlignmentMapViewResponse>)((ObjectResult)result).Value);
            int finalData = requData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task AllLevelOkrViewResponse_InvalidYear()
        {
            long empId = 1;
            int cycle = 1;
            bool isTeams = false;
            int year = 0;
            long teamId = 1;
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await alignmentController.OkrView(empId, new List<string>(), cycle, year, isTeams, teamId);
            PayloadCustom<AlignmentMapViewResponse> requData = ((PayloadCustom<AlignmentMapViewResponse>)((ObjectResult)result).Value);
            int finalData = requData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        #region Private Methods

        private void SetUserClaimsAndRequest()
        {
            alignmentController.ControllerContext = new ControllerContext();

            List<Claim> claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name, "108"),
                new Claim(ClaimTypes.NameIdentifier, "108")
            };

            ClaimsIdentity identity = new ClaimsIdentity(claims, "108");
            ClaimsPrincipal claimsPrincipal = new ClaimsPrincipal(identity);

            alignmentController.ControllerContext.HttpContext = new DefaultHttpContext()
            {
                User = claimsPrincipal
            };
            string sampleAuthToken = Guid.NewGuid().ToString();
        }

        #endregion
    }
}