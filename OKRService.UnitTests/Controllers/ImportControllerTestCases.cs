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

namespace OKRService.UnitTests.Controllers
{
    public class ImportControllerTestCases
    {
        private readonly Mock<IImportService> importService;
        private readonly Mock<ICommonService> commonService;
        private readonly ImportController importController;
        private readonly Mock<ILoggerFactory> mockLoggerFactory;

        public ImportControllerTestCases()
        {
            importService = new Mock<IImportService>();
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

            importController = new ImportController(mockLoggerFactory.Object, importService.Object, commonService.Object);
            SetUserClaimsAndRequest();
        }

        [Fact]
        public async Task ImportOkr_InvalidToken()
        {
            List<ImportObjectivesRequest> import = new List<ImportObjectivesRequest>();
            import.Add(new ImportObjectivesRequest
            {
                Year = 0,
                ObjectiveName = "",
                ImportKeyResults = new List<ImportKeyResults> { new ImportKeyResults {
                KeyDescription = ""

                } }
            });

            commonService.Setup(e => e.GetUserIdentity(It.IsAny<string>()));

            StatusCodeResult result = await importController.ImportOkr(import) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }


        [Fact]
        public async Task ImportOkr_Error()
        {
            List<ImportObjectivesRequest> import = new List<ImportObjectivesRequest>();
            import.Add(new ImportObjectivesRequest
            {
                Year = 0,
                ObjectiveName = "",
                ImportKeyResults = new List<ImportKeyResults> { new ImportKeyResults {
                KeyDescription = ""

                } }
            });
            UserIdentity userIdentity = new UserIdentity();

            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);

            IActionResult result = await importController.ImportOkr(import);
            PayloadCustom<ImportObjectivesRequest> reqData = ((PayloadCustom<ImportObjectivesRequest>)((ObjectResult)result).Value);
            int finalData = reqData.Status;
            Assert.Equal((int)HttpStatusCode.BadRequest, finalData);
        }


        [Fact]
        public async Task ImportOkr_ValidToken()
        {
            List<ImportObjectivesRequest> import = new List<ImportObjectivesRequest>();
            import.Add(new ImportObjectivesRequest
            {
                Year = 12,
                ObjectiveName = "abc",
                ImportKeyResults = new List<ImportKeyResults> { new ImportKeyResults {
                KeyDescription = "abc"

                } }
            });
            UserIdentity userIdentity = new UserIdentity() { EmployeeId = 108 };


            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            importService.Setup(e => e.ImportOkr(It.IsAny<List<ImportObjectivesRequest>>(), It.IsAny<UserIdentity>())).ReturnsAsync(import);

            IActionResult result = await importController.ImportOkr(import);
            PayloadCustom<ImportObjectivesRequest> reqData = ((PayloadCustom<ImportObjectivesRequest>)((ObjectResult)result).Value);
            Assert.False(reqData.IsSuccess);
        }


        [Fact]
        public async Task ImportOkr_IsSuccess()
        {
            List<ImportObjectivesRequest> import = new List<ImportObjectivesRequest>();
            import.Add(new ImportObjectivesRequest
            {
                Year = 12,
                ObjectiveName = "abc",
                EmployeeId = 1,
                ObjectiveCycleId = 1,
                ImportKeyResults = new List<ImportKeyResults> { new ImportKeyResults {
                KeyDescription = "abc"

                } }
            });
            UserIdentity userIdentity = new UserIdentity() { EmployeeId = 108 };
            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            importService.Setup(e => e.ImportOkr(It.IsAny<List<ImportObjectivesRequest>>(), It.IsAny<UserIdentity>())).ReturnsAsync(import);
            IActionResult result = await importController.ImportOkr(import);
            PayloadCustom<ImportObjectivesRequest> reqData = ((PayloadCustom<ImportObjectivesRequest>)((ObjectResult)result).Value);
            Assert.True(reqData.IsSuccess);
        }

        [Fact]
        public async Task GetImportLibrary_InvalidToken()
        {

            commonService.Setup(e => e.GetUserIdentity(It.IsAny<string>()));
            StatusCodeResult result = await importController.GetImportLibrary() as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }



        //[Fact]
        //public async Task GetImportLibrary_ValidToken()
        //{
        //    var import = new ImportLibraryResponse
        //    {
        //        ImportLibraryCategoryResponse = new List<ImportLibraryCategoryResponse> { new ImportLibraryCategoryResponse {
        //     ImportLibraryCategoryId = 1
        //    } }
        //    };
        //    UserIdentity userIdentity = new UserIdentity() { EmployeeId = 108 };
        //    commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
        //    importService.Setup(e => e.ImportOkrLibrary()).ReturnsAsync(import);

        //    var result = await importController.GetImportLibrary();
        //    PayloadCustom<ImportLibraryResponse> reqData = ((PayloadCustom<ImportLibraryResponse>)((ObjectResult)result).Value);
        //    Assert.True(reqData.IsSuccess);
        //}

        [Fact]
        public async Task GetImportCategoryLibrary_InvalidToken()
        {

            commonService.Setup(e => e.GetUserIdentity(It.IsAny<string>()));
            StatusCodeResult result = await importController.GetImportCategoryLibrary() as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }
        [Fact]
        public async Task GetImportCategoryLibrary_ValidToken()
        {
            List<ImportCategoryResponse> import = new List<ImportCategoryResponse>
            {
               new ImportCategoryResponse {
               CategoryName = "abc"

               }
            };
            UserIdentity userIdentity = new UserIdentity() { EmployeeId = 108 };
            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            //importService.Setup(e => e.ImportLibrary(userIdentity)).ReturnsAsync(import);

            IActionResult result = await importController.GetImportCategoryLibrary();
            PayloadCustom<ImportCategoryResponse> reqData = ((PayloadCustom<ImportCategoryResponse>)((ObjectResult)result).Value);
            Assert.True(reqData.IsSuccess);
        }

        [Fact]
        public async Task GetImportOkr_InvalidToken()
        {
            ImportOkrRequest importOkr = new ImportOkrRequest
            {
                CycleId = new List<long> { 1, 1 },
                EmployeeId = 11,
                Search = "abc",
            };

            commonService.Setup(e => e.GetUserIdentity(It.IsAny<string>()));

            StatusCodeResult result = await importController.GetImportOkr(importOkr) as StatusCodeResult;
            Assert.Equal((int)HttpStatusCode.Unauthorized, result.StatusCode);
        }

        [Fact]
        public async Task GetImportOkr_ValidToken()
        {
            ImportOkrRequest importOkr = new ImportOkrRequest
            {
                CycleId = new List<long> { 1, 1 },
                EmployeeId = 11,
                Search = "abc",
            };

            PageResults<ImportResponse> import = new PageResults<ImportResponse>()
            {

                Records = new List<ImportResponse> {
                    new ImportResponse {
                        DueCycle = "abc",
                        ImportOkrResponses = new List<ImportOkrResponse> {
                         new ImportOkrResponse {

                             GoalObjectiveId = 1,
                             GoalNatureId = 1,
                             ObjectiveName = "test",
                             ImportKrResponses = new List<ImportKrResponse>{
                             new ImportKrResponse {
                              KeyDescription = "abc",
                              GoalkeyId = 12

                             }

                             }
                         }

                        }

                    }
                },

            };
            UserIdentity userIdentity = new UserIdentity() { EmployeeId = 108 };
            commonService.Setup(e => e.GetUserIdentity()).ReturnsAsync(userIdentity);
            importService.Setup(e => e.GetImportOkr(importOkr)).ReturnsAsync(import);
            IActionResult result = await importController.GetImportOkr(importOkr);
            PayloadCustom<PageResults<ImportResponse>> reqData = ((PayloadCustom<PageResults<ImportResponse>>)((ObjectResult)result).Value);
            Assert.True(reqData.IsSuccess);
        }

        private void SetUserClaimsAndRequest()
        {
            importController.ControllerContext = new ControllerContext();

            List<Claim> claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name, "108"),
                new Claim(ClaimTypes.NameIdentifier, "108")
            };

            ClaimsIdentity identity = new ClaimsIdentity(claims, "108");
            ClaimsPrincipal claimsPrincipal = new ClaimsPrincipal(identity);

            importController.ControllerContext.HttpContext = new DefaultHttpContext()
            {
                User = claimsPrincipal
            };
            string sampleAuthToken = Guid.NewGuid().ToString();

        }
    }
}
