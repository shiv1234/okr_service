using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Moq;
using OKRService.Service.Contracts;
using OKRService.WebCore.Middleware;
using System;
using Xunit;

namespace OKRService.UnitTests.Middleware
{
    public class TokenManagerMiddlewareTest
    {
        private readonly Mock<IConfiguration> mockIConfiguration;
        private readonly Mock<ISystemService> mockISystemService;
        private readonly Mock<RequestDelegate> mockRequestDelegate;
        public TokenManagerMiddlewareTest()
        {
            mockIConfiguration = new Mock<IConfiguration>();
            mockISystemService = new Mock<ISystemService>();
            mockRequestDelegate = new Mock<RequestDelegate>();
        }
        [Fact]
        public void TokenManagerMiddleware_HealthPath_IsNull()
        {
            // Arrange
            DefaultHttpContext context = new DefaultHttpContext();
            context.Request.Path = "/Home/health";
            // Act
            TokenManagerMiddleware objResultFilter = new TokenManagerMiddleware(mockIConfiguration.Object, mockISystemService.Object);
            System.Threading.Tasks.Task response = objResultFilter.InvokeAsync(context, mockRequestDelegate.Object);
            // Assert
            Assert.NotNull(response);
            mockIConfiguration.Verify();
        }
        [Fact]
        public void TokenManagerMiddleware_HealthPath_IsError()
        {
            // Arrange
            DefaultHttpContext context = new DefaultHttpContext();
            context.Request.Path = "/Home/Test";
            context.Request.Headers["Authorization"] = "";
            // Act
            TokenManagerMiddleware objResultFilter = new TokenManagerMiddleware(mockIConfiguration.Object, mockISystemService.Object);
            System.Threading.Tasks.Task response = objResultFilter.InvokeAsync(context, mockRequestDelegate.Object);
            // Assert
            Assert.NotNull(response);
            mockIConfiguration.Verify();
        }
        [Fact]
        public void TokenManagerMiddleware_APIPath_IsSuccess()
        {
            // Arrange
            DefaultHttpContext context = new DefaultHttpContext();
            context.Request.Path = "/Home/Index";
            context.Request.Headers["Authorization"] = "Bearer TEST_JWT_TOKEN_FOR_UNIT_TESTING";
            string token = "Bearer TEST_TOKEN_FOR_UNIT_TESTING";
            context.Request.Headers["Token"] = token;
            context.Request.Headers["TenantId"] = "TEST_TENANT_ID_ENCRYPTED";
            context.Request.Headers["OriginHost"] = "https://test.com";

            mockISystemService.Setup(p => p.SystemUri(It.IsAny<string>())).Returns(new Uri("https://test.com"));

            // Act
            TokenManagerMiddleware objResultFilter = new TokenManagerMiddleware(mockIConfiguration.Object,
                mockISystemService.Object);
            System.Threading.Tasks.Task response = objResultFilter.InvokeAsync(context, mockRequestDelegate.Object);

            // Assert
            Assert.NotNull(response);
            mockIConfiguration.Verify();
        }
        [Fact]
        public void TokenManagerMiddleware_TokenWithoutEmail_IsNull()
        {
            // Arrange
            DefaultHttpContext context = new DefaultHttpContext();
            context.Request.Path = "/Home/Index";
            context.Request.Headers["Authorization"] = "Bearer TEST_JWT_TOKEN_WITHOUT_EMAIL";
            string token = "Bearer TEST_TOKEN_FOR_UNIT_TESTING";
            context.Request.Headers["Token"] = token;
            context.Request.Headers["TenantId"] = "TEST_TENANT_ID_ENCRYPTED";
            context.Request.Headers["OriginHost"] = "https://test.com";

            mockISystemService.Setup(p => p.SystemUri(It.IsAny<string>())).Returns(new Uri("https://test.com"));

            // Act
            TokenManagerMiddleware objResultFilter = new TokenManagerMiddleware(mockIConfiguration.Object,
                mockISystemService.Object);
            System.Threading.Tasks.Task response = objResultFilter.InvokeAsync(context, mockRequestDelegate.Object);

            // Assert
            Assert.NotNull(response);
            mockIConfiguration.Verify();
        }
        [Fact]
        public void TokenManagerMiddleware_TokenWithoutEmailAndPreferredUsername_IsNull()
        {
            // Arrange
            DefaultHttpContext context = new DefaultHttpContext();
            context.Request.Path = "/Home/Index";
            context.Request.Headers["Authorization"] = "Bearer TEST_JWT_TOKEN_WITHOUT_EMAIL_AND_USERNAME";
            string token = "Bearer TEST_TOKEN_FOR_UNIT_TESTING";
            context.Request.Headers["Token"] = token;
            context.Request.Headers["TenantId"] = "TEST_TENANT_ID_ENCRYPTED";
            context.Request.Headers["OriginHost"] = "https://test.com";

            mockISystemService.Setup(p => p.SystemUri(It.IsAny<string>())).Returns(new Uri("https://test.com"));

            // Act
            TokenManagerMiddleware objResultFilter = new TokenManagerMiddleware(mockIConfiguration.Object,
                mockISystemService.Object);
            System.Threading.Tasks.Task response = objResultFilter.InvokeAsync(context, mockRequestDelegate.Object);

            // Assert
            Assert.NotNull(response);
            mockIConfiguration.Verify();
        }
    }
}
