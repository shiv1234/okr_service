using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.OpenApi.Models;
using Moq;
using OKRService.WebCore.Filters;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;
using Xunit;

namespace OKRService.UnitTests.Filters
{
    public class CustomHeaderSwaggerFilterAttributeTest
    {
        [Fact]
        public void CustomHeaderSwaggerFilterAttribute_IsSuccess()
        {
            // Arrange
            OpenApiOperation operation = new OpenApiOperation();
            ApiDescription mockApiDescription = new ApiDescription();
            Mock<ISchemaGenerator> mockISchemaGenerator = new Mock<ISchemaGenerator>();
            SchemaRepository mockSchemaRepository = new SchemaRepository();
            Mock<MethodInfo> mockMethodInfo = new Mock<MethodInfo>();

            OperationFilterContext context = new OperationFilterContext(mockApiDescription, mockISchemaGenerator.Object,
                mockSchemaRepository, mockMethodInfo.Object);

            // Act
            CustomHeaderSwaggerFilter objCustomHeaderSwaggerFilterAttribute = new CustomHeaderSwaggerFilter();
            objCustomHeaderSwaggerFilterAttribute.Apply(operation, context);

            // Assert
            mockISchemaGenerator.Verify();
            mockMethodInfo.Verify();
        }

    }
}
