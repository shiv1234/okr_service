using Microsoft.Extensions.Logging;
using MockQueryable.Moq;
using Moq;
using OKRService.EF;
using OKRService.Service;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Xunit;

namespace OKRService.UnitTests.Serviecs
{
    public class ImportServiceTest
    {
        private readonly Mock<IServicesAggregator> mockIServicesAggregator;
        private readonly Mock<ILogger<ImportService>> mockILogger;
        private readonly Mock<ICommonService> mockICommonService;
        private readonly Mock<IRepositoryAsync<ImportLibraryCategory>> mockImportLibraryCategory;
        private readonly Mock<IRepositoryAsync<ImportLibrarySubCategory>> mockImportLibrarySubCategory;
        private readonly Mock<IRepositoryAsync<ImportLibraryOkr>> mockImportLibraryOkr;
        private readonly Mock<IRepositoryAsync<ImportLibraryKr>> mockImportLibraryKr;
        private readonly Mock<IRepositoryAsync<GoalKey>> mockGoalKey;
        private readonly Mock<IRepositoryAsync<TeamCycleDetails>> mockTeamCycleDetails;
        private readonly Mock<IRepositoryAsync<GoalObjective>> mockGoalObjective;
        private readonly Mock<IRepositoryAsync<CycleSymbols>> mockCycleSymbols;
        private readonly Mock<IRepositoryAsync<Teams>> mockTeams;
        private readonly Mock<IDapper> mockDapperService;


        public ImportServiceTest()
        {
            mockImportLibraryCategory = new Mock<IRepositoryAsync<ImportLibraryCategory>>();
            mockGoalObjective = new Mock<IRepositoryAsync<GoalObjective>>();
            mockImportLibrarySubCategory = new Mock<IRepositoryAsync<ImportLibrarySubCategory>>();
            mockTeamCycleDetails = new Mock<IRepositoryAsync<TeamCycleDetails>>();
            mockImportLibraryOkr = new Mock<IRepositoryAsync<ImportLibraryOkr>>();
            mockImportLibraryKr = new Mock<IRepositoryAsync<ImportLibraryKr>>();
            mockGoalKey = new Mock<IRepositoryAsync<GoalKey>>();
            mockIServicesAggregator = new Mock<IServicesAggregator>();
            mockILogger = new Mock<ILogger<ImportService>>();
            mockICommonService = new Mock<ICommonService>();
            mockCycleSymbols = new Mock<IRepositoryAsync<CycleSymbols>>();
            mockTeams = new Mock<IRepositoryAsync<Teams>>();
            mockDapperService = new Mock<IDapper>();

            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<ImportLibraryCategory>())
              .Returns(mockImportLibraryCategory.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalObjective>())
                .Returns(mockGoalObjective.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<ImportLibrarySubCategory>())
                .Returns(mockImportLibrarySubCategory.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<TeamCycleDetails>())
               .Returns(mockTeamCycleDetails.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<ImportLibraryOkr>())
              .Returns(mockImportLibraryOkr.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<ImportLibraryKr>())
                .Returns(mockImportLibraryKr.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalKey>())
              .Returns(mockGoalKey.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<CycleSymbols>())
            .Returns(mockCycleSymbols.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<Teams>())
           .Returns(mockTeams.Object);

            SetUp();
        }
        [Obsolete("")]
        public ImportService objImportService()
        {
            return new ImportService(mockIServicesAggregator.Object,
                mockICommonService.Object, mockILogger.Object,mockDapperService.Object);
        }
        private void SetUp()
        {
            // Mock ImportLibraryCategory
            List<ImportLibraryCategory> listImportLibraryCategory = new List<ImportLibraryCategory>() {
                new ImportLibraryCategory(){
                    IsActive = true,
                    CreatedBy = 1,
                    CreatedOn = DateTime.UtcNow,
                    ImportLibraryCategoryId =1,
                    Name = "test",
                    Sequence=1,
                    UpdatedBy = 1,
                    UpdatedOn = DateTime.UtcNow
                }
            };

            IQueryable<ImportLibraryCategory> objImportLibraryCategoryValue = listImportLibraryCategory.AsQueryable().BuildMock();

            mockImportLibraryCategory.Setup(p => p.GetQueryable()).Returns(objImportLibraryCategoryValue);

            mockImportLibraryCategory.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<ImportLibraryCategory, bool>>>()))
                .ReturnsAsync(new ImportLibraryCategory()
                {
                    IsActive = true,
                    CreatedBy = 1,
                    CreatedOn = DateTime.UtcNow,
                    ImportLibraryCategoryId = 1,
                    Name = "test",
                    Sequence = 1,
                    UpdatedBy = 1,
                    UpdatedOn = DateTime.UtcNow
                });

            // Mock GoalObjective
            GoalKey objGoalKey = new GoalKey()
            {
                Owner = 1,
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                ContributorValue = 1,
                CurrencyCode = "test",
                CurrencyId = 1,
                CurrentValue = 1,
                CycleId = 1,
                DueDate = DateTime.UtcNow.AddDays(10),
                EmployeeId = 1,
                GoalKeyId = 1,
                GoalObjectiveId = 1,
                GoalStatusId = 3,
                ImportedId = 1,
                ImportedType = 1,
                IsActive = true,
                KeyDescription = "test",
                KeyNotes = "test",
                KrStatusId = 2,
                MetricId = 1,
                MyScore = 1,
                Progress = 2,
                StartValue = 1,
                TeamId = 1,
                Score = 1,
                WeightId = 1,
                Source = 1,
                TargetValue = 1,
                StartDate = DateTime.UtcNow.AddDays(30),
                CreatedBy = 1,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = 1,
                UpdatedOn = DateTime.UtcNow
            };
            List<GoalKey> listGoalKey = new List<GoalKey>
            {
                objGoalKey
            };

            List<GoalObjective> objGoalObjectiveValue = new List<GoalObjective>()
            {
                new GoalObjective(){
                    EmployeeId = 1, GoalNatureId = 1, GoalObjectiveId = 1, GoalStatusId =2,
                    IsActive = true,IsPrivate = false,ImportedId = 1, GoalTypeId = 1,
                    IsCoachCreation = false, LinkedObjectiveId = 1, ObjectiveCycleId = 1,
                    ObjectiveDescription = "test", ObjectiveName = "test", Year = 2022,TeamId =1,
                    Owner = 1,GoalKey = listGoalKey,
                    EndDate = DateTime.UtcNow,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy =1,
                    ImportedType=1,
                    Progress =1,
                    Score=1,
                    Sequence =1,
                    Source =1,
                    StartDate = DateTime.UtcNow,
                    UpdatedBy =1,
                    UpdatedOn = DateTime.UtcNow
                }
            };

            IQueryable<GoalObjective> objGoalObjective = objGoalObjectiveValue.AsQueryable().BuildMock();

            mockGoalObjective.Setup(p => p.GetQueryable()).Returns(objGoalObjective);

            mockGoalObjective.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<GoalObjective, bool>>>()))
                .ReturnsAsync(new GoalObjective()
                {
                    EmployeeId = 1,
                    GoalNatureId = 1,
                    GoalObjectiveId = 1,
                    GoalStatusId = 2,
                    IsActive = true,
                    IsPrivate = true,
                    ImportedId = 1,
                    GoalTypeId = 1,
                    IsCoachCreation = false,
                    LinkedObjectiveId = 1,
                    ObjectiveCycleId = 1,
                    ObjectiveDescription = "test",
                    ObjectiveName = "test",
                    Year = 2022,
                    TeamId = 1,
                    Owner = 1,
                    GoalKey = listGoalKey,
                    EndDate = DateTime.UtcNow,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = 1,
                    ImportedType = 1,
                    Progress = 1,
                    Score = 1,
                    Sequence = 1,
                    Source = 1,
                    StartDate = DateTime.UtcNow,
                    UpdatedBy = 1,
                    UpdatedOn = DateTime.UtcNow
                });

            // Mock TeamCycleDetails
            List<TeamCycleDetails> objTeamCycleDetails = new List<TeamCycleDetails>()
            {
                new TeamCycleDetails(){
                    IsActive = true,
                    CycleId =1,
                    CycleEndDate = DateTime.UtcNow.AddDays(30),
                    CycleStartDate = DateTime.UtcNow.AddDays(-1),
                    CycleSymbolId =1,
                    CycleYear =2022,
                    TeamCycleDetailId =1,
                    TeamId =1
                }
            };

            IQueryable<TeamCycleDetails> objTeamCycleDetailsValue = objTeamCycleDetails.AsQueryable().BuildMock();

            mockTeamCycleDetails.Setup(p => p.GetQueryable()).Returns(objTeamCycleDetailsValue);

            mockTeamCycleDetails.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<TeamCycleDetails, bool>>>()))
                .ReturnsAsync(new TeamCycleDetails()
                {
                    IsActive = true,
                    CycleId = 1,
                    CycleEndDate = DateTime.UtcNow.AddDays(30),
                    CycleStartDate = DateTime.UtcNow.AddDays(-1),
                    CycleSymbolId = 1,
                    CycleYear = 2022,
                    TeamCycleDetailId = 1,
                    TeamId = 1
                });

            // Mock ImportLibrarySubCategory
            List<ImportLibrarySubCategory> objImportLibrarySubCategory = new List<ImportLibrarySubCategory>()
            {
                new ImportLibrarySubCategory(){
                    IsActive = true,
                    UpdatedOn = DateTime.UtcNow,
                    UpdatedBy =1,
                    Sequence =1,
                    Name = "test",
                    ImportLibraryCategoryId =1,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy =1,
                    ImportLibrarySubCategoryId =1
                }
            };

            IQueryable<ImportLibrarySubCategory> objImportLibrarySubCategoryValue = objImportLibrarySubCategory.AsQueryable().BuildMock();

            mockImportLibrarySubCategory.Setup(p => p.GetQueryable()).Returns(objImportLibrarySubCategoryValue);

            mockImportLibrarySubCategory.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<ImportLibrarySubCategory, bool>>>()))
                .ReturnsAsync(new ImportLibrarySubCategory()
                {
                    IsActive = true,
                    UpdatedOn = DateTime.UtcNow,
                    UpdatedBy = 1,
                    Sequence = 1,
                    Name = "test",
                    ImportLibraryCategoryId = 1,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = 1,
                    ImportLibrarySubCategoryId = 1
                });
            // Mock ImportLibraryOkr
            List<ImportLibraryOkr> objImportLibraryOkr = new List<ImportLibraryOkr>()
            {
                new ImportLibraryOkr(){
                    IsActive = true,
                    Sequence =1,
                    ImportLibrarySubCategoryId =1,
                    CreatedBy = 1,
                    CreatedOn = DateTime.UtcNow,
                    UpdatedBy = 1,
                    UpdatedOn = DateTime.UtcNow,
                    ImportLibraryOkrId =1,
                    OkrName = "test"
                }
            };

            IQueryable<ImportLibraryOkr> objImportLibraryOkrValue = objImportLibraryOkr.AsQueryable().BuildMock();

            mockImportLibraryOkr.Setup(p => p.GetQueryable()).Returns(objImportLibraryOkrValue);

            mockImportLibraryOkr.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<ImportLibraryOkr, bool>>>()))
                .ReturnsAsync(new ImportLibraryOkr()
                {
                    IsActive = true,
                    Sequence = 1,
                    ImportLibrarySubCategoryId = 1,
                    CreatedBy = 1,
                    CreatedOn = DateTime.UtcNow,
                    UpdatedBy = 1,
                    UpdatedOn = DateTime.UtcNow,
                    ImportLibraryOkrId = 1,
                    OkrName = "test"
                });
            // Mock ImportLibraryKr
            List<ImportLibraryKr> objImportLibraryKr = new List<ImportLibraryKr>()
            {
                new ImportLibraryKr(){
                    IsActive = true,
                    Sequence =1,
                    UpdatedOn = DateTime.UtcNow,
                    ImportLibraryOkrId =1,
                    UpdatedBy = 1,
                    CreatedOn= DateTime.UtcNow,
                    CreatedBy =1,
                    ImportLibraryKrId =1,
                    krName = "test"
                }
            };

            IQueryable<ImportLibraryKr> objImportLibraryKrValue = objImportLibraryKr.AsQueryable().BuildMock();

            mockImportLibraryKr.Setup(p => p.GetQueryable()).Returns(objImportLibraryKrValue);

            mockImportLibraryKr.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<ImportLibraryKr, bool>>>()))
                .ReturnsAsync(new ImportLibraryKr()
                {
                    IsActive = true,
                    Sequence = 1,
                    UpdatedOn = DateTime.UtcNow,
                    ImportLibraryOkrId = 1,
                    UpdatedBy = 1,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = 1,
                    ImportLibraryKrId = 1,
                    krName = "test"
                });

            List<CycleSymbols> objCycleSymbols = new List<CycleSymbols>()
            {
                new CycleSymbols(){
                    IsActive = true,
                    CycleId =1,
                    SymbolName = "Q1",
                    CycleSymbolId =1,
                    Description = "Q1",
                }
            };

            IQueryable<CycleSymbols> objCycleSymbolValue = objCycleSymbols.AsQueryable().BuildMock();

            mockCycleSymbols.Setup(p => p.GetQueryable()).Returns(objCycleSymbolValue);

            mockCycleSymbols.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<CycleSymbols, bool>>>()))
                .ReturnsAsync(new CycleSymbols()
                {
                    IsActive = true,
                    CycleId = 1,
                    SymbolName = "Q1",
                    CycleSymbolId = 1,
                    Description = "Q1",
                });

            // Mock Teams
            List<Teams> objTeams = new List<Teams>()
            {
                new Teams(){
                    IsActive = true,
                   TeamHead = 620,
                   TeamId = 1,
                   TeamName = "Test",
                   Colorcode = "abc",
                   BackGroundColorCode = "abc",
                   LogoImagePath = "www.images.com",
                   ParentId = 0,
                   LogoName = "abc",
                    UpdatedBy = 1,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = 1,
                    UpdatedOn = DateTime.UtcNow,
                    Description = "Q1",
                }
            };

            IQueryable<Teams> objTeamsValue = objTeams.AsQueryable().BuildMock();

            mockTeams.Setup(p => p.GetQueryable()).Returns(objTeamsValue);

            mockTeams.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<Teams, bool>>>()))
                .ReturnsAsync(new Teams()
                {
                    IsActive = true,
                    TeamHead = 620,
                    TeamId = 1,
                    TeamName = "Test",
                    Colorcode = "abc",
                    BackGroundColorCode = "abc",
                    LogoImagePath = "www.images.com",
                    ParentId = 0,
                    LogoName = "abc",
                    UpdatedBy = 1,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = 1,
                    UpdatedOn = DateTime.UtcNow,
                    Description = "Q1",
                });


            List<GoalObjective> objGoalValue = new List<GoalObjective>()
            {
                new GoalObjective(){
                    EmployeeId = 1, GoalNatureId = 1, GoalObjectiveId = 1, GoalStatusId =2,
                    IsActive = true,IsPrivate = false,ImportedId = 1, GoalTypeId = 1,
                    IsCoachCreation = false, LinkedObjectiveId = 1, ObjectiveCycleId = 1,
                    ObjectiveDescription = "test", ObjectiveName = "test", Year = 2022,TeamId =1,
                    Owner = 1,GoalKey = listGoalKey,
                    EndDate = DateTime.UtcNow,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy =1,
                    ImportedType=1,
                    Progress =1,
                    Score=1,
                    Sequence =1,
                    Source =1,
                    StartDate = DateTime.UtcNow,
                    UpdatedBy =1,
                    UpdatedOn = DateTime.UtcNow
                }
            };

            IQueryable<GoalObjective> obj = objGoalValue.AsQueryable().BuildMock();

            mockGoalObjective.Setup(p => p.GetQueryable()).Returns(obj);

            mockGoalObjective.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<GoalObjective, bool>>>()))
                .ReturnsAsync(new GoalObjective()
                {
                    EmployeeId = 11,
                    GoalNatureId = 1,
                    GoalObjectiveId = 1,
                    Year = 2022,
                    TeamId = 1,
                    Score = 1,
                    ObjectiveCycleId = 1,
                    ObjectiveName = "test"
                });

            List<GoalKey> key = new List<GoalKey>()
            {
                new GoalKey(){
                 Owner = 1,
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                ContributorValue = 1,
                CurrencyCode = "test",
                CurrencyId = 1,
                CurrentValue = 1,
                CycleId = 1,
                DueDate = DateTime.UtcNow.AddDays(10),
                EmployeeId = 1,
                GoalKeyId = 1,
                GoalObjectiveId = 1,
                GoalStatusId = 2,
                ImportedId = 1,
                ImportedType = 1,
                IsActive = true,
                KeyDescription = "test",
                KeyNotes = "test",
                KrStatusId = 2,
                MetricId = 1,
                MyScore = 1,
                Progress = 2,
                StartValue = 1,
                TeamId = 1,
                Score = 1,
                WeightId = 1,
                Source = 1,
                TargetValue = 1,
                StartDate = DateTime.UtcNow.AddDays(30),
                CreatedBy = 1,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = 1,
                UpdatedOn = DateTime.UtcNow

            }

            };


            IQueryable<GoalKey> KeyValue = key.AsQueryable().BuildMock();

            mockGoalKey.Setup(p => p.GetQueryable()).Returns(KeyValue);
        }

        [Fact]
        [Obsolete("")]
        public void ImportOkr_NotNull()
        {
            //Arrange
            UserIdentity userIdentity = new UserIdentity()
            {
                EmailId = "test@test.com",
                EmployeeCode = "1",
                EmployeeId = 1,
                FirstName = "test",
                IsActive = true,
                LastName = "test",
                OrganisationId = 1,
                ReportingTo = "2",
                RoleId = 1,
                LastLoginDateTime = DateTime.UtcNow,
                IsImpersonatedUser = true
            };
            ImportService myImportService = objImportService();
            List<ImportObjectivesRequest> importObjectivesRequests = new List<ImportObjectivesRequest>() {
                new ImportObjectivesRequest(){
                    EmployeeId =1,
                    GoalNatureId =1,
                    ImportKeyResults = new List<ImportKeyResults>(){
                        new ImportKeyResults(){
                            CurrencyCode = "1",
                            CurrencyId =1,
                            KeyDescription = "test",
                            MetricId = 1
                        }
                    },
                    ObjectiveCycleId =1,
                    ObjectiveName = "test",
                    Year = 2022
                }
            };
            //Act
            System.Threading.Tasks.Task<List<ImportObjectivesRequest>> result = myImportService.ImportOkr(importObjectivesRequests, userIdentity);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void ImportLibrary_NotNull()
        {
            //Arrange
            ImportService myImportService = objImportService();

            //Act
            System.Threading.Tasks.Task<List<OKRService.ViewModel.Response.ImportCategoryResponse>> result = myImportService.ImportLibrary();

            // Assert
            Assert.NotNull(result);
        }
        //[Fact]
        //[Obsolete("")]
        //public void ImportOkrLibrary_NotNull()
        //{
        //    //Arrange
        //    var myImportService = objImportService();

        //    //Act
        //    var result = myImportService.ImportOkrLibrary();

        //    // Assert
        //    Assert.NotNull(result);
        //}

        [Fact]
        [Obsolete("")]
        public void GetImportOkr_NotNull()
        {
            ImportOkrRequest importOkr = new ImportOkrRequest
            {
                CycleId = new List<long> { 1 },
                EmployeeId = 1,
                Search = "",
                PageIndex = 1,
                PageSize = 10
            };
            //Arrange
            ImportService myImportService = objImportService();

            //Act
            System.Threading.Tasks.Task<PageResults<OKRService.ViewModel.Response.ImportResponse>> result = myImportService.GetImportOkr(importOkr);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        [Obsolete("")]
        public void GetImportOkrWithSearch_NotNull()
        {
            ImportOkrRequest importOkr = new ImportOkrRequest
            {
                CycleId = new List<long> { 1 },
                EmployeeId = 1,
                Search = "test",
                PageIndex = 1,
                PageSize = 10
            };
            //Arrange
            ImportService myImportService = objImportService();

            //Act
            System.Threading.Tasks.Task<PageResults<OKRService.ViewModel.Response.ImportResponse>> result = myImportService.GetImportOkr(importOkr);

            // Assert
            Assert.NotNull(result);
        }

    }
}
