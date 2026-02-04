using Microsoft.Extensions.Diagnostics.HealthChecks;
using OKRService.WebCore;
using System.Threading;
using Xunit;

namespace OKRService.UnitTests
{
    public class ApplicationHealthCheckTest
    {
        [Fact]
        public void ApplicationHealthCheck_IsSuccess()
        {
            // Arrange
            HealthCheckContext mockHealthCheckContext = new HealthCheckContext();
            ApplicationHealthCheck objApplicationHealthCheck = new ApplicationHealthCheck();
            CancellationToken objCancellationToken = new CancellationToken();
            // Act
            System.Threading.Tasks.Task<HealthCheckResult> response = objApplicationHealthCheck.CheckHealthAsync(mockHealthCheckContext, objCancellationToken);
            // Assert
            Assert.NotNull(response);
            Assert.Equal("Healthy", response.Result.Status.ToString());
        }
    }
}
