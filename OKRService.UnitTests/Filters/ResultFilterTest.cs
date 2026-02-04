using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Moq;
using OKRService.WebCore.Filters;
using System.Collections.Generic;
using Xunit;

namespace OKRService.UnitTests.Filters
{
    public class ResultFilterTest
    {
        [Fact]
        public void ResultFilter_IsSuccess()
        {
            // Arrange
            string headersName = "aheadername";
            // Create a default ActionContext (depending on our case-scenario)
            ActionContext actionContext = new ActionContext()
            {
                HttpContext = new DefaultHttpContext(),
                RouteData = new RouteData(),
                ActionDescriptor = new ActionDescriptor()
            };
            List<IFilterMetadata> objIFilterMetadata = new List<IFilterMetadata>();
            Mock<IActionResult> mockIActionResult = new Mock<IActionResult>();
            // Create the filter input parameters (depending on our case-scenario)
            ResultExecutingContext resultExecutingContext = new ResultExecutingContext(
                actionContext,
                new List<IFilterMetadata>(),
                new ObjectResult("A dummy result from the action method."),
                Mock.Of<Controller>()
            );

            ResultExecutedContext objResultExecutedContext = new ResultExecutedContext(actionContext, objIFilterMetadata, mockIActionResult.Object, resultExecutingContext);
            // Act
            ResultFilter objResultFilter = new ResultFilter();
            objResultFilter.OnResultExecuted(objResultExecutedContext);
            // Assert
            Assert.Equal(0, resultExecutingContext.HttpContext.Response.Headers.Count);
            Assert.False(resultExecutingContext.HttpContext.Response.Headers.ContainsKey(headersName));
        }
    }
}
