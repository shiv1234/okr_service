using Microsoft.Extensions.Logging;
using Moq;
using OKRService.Service;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Request;
using System;
using Xunit;

namespace OKRService.UnitTests.Serviecs
{
    public class DapperServiceTest
    {
        private readonly Mock<IServicesAggregator> mockIServicesAggregator;
        private readonly Mock<ISystemService> mockISystemService;
        private readonly Mock<ILogger<DapperService>> mockILogger;

        public DapperServiceTest()
        {
            mockIServicesAggregator = new Mock<IServicesAggregator>();
            mockISystemService = new Mock<ISystemService>();
            mockILogger = new Mock<ILogger<DapperService>>();

            //System Service
            mockISystemService.Setup(p => p.TenantId)
                .Returns("e648628f-f65c-40cc-8a28-c601daf26a89");

            //Configuration
            mockIServicesAggregator.Setup(p => p.Configuration.GetSection("KeyVaultConfig:PostFix").Value)
                .Returns("test");
            mockIServicesAggregator.Setup(p => p.Configuration
            .GetSection("e648628f-f65c-40cc-8a28-c601daf26a89-Connectiontest").Value)
                .Returns(string.Empty);

        }
        [Obsolete("")]
        public DapperService objDapperService()
        {
            return new DapperService(mockIServicesAggregator.Object, mockILogger.Object, mockISystemService.Object);
        }


        [Fact]
        [Obsolete("")]
        public void GetAllAlignmentMapsData_NotNull()
        {
            //Arrange
            DapperService myDapperService = objDapperService();

            //Act
            OKRService.ViewModel.Response.AlignmentMapsData result = myDapperService.GetAllAlignmentMapsData(1, 1,
            DateTime.UtcNow, "1", "1", "1", "1");

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetAllObjectives_NotNull()
        {
            //Arrange
            DapperService myDapperService = objDapperService();

            //Act
            System.Collections.Generic.List<EF.GoalObjective> result = myDapperService.GetAllObjectives(1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetAllTeamsObjectives_NotNull()
        {
            //Arrange
            DapperService myDapperService = objDapperService();

            //Act
            System.Collections.Generic.List<EF.GoalObjective> result = myDapperService.GetAllTeamsObjectives(1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetAllDataFromDBForDashboard_NotNull()
        {
            //Arrange
            DapperService myDapperService = objDapperService();

            //Act
            OKRService.ViewModel.Response.DashboardDatabaseResponse result = myDapperService.GetAllDataFromDBForDashboard(1, 1,
            DateTime.UtcNow, "1", "1", "1", "1");

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetAllDataFromDBForEmployeeView_NotNull()
        {
            //Arrange
            DapperService myDapperService = objDapperService();

            //Act
            OKRService.ViewModel.Response.EmployeeViewDatabaseResponse result = myDapperService.GetAllDataFromDBForEmployeeView(1, 1,
            DateTime.UtcNow, "1", "1", "1", "1");

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetCommonDataBaseFromDB_NotNull()
        {
            //Arrange
            DapperService myDapperService = objDapperService();

            //Act
            OKRService.ViewModel.Response.CommonDataBaseResponse result = myDapperService.GetCommonDataBaseFromDB(1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void TeamOkrProgressCardData_NotNull()
        {
            //Arrange
            DapperService myDapperService = objDapperService();

            //Act
            OKRService.ViewModel.Response.TeamOkrProgressCardDataResponse result = myDapperService.TeamOkrProgressCardData(1, 1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetDirectReportData_NotNull()
        {
            //Arrange
            DapperService myDapperService = objDapperService();

            //Act
            OKRService.ViewModel.Response.DirectReportData result = myDapperService.GetDirectReportData(1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetPeopleViewData_NotNull()
        {
            //Arrange
            DapperService myDapperService = objDapperService();

            //Act
            OKRService.ViewModel.Response.PeopleViewData result = myDapperService.GetPeopleViewData(1, 1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetDeltaScoreData_NotNull()
        {
            //Arrange
            DapperService myDapperService = objDapperService();

            //Act
            OKRService.ViewModel.Response.DeltaScoreData result = myDapperService.GetDeltaScoreData(1, 1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetRecentContributorData_NotNull()
        {
            //Arrange
            DapperService myDapperService = objDapperService();

            //Act
            OKRService.ViewModel.Response.DeltaScoreData result = myDapperService.GetRecentContributorData(1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetAllOkrDashboardCardData_NotNull()
        {
            //Arrange
            DapperService myDapperService = objDapperService();

            //Act
            OKRService.ViewModel.Response.AllOkrDashboardCardDataResponse result = myDapperService.GetAllOkrDashboardCardData(1, 1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void ProgressReportData_NotNull()
        {
            //Arrange
            DapperService myDapperService = objDapperService();

            //Act
            System.Collections.Generic.List<OKRService.ViewModel.Response.ProgressReportResponse> result = myDapperService.ProgressReportData(1, 1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void QuarterReportData_NotNull()
        {
            //Arrange
            DapperService myDapperService = objDapperService();

            //Act
            System.Collections.Generic.List<OKRService.ViewModel.Response.QuarterReportResponse> result = myDapperService.QuarterReportData(1, 1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetWeeklyTrendFromDB_NotNull()
        {
            //Arrange
            DapperService myDapperService = objDapperService();

            //Act
            OKRService.ViewModel.Response.WeeklyTrendDataFromDbResponse result = myDapperService.GetWeeklyTrendFromDB(1, 1);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        [Obsolete("")]
        public void GetAllGoalObjectives_NotNull()
        {
            //Arrange
            DapperService myDapperService = objDapperService();

            //Act
            OKRService.ViewModel.Response.DashboardDatabaseResponse result = myDapperService.GetAllGoalObjectives(1, 1, 2022, new UserIdentity());

            // Assert
            Assert.NotNull(result);
        }
    }
}
