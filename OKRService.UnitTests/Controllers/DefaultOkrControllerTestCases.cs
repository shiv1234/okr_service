using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using OKRService.Common;
using OKRService.EF;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using OKRService.WebCore.Controllers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace OKRService.WebCoreTest.Controllers
{
    public class DefaultOkrControllerTestCases
    {
        private readonly Mock<IDefaultOkrService> defaultOkrService;
        private readonly Mock<ICommonService> commonService;
        private readonly DefaultOkrController defaultOkrController;

        private readonly Mock<ILoggerFactory> mockLoggerFactory;
        public DefaultOkrControllerTestCases()
        {
            defaultOkrService = new Mock<IDefaultOkrService>();
            commonService = new Mock<ICommonService>();

            mockLoggerFactory = new Mock<ILoggerFactory>();
            Mock<ILogger<DefaultOkrController>> mockLogger = new Mock<ILogger<DefaultOkrController>>();
            mockLogger.Setup(
                m => m.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.IsAny<object>(),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<object, Exception, string>>()));
            mockLoggerFactory.Setup(x => x.CreateLogger(It.IsAny<string>())).Returns(() => mockLogger.Object);

            defaultOkrController = new DefaultOkrController(mockLoggerFactory.Object,
                commonService.Object,
                defaultOkrService.Object);
            SetUserClaimsAndRequest();
        }

        #region GetDefaultOkrList_TestCases
        [Fact]
        public async Task GetDefaultOkrList_ValidRequest_ReturnsOkResult()
        {
            // Arrange
            DefaultOkrListRequest validRequest = new DefaultOkrListRequest()
            {
                CycleId = 1,
                DesignationAssignId = new List<int> { 1, 2, 3 },

            };
            PayloadCustom<DefaultOkrListResponse> response = new PayloadCustom<DefaultOkrListResponse>()
            { IsSuccess = true, Status = (int)HttpStatusCode.OK };

            UserIdentity userIdentity = new UserIdentity() { EmployeeId = 108 };
            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            // Act
            defaultOkrService.Setup(e => e.GetDefaultOkrList(It.IsAny<DefaultOkrListRequest>()
               , It.IsAny<UserIdentity>())).ReturnsAsync(response);
            Mock<HttpResponse> responseMock = new Mock<HttpResponse>();


            IActionResult result = await defaultOkrController.GetDefaultOkrList(validRequest);

            // Assert
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
            PayloadCustom<DefaultOkrListResponse> payload = Assert.IsType<PayloadCustom<DefaultOkrListResponse>>(okResult.Value);
            Assert.True(payload.IsSuccess);
            Assert.Equal((int)HttpStatusCode.OK, okResult.StatusCode);
        }

        [Fact]
        public async Task GetDefaultOkrList_InvalidToken()
        {
            // Arrange
            DefaultOkrListRequest validRequest = new DefaultOkrListRequest()
            {
                CycleId = 1,
                DesignationAssignId = new List<int> { 1, 2, 3 },

            };

            commonService.Setup(e => e.GetUserIdentity(It.IsAny<string>()));

            StatusCodeResult result = await defaultOkrController.GetDefaultOkrList(validRequest) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }
        #endregion

        #region GetDefaultOkrDetails_TestCases
        [Fact]
        public async Task GetDefaultOkrDetails_InvalidToken()
        {
            // Arrange
            long defaultGoalObjectiveId = 1;

            commonService.Setup(e => e.GetUserIdentity(It.IsAny<string>()));

            StatusCodeResult result = await defaultOkrController.GetDefaultOkrDetails(defaultGoalObjectiveId)
                as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }
        [Fact]
        public async Task GetDefaultOkrDetails_ValidRequest_ReturnsOkResult()
        {
            // Arrange
            int defaultGoalObjectiveId = 123; // Replace with a valid ID
            UserIdentity loginUser = new UserIdentity(); // Replace with a valid user identity
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync(loginUser);

            PayloadCustom<GetDefaultOkrDetailsResponse> expectedResponse = new PayloadCustom<GetDefaultOkrDetailsResponse>(); // Replace with an expected response
            defaultOkrService.Setup(ds => ds.GetDefaultOkrDetails(defaultGoalObjectiveId, loginUser))
                .ReturnsAsync(expectedResponse);

            // Act
            IActionResult result = await defaultOkrController.GetDefaultOkrDetails(defaultGoalObjectiveId);

            // Assert
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
            PayloadCustom<GetDefaultOkrDetailsResponse> payload = Assert.IsType<PayloadCustom<GetDefaultOkrDetailsResponse>>(okResult.Value);
            Assert.True(payload.IsSuccess);
            Assert.Equal((int)HttpStatusCode.OK, okResult.StatusCode);
        }
        #endregion

        #region DeleteDefaultOkr_TestCase
        [Fact]
        public async Task DeleteDefaultOkr_Unauthorized_ReturnsUnauthorized()
        {
            // Arrange
            int id = 123; // Replace with a valid ID
            bool isGoalObjective = true; // Replace with a valid value
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync((UserIdentity)null);

            // Act
            IActionResult result = await defaultOkrController.DeleteDefaultOkr(id, isGoalObjective);

            // Assert
            Assert.Equal((int)HttpStatusCode.Unauthorized, (result as StatusCodeResult)?.StatusCode);
        }
        [Fact]
        public async Task DeleteDefaultOkr_ValidRequest_ReturnsOkResult()
        {
            // Arrange
            int id = 1; // Replace with a valid ID
            bool isGoalObjective = true; // Replace with a valid value
            UserIdentity userIdentity = new UserIdentity() { EmployeeId = 1 };

            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync(userIdentity);

            PayloadCustom<long> expectedResponse = new PayloadCustom<long>(); // Replace with an expected response
            defaultOkrService.Setup(ds => ds.DeleteDefaultOkr(id, isGoalObjective, userIdentity, It.IsAny<string>()))
                .ReturnsAsync(expectedResponse);

            // Act
            IActionResult result = await defaultOkrController.DeleteDefaultOkr(id, isGoalObjective);

            // Assert
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
            PayloadCustom<long> payload = Assert.IsType<PayloadCustom<long>>(okResult.Value);
            // Add assertions for the expected payload values here
            Assert.Equal((int)HttpStatusCode.OK, okResult.StatusCode);
        }
        #endregion

        #region CreateDefaultOkr_Testcases
        [Fact]
        public async Task CreateDefaultOkr_Unauthorized_ReturnsUnauthorized()
        {
            // Arrange
            CreateDefaultOkrRequest request = new CreateDefaultOkrRequest();
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync((UserIdentity)null);

            // Act
            IActionResult result = await defaultOkrController.CreateDefaultOkr(request);

            // Assert
            Assert.Equal((int)HttpStatusCode.Unauthorized, (result as StatusCodeResult)?.StatusCode);
        }
        [Fact]
        public async Task CreateDefaultOkr_InvalidModelState_ReturnsBadRequest()
        {
            // Arrange
            CreateDefaultOkrRequest request = new CreateDefaultOkrRequest(/* initialize with invalid data */);
            UserIdentity loginUser = new UserIdentity() { EmployeeId = 1 }; // Replace with a valid user identity

            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync(loginUser);

            // Simulate an invalid model state by adding errors to ModelState
            defaultOkrController.ModelState.AddModelError("PropertyName", "ErrorMessage");

            // Act
            OkObjectResult result = await defaultOkrController.CreateDefaultOkr(request) as OkObjectResult;
            PayloadCustom<CreateDefaultOkrRequest> payload = (result.Value) as PayloadCustom<CreateDefaultOkrRequest>;
            // Assert
            Assert.IsType<PayloadCustom<CreateDefaultOkrRequest>>(result.Value);
            Assert.Equal((int)HttpStatusCode.BadRequest, payload.Status);

            Assert.NotNull(result);
            Assert.NotNull(((OkObjectResult)result).Value);


        }


        [Fact]
        public async Task CreateDefaultOkr_Draft_ValidRequest_ReturnsOkResult()
        {
            // Arrange
            CreateDefaultOkrRequest request = new CreateDefaultOkrRequest()
            {
                Status = 1,
                DefaultGoalObjectiveId = 0,
                TeamCycleDetailId = 1,
                Name = "test",
                NatureTypeId = 2,

            };
            UserIdentity loginUser = new UserIdentity(); // Replace with a valid user identity
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync(loginUser);

            PayloadCustom<CreateDefaultOkrRequest> expectedResponse = new PayloadCustom<CreateDefaultOkrRequest>(); // Replace with an expected response
            defaultOkrService.Setup(ds => ds.CreateDefaultOkr(request, loginUser))
                .ReturnsAsync(expectedResponse);

            // Act
            IActionResult result = await defaultOkrController.CreateDefaultOkr(request);

            // Assert
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
            PayloadCustom<CreateDefaultOkrRequest> payload = Assert.IsType<PayloadCustom<CreateDefaultOkrRequest>>(okResult.Value);
            // Add assertions for the expected payload values here
            Assert.True(payload.IsSuccess);
            Assert.Equal((int)HttpStatusCode.OK, okResult.StatusCode);
        }

        [Fact]
        public async Task CreateDefaultOkr_Published_ValidRequest_ReturnsOkResult()
        {
            // Arrange
            CreateDefaultOkrRequest request = new CreateDefaultOkrRequest()
            {
                Status = 2,
                DefaultGoalObjectiveId = 0,
                AssignType = 1,
                TeamCycleDetailId = 1,
                Name = "test",
                NatureTypeId = 2,
                AssignIds = new List<DefaultGoalObjectiveAssignMappingRequest> {
                 new DefaultGoalObjectiveAssignMappingRequest() { DefaultGoalObjectiveId=0, AssignId=1
                 }

                },
                DefaultGoalKeys = new List<DefaultGoalKeyRequest>
                {

                     new DefaultGoalKeyRequest{ CurrencyId=1, Name="test", MetricType=1, Status=2 }

                }
            };
            UserIdentity loginUser = new UserIdentity(); // Replace with a valid user identity
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync(loginUser);

            PayloadCustom<CreateDefaultOkrRequest> expectedResponse = new PayloadCustom<CreateDefaultOkrRequest>(); // Replace with an expected response
            defaultOkrService.Setup(ds => ds.CreateDefaultOkr(request, loginUser))
                .ReturnsAsync(expectedResponse);

            // Act
            IActionResult result = await defaultOkrController.CreateDefaultOkr(request);

            // Assert
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
            PayloadCustom<CreateDefaultOkrRequest> payload = Assert.IsType<PayloadCustom<CreateDefaultOkrRequest>>(okResult.Value);
            // Add assertions for the expected payload values here
            Assert.True(payload.IsSuccess);
            Assert.Equal((int)HttpStatusCode.OK, okResult.StatusCode);
        }

        #endregion

        #region EditDefaultOkr_Testcases
        [Fact]
        public async Task EditDefaultOkr_Unauthorized_ReturnsUnauthorized()
        {
            // Arrange
            CreateDefaultOkrRequest request = new CreateDefaultOkrRequest();
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync((UserIdentity)null);

            // Act
            IActionResult result = await defaultOkrController.EditDefaultOkr(request);

            // Assert
            Assert.Equal((int)HttpStatusCode.Unauthorized, (result as StatusCodeResult)?.StatusCode);
        }

        [Fact]
        public async Task EditDefaultOkr_InvalidModelState_ReturnsBadRequest()
        {
            // Arrange
            CreateDefaultOkrRequest request = new CreateDefaultOkrRequest() { DefaultGoalObjectiveId = 1 };
            UserIdentity loginUser = new UserIdentity() { EmployeeId = 1 }; // Replace with a valid user identity

            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync(loginUser);

            // Act
            OkObjectResult result = await defaultOkrController.EditDefaultOkr(request) as OkObjectResult;
            PayloadCustom<CreateDefaultOkrRequest> payload = (result.Value) as PayloadCustom<CreateDefaultOkrRequest>;
            // Assert
            Assert.IsType<PayloadCustom<CreateDefaultOkrRequest>>(result.Value);
            Assert.Equal((int)HttpStatusCode.BadRequest, payload.Status);

            Assert.NotNull(result);
            Assert.NotNull(((OkObjectResult)result).Value);


        }

        [Fact]
        public async Task EditDefaultOkr_Draft_ValidRequest_ReturnsOkResult()
        {
            // Arrange
            CreateDefaultOkrRequest request = new CreateDefaultOkrRequest()
            {
                Status = 1,
                DefaultGoalObjectiveId = 1,
                TeamCycleDetailId = 1,
                Name = "test",
                NatureTypeId = 2,

            };
            UserIdentity loginUser = new UserIdentity(); // Replace with a valid user identity
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync(loginUser);

            PayloadCustom<CreateDefaultOkrRequest> expectedResponse = new PayloadCustom<CreateDefaultOkrRequest>(); // Replace with an expected response
            defaultOkrService.Setup(ds => ds.EditDefaultOkr(request, loginUser))
                .ReturnsAsync(expectedResponse);

            // Act
            IActionResult result = await defaultOkrController.EditDefaultOkr(request);

            // Assert
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
            PayloadCustom<CreateDefaultOkrRequest> payload = Assert.IsType<PayloadCustom<CreateDefaultOkrRequest>>(okResult.Value);
            // Add assertions for the expected payload values here
            Assert.True(payload.IsSuccess);
            Assert.Equal((int)HttpStatusCode.OK, okResult.StatusCode);
        }

        [Fact]
        public async Task EditDefaultOkr_Published_ValidRequest_ReturnsOkResult()
        {
            // Arrange
            CreateDefaultOkrRequest request = new CreateDefaultOkrRequest()
            {
                Status = 2,
                DefaultGoalObjectiveId = 1,
                AssignType = 1,
                TeamCycleDetailId = 1,
                Name = "test",
                NatureTypeId = 2,
                AssignIds = new List<DefaultGoalObjectiveAssignMappingRequest> {
                 new DefaultGoalObjectiveAssignMappingRequest() { DefaultGoalObjectiveId=0, AssignId=1
                 }

                },
                DefaultGoalKeys = new List<DefaultGoalKeyRequest>
                {

                     new DefaultGoalKeyRequest{ CurrencyId=1, Name="test", MetricType=1, Status=2 }

                }
            };
            UserIdentity loginUser = new UserIdentity(); // Replace with a valid user identity
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync(loginUser);

            PayloadCustom<CreateDefaultOkrRequest> expectedResponse = new PayloadCustom<CreateDefaultOkrRequest>(); // Replace with an expected response
            defaultOkrService.Setup(ds => ds.EditDefaultOkr(request, loginUser))
                .ReturnsAsync(expectedResponse);

            // Act
            IActionResult result = await defaultOkrController.EditDefaultOkr(request);

            // Assert
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
            PayloadCustom<CreateDefaultOkrRequest> payload = Assert.IsType<PayloadCustom<CreateDefaultOkrRequest>>(okResult.Value);
            // Add assertions for the expected payload values here
            Assert.True(payload.IsSuccess);
            Assert.Equal((int)HttpStatusCode.OK, okResult.StatusCode);
        }


        #endregion

        #region CloneOkr_Testcases
        [Fact]
        public async Task CloneDefaultOkr_ValidRequest_ReturnsOkResultWithSuccessMessage()
        {
            // Arrange
            CloneDefaultOkrRequest request = new CloneDefaultOkrRequest { DefaultGoalObjectiveId = 1 };
            UserIdentity loginUser = new UserIdentity(); // Replace with a valid user identity
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync(loginUser);

            PayloadCustom<bool> expectedResponse = new PayloadCustom<bool> { Entity = true }; // Replace with an expected response
            defaultOkrService.Setup(ds => ds.CloneDefaultOkr(request, loginUser))
                .ReturnsAsync(expectedResponse);

            // Act
            IActionResult result = await defaultOkrController.CloneDefaultOkr(request);

            // Assert
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
            PayloadCustom<bool> payload = Assert.IsType<PayloadCustom<bool>>(okResult.Value);
            // Add assertions for the expected payload values here
            Assert.True(payload.IsSuccess);
            Assert.Equal((int)HttpStatusCode.OK, okResult.StatusCode);
            Assert.Contains(Constants.Result, payload.MessageList.Keys);
            Assert.Equal(Constants.CloneOKRCreated, payload.MessageList[Constants.Result]);
        }

        [Fact]
        public async Task CloneDefaultOkr_Unauthorized_ReturnsUnauthorized()
        {
            // Arrange
            CloneDefaultOkrRequest request = new CloneDefaultOkrRequest(/* initialize with valid data */);
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync((UserIdentity)null);

            // Act
            IActionResult result = await defaultOkrController.CloneDefaultOkr(request);

            // Assert
            Assert.Equal((int)HttpStatusCode.Unauthorized, (result as StatusCodeResult)?.StatusCode);

        }
        [Fact]
        public async Task CloneDefaultOkr_InvalidModelState_ReturnsBadRequest()
        {
            // Arrange
            CloneDefaultOkrRequest request = new CloneDefaultOkrRequest(/* initialize with invalid data */);
            UserIdentity loginUser = new UserIdentity(); // Replace with a valid user identity
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync(loginUser);

            // Simulate an invalid model state by adding errors to ModelState
            defaultOkrController.ModelState.AddModelError("PropertyName", "ErrorMessage");

            // Act
            IActionResult result = await defaultOkrController.CloneDefaultOkr(request);
            // Assert
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
            PayloadCustom<bool> payload = Assert.IsType<PayloadCustom<bool>>(okResult.Value);
        }

        [Fact]
        public async Task CloneDefaultOkr_ResponseEntityIsFalse_ReturnsOkResultWithErrorMessage()
        {
            // Arrange
            CloneDefaultOkrRequest request = new CloneDefaultOkrRequest(/* initialize with valid data */);
            UserIdentity loginUser = new UserIdentity(); // Replace with a valid user identity
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync(loginUser);

            PayloadCustom<bool> expectedResponse = new PayloadCustom<bool> { Entity = false }; // Simulate a response with Entity = false
            defaultOkrService.Setup(ds => ds.CloneDefaultOkr(request, loginUser))
                .ReturnsAsync(expectedResponse);

            // Act
            IActionResult result = await defaultOkrController.CloneDefaultOkr(request);

            // Assert
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
            PayloadCustom<bool> payload = Assert.IsType<PayloadCustom<bool>>(okResult.Value);
            // Add assertions for the expected payload values here
            Assert.False(payload.IsSuccess);
            Assert.Equal((int)HttpStatusCode.OK, okResult.StatusCode);
            Assert.Contains("DefaultGoalObjectiveId", payload.MessageList.Keys);
            Assert.Equal(Constants.DefaultGoalObjectiveIdMsg, payload.MessageList["DefaultGoalObjectiveId"]);
        }
        #endregion

        #region BulkValidate_TestCases

        [Fact]
        public async Task UploadBulkValidateUser_PassValidationTrue_Expected_Success()
        {
            // Arrange
            UserIdentity loginUser = new UserIdentity(); // Replace with a valid user identity
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync(loginUser);
            // Create a byte array with your desired content (e.g., file content)
            byte[] fileContent = System.Text.Encoding.UTF8.GetBytes("Your file content goes here.");

            // Create a MemoryStream from the content
            MemoryStream fileStream = new MemoryStream(fileContent);

            // Create a Mock<IFormFile> and set up its properties
            Mock<IFormFile> mockIFormFile = new Mock<IFormFile>();
            mockIFormFile.Setup(f => f.FileName).Returns("example.xls"); // Set the desired file name
            mockIFormFile.Setup(f => f.Length).Returns(fileContent.Length); // Set the file length
            mockIFormFile.Setup(f => f.OpenReadStream()).Returns(fileStream); // Set the stream
            ;
            PayloadCustom<BulkDefultOkrUploadValidateResponse> mockPayload = new PayloadCustom<BulkDefultOkrUploadValidateResponse>();
            BulkDefultOkrUploadValidateRequest request = new BulkDefultOkrUploadValidateRequest
            {
                UserIdentity = loginUser,
                FormFile = mockIFormFile.Object
            };

            defaultOkrService.Setup(x => x.UploadBulkValidate(request)).ReturnsAsync(
                new PayloadCustom<BulkDefultOkrUploadValidateResponse>
                {
                    EntityList = new List<BulkDefultOkrUploadValidateResponse>()
                });

            // Act
            IActionResult result = await defaultOkrController.UploadBulkValidate(mockIFormFile.Object);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<OkObjectResult>(result);

            OkObjectResult okResult = result as OkObjectResult;
            Assert.Equal(200, okResult.StatusCode);


        }

        [Fact]
        public async Task UploadBulkValidate_Unauthorized_ReturnsUnauthorized()
        {
            // Arrange
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync((UserIdentity)null);
            Mock<IFormFile> formFileMock = new Mock<IFormFile>();

            // Act
            IActionResult result = await defaultOkrController.UploadBulkValidate(formFileMock.Object);

            // Assert
            Assert.Equal((int)HttpStatusCode.Unauthorized, (result as StatusCodeResult)?.StatusCode);
        }


        #endregion

        #region Bulk_TestCases

        [Fact]
        public async Task UploadValidateUser_PassValidationTrue_Expected_Success()
        {
            // Arrange
            UserIdentity loginUser = new UserIdentity(); // Replace with a valid user identity
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync(loginUser);
            // Create a byte array with your desired content (e.g., file content)
            byte[] fileContent = System.Text.Encoding.UTF8.GetBytes("Your file content goes here.");

            // Create a MemoryStream from the content
            MemoryStream fileStream = new MemoryStream(fileContent);

            // Create a Mock<IFormFile> and set up its properties
            Mock<IFormFile> mockIFormFile = new Mock<IFormFile>();
            mockIFormFile.Setup(f => f.FileName).Returns("example.xls"); // Set the desired file name
            mockIFormFile.Setup(f => f.Length).Returns(fileContent.Length); // Set the file length
            mockIFormFile.Setup(f => f.OpenReadStream()).Returns(fileStream); // Set the stream
            ;
            PayloadCustom<BulkDefultOkrUploadValidateResponse> mockPayload = new PayloadCustom<BulkDefultOkrUploadValidateResponse>();
            BulkDefultOkrUploadValidateRequest request = new BulkDefultOkrUploadValidateRequest
            {
                UserIdentity = loginUser,
                FormFile = mockIFormFile.Object
            };

            defaultOkrService.Setup(x => x.UploadBulk(request)).ReturnsAsync(
                new PayloadCustom<bool>
                {
                    EntityList = new List<bool>()
                });

            // Act
            IActionResult result = await defaultOkrController.UploadBulk(mockIFormFile.Object);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<OkObjectResult>(result);

            OkObjectResult okResult = result as OkObjectResult;
            Assert.Equal(200, okResult.StatusCode);


        }

        [Fact]
        public async Task UploadBulk_Unauthorized_ReturnsUnauthorized()
        {
            // Arrange
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync((UserIdentity)null);
            Mock<IFormFile> formFileMock = new Mock<IFormFile>();

            // Act
            IActionResult result = await defaultOkrController.UploadBulk(formFileMock.Object);

            // Assert
            Assert.Equal((int)HttpStatusCode.Unauthorized, (result as StatusCodeResult)?.StatusCode);
        }


        #endregion

        #region PublishOkr_TestCases
        [Fact]
        public async Task PublishOkr_Unauthorized_ReturnsUnauthorized()
        {
            // Arrange
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync((UserIdentity)null);
            PublishOkrRequest request = new PublishOkrRequest(/* initialize with valid data */);

            // Act
            IActionResult result = await defaultOkrController.PublishOkr(request);

            // Assert
            Assert.Equal((int)HttpStatusCode.Unauthorized, (result as StatusCodeResult)?.StatusCode);
        }
        [Fact]
        public async Task PublishOkr_ValidRequest_ReturnsOkResultWithSuccessMessage()
        {
            // Arrange
            UserIdentity loginUser = new UserIdentity() { EmployeeId = 1 }; // Replace with a valid user identity
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync(loginUser);

            PublishOkrRequest request = new PublishOkrRequest() { LoginUserId = 1, ObjectiveId = 1, TeamCycleDetailId = 1 };

            PayloadCustom<bool> expectedResponse = new PayloadCustom<bool> { Entity = true }; // Replace with an expected response
            defaultOkrService.Setup(ds => ds.PublishDefaultOkrs(request, loginUser))
                .ReturnsAsync(expectedResponse);

            // Act
            IActionResult result = await defaultOkrController.PublishOkr(request);

            // Assert
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
            PayloadCustom<bool> payload = Assert.IsType<PayloadCustom<bool>>(okResult.Value);
            // Add assertions for the expected payload values here
            Assert.True(payload.IsSuccess);
            Assert.Equal((int)HttpStatusCode.OK, okResult.StatusCode);
            Assert.Contains(Constants.Result, payload.MessageList.Keys);
            Assert.Equal(Constants.CloneOKRCreated, payload.MessageList[Constants.Result]);
        }

        [Fact]
        public async Task PublishOkr_ValidRequestEntityFalse_ReturnsOkResultWithErrorMessage()
        {
            // Arrange
            UserIdentity loginUser = new UserIdentity() { EmployeeId = 1 }; // Replace with a valid user identity
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync(loginUser);

            PublishOkrRequest request = new PublishOkrRequest() { TeamCycleDetailId = 1, ObjectiveId = 1, LoginUserId = 1 };

            PayloadCustom<bool> expectedResponse = new PayloadCustom<bool> { Entity = false }; // Simulate a response with Entity = false
            defaultOkrService.Setup(ds => ds.PublishDefaultOkrs(request, loginUser))
                .ReturnsAsync(expectedResponse);

            // Act
            IActionResult result = await defaultOkrController.PublishOkr(request);

            // Assert
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
            PayloadCustom<bool> payload = Assert.IsType<PayloadCustom<bool>>(okResult.Value);
            // Add assertions for the expected payload values here
            Assert.False(payload.IsSuccess);
            Assert.Equal((int)HttpStatusCode.OK, okResult.StatusCode);

        }

        #endregion

        #region CopyDefaultOkr_TestCases
        [Fact]
        public async Task GetCopyDefaultOkr_Unauthorized_ReturnsUnauthorized()
        {
            // Arrange
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync((UserIdentity)null);
            DefaultCopyOkrRequest request = new DefaultCopyOkrRequest(/* initialize with valid data */);

            // Act
            IActionResult result = await defaultOkrController.GetCopyDefaultOkr(request);

            // Assert
            Assert.Equal((int)HttpStatusCode.Unauthorized, (result as StatusCodeResult)?.StatusCode);
        }

        [Fact]
        public async Task GetCopyDefaultOkr_ValidRequest_ReturnsOkResultWithSuccessPayload()
        {
            // Arrange
            UserIdentity loginUser = new UserIdentity();
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync(loginUser);

            DefaultCopyOkrRequest request = new DefaultCopyOkrRequest();
            PageResults<DefaultCopyResponse> expectedEntity = new PageResults<DefaultCopyResponse>(); // Replace with expected entity data

            defaultOkrService.Setup(ds => ds.GetDefaultCopyOkr(request))
                .ReturnsAsync(expectedEntity);

            // Act
            IActionResult result = await defaultOkrController.GetCopyDefaultOkr(request);

            // Assert
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
            PayloadCustom<PageResults<DefaultCopyResponse>> payload = Assert.IsType<PayloadCustom<PageResults<DefaultCopyResponse>>>(okResult.Value);

            Assert.True(payload.IsSuccess);
            Assert.Equal((int)HttpStatusCode.OK, okResult.StatusCode);
            Assert.Equal(expectedEntity, payload.Entity);
            Assert.Contains(Constants.Result, payload.MessageList.Keys);
            Assert.Equal(Constants.CloneOKRCreated, payload.MessageList[Constants.Result]);
        }

        [Fact]
        public async Task GetCopyDefaultOkr_ValidRequestEntityNull_ReturnsOkResultWithErrorMessage()
        {
            // Arrange
            UserIdentity loginUser = new UserIdentity(); // Replace with a valid user identity
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync(loginUser);

            DefaultCopyOkrRequest request = new DefaultCopyOkrRequest(/* initialize with valid data */);

            // Simulate a response with a null entity
            defaultOkrService.Setup(ds => ds.GetDefaultCopyOkr(request))
                .ReturnsAsync((PageResults<DefaultCopyResponse>)null);

            // Act
            IActionResult result = await defaultOkrController.GetCopyDefaultOkr(request);

            // Assert
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
            PayloadCustom<PageResults<DefaultCopyResponse>> payload = Assert.IsType<PayloadCustom<PageResults<DefaultCopyResponse>>>(okResult.Value);

            Assert.False(payload.IsSuccess);
            Assert.Equal((int)HttpStatusCode.OK, okResult.StatusCode);
            Assert.Null(payload.Entity);
            Assert.Contains(Constants.Result, payload.MessageList.Keys);
            Assert.Equal(Constants.CloneOKRCreatedError, payload.MessageList[Constants.Result]);
        }

        [Fact]
        public async Task GetCopyDefaultOkr_InvalidModelState_ReturnsBadRequest()
        {
            // Arrange
            UserIdentity loginUser = new UserIdentity();
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync(loginUser);

            DefaultCopyOkrRequest request = new DefaultCopyOkrRequest();
            defaultOkrController.ModelState.AddModelError("PropertyName", "ErrorMessage"); // Simulate an invalid model state

            // Act
            IActionResult result = await defaultOkrController.GetCopyDefaultOkr(request);

            // Assert
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
            PayloadCustom<PageResults<DefaultCopyResponse>> payload = Assert.IsType<PayloadCustom<PageResults<DefaultCopyResponse>>>(okResult.Value);

            Assert.False(payload.IsSuccess);
            Assert.Equal((int)HttpStatusCode.BadRequest, payload.Status);

        }

        #endregion

        #region CreateCopyOKR_TestCases

        [Fact]
        public async Task CreateCopyDefaultOkr_Unauthorized_ReturnsUnauthorized()
        {
            // Arrange
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync((UserIdentity)null);
            List<DefaultCopyObjectiveRequest> request = new List<DefaultCopyObjectiveRequest>();

            // Act
            IActionResult result = await defaultOkrController.CreateCopyDefaultOkr(request);

            // Assert
            Assert.Equal((int)HttpStatusCode.Unauthorized, (result as StatusCodeResult)?.StatusCode);
        }

        [Fact]
        public async Task CreateCopyDefaultOkr_ValidRequest_ReturnsOkResultWithSuccessPayload()
        {
            // Arrange
            UserIdentity loginUser = new UserIdentity();
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync(loginUser);

            List<DefaultCopyObjectiveRequest> request = new List<DefaultCopyObjectiveRequest>();
            List<DefaultCopyObjectiveRequest> expectedEntityList = new List<DefaultCopyObjectiveRequest>() {
                new DefaultCopyObjectiveRequest { } };

            defaultOkrService.Setup(ds => ds.CreateCopyDefaultOkr(request, loginUser))
                 .ReturnsAsync(expectedEntityList);

            // Act
            IActionResult result = await defaultOkrController.CreateCopyDefaultOkr(request);

            // Assert
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);

            PayloadCustom<DefaultCopyObjectiveRequest> payload = Assert.IsType<PayloadCustom<DefaultCopyObjectiveRequest>>(okResult.Value);

            Assert.True(payload.IsSuccess);
            Assert.Equal((int)HttpStatusCode.OK, okResult.StatusCode);
            Assert.Equal(expectedEntityList, payload.EntityList);
            Assert.Contains(Constants.Result, payload.MessageList.Keys);
            Assert.Equal(Constants.CloneOKRCreated, payload.MessageList[Constants.Result]);
        }

        [Fact]
        public async Task CreateCopyDefaultOkr_ValidRequestEmptyEntityList_ReturnsOkResultWithEmptyList()
        {
            // Arrange
            UserIdentity loginUser = new UserIdentity();
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync(loginUser);

            List<DefaultCopyObjectiveRequest> request = new List<DefaultCopyObjectiveRequest>();

            // Simulate an empty response entity list
            defaultOkrService.Setup(ds => ds.CreateCopyDefaultOkr(request, loginUser))
                .ReturnsAsync(new List<DefaultCopyObjectiveRequest>());

            // Act
            IActionResult result = await defaultOkrController.CreateCopyDefaultOkr(request);

            // Assert
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
            PayloadCustom<DefaultCopyObjectiveRequest> payload = Assert.IsType<PayloadCustom<DefaultCopyObjectiveRequest>>(okResult.Value);

            Assert.False(payload.IsSuccess);
            Assert.Equal((int)HttpStatusCode.OK, okResult.StatusCode);
            Assert.Empty(payload.EntityList);
            Assert.Contains(Constants.Result, payload.MessageList.Keys);
            Assert.Equal(Constants.CloneOKRCreatedError, payload.MessageList[Constants.Result]);
        }

        [Fact]
        public async Task CreateCopyDefaultOkr_InvalidModelState_ReturnsBadRequest()
        {
            // Arrange
            UserIdentity loginUser = new UserIdentity(); // Replace with a valid user identity
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync(loginUser);

            List<DefaultCopyObjectiveRequest> request = new List<DefaultCopyObjectiveRequest>();
            List<DefaultCopyObjectiveRequest> expectedEntityList = new List<DefaultCopyObjectiveRequest>()
            {
            };

            defaultOkrService.Setup(ds => ds.CreateCopyDefaultOkr(request, loginUser))
                 .ReturnsAsync(expectedEntityList);

            // Act
            IActionResult result = await defaultOkrController.CreateCopyDefaultOkr(request);
            // Assert
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);

            PayloadCustom<DefaultCopyObjectiveRequest> payload = Assert.IsType<PayloadCustom<DefaultCopyObjectiveRequest>>(okResult.Value);

            Assert.False(payload.IsSuccess);
            Assert.Equal((int)HttpStatusCode.BadRequest, payload.Status);
            Assert.Equal(expectedEntityList, payload.EntityList);
            Assert.Contains(Constants.Result, payload.MessageList.Keys);
            Assert.Equal(Constants.CloneOKRCreatedError, payload.MessageList[Constants.Result]);
        }

        #endregion

        #region RePublishOkr_TestCases
        [Fact]
        public async Task RePublishOkr_Unauthorized_ReturnsUnauthorized()
        {
            // Arrange
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync((UserIdentity)null);
            RepublishRequest republishRequest = new RepublishRequest(/* initialize with valid data */);

            // Act
            IActionResult result = await defaultOkrController.RePublishOkr(republishRequest);

            // Assert
            Assert.Equal((int)HttpStatusCode.Unauthorized, (result as StatusCodeResult)?.StatusCode);
        }

        [Fact]
        public async Task RePublishOkr_ValidRequest_ReturnsOkResultWithSuccessPayload()
        {
            // Arrange
            UserIdentity loginUser = new UserIdentity();
            commonService.Setup(cs => cs.GetUserIdentity()).ReturnsAsync(loginUser);

            RepublishRequest republishRequest = new RepublishRequest();
            PayloadCustom<bool> expectedPayload = new PayloadCustom<bool> { Entity = true };

            defaultOkrService.Setup(ds => ds.RePublishDefaultOkrs(republishRequest, loginUser))
                .ReturnsAsync(expectedPayload);

            // Act
            IActionResult result = await defaultOkrController.RePublishOkr(republishRequest);

            // Assert
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
            PayloadCustom<bool> payload = Assert.IsType<PayloadCustom<bool>>(okResult.Value);

            Assert.True(payload.IsSuccess);
            Assert.Equal((int)HttpStatusCode.OK, okResult.StatusCode);
            Assert.True(payload.Entity);
            Assert.Contains(Constants.Result, payload.MessageList.Keys);
            Assert.Equal(Constants.CloneOKRCreated, payload.MessageList[Constants.Result]);
        }

        #endregion
        #region Private Methods

        private void SetUserClaimsAndRequest()
        {

        }

        #endregion
    }
}
