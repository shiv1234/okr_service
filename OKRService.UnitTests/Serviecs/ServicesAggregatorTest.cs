using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Moq;
using OKRService.EF;
using OKRService.Service;
using System;
using Xunit;

namespace OKRService.UnitTests.Serviecs
{
    public class ServicesAggregatorTest
    {
        private readonly Mock<IUnitOfWorkAsync> mockIUnitOfWorkAsync;
        private readonly Mock<IOperationStatus> mockIOperationStatus;
        private readonly Mock<IConfiguration> mockIConfiguration;
        private readonly Mock<IMapper> mockIMapper;
        [Obsolete("")]
        private readonly Mock<IHostingEnvironment> mockIWebHostEnvironment;
        private readonly Mock<OkrServiceDbContext> mockOkrServiceDbContext;

        [Obsolete("")]
        public ServicesAggregatorTest()
        {
            mockIUnitOfWorkAsync = new Mock<IUnitOfWorkAsync>();
            mockIOperationStatus = new Mock<IOperationStatus>();
            mockIConfiguration = new Mock<IConfiguration>();
            mockIMapper = new Mock<IMapper>();
            mockIWebHostEnvironment = new Mock<IHostingEnvironment>();
            mockOkrServiceDbContext = new Mock<OkrServiceDbContext>();
        }
        [Obsolete("")]
        public ServicesAggregator objServicesAggregator()
        {
            return new ServicesAggregator(mockIUnitOfWorkAsync.Object,
                mockIOperationStatus.Object, mockIConfiguration.Object,
                mockIMapper.Object, mockIWebHostEnvironment.Object,
                mockOkrServiceDbContext.Object);
        }
        [Fact]
        [Obsolete("")]
        public void ServicesAggregator_VerifyProp()
        {
            //Arrange
            mockIWebHostEnvironment.Setup(p => p.ApplicationName).Returns("test");
            ServicesAggregator ServicesAggregatorObj = objServicesAggregator();
            //Assert
            mockIUnitOfWorkAsync.Verify();
            mockIOperationStatus.Verify();
            mockIConfiguration.Verify();
            mockIMapper.Verify();
            mockIWebHostEnvironment.Verify();
            mockOkrServiceDbContext.Verify();
            Assert.Equal("test", ServicesAggregatorObj.HostingEnvironment.ApplicationName);
        }
    }
}
