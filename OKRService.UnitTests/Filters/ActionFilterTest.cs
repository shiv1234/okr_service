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
    public class ActionFilterTest
    {
        [Fact]
        public void ActionFilter_IsSuccess()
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


            ActionExecutedContext objActionExecutedContext = new ActionExecutedContext(actionContext, objIFilterMetadata, mockIActionResult.Object);
            // Act
            ActionFilter objActionFilter = new ActionFilter();
            objActionFilter.OnActionExecuted(objActionExecutedContext);
            // Assert
            Assert.Equal(0, objActionExecutedContext.HttpContext.Response.Headers.Count);
            Assert.False(objActionExecutedContext.HttpContext.Response.Headers.ContainsKey(headersName));
        }
    }
}
