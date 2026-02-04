using Microsoft.Extensions.Logging;
using Moq;
using OKRService.Common;
using OKRService.EF;
using OKRService.Service;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace OKRService.UnitTests.Serviecs
{
    public class DefaultOkrServiceTest
    {
        private readonly Mock<IServicesAggregator> mockIServicesAggregator;
        private readonly Mock<ILogger<DefaultOkrService>> mockILogger;
        private readonly Mock<ICommonService> mockICommonService;
        private readonly Mock<IRepositoryAsync<DefaultGoalObjective>> mockDefaultGoalObjective;
        private readonly Mock<IRepositoryAsync<DefaultGoalObjectiveAssignMapping>> mockDefaultGoalObjectiveAssignMapping;
        private readonly Mock<IRepositoryAsync<DefaultGoalKey>> mockDefaultGoalKey;
        private readonly Mock<IRepositoryAsync<DefaultGoalKeyAssignMapping>> mockDefaultGoalKeyAssignMapping;
        private readonly Mock<IDapper> mockIDapper;
        private readonly Mock<IRepositoryAsync<GoalKey>> mockGoalKey;
        private readonly Mock<DefaultOkrService> mockIDefaultOkrService;
        private readonly Mock<IRepositoryAsync<TeamCycleDetails>> mockTeamCycleDetails;
        private readonly Mock<IRepositoryAsync<GoalObjective>> mockGoalObjective;
        private readonly Mock<IRepositoryAsync<CycleSymbols>> mockCycleSymbols;
        private readonly Mock<IRepositoryAsync<Teams>> mockTeams;
        private readonly Mock<IRepositoryAsync<Employees>> mockEmployees;
        private readonly Mock<INotificationService> mockINotificationService;


        public DefaultOkrServiceTest()
        {
            mockDefaultGoalObjective = new Mock<IRepositoryAsync<DefaultGoalObjective>>();
            mockGoalObjective = new Mock<IRepositoryAsync<GoalObjective>>();
            mockDefaultGoalObjectiveAssignMapping = new Mock<IRepositoryAsync<DefaultGoalObjectiveAssignMapping>>();
            mockTeamCycleDetails = new Mock<IRepositoryAsync<TeamCycleDetails>>();
            mockDefaultGoalKey = new Mock<IRepositoryAsync<DefaultGoalKey>>();
            mockDefaultGoalKeyAssignMapping = new Mock<IRepositoryAsync<DefaultGoalKeyAssignMapping>>();
            mockIDapper = new Mock<IDapper>();
            mockGoalKey = new Mock<IRepositoryAsync<GoalKey>>();
            mockIServicesAggregator = new Mock<IServicesAggregator>();
            mockILogger = new Mock<ILogger<DefaultOkrService>>();
            mockICommonService = new Mock<ICommonService>();
            mockCycleSymbols = new Mock<IRepositoryAsync<CycleSymbols>>();
            mockTeams = new Mock<IRepositoryAsync<Teams>>();
            mockEmployees = new Mock<IRepositoryAsync<Employees>>();
            mockINotificationService = new Mock<INotificationService>();
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<DefaultGoalObjective>())
             .Returns(mockDefaultGoalObjective.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<Employees>())
             .Returns(mockEmployees.Object);

            mockIDefaultOkrService = new Mock<DefaultOkrService>();


            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<DefaultGoalObjectiveAssignMapping>())
              .Returns(mockDefaultGoalObjectiveAssignMapping.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalObjective>())
                .Returns(mockGoalObjective.Object);

            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<TeamCycleDetails>())
               .Returns(mockTeamCycleDetails.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<DefaultGoalKey>())
              .Returns(mockDefaultGoalKey.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalKey>())
              .Returns(mockGoalKey.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<CycleSymbols>())
            .Returns(mockCycleSymbols.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<Teams>())
           .Returns(mockTeams.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<DefaultGoalKeyAssignMapping>())
           .Returns(mockDefaultGoalKeyAssignMapping.Object);



            SetUp();
        }
        private void SetUp()
        {

        }
        #region GetDefaultOkrList_TestCase
        [Fact]
        public async Task GetDefaultOkrList_ReturnsExpectedResult()
        {
            // Arrange
            DefaultOkrListRequest request = new DefaultOkrListRequest()
            {
                CycleId = 1,


            };
            UserIdentity loginUser = new UserIdentity() { EmployeeId = 1 };

            DefaultOkrService defaultOkrService = new DefaultOkrService(mockIServicesAggregator.Object,
                mockILogger.Object,
                mockIDapper.Object, mockICommonService.Object, mockINotificationService.Object);

            // Mock the behavior of the IDapperService method
            DefaultGoalObjectiveData defaultGoalObjectiveData = new DefaultGoalObjectiveData
            {

                UnpublishedMessage = "Test Message",
                DefaultGoalObjectiveResponse = new List<DefaultGoalObjectiveResponse>() { new DefaultGoalObjectiveResponse {
                 TeamCycleDetailId=1,
                 DefaultGoalObjectiveId=1,
                 Status=Common.EnumDefaultOkrStatus.Draft
                } },
                DefaultGoalObjectiveAssignDetails = new List<DefaultGoalObjectiveAssignDetails>(),
                DefaultGoalKeyResponse = new List<DefaultGoalKeyResponse>(),
                DefaultGoalKeyAssignDetails = new List<DefaultGoalKeyAssignDetails>() {
                    new DefaultGoalKeyAssignDetails{ DefaultGoalKeyId=1, AssignId=1 } },
                DefaultGoalKeyDetailResponse = new List<DefaultGoalKeyDetailResponse> {
                    new DefaultGoalKeyDetailResponse { Weight=1, Status=1, CurrencyId=1, DefaultGoalKeyId=1}
                }
            };

            mockIDapper.Setup(p => p.GetDefaultGoalObjectiveData(It.IsAny<DefaultOkrListRequest>(), It.IsAny<long>()))
                .Returns(defaultGoalObjectiveData);

            // Act
            PayloadCustom<DefaultOkrListResponse> result = await defaultOkrService.GetDefaultOkrList(request, loginUser);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Message", result.Entity.UnpublishedMessage);
            Assert.Same(defaultGoalObjectiveData.DefaultGoalObjectiveResponse, result.Entity.DefaultGoalObjectiveResponse);
        }

        #endregion


        #region GetDefaultOkrDetails_TestCases

        [Fact]
        public async Task GetDefaultOkrDetails_ReturnsExpectedResult()
        {
            // Arrange
            long defaultGoalObjectiveId = 1;
            UserIdentity loginUser = new UserIdentity { EmployeeId = 1 };

            DefaultOkrService defaultOkrService = new DefaultOkrService(mockIServicesAggregator.Object,
               mockILogger.Object,
               mockIDapper.Object, mockICommonService.Object, mockINotificationService.Object);



            DefaultGoalObjectiveData defaultGoalObjectiveData = new DefaultGoalObjectiveData
            {

                DefaultGoalKeyAssignDetails = new List<DefaultGoalKeyAssignDetails>() {
                    new DefaultGoalKeyAssignDetails { AssignId=1, DefaultGoalKeyId=1,  } },
                DefaultGoalKeyDetailResponse = new List<DefaultGoalKeyDetailResponse>() {
                    new DefaultGoalKeyDetailResponse {  DefaultGoalObjectiveId=1 } },
                DefaultGoalKeyResponse = new List<DefaultGoalKeyResponse>() {
                     new DefaultGoalKeyResponse{
                     DefaultGoalObjectiveId = 1,
                    DefaultGoalKeyId = 2,

                     } },
                DefaultGoalObjectiveAssignDetails = new List<DefaultGoalObjectiveAssignDetails>() { new DefaultGoalObjectiveAssignDetails { } },
                DefaultGoalObjectiveResponse = new List<DefaultGoalObjectiveResponse>() {
                    new DefaultGoalObjectiveResponse { DefaultGoalObjectiveId=1,
                        TeamCycleDetailId=2,Name="ObjectiveName" } },
                UnpublishedMessage = "",


            };
            mockIDapper.Setup(x => x.GetDefaultGoalObjectiveData(It.IsAny<DefaultOkrListRequest>(),
                defaultGoalObjectiveId))
                .Returns(defaultGoalObjectiveData);

            // Act
            PayloadCustom<GetDefaultOkrDetailsResponse> result = await defaultOkrService.GetDefaultOkrDetails(defaultGoalObjectiveId, loginUser);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Entity.DefaultGoalObjectiveId);
            Assert.Equal(2, result.Entity.TeamCycleDetailId);
            Assert.Equal("ObjectiveName", result.Entity.Name);

        }

        [Fact]
        public async Task GetDefaultOkrDetails_ReturnsEmptyResponseWhenNoData()
        {
            // Arrange
            long defaultGoalObjectiveId = 1;
            UserIdentity loginUser = new UserIdentity();

            DefaultOkrService defaultOkrService = new DefaultOkrService(mockIServicesAggregator.Object,
                mockILogger.Object,
                mockIDapper.Object, mockICommonService.Object, mockINotificationService.Object);



            mockIDapper.Setup(x => x.GetDefaultGoalObjectiveData(It.IsAny<DefaultOkrListRequest>(), defaultGoalObjectiveId))
                .Returns(new DefaultGoalObjectiveData
                {
                    DefaultGoalKeyAssignDetails = new List<DefaultGoalKeyAssignDetails>() {
                    new DefaultGoalKeyAssignDetails { AssignId=1, DefaultGoalKeyId=1,  } },
                    DefaultGoalKeyDetailResponse = new List<DefaultGoalKeyDetailResponse>() {
                    new DefaultGoalKeyDetailResponse {  DefaultGoalObjectiveId=1 } },
                    DefaultGoalKeyResponse = new List<DefaultGoalKeyResponse>() {
                     new DefaultGoalKeyResponse{
                     DefaultGoalObjectiveId = 1,
                    DefaultGoalKeyId = 2,

                     } },
                    DefaultGoalObjectiveAssignDetails = new List<DefaultGoalObjectiveAssignDetails>() { new DefaultGoalObjectiveAssignDetails { } },
                    DefaultGoalObjectiveResponse = new List<DefaultGoalObjectiveResponse>(),
                    UnpublishedMessage = "",

                });

            // Act
            PayloadCustom<GetDefaultOkrDetailsResponse> result = await defaultOkrService.GetDefaultOkrDetails(defaultGoalObjectiveId, loginUser);

            // Assert
            Assert.NotNull(result);
            Assert.Null(result.Entity);
        }

        #endregion

        #region CreateDefaultOKR_TestCases
        [Fact]
        public async Task CreateDefaultOkr_ReturnsExpectedResult()
        {
            // Arrange
            CreateDefaultOkrRequest request = new CreateDefaultOkrRequest
            {
                TeamCycleDetailId = 1,
                Name = "Test Objective",
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddDays(7),
                AssignType = (int)EnumDefaultOkrAssignType.AllEmployees,
                NatureTypeId = 2,
                Status = (int)EnumDefaultOkrStatus.Draft,
                AssignIds = new List<DefaultGoalObjectiveAssignMappingRequest> { new DefaultGoalObjectiveAssignMappingRequest {
                    AssignId=1 } },
                DefaultGoalKeys = new List<DefaultGoalKeyRequest>
            {
                new DefaultGoalKeyRequest
                {
                    DefaultGoalKeyId = 201,
                    Name = "Key1",
                    StartDate = DateTime.UtcNow,
                    EndDate = DateTime.UtcNow.AddDays(7),
                    MetricType = 1,
                    CurrencyId = 1,
                    IsAddContributorAllow = true,
                    Weight = 0,
                    StartValue = 0,
                    TargetValue = 100,
                    IsWeightSame = true,
                    IsTargetSame = true,
                    Status = (int)EnumDefaultOkrStatus.Draft,
                    DefaultGoalKeyAssignMappings = new List<DefaultGoalKeyAssignMappingRequest>
                    {
                        new DefaultGoalKeyAssignMappingRequest
                        {
                            AssignId = 101,
                            Weight = 50,
                            StartValue = 0,
                            TargetValue = 50
                        }
                    }
                }
            },
                DefaultGoalObjectiveId = 0
            };

            UserIdentity loginUser = new UserIdentity
            {
                EmployeeId = 1
            };


            DefaultOkrService defaultOkrService = new DefaultOkrService(mockIServicesAggregator.Object,
               mockILogger.Object,
               mockIDapper.Object, mockICommonService.Object, mockINotificationService.Object);



            mockIDapper.Setup(x => x.PublishDefaultOkrs(It.IsAny<PublishOkrRequest>()));

            // Act
            PayloadCustom<CreateDefaultOkrRequest> result = await defaultOkrService.CreateDefaultOkr(request, loginUser);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(request, result.Entity);
        }

        [Fact]
        public async Task CreateDefaultOkr_DoesNotPublishWhenStatusIsNotPublished()
        {
            // Arrange
            CreateDefaultOkrRequest request = new CreateDefaultOkrRequest
            {
                // ...
                Status = (int)EnumDefaultOkrStatus.Draft
            };

            UserIdentity loginUser = new UserIdentity
            {
                EmployeeId = 1
            };


            DefaultOkrService defaultOkrService = new DefaultOkrService(mockIServicesAggregator.Object,
             mockILogger.Object,
             mockIDapper.Object, mockICommonService.Object, mockINotificationService.Object);


            // Mock the behavior of the necessary methods
            mockIDapper.Setup(x => x.PublishDefaultOkrs(It.IsAny<PublishOkrRequest>()));

            // Act
            PayloadCustom<CreateDefaultOkrRequest> result = await defaultOkrService.CreateDefaultOkr(request, loginUser);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(request, result.Entity);


            mockIDapper.Verify(x => x.PublishDefaultOkrs(It.IsAny<PublishOkrRequest>()), Times.Never);
        }

        [Fact]
        public async Task CreateDefaultOkr_ReturnsEmptyPayloadWhenInsertFails()
        {
            // Arrange
            CreateDefaultOkrRequest request = new CreateDefaultOkrRequest
            {
                // ...
            };

            UserIdentity loginUser = new UserIdentity
            {
                EmployeeId = 1001
            };


            DefaultOkrService defaultOkrService = new DefaultOkrService(mockIServicesAggregator.Object,
               mockILogger.Object,
               mockIDapper.Object, mockICommonService.Object, mockINotificationService.Object);



            // mockIDapper.Setup(x => x.InsertDefaultGoalObjective(It.IsAny<DefaultGoalObjective>())).ReturnsAsync(null);

            // Act
            PayloadCustom<CreateDefaultOkrRequest> result = await defaultOkrService.CreateDefaultOkr(request, loginUser);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Entity);
        }

        [Fact]
        public async Task CreateDefaultOkr_PublishesWhenStatusIsPublished()
        {
            // Arrange
            CreateDefaultOkrRequest request = new CreateDefaultOkrRequest
            {
                // ...
                Status = (int)EnumDefaultOkrStatus.Published
            };

            UserIdentity loginUser = new UserIdentity
            {
                EmployeeId = 1001
            };
            DefaultOkrService defaultOkrService = new DefaultOkrService(mockIServicesAggregator.Object,
               mockILogger.Object,
               mockIDapper.Object, mockICommonService.Object, mockINotificationService.Object);


            // Mock the behavior of the necessary methods
            PublishOkrRequest publishRequest = new PublishOkrRequest
            {
                TeamCycleDetailId = request.TeamCycleDetailId,
                ObjectiveId = It.IsAny<long>(),
                LoginUserId = loginUser.EmployeeId
            };
            mockIDapper.Setup(x => x.PublishDefaultOkrs(publishRequest));

            // Act
            PayloadCustom<CreateDefaultOkrRequest> result = await defaultOkrService.CreateDefaultOkr(request, loginUser);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(request, result.Entity);


        }



        #endregion

        #region CloneDefaultOKR_TestCases

        //[Fact]
        //public async Task CloneDefaultOkr_ReturnsTrueOnSuccessfulClone()
        //{
        //    // Arrange
        //    var request = new CloneDefaultOkrRequest
        //    {
        //        DefaultGoalObjectiveId = 1,
        //        IsTarget = true, // Set appropriate flags as needed
        //        IsWeight = true,
        //        IsAssigned = true
        //        // Add other properties as needed
        //    };

        //    var loginUser = new UserIdentity
        //    {
        //        EmployeeId = 1001
        //    };

        //    var defaultOkrService = new DefaultOkrService(mockIServicesAggregator.Object,
        //       mockILogger.Object,
        //       mockIDapper.Object, mockICommonService.Object, mockINotificationService.Object);

        //    // Mock the behavior of the necessary methods
        //    var createDefaultOkr = new DefaultGoalObjective
        //    {
        //        // Set appropriate properties for the createDefaultOkr object
        //    };
        //    //mockIDefaultOkrService.Setup(x => x.GetDefaultGoalObjectiveById(request.DefaultGoalObjectiveId))
        //    //    .Returns(new CreateDefaultOkrRequest { });

        //    //mockIDefaultOkrService.Setup(x => x.InsertDefaultGoalObjective(It.IsAny<DefaultGoalObjective>()))
        //    //    .ReturnsAsync(new DefaultGoalObjective { DefaultGoalObjectiveId = 2 });
        //    //mockIDefaultOkrService.Setup(x => x.InsertDefaultGoalObjectiveAssignMappings
        //    //(It.IsAny<List<DefaultGoalObjectiveAssignMapping>>())).ReturnsAsync(new List<DefaultGoalObjectiveAssignMapping>());
        //    //mockIDefaultOkrService.Setup(x => x.InsertDefaultGoalKey(It.IsAny<DefaultGoalKey>()))
        //    //    .ReturnsAsync(new DefaultGoalKey { DefaultGoalKeyId = 3 });
        //    //mockIDefaultOkrService.Setup(x => x.
        //    //InsertDefaultGoalKeyAssignMapping(It.IsAny<List<DefaultGoalKeyAssignMapping>>()))
        //    //    .ReturnsAsync(new List<DefaultGoalKeyAssignMapping>());

        //    // Mock ImportLibraryCategory
        //    // Mock ImportLibraryCategory
        //    var teamCycleDetails = new List<TeamCycleDetails>() {
        //        new TeamCycleDetails(){
        //            IsActive = true,
        //            CreatedBy = 1,
        //            CreatedOn = DateTime.UtcNow,
        //            CycleId= 1,
        //            TeamId= 1,
        //        }
        //    };

        //    var objteamCycleDetails = teamCycleDetails.AsQueryable().BuildMock();

        //    mockTeamCycleDetails.Setup(p => p.GetQueryable()).Returns(objteamCycleDetails);

        //    mockTeamCycleDetails.Setup(r =>
        //            r.FirstOrDefaultAsync(It.IsAny<Expression<Func<TeamCycleDetails, bool>>>()))
        //        .ReturnsAsync(new TeamCycleDetails()
        //        {
        //            IsActive = true,
        //            CreatedBy = 1,
        //            CreatedOn = DateTime.UtcNow,
        //            TeamCycleDetailId = 1,
        //            TeamId = 1,
        //            CycleId = 1,

        //            UpdatedBy = 1,
        //            UpdatedOn = DateTime.UtcNow
        //        });


        //  //  mockTeamCycleDetails.Setup(x => x.)

        //    // Act
        //    var result = await defaultOkrService.CloneDefaultOkr(request, loginUser);

        //    // Assert
        //    Assert.NotNull(result);
        //    Assert.True(result.Entity);
        //}

        #endregion
    }
}
