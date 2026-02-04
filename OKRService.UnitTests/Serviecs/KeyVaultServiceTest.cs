using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using OKRService.EF;
using OKRService.Service;
using OKRService.Service.Contracts;
using System;
using Xunit;

namespace OKRService.UnitTests.Serviecs
{
    public class KeyVaultServiceTest
    {
        private readonly Mock<IServicesAggregator> mockIServicesAggregator;
        private readonly Mock<IRepositoryAsync<Note>> mockNote;
        private readonly Mock<ISystemService> mockISystemService;
        private readonly Mock<ICommonService> mockICommonService;
        private readonly Mock<ILogger<BaseService>> mockILogger;

        public KeyVaultServiceTest()
        {
            mockIServicesAggregator = new Mock<IServicesAggregator>();

            mockNote = new Mock<IRepositoryAsync<Note>>();
            mockICommonService = new Mock<ICommonService>();
            mockISystemService = new Mock<ISystemService>();
            mockILogger = new Mock<ILogger<BaseService>>();

            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<Note>()).Returns(mockNote.Object);
        }
        [Obsolete("")]
        public KeyVaultService objKeyVaultService()
        {
            return new KeyVaultService(mockIServicesAggregator.Object, mockILogger.Object,
                mockICommonService.Object, mockISystemService.Object);
        }

        #region GetAzureBlobKeys
        [Fact]
        [Obsolete("")]
        public void GetAzureBlobKeys_IsTokenActiveFalse_Null()
        {
            //Arrange
            mockISystemService.Setup(c => c.IsTokenActive).Returns(false);
            KeyVaultService keyVaultService = objKeyVaultService();

            //Act
            System.Threading.Tasks.Task<OKRService.ViewModel.Response.BlobVaultResponse> result = keyVaultService.GetAzureBlobKeys();

            //Assert
            Assert.Null(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void GetAzureBlobKeys_IsSuccessTrue()
        {
            //Arrange
            DefaultHttpContext httpContext = new DefaultHttpContext();
            httpContext.Request.Headers["TenantId"] = "6+XUkhjhXDVjBiCqODikcVJrho0PY3FwijTIdAdbywQlayt+AbCpwj9WwbVSXPpG";
            mockISystemService.Setup(c => c.IsTokenActive).Returns(true);

            mockISystemService.Setup(c => c.HttpContext).Returns(httpContext);
            mockIServicesAggregator.Setup(p => p.Configuration.GetSection("AzureBlob:BlobAccountKey").Value).Returns("test");
            mockIServicesAggregator.Setup(p => p.Configuration.GetSection("AzureBlob:BlobAccountName").Value).Returns("test");
            mockIServicesAggregator.Setup(p => p.Configuration.GetSection("AzureBlob:BlobCdnUrl").Value).Returns("test");

            KeyVaultService keyVaultService = objKeyVaultService();

            //Act
            System.Threading.Tasks.Task<OKRService.ViewModel.Response.BlobVaultResponse> result = keyVaultService.GetAzureBlobKeys();

            //Assert
            Assert.NotNull(result);
            Assert.Equal("test", result.Result.BlobCdnUrl);
            Assert.Equal("testcommon/", result.Result.BlobCdnCommonUrl);
        }
        #endregion
        #region GetSettingsAndUrls
        [Fact]
        [Obsolete("")]
        public void GetSettingsAndUrls_IsTokenActiveFalse_Null()
        {
            //Arrange
            mockISystemService.Setup(c => c.IsTokenActive).Returns(false);
            KeyVaultService keyVaultService = objKeyVaultService();

            //Act
            System.Threading.Tasks.Task<OKRService.ViewModel.Response.ServiceSettingUrlResponse> result = keyVaultService.GetSettingsAndUrls();

            //Assert
            Assert.Null(result.Result);
        }
        [Fact]
        [Obsolete("")]
        public void GetSettingsAndUrls_IsSuccessTrue()
        {
            //Arrange
            DefaultHttpContext httpContext = new DefaultHttpContext();
            httpContext.Request.Headers["TenantId"] = "6+XUkhjhXDVjBiCqODikcVJrho0PY3FwijTIdAdbywQlayt+AbCpwj9WwbVSXPpG";
            httpContext.Request.Headers["OriginHost"] = "https:\\test.com";
            mockISystemService.Setup(c => c.IsTokenActive).Returns(true);

            mockISystemService.Setup(c => c.HttpContext).Returns(httpContext);
            mockIServicesAggregator.Setup(p => p.Configuration.GetSection("OkrService:UnlockLog").Value).Returns("test");
            mockIServicesAggregator.Setup(p => p.Configuration.GetSection("OkrService:BaseUrl").Value).Returns("test");
            mockIServicesAggregator.Setup(p => p.Configuration.GetSection("OkrService:UnlockTime").Value).Returns("test");

            mockIServicesAggregator.Setup(p => p.Configuration.GetSection("Notifications:BaseUrl").Value).Returns("test");
            mockIServicesAggregator.Setup(p => p.Configuration.GetSection("ResetPassUrl").Value).Returns("test");

            mockIServicesAggregator.Setup(p => p.Configuration.GetSection("ReportService:BaseUrl").Value).Returns("test");
            mockIServicesAggregator.Setup(p => p.Configuration.GetSection("ConversationService:BaseUrl").Value).Returns("test");

            mockIServicesAggregator.Setup(p => p.Configuration.GetSection("OkrFrontendURL:FacebookURL").Value).Returns("test");
            mockIServicesAggregator.Setup(p => p.Configuration.GetSection("OkrFrontendURL:TwitterUrl").Value).Returns("test");
            mockIServicesAggregator.Setup(p => p.Configuration.GetSection("OkrFrontendURL:LinkedInUrl").Value).Returns("test");
            mockIServicesAggregator.Setup(p => p.Configuration.GetSection("OkrFrontendURL:InstagramUrl").Value).Returns("test");
            mockIServicesAggregator.Setup(p => p.Configuration.GetSection("AzureServiceBus:ConnectionString").Value).Returns("test");
            mockIServicesAggregator.Setup(p => p.Configuration.GetSection("TenantService:BaseUrl").Value).Returns("test");
            KeyVaultService keyVaultService = objKeyVaultService();

            //Act
            System.Threading.Tasks.Task<OKRService.ViewModel.Response.ServiceSettingUrlResponse> result = keyVaultService.GetSettingsAndUrls();

            //Assert
            Assert.NotNull(result);
            Assert.Equal("test", result.Result.OkrBaseAddress);
            Assert.Equal("test", result.Result.OkrUnlockTime);
            Assert.Equal("test", result.Result.AzureConnectionString);
            Assert.Equal("test", result.Result.FacebookUrl);

            Assert.Equal("test", result.Result.InstagramUrl);
            Assert.Equal("test", result.Result.LinkedInUrl);
            Assert.Equal("test", result.Result.NotificationBaseAddress);
        }
        #endregion
    }
}
