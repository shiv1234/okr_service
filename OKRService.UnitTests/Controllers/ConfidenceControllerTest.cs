using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using OKRService.EF;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using OKRService.WebCore.Controllers;
using System;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace OKRService.UnitTests.Controllers
{
    public class ConfidenceControllerTest
    {
        private readonly Mock<IConfidenceService> confidenceService;
        private readonly Mock<ICommonService> commonService;
        private readonly ConfidenceController confidenceController;
        private readonly Mock<ILoggerFactory> mockLoggerFactory;
        public ConfidenceControllerTest()
        {
            confidenceService = new Mock<IConfidenceService>();
            commonService = new Mock<ICommonService>();
            mockLoggerFactory = new Mock<ILoggerFactory>();

            Mock<ILogger<ConfidenceController>> mockLogger = new Mock<ILogger<ConfidenceController>>();
            mockLogger.Setup(
                m => m.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.IsAny<object>(),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<object, Exception, string>>()));
            mockLoggerFactory.Setup(x => x.CreateLogger(It.IsAny<string>())).Returns(() => mockLogger.Object);

            confidenceController = new ConfidenceController(mockLoggerFactory.Object, confidenceService.Object, commonService.Object);
        }
        #region UpdateConfidence
        [Fact]
        public async Task UpdateConfidence_Unauthorized()
        {
            ConfidenceRequest confidenceRequest = new ConfidenceRequest() { };

            commonService.Setup(e => e.GetUserIdentity());

            StatusCodeResult result = await confidenceController.UpdateConfidence(confidenceRequest) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }
        [Fact]
        public async Task AllOkrViewResponse_ValidToken()
        {
            ConfidenceRequest confidenceRequest = new ConfidenceRequest()
            {
                ConfidenceId = 1,
                GoalKeyId = 1
            };

            UserIdentity userIdentity = new UserIdentity();


            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            confidenceService.Setup(e => e.UpdateConfidence(It.IsAny<ConfidenceRequest>(), It.IsAny<UserIdentity>()))
            .ReturnsAsync(true);

            IActionResult result = await confidenceController.UpdateConfidence(confidenceRequest);
            PayloadCustom<bool> requData = ((PayloadCustom<bool>)((ObjectResult)result).Value);
            Assert.NotNull(result);
            Assert.True(requData.IsSuccess);
        }
        #endregion

        #region GetConfidenceAlert
        [Fact]
        public async Task GetConfidenceAlert_Unauthorized()
        {
            commonService.Setup(e => e.GetUserIdentity());

            StatusCodeResult result = await confidenceController.GetConfidenceAlert(1) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }
        [Fact]
        public async Task GetConfidenceAlert_ValidToken()
        {
            ConfidenceAlertResponse confidenceAlertResponse = new ConfidenceAlertResponse()
            {
                IsConfidenceAlert = true,
                IsNewOkrAlert = true
            };

            UserIdentity userIdentity = new UserIdentity();


            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            confidenceService.Setup(e => e.GetConfidenceAlert(It.IsAny<UserIdentity>(), It.IsAny<int>()))
            .ReturnsAsync(confidenceAlertResponse);

            IActionResult result = await confidenceController.GetConfidenceAlert(1);
            PayloadCustom<ConfidenceAlertResponse> requData = ((PayloadCustom<ConfidenceAlertResponse>)((ObjectResult)result).Value);
            Assert.NotNull(result);
            Assert.True(requData.IsSuccess);
        }
        #endregion
    }
}
