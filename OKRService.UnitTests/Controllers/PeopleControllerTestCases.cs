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
    public class PeopleControllerTestCases
    {
        private readonly Mock<IPeopleService> peopleService;
        private readonly Mock<ICommonService> commonService;
        private readonly PeopleController peopleController;
        private readonly Mock<ILoggerFactory> mockLoggerFactory;

        public PeopleControllerTestCases()
        {
            peopleService = new Mock<IPeopleService>();
            commonService = new Mock<ICommonService>();
            mockLoggerFactory = new Mock<ILoggerFactory>();

            Mock<ILogger<PeopleController>> mockLogger = new Mock<ILogger<PeopleController>>();
            mockLogger.Setup(
                m => m.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.IsAny<object>(),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<object, Exception, string>>()));
            mockLoggerFactory.Setup(x => x.CreateLogger(It.IsAny<string>())).Returns(() => mockLogger.Object);

            peopleController = new PeopleController(mockLoggerFactory.Object, peopleService.Object, commonService.Object);
            SetUserClaimsAndRequest();
        }

        [Fact]
        public async Task EmployeeView_InvalidToken()
        {
            long empId = 108;
            int cycle = 1;
            int year = 2020;

            commonService.Setup(e => e.GetUserIdentity());

            StatusCodeResult result = await peopleController.EmployeeView(empId, cycle, year) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }

        [Fact]
        public async Task EmployeeView_InvalidEmployeeId()
        {
            long empId = 0;
            int cycle = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await peopleController.EmployeeView(empId, cycle, year);
            PayloadCustom<PeopleResponse> requData = ((PayloadCustom<PeopleResponse>)((ObjectResult)result).Value);
            int finalData = requData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task EmployeeView_InvalidCycle()
        {
            long empId = 108;
            int cycle = 0;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await peopleController.EmployeeView(empId, cycle, year);
            PayloadCustom<PeopleResponse> requData = ((PayloadCustom<PeopleResponse>)((ObjectResult)result).Value);
            int finalData = requData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task EmployeeView_InvalidYear()
        {
            long empId = 108;
            int cycle = 1;
            int year = 0;
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await peopleController.EmployeeView(empId, cycle, year);
            PayloadCustom<PeopleResponse> requData = ((PayloadCustom<PeopleResponse>)((ObjectResult)result).Value);
            int finalData = requData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }

        [Fact]
        public async Task EmployeeView_ValidToken()
        {
            long empId = 108;
            int cycle = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();
            PeopleResponse peopleResponse = new PeopleResponse() { OkrCount = 1 };

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            peopleService.Setup(e => e.EmployeeView(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>())).ReturnsAsync(peopleResponse);

            IActionResult result = await peopleController.EmployeeView(empId, cycle, year);
            PayloadCustom<PeopleResponse> requData = ((PayloadCustom<PeopleResponse>)((ObjectResult)result).Value);
            Assert.True(requData.IsSuccess);
        }

        [Fact]
        public async Task EmployeeView_NotSuccess()
        {
            long empId = 108;
            int cycle = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();
            PeopleResponse peopleResponse = new PeopleResponse();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            peopleService.Setup(e => e.EmployeeView(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UserIdentity>())).ReturnsAsync(peopleResponse);

            IActionResult result = await peopleController.EmployeeView(empId, cycle, year);
            PayloadCustom<PeopleResponse> requData = ((PayloadCustom<PeopleResponse>)((ObjectResult)result).Value);
            Assert.False(requData.IsSuccess);
        }

        [Fact]
        public async Task PeopleView_InvalidToken()
        {
            long empId = 108;
            int cycle = 1;
            int year = 2020;
            List<string> searTexts = new List<string>();

            commonService.Setup(e => e.GetUserIdentity());

            StatusCodeResult result = await peopleController.PeopleView(empId, cycle, year, searTexts) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }


        [Fact]
        public async Task PeopleView_InvalidEmployeeId()
        {
            long empId = 0;
            int cycle = 1;
            int year = 2020;
            UserIdentity userIdentity = new UserIdentity();
            List<string> searTexts = new List<string>();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await peopleController.PeopleView(empId, cycle, year, searTexts);
            PayloadCustom<List<PeopleViewResponse>> requData = ((PayloadCustom<List<PeopleViewResponse>>)((ObjectResult)result).Value);
            int finalData = requData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }


        [Fact]
        public async Task PeopleView_InvalidCycle()
        {
            long empId = 1;
            int cycle = 0;
            int year = 2020;
            List<string> searTexts = new List<string>();
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await peopleController.PeopleView(empId, cycle, year, searTexts);
            PayloadCustom<List<PeopleViewResponse>> requData = ((PayloadCustom<List<PeopleViewResponse>>)((ObjectResult)result).Value);
            int finalData = requData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }


        [Fact]
        public async Task PeopleView_ValidToken()
        {
            long empId = 108;
            int cycle = 1;
            int year = 2020;
            List<string> searTexts = new List<string>();
            UserIdentity userIdentity = new UserIdentity();
            userIdentity.OrganisationId = 1;

            PeopleViewRequest peopleViewRequest = new PeopleViewRequest()
            {
                EmployeeId = empId,
                IsNested = false,
                ActionLevel = 0,
                ParentObjList = new List<ParentObjectiveResponse>(),
                PeopleViewResponse = new List<PeopleViewResponse>()
            };


            List<PeopleViewResponse> people = new List<PeopleViewResponse> { new PeopleViewResponse {

                    EmployeeId = 108,
                    TeamId = 1

            } };


            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            peopleService.Setup(e => e.AllPeopleViewResponse(peopleViewRequest, new List<string>(), cycle, userIdentity.OrganisationId)).ReturnsAsync(people);

            IActionResult result = await peopleController.PeopleView(empId, cycle, year, searTexts);
            PayloadCustom<List<PeopleViewResponse>> requData = ((PayloadCustom<List<PeopleViewResponse>>)((ObjectResult)result).Value);
            Assert.False(requData.IsSuccess);
        }


        #region Private Methods

        private void SetUserClaimsAndRequest()
        {
            peopleController.ControllerContext = new ControllerContext();

            List<Claim> claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name, "108"),
                new Claim(ClaimTypes.NameIdentifier, "108")
            };

            ClaimsIdentity identity = new ClaimsIdentity(claims, "108");
            ClaimsPrincipal claimsPrincipal = new ClaimsPrincipal(identity);

            peopleController.ControllerContext.HttpContext = new DefaultHttpContext()
            {
                User = claimsPrincipal
            };
            string sampleAuthToken = Guid.NewGuid().ToString();
            //peopleController.ControllerHeader = sampleAuthToken;
        }

        #endregion
    }
}
