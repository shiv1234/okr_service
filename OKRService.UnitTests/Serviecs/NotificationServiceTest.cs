using Microsoft.Extensions.Logging;
using MockQueryable.Moq;
using Moq;
using OKRService.EF;
using OKRService.Service;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Xunit;

namespace OKRService.UnitTests.Serviecs
{
    public class NotificationServiceTest
    {
        private readonly Mock<IServicesAggregator> mockIServicesAggregator;
        private readonly Mock<ILogger<NotificationService>> mockILogger;
        private readonly Mock<ICommonService> mockICommonService;
        private readonly Mock<IKeyVaultService> mockIKeyVaultService;

        private readonly Mock<IRepositoryAsync<Employees>> mockEmployees;
        private readonly Mock<IRepositoryAsync<CycleSymbols>> mockCycleSymbols;

        private readonly Mock<IRepositoryAsync<GoalKey>> mockGoalKey;
        private readonly Mock<IRepositoryAsync<TeamCycleDetails>> mockTeamCycleDetails;
        private readonly Mock<IRepositoryAsync<GoalObjective>> mockGoalObjective;
        private readonly Mock<IDapper> mockIDapperService;


        public NotificationServiceTest()
        {
            mockEmployees = new Mock<IRepositoryAsync<Employees>>();
            mockGoalObjective = new Mock<IRepositoryAsync<GoalObjective>>();
            mockCycleSymbols = new Mock<IRepositoryAsync<CycleSymbols>>();
            mockTeamCycleDetails = new Mock<IRepositoryAsync<TeamCycleDetails>>();
            mockGoalKey = new Mock<IRepositoryAsync<GoalKey>>();

            mockIServicesAggregator = new Mock<IServicesAggregator>();
            mockILogger = new Mock<ILogger<NotificationService>>();
            mockICommonService = new Mock<ICommonService>();
            mockIKeyVaultService = new Mock<IKeyVaultService>();
            mockIDapperService = new Mock<IDapper>();

            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<Employees>())
              .Returns(mockEmployees.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalObjective>())
                .Returns(mockGoalObjective.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<CycleSymbols>())
                .Returns(mockCycleSymbols.Object);
            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<TeamCycleDetails>())
               .Returns(mockTeamCycleDetails.Object);

            mockIServicesAggregator.Setup(c => c.UnitOfWorkAsync.RepositoryAsync<GoalKey>())
              .Returns(mockGoalKey.Object);

            // Mock Common
            EmployeeResult employeeResult = new EmployeeResult()
            {
                HeaderCode = 1,
                PageIndex = 1,
                PageSize = 1,
                Results = new List<UserResponse>() {
                    new UserResponse(){
                        Designation = "test",
                        EmailId = "test@test.com",
                        EmployeeCode = "test",
                        EmployeeId =1,
                        FirstName = "test",
                        ImagePath = "test",
                        IsActive = true,
                        LastName= "test",
                        OrganisationID =1,
                        OrganisationName= "test",
                        ReportingToDesignation = "test",
                        ReportingToName = "test"
                    }
                }
            };
            mockICommonService.Setup(p => p.GetAllUserFromUsers(It.IsAny<string>()))
            .Returns(employeeResult);

            MailerTemplateRequest mailerTemplateRequest = new MailerTemplateRequest()
            {
                Body = "test",
                IsActive = true,
                Subject = "test",
                CreatedBy = 1,
                CreatedOn = DateTime.UtcNow,
                Id = 1,
                TemplateCode = "test",
                TemplateName = "test"
            };
            mockICommonService.Setup(p => p.GetMailerTemplate(It.IsAny<string>(), It.IsAny<string>()))
           .ReturnsAsync(mailerTemplateRequest);


            // Mock KeyVault
            BlobVaultResponse blobVaultResponse = new BlobVaultResponse()
            {
                BlobCdnCommonUrl = "test.test.com",
                BlobCdnUrl = "test.test.com"
            };
            mockIKeyVaultService.Setup(p => p.GetAzureBlobKeys())
            .ReturnsAsync(blobVaultResponse);

            ServiceSettingUrlResponse serviceSettingUrlResponse = new ServiceSettingUrlResponse()
            {
                AzureConnectionString = "test",
                FacebookUrl = "test",
                FrontEndUrl = "test",
                InstagramUrl = "test",
                LinkedInUrl = "test",
                NotificationBaseAddress = "test",
                OkrBaseAddress = "test",
                OkrConversationBaseAddress = "test",
                OkrUnlockTime = "test",
                ReportBaseAddress = "test",
                ResetPassUrl = "test",
                TwitterUrl = "test",
                UnlockLog = "test"
            };
            mockIKeyVaultService.Setup(p => p.GetSettingsAndUrls())
            .ReturnsAsync(serviceSettingUrlResponse);

            //Configuration
            mockIServicesAggregator.Setup(p => p.Configuration.GetSection("OkrFrontendURL:SecretLogin").Value)
                .Returns("test");

            SetUp();
        }
        [Obsolete("")]
        public NotificationService objNotificationService()
        {
            return new NotificationService(mockIServicesAggregator.Object, mockILogger.Object,
                mockICommonService.Object, mockIKeyVaultService.Object, mockIDapperService.Object);
        }
        private void SetUp()
        {
            // Mock GoalKey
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

            List<GoalKey> listGoalKey = new List<GoalKey>();
            listGoalKey.Add(objGoalKey);

            IQueryable<GoalKey> objGoalKeyValue = listGoalKey.AsQueryable().BuildMock();

            mockGoalKey.Setup(p => p.GetQueryable()).Returns(objGoalKeyValue);

            mockGoalKey.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<GoalKey, bool>>>()))
                .ReturnsAsync(new GoalKey()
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
                    GoalStatusId = 2,
                    ImportedId = 1,
                    ImportedType = 1,
                    IsActive = true,
                    KeyDescription = "test",
                    KeyNotes = "test",
                    KrStatusId = 3,
                    MetricId = 1,
                    MyScore = 1,
                    Progress = 2,
                    StartValue = 1,
                    TeamId = 1,
                    Score = 1,
                    WeightId = 1,
                    Source = 1,
                    TargetValue = 1,
                    StartDate = DateTime.UtcNow.AddDays(30)
                });

            // Mock GoalObjective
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

            // Mock Employees
            List<Employees> objEmployees = new List<Employees>()
            {
                new Employees(){
                    Designation = "test",
                    EmailId = "test@test.com",
                    EmployeeCode = "1",
                    EmployeeContactDetail = new List<EmployeeContactDetail>()
                    {
                        new EmployeeContactDetail()
                        {
                            ContactId =1,
                            CountryStdCode ="1",
                            DeskPhoneNumber = "1",
                            EmployeeId = 1,
                            LinkedInUrl = "test.test.com",
                            PhoneNumber = "1",
                            SkypeUrl = "test.test.com",
                            TwitterUrl = "test.test.com",
                        }
                    },
                    EmployeeId =1,
                    FirstName = "test",
                    IsActive = true,
                    LastName = "test",
                    Password = "test",
                    PasswordSalt = "test"
                }
            };

            IQueryable<Employees> objEmployeesValue = objEmployees.AsQueryable().BuildMock();

            mockEmployees.Setup(p => p.GetQueryable()).Returns(objEmployeesValue);

            mockEmployees.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<Employees, bool>>>()))
                .ReturnsAsync(new Employees()
                {
                    Designation = "test",
                    EmailId = "test@test.com",
                    EmployeeCode = "1",
                    EmployeeContactDetail = new List<EmployeeContactDetail>()
                    {
                        new EmployeeContactDetail()
                        {
                            ContactId =1,
                            CountryStdCode ="1",
                            DeskPhoneNumber = "1",
                            EmployeeId = 1,
                            LinkedInUrl = "test.test.com",
                            PhoneNumber = "1",
                            SkypeUrl = "test.test.com",
                            TwitterUrl = "test.test.com",
                        }
                    },
                    EmployeeId = 1,
                    FirstName = "test",
                    IsActive = true,
                    LastName = "test",
                    Password = "test",
                    PasswordSalt = "test"
                });
            // Mock CycleSymbols
            List<CycleSymbols> objCycleSymbols = new List<CycleSymbols>()
            {
                new CycleSymbols(){
                    IsActive = true,
                    CycleId=1,
                    CycleSymbolId =1,
                    Description = "test",
                    SymbolName = "test"
                }
            };

            IQueryable<CycleSymbols> objCycleSymbolsValue = objCycleSymbols.AsQueryable().BuildMock();

            mockCycleSymbols.Setup(p => p.GetQueryable()).Returns(objCycleSymbolsValue);

            mockCycleSymbols.Setup(r =>
                    r.FirstOrDefaultAsync(It.IsAny<Expression<Func<CycleSymbols, bool>>>()))
                .ReturnsAsync(new CycleSymbols()
                {
                    IsActive = true,
                    CycleId = 1,
                    CycleSymbolId = 1,
                    Description = "test",
                    SymbolName = "test"

                });
        }

        [Fact]
        [Obsolete("")]
        public void ObjContributorsNotifications_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();

            //Act
            System.Threading.Tasks.Task result = myNotificationService.ObjContributorsNotifications(string.Empty, 1,
            1, 1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void AlignObjNotifications_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();

            //Act
            System.Threading.Tasks.Task result = myNotificationService.AlignObjNotifications(string.Empty, 1,
            1, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void ALockGoalsNotifications_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();

            //Act
            System.Threading.Tasks.Task result = myNotificationService.LockGoalsNotifications(1, string.Empty);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        [Obsolete("")]
        public void BulkUnlockApproveNotificationsAndEmails_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();
            EmployeeResult users = new EmployeeResult()
            {
                HeaderCode = 1,
                PageIndex = 1,
                PageSize = 1,
                Results = new List<UserResponse>() {
                    new UserResponse(){
                        Designation = "test",
                        IsActive = true,
                        EmailId = "test@test.com",
                        EmployeeCode = "1",
                        EmployeeId =1,
                        FirstName = "test",
                        ImagePath ="test",
                        LastName ="test",
                        OrganisationID = 1,
                        OrganisationName = "test",
                        ReportingTo = "1",
                        ReportingToDesignation = "test",
                        ReportingToName = "test",
                        RoleDetails = new List<RoleDetails>(){
                            new RoleDetails(){
                                RoleId =1,
                                RoleName = "test"
                            }
                        }
                    }

                },
                TotalPages = 1,
                TotalRecords = 1
            };

            UnLockRequest item = new UnLockRequest()
            {
                Cycle = 1,
                EmployeeId = 1,
                Year = 2022
            };
            //Act
            System.Threading.Tasks.Task result = myNotificationService.BulkUnlockApproveNotificationsAndEmails(users,
                 item, string.Empty);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void DeleteContributorsByChangingType_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();
            //Act
            System.Threading.Tasks.Task result = myNotificationService.DeleteContributorsByChangingType(1,
                string.Empty, "1", 1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetGoalObjective_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();
            //Act
            GoalObjective result = myNotificationService.GetGoalObjective(1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetGoalKey_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();
            //Act
            GoalKey result = myNotificationService.GetGoalKey(1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetImportedObjective_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();
            //Act
            GoalObjective result = myNotificationService.GetImportedObjective(1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetObjective_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();
            //Act
            GoalObjective result = myNotificationService.GetObjective(1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetObjectiveParent_One()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();
            //Act
            long result = myNotificationService.GetObjectiveParent(1);

            // Assert
            Assert.Equal("1", result.ToString());
        }
        [Fact]
        [Obsolete("")]
        public void GetDeletedKey_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();
            //Act
            GoalKey result = myNotificationService.GetDeletedKey(1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void GetKeyParent_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();
            //Act
            long? result = myNotificationService.GetKeyParent(1);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void KeyContributorsNotifications_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();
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
            //Act
            System.Threading.Tasks.Task result = myNotificationService.KeyContributorsNotifications(string.Empty, 1, 1,
            1, 1, objGoalKey);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void AligningParentObjective_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();
            AddContributorRequest addContributorRequest = new AddContributorRequest()
            {
                EmployeeId = 1,
                AssignmentTypeId = 1,
                ConfidenceId = 1,
                Contributors = new List<ContributorDetails>() {
                    new ContributorDetails(){
                        TeamId =1,
                        TargetValue = 1,
                        StartValue =0,
                        StartDate = DateTime.UtcNow.AddDays(-30),
                        Score =1,
                        ObjectiveName = "test",
                        AssignmentTypeId =1,
                        CurrentValue = 1,
                        CycleId =1,
                        DueDate = DateTime.UtcNow.AddDays(30),
                        EmployeeId =1,
                        GoalStatusId =1,
                        IsTeamSelected = false,
                        KeyResult = "test",
                        KrAssignerMessage = "test",
                        KrStatusId =1,
                        Year = 2022
                    }
                },
                CurrencyId = 1,
                CurrentValue = 1,
                DueDate = DateTime.UtcNow.AddDays(30),
                GoalKeyId = 1,
                GoalObjectiveId = 1,
                GoalStatusId = 1,
                GoalTypeId = 1,
                IsSelf = false,
                KeyDescription = "test",
                KrAssignerMessage = "test",
                KrStatusId = 1,
                MetricId = 1,
                ObjectiveCycleId = 1,
                ObjectiveName = "test",
                Score = 1,
                StartDate = DateTime.UtcNow.AddDays(-30),
                StartValue = 0,
                TargetValue = 1,
                TeamId = 1
            };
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
            //Act
            System.Threading.Tasks.Task result = myNotificationService.AligningParentObjective(string.Empty, 1,
            addContributorRequest, objGoalKey);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        [Obsolete("")]
        public void DraftOkrNotifications_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();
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
                LastLoginDateTime = DateTime.UtcNow
            };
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

            List<GoalKey> listGoalKey = new List<GoalKey>();
            listGoalKey.Add(objGoalKey);
            GoalObjective goalObjective = new GoalObjective()
            {
                EmployeeId = 1,
                GoalNatureId = 1,
                GoalObjectiveId = 1,
                GoalStatusId = 2,
                IsActive = true,
                IsPrivate = false,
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
            };
            //Act
            System.Threading.Tasks.Task result = myNotificationService.DraftOkrNotifications(string.Empty,
                 userIdentity, goalObjective);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        [Obsolete("")]
        public void TeamKeyContributorsNotifications_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();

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
            //Act
            System.Threading.Tasks.Task result = myNotificationService.TeamKeyContributorsNotifications(string.Empty, 1,
            1, 1, 1, objGoalKey);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateContributorsOkrNotifications_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();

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
            List<GoalKey> listGoalKey = new List<GoalKey>();
            listGoalKey.Add(objGoalKey);
            GoalObjective goalObjective = new GoalObjective()
            {
                EmployeeId = 1,
                GoalNatureId = 1,
                GoalObjectiveId = 1,
                GoalStatusId = 2,
                IsActive = true,
                IsPrivate = false,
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
            };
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
                LastLoginDateTime = DateTime.UtcNow
            };
            //Act
            System.Threading.Tasks.Task result = myNotificationService.UpdateContributorsOkrNotifications(goalObjective,
            userIdentity, string.Empty);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateContributorsKeyNotifications_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();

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
                LastLoginDateTime = DateTime.UtcNow
            };
            //Act
            System.Threading.Tasks.Task result = myNotificationService.UpdateContributorsKeyNotifications(objGoalKey,
                userIdentity, string.Empty);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateContributorsKeyNotifications2_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();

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
            List<GoalKey> listGoalKey = new List<GoalKey>();
            listGoalKey.Add(objGoalKey);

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
                LastLoginDateTime = DateTime.UtcNow
            };
            //Act
            System.Threading.Tasks.Task result = myNotificationService.UpdateContributorsKeyNotifications2(listGoalKey,
                userIdentity, string.Empty);

            // Assert
            Assert.NotNull(result);
        }
        [Fact]
        [Obsolete("")]
        public void UpdateProgress_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();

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
            //Act
            System.Threading.Tasks.Task result = myNotificationService.UpdateProgress(1, objGoalKey,
            string.Empty, 1, 1, 2022);

            // Assert
            Assert.NotNull(result);
        }
        [Obsolete("")]
        [Fact]
        public void VirtualLinkingNotifications_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();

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
                LastLoginDateTime = DateTime.UtcNow
            };
            //Act
            System.Threading.Tasks.Task result = myNotificationService.VirtualLinkingNotifications(1, userIdentity, string.Empty);

            // Assert
            Assert.NotNull(result);
        }
        [Obsolete("")]
        [Fact]
        public void UpdateDueDateNotifications_OkrIdOne_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();

            List<DueDateResponse> dueDateResponse = new List<DueDateResponse>()
            {
               new DueDateResponse(){
                DueDate = DateTime.UtcNow,
                EmployeeId =2,
                KrId = new List<long>(){ 1 },
                OkrId = 1
               }
            };
            //Act
            System.Threading.Tasks.Task result = myNotificationService.UpdateDueDateNotifications(dueDateResponse,
            1, string.Empty, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Obsolete("")]
        [Fact]
        public void UpdateDueDateNotifications_OkrIdMinusOne_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();

            List<DueDateResponse> dueDateResponse = new List<DueDateResponse>()
            {
               new DueDateResponse(){
                DueDate = DateTime.UtcNow,
                EmployeeId =2,
                KrId = new List<long>(){ 1 },
                OkrId = -1
               }
            };
            //Act
            System.Threading.Tasks.Task result = myNotificationService.UpdateDueDateNotifications(dueDateResponse,
            1, string.Empty, 1);

            // Assert
            Assert.NotNull(result);
        }
        [Obsolete("")]
        [Fact]
        public void CoachPublicOkrNotificationsForTeamLeader_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();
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
                LastLoginDateTime = DateTime.UtcNow
            };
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
            List<GoalKey> listGoalKey = new List<GoalKey>();
            listGoalKey.Add(objGoalKey);

            GoalObjective objGoalObjectiveValue = new GoalObjective()
            {
                EmployeeId = 1,
                GoalNatureId = 1,
                GoalObjectiveId = 1,
                GoalStatusId = 2,
                IsActive = true,
                IsPrivate = false,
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
            };
            //Act
            System.Threading.Tasks.Task result = myNotificationService.CoachPublicOkrNotificationsForTeamLeader(string.Empty,
            userIdentity, objGoalObjectiveValue);

            // Assert
            Assert.NotNull(result);
        }
        [Obsolete("")]
        [Fact]
        public void TeamKeyContributorsNotifications2_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();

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
            List<GoalKey> listGoalKey = new List<GoalKey>();
            listGoalKey.Add(objGoalKey);

            List<ContributorGoalKeyMapping> contribEmployeeId = new List<ContributorGoalKeyMapping>() {
                new ContributorGoalKeyMapping(){
                    ContributorEmployeeId = 1,
                    ContributorGoalKeyId =1,
                    GoalKeyId =1,
                    GoalStatusId =1
                }
            };

            List<GoalObjective> objGoalObjectiveValue = new List<GoalObjective>() {
                new GoalObjective()
                {
                    EmployeeId = 1,
                    GoalNatureId = 1,
                    GoalObjectiveId = 1,
                    GoalStatusId = 2,
                    IsActive = true,
                    IsPrivate = false,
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
                }
            };
            //Act
            System.Threading.Tasks.Task result = myNotificationService.TeamKeyContributorsNotifications2(string.Empty, 1,
             contribEmployeeId, listGoalKey,
            listGoalKey, objGoalObjectiveValue);

            // Assert
            Assert.NotNull(result);
        }
        [Obsolete("")]
        [Fact]
        public void KeyContributorsNotifications2_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();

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
            List<GoalKey> listGoalKey = new List<GoalKey>();
            listGoalKey.Add(objGoalKey);

            List<ContributorGoalKeyMapping> contribEmployeeId = new List<ContributorGoalKeyMapping>() {
                new ContributorGoalKeyMapping(){
                    ContributorEmployeeId = 1,
                    ContributorGoalKeyId =1,
                    GoalKeyId =1,
                    GoalStatusId =1
                }
            };

            List<GoalObjective> objGoalObjectiveValue = new List<GoalObjective>() {
                new GoalObjective()
                {
                    EmployeeId = 1,
                    GoalNatureId = 1,
                    GoalObjectiveId = 1,
                    GoalStatusId = 2,
                    IsActive = true,
                    IsPrivate = false,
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
                }
            };
            //Act
            System.Threading.Tasks.Task result = myNotificationService.KeyContributorsNotifications2(string.Empty, 1,
             contribEmployeeId, listGoalKey,
            listGoalKey, objGoalObjectiveValue);

            // Assert
            Assert.NotNull(result);
        }
        [Obsolete("")]
        [Fact]
        public void MetricValueChange_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();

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

            //Act
            System.Threading.Tasks.Task result = myNotificationService.MetricValueChange(objGoalKey, string.Empty,
            1, "1", 1);

            // Assert
            Assert.NotNull(result);
        }
        [Obsolete("")]
        [Fact]
        public void MetricTypeChange_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();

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
                LastLoginDateTime = DateTime.UtcNow
            };
            List<KrContributors> listKrContributors = new List<KrContributors>() {
                new KrContributors(){
                    AssignmentTypeId = 1,
                    ConfidenceId =1,
                     ContributorValue =2,
                     CurrencyCode ="1",
                     CurrencyId =1,
                     CurrentValue =1,
                     EmployeeId =1,
                     GoalObjectiveId =1,
                     GoalId =1,
                     GoalStatusId =1,
                     ImportedId =1,
                     ImportedType =1,
                     IsActive = true,
                     KeyDescription = "test",
                     CycleId =1,
                     KeyNotes = "test",
                     KrStatusId =1,
                     MetricId =1,
                     Owner =1,
                     Progress =1,
                     Score =1,
                     Source =1,
                     TargetValue =1,
                     TeamId =1,
                     StartValue =0,
                     WeightId =1,
                     StartDate = DateTime.UtcNow.AddDays(-30),
                     DueDate = DateTime.UtcNow
                }
            };
            //Act
            System.Threading.Tasks.Task result = myNotificationService.MetricTypeChange(objGoalKey, string.Empty,
            userIdentity, listKrContributors);

            // Assert
            Assert.NotNull(result);
        }
        [Obsolete("")]
        [Fact]
        public void GetCycleDetailGoalKey_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();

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
            //Act
            System.Threading.Tasks.Task<CycleDetailRequest> result = myNotificationService.GetCycleDetailGoalKey(objGoalKey);

            // Assert
            Assert.NotNull(result);
        }
        [Obsolete("")]
        [Fact]
        public void GetCycleDetailGoalObject_NotNull()
        {
            //Arrange
            NotificationService myNotificationService = objNotificationService();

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
            List<GoalKey> listGoalKey = new List<GoalKey>();
            listGoalKey.Add(objGoalKey);
            GoalObjective goalObjective = new GoalObjective()
            {
                EmployeeId = 1,
                GoalNatureId = 1,
                GoalObjectiveId = 1,
                GoalStatusId = 2,
                IsActive = true,
                IsPrivate = false,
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
            };
            //Act
            System.Threading.Tasks.Task<CycleDetailRequest> result = myNotificationService.GetCycleDetailGoalObject(goalObjective);

            // Assert
            Assert.NotNull(result);
        }
    }
}
