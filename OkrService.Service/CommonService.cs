using Azure.Messaging.ServiceBus;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using OKRService.Common;
using OKRService.EF;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace OKRService.Service
{
    public class CommonService : BaseService, ICommonService
    {
        private readonly IRepositoryAsync<GoalObjective> goalObjectiveRepo;
        private readonly IRepositoryAsync<GoalKey> goalKeyRepo;
        private readonly IRepositoryAsync<GoalKeyAudit> goalKeyAuditRepo;
        private readonly IRepositoryAsync<ErrorLog> errorLogRepo;
        private readonly IRepositoryAsync<UnLockLog> unlockLogRepo;
        private readonly IRepositoryAsync<Constant> constantRepo;
        private readonly IRepositoryAsync<GoalKeyHistory> goalKeyHistoryRepo;
        protected readonly IDistributedCache _distributedCache;
        private readonly IRepositoryAsync<Employees> _employeeRepo;
        private readonly IRepositoryAsync<EmployeeTeamMappings> _employeeTeamMappingsRepo;
        private readonly IRepositoryAsync<Teams> _teamsRepo;
        private readonly IRepositoryAsync<ProgressAudit> ProgressAuditRepo;
        private readonly IRepositoryAsync<RecentSearchDetails> recentSearchDetailsRepo;
        private readonly IRepositoryAsync<SoTimeframe> _soTimeframe;
        private readonly IRepositoryAsync<SoDetails> _soDetails;
        protected ILogger<CommonService> Logger { get; private set; }

        private ServiceBusClient _client;

        private ServiceBusSender _clientSender;
        public IServicesAggregator _servicesAggregateService { get; set; }
        public ISystemService _systemService { get; set; }

        private readonly IRepositoryAsync<TeamCycleDetails> _teamCycleDetailsRepo;

        public CommonService(IServicesAggregator servicesAggregateService, ILogger<CommonService> _logger,
            IDistributedCache distributedCache, ISystemService systemService) : base(servicesAggregateService, _logger)
        {
            goalObjectiveRepo = UnitOfWorkAsync.RepositoryAsync<GoalObjective>();
            goalKeyRepo = UnitOfWorkAsync.RepositoryAsync<GoalKey>();
            goalKeyAuditRepo = UnitOfWorkAsync.RepositoryAsync<GoalKeyAudit>();
            errorLogRepo = UnitOfWorkAsync.RepositoryAsync<ErrorLog>();
            unlockLogRepo = UnitOfWorkAsync.RepositoryAsync<UnLockLog>();
            constantRepo = UnitOfWorkAsync.RepositoryAsync<Constant>();
            goalKeyHistoryRepo = UnitOfWorkAsync.RepositoryAsync<GoalKeyHistory>();
            _employeeRepo = UnitOfWorkAsync.RepositoryAsync<Employees>();
            _employeeTeamMappingsRepo = UnitOfWorkAsync.RepositoryAsync<EmployeeTeamMappings>();
            _teamsRepo = UnitOfWorkAsync.RepositoryAsync<Teams>();
            _distributedCache = distributedCache;
            Logger = _logger;
            ProgressAuditRepo = UnitOfWorkAsync.RepositoryAsync<ProgressAudit>();
            _servicesAggregateService = servicesAggregateService;
            _systemService = systemService;
            _teamCycleDetailsRepo = UnitOfWorkAsync.RepositoryAsync<TeamCycleDetails>();
            recentSearchDetailsRepo = UnitOfWorkAsync.RepositoryAsync<RecentSearchDetails>();
            _soTimeframe = UnitOfWorkAsync.RepositoryAsync<SoTimeframe>();
            _soDetails = UnitOfWorkAsync.RepositoryAsync<SoDetails>();
        }

        public EmployeeResult GetAllUserFromUsers(string jwtToken)
        {
            EmployeeResult employeeResponse = new EmployeeResult();
            if (jwtToken != "")
            {
                using HttpClient httpClient = GetHttpClient(jwtToken);
                using HttpResponseMessage response = httpClient.GetAsync($"api/User/GetAllusers?pageIndex=1&pageSize=9999").Result;
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = response.Content.ReadAsStringAsync().Result;
                    PayloadCustomList<PageResults<UserResponse>> user = JsonConvert.DeserializeObject<PayloadCustomList<PageResults<UserResponse>>>(apiResponse);
                    employeeResponse.Results = user.Entity.Records;

                }
            }
            return employeeResponse;
        }

        public Task<List<UserDashboardResponse>> GetAllDashboardUsers(string jwtToken, List<long> userIds)
        {
            List<UserDashboardResponse> userResponse = new List<UserDashboardResponse>();
            if (jwtToken != "")
            {
                HttpClient httpClient = GetHttpClient(jwtToken);
                HttpResponseMessage response = httpClient.PostAsJsonAsync($"api/User/GetAllDashboardUsers", userIds).Result;
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = response.Content.ReadAsStringAsync().Result;
                    PayloadCustomList<UserDashboardResponse> user = JsonConvert.DeserializeObject<PayloadCustomList<UserDashboardResponse>>(apiResponse);
                    userResponse = user.EntityList;
                }

            }
            return Task.FromResult(userResponse);
        }

        public async Task<UserIdentity> GetUserIdentity()
        {
            Logger.LogInformation("GetUserIdentity called");
            bool hasIdentity = _systemService.HttpContext.Request.Headers.TryGetValue("UserIdentity", out Microsoft.Extensions.Primitives.StringValues userIdentity);
            Logger.LogInformation("is found the user identity in  header-" + hasIdentity);

            Logger.LogInformation("Path - " + _systemService.HttpContext.Request.Path);
            Logger.LogInformation("Method - " + _systemService.HttpContext.Request.Method);

            if (!hasIdentity) return await GetUserIdentity(_systemService.UserToken);
            Logger.LogInformation("Value found the user identity in  header-" + userIdentity);
            string decryptVal = Encryption.DecryptStringAes(userIdentity, Constants.EncryptionSecretKey, Constants.EncryptionSecretIvKey);
            UserIdentity identity = JsonConvert.DeserializeObject<UserIdentity>(decryptVal);
            Logger.LogInformation("User information is received for employee id" + identity.EmployeeId);
            return await Task.FromResult(identity).ConfigureAwait(false);
        }

        public async Task<UserIdentity> GetUserIdentity(string jwtToken)
        {
            UserIdentity loginUserDetail = new UserIdentity();
            if (jwtToken != "")
            {
                using HttpClient httpClient = GetHttpClient(jwtToken);
                httpClient.BaseAddress =
                    _systemService.SystemUri(_servicesAggregateService.Configuration.GetValue<string>("OkrUser:BaseUrl"));
                using HttpResponseMessage response = await httpClient.GetAsync($"Identity");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    PayloadCustom<UserIdentity> user = JsonConvert.DeserializeObject<PayloadCustom<UserIdentity>>(apiResponse);
                    loginUserDetail = user.Entity;
                }
            }
            return loginUserDetail;
        }

        public List<CycleDetails> GetOrganisationCycleDetail(long orgId, string jwtToken)
        {
            List<CycleDetails> cycleDetails = new List<CycleDetails>();
            if (jwtToken != "")
            {
                using HttpClient httpClient = GetHttpClient(jwtToken);
                HttpResponseMessage response = httpClient.GetAsync($"api/Organisation/GetOrganisationCycleDetails?organisationId=" + orgId).Result;
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = response.Content.ReadAsStringAsync().Result;
                    PayloadCustom<OrganisationCycleDetails> organizationCycleDetails = JsonConvert.DeserializeObject<PayloadCustom<OrganisationCycleDetails>>(apiResponse);
                    cycleDetails = organizationCycleDetails.Entity.CycleDetails;
                }
            }
            return cycleDetails;
        }

        public List<ContributorsDotResponse> GetContributors(int goalType, long goalId,
            List<UserResponse> allEmployee, long organisationId)
        {
            List<GoalObjective> contributors = GetObjectiveContributor(goalType, goalId);
            string minimumOrganisationThreshold = MinimumOrganisationThreshold();
            List<ContributorsDotResponse> contributorsResponse = new List<ContributorsDotResponse>();
            if (contributors.Count > 0)
            {
                contributorsResponse = SeparationContributors_GetContributors(contributors, allEmployee, organisationId, minimumOrganisationThreshold);
            }

            return contributorsResponse;
        }

        public List<KeyContributorsResponse> GetKeyContributors(int goalType, long goalId,
            List<UserResponse> allEmployee, long organisationId)
        {
            List<KeyContributorsResponse> contributorsKey = new List<KeyContributorsResponse>();
            List<GoalKey> contributors = GetKRContributor(goalType, goalId);

            if (contributors.Count > 0)
            {
                foreach (GoalKey item in contributors)
                {
                    if (allEmployee.Any(x => x.EmployeeId == item.EmployeeId))
                    {
                        string imagePath = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.ImagePath;

                        contributorsKey.Add(new KeyContributorsResponse
                        {
                            GoalKeyId = item.GoalKeyId,
                            EmployeeId = item.EmployeeId,
                            OrganisationId = organisationId,
                            FirstName = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.FirstName,
                            LastName = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.LastName,
                            ImagePath = imagePath != null ? imagePath.Trim() : imagePath,
                            Designation = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.Designation,
                            Score = item.Score,
                            KeyDescription = item.KeyDescription,
                            Progress = item.Progress ?? 0,
                            KrUpdates = GetKrUpdates(item.GoalKeyId)
                        });
                    }
                }
            }

            return contributorsKey;
        }

        public int GetContributeKrUpdates(int goalType, long goalId)
        {
            int result = 0;
            List<GoalKey> contributors = GetKRContributor(goalType, goalId);
            foreach (GoalKey item in contributors)
            {
                result += GetKrUpdates(item.GoalKeyId);
            }

            return result;
        }

        public List<ContributorsResponse> GetObjectiveContributor(int goalType, long goalId, List<UserResponse> allEmployee)
        {
            List<ContributorsResponse> contributorsResponse = new List<ContributorsResponse>();
            List<GoalObjective> contributors = GetObjectiveContributor(goalType, goalId);

            foreach (GoalObjective item in contributors)
            {
                if (allEmployee.Any(x => x.EmployeeId == item.EmployeeId))
                {
                    string imagePath = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.ImagePath;

                    contributorsResponse.Add(new ContributorsResponse
                    {
                        EmployeeId = item.EmployeeId,
                        FirstName = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.FirstName,
                        LastName = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.LastName,
                        ImagePath = imagePath != null ? imagePath.Trim() : imagePath,
                        Designation = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.Designation,
                        AssignmentTypeId = (int)AssignmentType.WithParentObjective,
                        GoalId = item.GoalObjectiveId,
                        GoalType = goalType,
                        DueDate = item.EndDate,
                        ObjectiveName = item.GoalObjectiveId != 0 ? GetGoalObjective(item.GoalObjectiveId)?.ObjectiveName : null,
                        StartDate = item.StartDate,
                        GoalStatusId = item.GoalStatusId

                    });
                }
            }

            return contributorsResponse;
        }

        public List<GoalObjective> GetObjectiveContributor(int goalType, long goalId)
        {
            return goalObjectiveRepo.GetQueryable()
                .Where(x => x.ImportedType == goalType && x.ImportedId == goalId && x.IsActive).ToList();
        }

        public List<ContributorPdfResponse> GetObjectiveContributorForPdf(int goalType, long goalId,
            List<UserResponse> allEmployee)
        {
            List<ContributorPdfResponse> contributorsResponse = new List<ContributorPdfResponse>();
            List<GoalObjective> contributors = GetObjectiveContributor(goalType, goalId);

            foreach (GoalObjective item in contributors)
            {
                if (allEmployee.Any(x => x.EmployeeId == item.EmployeeId))
                {
                    string imagePath = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.ImagePath;
                    contributorsResponse.Add(new ContributorPdfResponse
                    {
                        FirstName = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.FirstName,
                        LastName = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.LastName,
                        ImagePath = imagePath?.Trim(),
                    });
                }
            }

            return contributorsResponse;
        }

        public async Task<List<ContributorsResponse>> GetObjectiveContributorAsync(int goalType, long goalId, List<UserResponse> allEmployee)
        {
            List<ContributorsResponse> contributorsResponse = new List<ContributorsResponse>();
            List<GoalObjective> contributors = await GetObjectiveContributorAsync(goalType, goalId);

            foreach (GoalObjective item in contributors)
            {
                List<GoalKey> keyContributors = await goalKeyRepo.GetQueryable().Where(x => x.GoalObjectiveId == item.GoalObjectiveId).ToListAsync();
                foreach (GoalKey key in keyContributors)
                {
                    if (allEmployee.Any(x => x.EmployeeId == item.EmployeeId))
                    {
                        string imagePath = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.ImagePath;

                        contributorsResponse.Add(new ContributorsResponse
                        {
                            EmployeeId = item.EmployeeId,
                            FirstName = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.FirstName,
                            LastName = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.LastName,
                            ImagePath = imagePath != null ? imagePath.Trim() : imagePath,
                            Designation = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.Designation,
                            AssignmentTypeId = (int)AssignmentType.WithParentObjective,
                            GoalId = item.GoalObjectiveId,
                            GoalType = goalType,
                            DueDate = item.EndDate,
                            ObjectiveName = item.GoalObjectiveId != 0 ? GetGoalObjective(item.GoalObjectiveId)?.ObjectiveName : null,
                            StartDate = item.StartDate,
                            GoalStatusId = item.GoalStatusId
                        });
                    }
                }
            }

            return contributorsResponse;
        }

        public async Task<List<GoalObjective>> GetObjectiveContributorAsync(int goalType, long goalId)
        {
            return await goalObjectiveRepo.GetQueryable().Where(x => x.ImportedType == goalType && x.ImportedId == goalId && x.IsActive).ToListAsync();
        }

        public List<ContributorsResponse> GetKRContributor(int goalType, long goalId, List<UserResponse> allEmployee,
            UserIdentity identity, decimal sourceTargetValue = 0)
        {
            List<ContributorsResponse> contributorsResponse = new List<ContributorsResponse>();
            List<GoalKey> contributors = GetKRContributor(goalType, goalId);
            decimal targetValue = sourceTargetValue == 0 ? 1 : sourceTargetValue;
            int index = Constants.Zero;
            long sourceKeyId = Constants.ZeroId;
            GoalKey goalKey = goalKeyRepo.FindOneAsync(x => x.GoalKeyId == goalId).Result;
            sourceKeyId = goalKey.GoalKeyId;
            if (goalKey.ImportedId > Constants.Zero)
            {
                GoalKey sourceKey = goalKeyRepo.FindOneAsync(x => x.GoalKeyId == goalKey.ImportedId).Result;
                contributors?.Insert(index, sourceKey);
                sourceKeyId = sourceKey.GoalKeyId;
                index++;
            }

            contributors?.Insert(index, goalKey);


            foreach (GoalKey item in contributors)
            {
                if (allEmployee.Any(x => x.EmployeeId == item.EmployeeId))
                {
                    string imagePath = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.ImagePath;

                    contributorsResponse.Add(new ContributorsResponse
                    {
                        GoalType = goalType,
                        GoalId = item.GoalKeyId,
                        EmployeeId = item.EmployeeId,
                        FirstName = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.FirstName,
                        LastName = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.LastName,
                        ImagePath = imagePath != null ? imagePath.Trim() : imagePath,
                        Designation = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.Designation,
                        DueDate = item.DueDate,
                        TargetValue = item.TargetValue ?? 0,
                        CurrentValue = item.CurrentValue ?? 0,
                        KeyResult = item.KeyDescription,
                        ObjectiveName = item.GoalObjectiveId != 0 ? GetGoalObjective(item.GoalObjectiveId)?.ObjectiveName : null,
                        KrStatusId = item.KrStatusId ?? 0,
                        AssignmentTypeId = item.AssignmentTypeId ?? 0,
                        StartDate = item.StartDate ?? DateTime.UtcNow,
                        GoalStatusId = item.GoalStatusId ?? 0,
                        StartValue = item.StartValue ?? 0,
                        ContributorsContribution = item.Score > 100 ? 100.00m : item.Score,
                        UpdatedOn = LatestUpdateGoalKey(item.GoalKeyId) == null ? item.CreatedOn : LatestUpdateGoalKey(item.GoalKeyId)?.UpdatedOn,
                        IsSource = item.GoalKeyId == sourceKeyId,
                        KrStatusName = item.KrStatusId == (int)KrStatus.Accepted ? Constants.Accepted : item.KrStatusId == (int)KrStatus.Declined ? Constants.Declined :
                        item.KrStatusId == (int)KrStatus.Pending ? Constants.Pending : IsSelfCreation(item) ? Constants.SelfAligned : "null",
                        MetricId = item.MetricId ?? 0,
                        CurrencyId = item.CurrencyId ?? 0
                    });
                }
            }

            List<ContributorsResponse> parent = contributorsResponse?.Where(x => x.IsSource).ToList();
            List<ContributorsResponse> owner = contributorsResponse?.Where(x => x.EmployeeId == identity.EmployeeId)?.Except(parent).ToList();
            List<ContributorsResponse> accepted = contributorsResponse?.Where(x => x.KrStatusId == (int)KrStatus.Accepted).OrderByDescending(x => x.ContributorsContribution).ThenByDescending(x => x.UpdatedOn).ToList();
            List<ContributorsResponse> excludeAcceptedDuplicates = accepted?.Except(parent).Except(owner).ToList();
            List<ContributorsResponse> pending = contributorsResponse?.Where(x => x.KrStatusId == (int)KrStatus.Pending).Except(owner).ToList();
            List<ContributorsResponse> declined = contributorsResponse?.Where(x => x.KrStatusId == (int)KrStatus.Declined).Except(owner).ToList();

            contributorsResponse = parent;
            contributorsResponse?.AddRange(owner);
            contributorsResponse?.AddRange(excludeAcceptedDuplicates);
            contributorsResponse?.AddRange(pending);
            contributorsResponse?.AddRange(declined);
            List<ContributorsResponse> distinctObjectivesContributors = contributorsResponse.GroupBy(x => x.EmployeeId).Select(x => x.FirstOrDefault()).ToList();
            contributorsResponse = distinctObjectivesContributors;
            return contributorsResponse;
        }

        public List<KrStatusContributorResponse> GetKrStatusContributor(int goalType, long goalKeyId,
            List<UserResponse> allEmployee)
        {
            List<KrStatusContributorResponse> contributorsResponse = new List<KrStatusContributorResponse>();
            List<GoalKey> contributors = GetKRContributor(goalType, goalKeyId);

            foreach (GoalKey item in contributors)
            {
                if (allEmployee.Any(x => x.EmployeeId == item.EmployeeId))
                {
                    string imagePath = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.ImagePath;

                    contributorsResponse.Add(new KrStatusContributorResponse
                    {
                        GoalKeyId = item.GoalKeyId,
                        EmployeeId = item.EmployeeId,
                        FirstName = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.FirstName,
                        LastName = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.LastName,
                        ImagePath = imagePath != null ? imagePath.Trim() : imagePath,
                        Designation = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.Designation,
                        DueDate = item.DueDate,
                        TargetValue = item.TargetValue ?? 0,
                        CurrentValue = item.CurrentValue ?? 0,
                        KeyResult = item.KeyDescription,
                        ObjectiveName = item.GoalObjectiveId != 0 ? GetGoalObjective(item.GoalObjectiveId).ObjectiveName : null,
                        KrStatusId = item.KrStatusId ?? 0,
                        AssignmentTypeId = item.AssignmentTypeId ?? 0,
                        StartDate = item.StartDate ?? DateTime.UtcNow
                    });
                }
            }

            return contributorsResponse;
        }

        public List<KrContributorResponse> GetKrContributor(int goalType, long goalKeyId, List<UserResponse> allEmployee)
        {
            List<KrContributorResponse> krContributorsResponse = new List<KrContributorResponse>();
            List<GoalKey> contributors = GetKRContributor(goalType, goalKeyId);

            foreach (GoalKey item in contributors)
            {
                if (allEmployee.Any(x => x.EmployeeId == item.EmployeeId))
                {
                    string imagePath = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.ImagePath;

                    krContributorsResponse.Add(new KrContributorResponse
                    {
                        GoalKeyId = item.GoalKeyId,
                        EmployeeId = item.EmployeeId,
                        FirstName = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.FirstName,
                        LastName = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.LastName,
                        ImagePath = imagePath != null ? imagePath.Trim() : imagePath,
                        Designation = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.Designation,
                        DueDate = item.DueDate,
                        TargetValue = item.TargetValue ?? 0,
                        CurrentValue = item.CurrentValue ?? 0,
                        KeyResult = item.KeyDescription,
                        ObjectiveName = item.GoalObjectiveId != 0 ? GetGoalObjective(item.GoalObjectiveId).ObjectiveName : null,
                        StartDate = item.StartDate ?? DateTime.UtcNow,
                        AssignmentTypeId = item.AssignmentTypeId ?? 0,
                    });
                }
            }

            return krContributorsResponse;
        }

        public GoalObjective GetGoalObjective(long GoalObjectiveId)
        {
            return goalObjectiveRepo.GetQueryable().FirstOrDefault(x => x.GoalObjectiveId == GoalObjectiveId && x.IsActive);
        }

        public List<GoalKey> GetKRContributor(int goalType, long goalId)
        {
            return goalKeyRepo.GetQueryable().Where(x => x.ImportedType == goalType && x.ImportedId == goalId && (x.IsActive ?? true)).ToList();
        }

        public List<ContributorPdfResponse> GetKRContributorForPdf(int goalType, long goalId, List<UserResponse> allEmployee)
        {
            List<ContributorPdfResponse> contributorsResponse = new List<ContributorPdfResponse>();
            List<GoalKey> contributors = GetKRContributor(goalType, goalId);

            foreach (GoalKey item in contributors)
            {
                if (allEmployee.Any(x => x.EmployeeId == item.EmployeeId))
                {
                    string imagePath = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.ImagePath;

                    contributorsResponse.Add(new ContributorPdfResponse
                    {
                        FirstName = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.FirstName,
                        LastName = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.LastName,
                        ImagePath = imagePath?.Trim()
                    });
                }
            }

            return contributorsResponse;
        }

        public async Task<List<ContributorsResponse>> GetKRContributorAsync(int goalType, long goalId,
            List<UserResponse> allEmployee, decimal sourceTargetValue = 0)
        {
            List<ContributorsResponse> contributorsResponse = new List<ContributorsResponse>();
            List<GoalKey> contributors = await GetKRContributorAsync(goalType, goalId);
            decimal targetValue = sourceTargetValue == 0 ? 1 : sourceTargetValue;
            int index = Constants.Zero;
            long sourceKeyId = Constants.ZeroId;
            GoalKey goalKey = await goalKeyRepo.FindOneAsync(x => x.GoalKeyId == goalId);
            sourceKeyId = goalKey.GoalKeyId;
            if (goalKey.ImportedId > Constants.Zero)
            {
                GoalKey sourceKey = await goalKeyRepo.FindOneAsync(x => x.GoalKeyId == goalKey.ImportedId);
                contributors?.Insert(index, sourceKey);
                sourceKeyId = sourceKey.GoalKeyId;
                index++;
            }

            contributors?.Insert(index, goalKey);

            foreach (GoalKey item in contributors)
            {
                if (allEmployee.Any(x => x.EmployeeId == item.EmployeeId))
                {
                    string imagePath = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.ImagePath;
                    contributorsResponse.Add(new ContributorsResponse
                    {
                        GoalType = goalType,
                        GoalId = item.GoalKeyId,
                        EmployeeId = item.EmployeeId,
                        FirstName = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.FirstName,
                        LastName = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.LastName,
                        ImagePath = imagePath != null ? imagePath.Trim() : imagePath,
                        Designation = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.Designation,
                        DueDate = item.DueDate,
                        TargetValue = item.TargetValue ?? 0,
                        CurrentValue = item.CurrentValue ?? 0,
                        KeyResult = item.KeyDescription,
                        ObjectiveName = item.GoalObjectiveId != 0 ? GetGoalObjective(item.GoalObjectiveId)?.ObjectiveName : null,
                        KrStatusId = item.KrStatusId ?? 0,
                        AssignmentTypeId = item.AssignmentTypeId ?? 0,
                        StartDate = item.StartDate ?? DateTime.UtcNow,
                        GoalStatusId = item.GoalStatusId ?? 0,
                        StartValue = item.StartValue ?? 0,
                        ContributorsContribution = item.Score > 100 ? 100.00m : item.Score,
                        UpdatedOn = LatestUpdateGoalKey(item.GoalKeyId) == null ? item.CreatedOn : LatestUpdateGoalKey(item.GoalKeyId)?.UpdatedOn,
                        IsSource = item.GoalKeyId == sourceKeyId
                    });
                }
            }

            return contributorsResponse;
        }

        public async Task<List<ContributorsResponse>> GetAllContributorAsync(int goalType, long goalId,
            List<UserResponse> allEmployee, UserIdentity identity, string token)
        {
            bool isExternal = false;
            List<ContributorsResponse> contributorsResponse = new List<ContributorsResponse>();
            List<GoalKey> contributors = await GetKRContributorAsync(goalType, goalId);

            int index = Constants.Zero;
            GoalKey goalKey = await goalKeyRepo.FindOneAsync(x => x.GoalKeyId == goalId);
            long sourceKeyId = goalKey.GoalKeyId;
            if (goalKey.ImportedId > Constants.Zero)
            {
                GoalKey sourceKey = await goalKeyRepo.FindOneAsync(x => x.GoalKeyId == goalKey.ImportedId);
                contributors?.Insert(index, sourceKey);
                sourceKeyId = sourceKey.GoalKeyId;
                index++;
            }

            contributors?.Insert(index, goalKey);

            foreach (GoalKey item in contributors)
            {
                if (allEmployee.Any(x => x.EmployeeId == item.EmployeeId))
                {
                    UserResponse itemUser = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId);
                    string imagePath = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.ImagePath;
                    decimal contributorContribution = item.Score > 100 ? 100.00m : item.Score < 0 ? 0.00m : item.Score;
                    decimal contributorlastLoginScore = 0.0m;
                    TeamDetails teamDetails = new TeamDetails();
                    string teamName = string.Empty;
                    if (item.TeamId > 0)
                    {
                        isExternal = item.TeamId != itemUser?.OrganisationID;
                        teamDetails = GetTeamEmployeeByTeamId(isExternal ? Convert.ToInt64(itemUser?.OrganisationID) : (item.TeamId ?? 0), token);
                        teamName = teamDetails == null ? " " : teamDetails.OrganisationName;
                    }

                    if (identity.LastLoginDateTime != null)
                    {
                        GoalKeyHistory goalKeyHistory = goalKeyHistoryRepo.GetQueryable().Where(x => x.CreatedOn <= identity.LastLoginDateTime && x.GoalKeyId == item.GoalKeyId).OrderByDescending(x => x.HistoryId).FirstOrDefault();
                        if (goalKeyHistory != null)
                            contributorlastLoginScore = goalKeyHistory.Score;
                    }

                    contributorsResponse.Add(new ContributorsResponse
                    {
                        GoalType = goalType,
                        GoalId = item.GoalKeyId,
                        EmployeeId = item.EmployeeId,
                        FirstName = itemUser?.FirstName,
                        LastName = itemUser?.LastName,
                        ImagePath = imagePath != null ? imagePath.Trim() : imagePath,
                        Designation = itemUser?.Designation,
                        DueDate = item.DueDate,
                        TargetValue = item.TargetValue ?? 0,
                        CurrentValue = item.CurrentValue ?? 0,
                        KeyResult = item.KeyDescription,
                        ObjectiveName = item.GoalObjectiveId != 0 ? GetGoalObjective(item.GoalObjectiveId)?.ObjectiveName : null,
                        KrStatusId = item.KrStatusId ?? 0,
                        AssignmentTypeId = item.AssignmentTypeId ?? 0,
                        StartDate = item.StartDate ?? DateTime.UtcNow,
                        GoalStatusId = item.GoalStatusId ?? 0,
                        StartValue = item.StartValue ?? 0,
                        ContributorsContribution = contributorContribution,
                        UpdatedOn = LatestUpdateGoalKey(item.GoalKeyId) == null ? item.CreatedOn : LatestUpdateGoalKey(item.GoalKeyId)?.UpdatedOn,
                        IsSource = item.GoalKeyId == sourceKeyId,
                        LastLoginScore = contributorContribution - contributorlastLoginScore,
                        TeamId = teamDetails == null ? 0 : teamDetails.OrganisationId,
                        TeamName = teamName,
                        IsExternal = item.TeamId != itemUser?.OrganisationID,
                        IsSelfCreation = IsSelfCreation(item),
                        ColorCode = teamDetails == null ? "null" : teamDetails.ColorCode,
                        BackGroundColorCode = teamDetails == null ? "null" : teamDetails.BackGroundColorCode,
                        MetricId = item.MetricId ?? 0,
                        CurrencyId = item.CurrencyId ?? 0,
                        KrStatusName = item.KrStatusId == (int)KrStatus.Accepted ? Constants.Accepted : item.KrStatusId == (int)KrStatus.Declined ? Constants.Declined :
                        item.KrStatusId == (int)KrStatus.Pending ? Constants.Pending : IsSelfCreation(item) ? Constants.SelfAligned : "null",
                        IsAlreadyAligned = await IsTeamKrAlreadyAligned(Convert.ToInt64(item.EmployeeId), item.Source, item.GoalKeyId)
                    });
                }
            }
            List<ContributorsResponse> parent = contributorsResponse?.Where(x => x.IsSource).ToList();
            List<ContributorsResponse> owner = contributorsResponse?.Where(x => x.EmployeeId == identity.EmployeeId)?.Except(parent).ToList();
            List<ContributorsResponse> accepted = contributorsResponse?.Where(x => x.KrStatusId == (int)KrStatus.Accepted).OrderByDescending(x => x.ContributorsContribution).ThenByDescending(x => x.UpdatedOn).ToList();
            List<ContributorsResponse> excludeAcceptedDuplicates = accepted?.Except(parent).Except(owner).ToList();
            List<ContributorsResponse> pending = contributorsResponse?.Where(x => x.KrStatusId == (int)KrStatus.Pending).Except(owner).ToList();
            List<ContributorsResponse> declined = contributorsResponse?.Where(x => x.KrStatusId == (int)KrStatus.Declined).Except(owner).ToList();

            contributorsResponse = parent;
            contributorsResponse?.AddRange(owner);
            contributorsResponse?.AddRange(excludeAcceptedDuplicates);
            contributorsResponse?.AddRange(pending);
            contributorsResponse?.AddRange(declined);
            List<ContributorsResponse> distinctObjectivesContributors = contributorsResponse.GroupBy(x => x.EmployeeId).Select(x => x.FirstOrDefault()).ToList();
            contributorsResponse = distinctObjectivesContributors;

            return contributorsResponse;
        }

        public Task<List<ContributorsResponse>> GetAllContributorAsyncDashboard(List<GoalKey> allKeyResults,
            List<GoalObjective> allGoalObjectives, List<GoalKeyResponse> allGoalKeySource, GoalKey selfKey,
            int goalType, long goalId, List<UserDashboardResponse> allEmployee, UserIdentity identity,
            string token, List<KrStatusMessageResponse> krStatusMessages, List<GoalKeyAuditDashboardResponse> allKRAudits,
            List<GoalKeyHistoryDashboardResponse> allKRHistory, List<TeamDashboardResponse> allTeams, List<EmployeeTeamMappings> employeeTeamMappings, List<RecognitionAudit> recognitionAudits = null)
        {

            bool isExternal = false;
            GoalKey sourceKey = new GoalKey();
            List<ContributorsResponse> contributorsResponse = new List<ContributorsResponse>();
            List<GoalKey> contributors = allKeyResults.Where(x => x.ImportedId == selfKey.GoalKeyId).ToList();

            int index = Constants.Zero;
            long sourceKeyId = selfKey.GoalKeyId;
            if (selfKey.ImportedId > Constants.Zero)
            {

                sourceKey = allKeyResults.FirstOrDefault(x => x.GoalKeyId == selfKey.ImportedId);
                if (sourceKey != null)
                {
                    contributors?.Insert(index, sourceKey);
                    sourceKeyId = sourceKey.GoalKeyId;
                    index++;
                }
            }
            bool coach = allGoalObjectives.FirstOrDefault(x => x.GoalObjectiveId == selfKey.GoalObjectiveId).IsCoachCreation;
            contributors?.Insert(index, selfKey);
            long sourceId = selfKey.Source == 0 ? selfKey.GoalKeyId : selfKey.Source;
            foreach (GoalKey item in contributors)
            {
                bool isSource = item.GoalKeyId == sourceKeyId;
                bool isKrOwner = item.EmployeeId == selfKey.EmployeeId;
                List<RecognitionAudit> audits = recognitionAudits?.Where(x => x.EmployeeId == item.EmployeeId && x.CreatedBy == identity.EmployeeId && (x.GoalKeyId == goalId || x.OriginalGoalKeyId == goalId || x.SourceId == sourceId)).ToList();
                UserDashboardResponse itemUser = (coach && item.GoalStatusId == (int)GoalStatus.Draft) ? allEmployee.FirstOrDefault(x => x.EmployeeId == item.Owner) : allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId);
                string imagePath = (coach && item.GoalStatusId == (int)GoalStatus.Draft) ? allEmployee.FirstOrDefault(x => x.EmployeeId == item.Owner)?.ImagePath : allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.ImagePath;
                //var contributorContribution = (item.OwnTargetValue == 0 && item.OwnStartValue == 0 && !isSource && !isKrOwner) ? 0 : KeySourceRoundOff(item.Score);
                decimal contributorContribution = KeySourceRoundOff(item.Score);
                decimal contributorlastLoginScore = 0.0m;
                TeamDashboardResponse teamDetails = new TeamDashboardResponse();
                string teamName = string.Empty;

                if (item.TeamId > 0)
                {
                    isExternal = !employeeTeamMappings.Any(x => x.TeamId == item.TeamId && x.EmployeeId == item.EmployeeId);
                    teamDetails = allTeams.FirstOrDefault(x => x.TeamId == (isExternal ? Convert.ToInt64(itemUser?.OrganisationID) : item.TeamId));
                    teamName = teamDetails == null ? " " : teamDetails.TeamName;
                }

                GoalKeyHistoryDashboardResponse goalKeyHistory = allKRHistory?.FirstOrDefault(x => x.GoalKeyId == item.GoalKeyId);
                if (goalKeyHistory != null)
                    contributorlastLoginScore = goalKeyHistory.Score;

                GoalKeyAuditDashboardResponse goalKeyAudit = allKRAudits?.FirstOrDefault(x => x.UpdatedGoalKeyId == item.GoalKeyId);

                string objectiveName = item.GoalObjectiveId != 0 ? allGoalObjectives.FirstOrDefault(x => x.GoalObjectiveId == item.GoalObjectiveId)?.ObjectiveName : null;

                bool IsAlreadyAligned = allGoalKeySource.Any(x => x.EmployeeId == Convert.ToInt64(item.EmployeeId) && (x.Source == item.Source || x.GoalKeyId == item.Source));
                decimal valueToBeAcheived;
                decimal ownerStartValue;
                decimal ownerTargetValue;
                long? sourceEmployeeId = sourceKey == null ? 0 : sourceKey.EmployeeId;
                if (item.EmployeeId == selfKey.EmployeeId || item.EmployeeId == sourceEmployeeId)
                {
                    valueToBeAcheived = item.OwnStartValue < item.OwnTargetValue ? (item.OwnTargetValue - item.OwnStartValue) : (item.OwnStartValue - item.OwnTargetValue);
                    ownerStartValue = item.OwnStartValue;
                    ownerTargetValue = item.OwnTargetValue;
                }
                else
                {
                    valueToBeAcheived = item.StartValue < item.TargetValue ? (decimal)(item.TargetValue - item.StartValue) : (decimal)(item.StartValue - item.TargetValue);
                    ownerStartValue = (decimal)item.StartValue;
                    ownerTargetValue = (decimal)item.TargetValue;
                }
                contributorsResponse.Add(new ContributorsResponse
                {
                    GoalType = goalType,
                    GoalId = item.GoalKeyId,
                    EmployeeId = (itemUser == null && item.EmployeeId == 0) ? Constants.Zero : itemUser?.EmployeeId,
                    FirstName = (itemUser == null && item.EmployeeId == 0) ? Constants.DummyUserFirstName : itemUser?.FirstName,
                    LastName = (itemUser == null && item.EmployeeId == 0) ? Constants.DummyUserLastName : itemUser?.LastName,
                    ImagePath = (itemUser == null && item.EmployeeId == 0) ? null : imagePath != null ? imagePath.Trim() : imagePath,
                    Designation = (itemUser == null && item.EmployeeId == 0) ? Constants.DummyUserDesignation : itemUser?.Designation,
                    EmailId = (itemUser == null && item.EmployeeId == 0) ? "" : itemUser?.EmailId,
                    DueDate = item.DueDate,
                    TargetValue = ownerTargetValue,
                    CurrentValue = item.CurrentValue ?? 0,
                    KeyResult = item.KeyDescription ?? string.Empty,
                    ObjectiveName = objectiveName,
                    KrStatusId = item.KrStatusId ?? 0,
                    AssignmentTypeId = item.AssignmentTypeId ?? 0,
                    StartDate = item.StartDate ?? DateTime.UtcNow,
                    GoalStatusId = item.GoalStatusId ?? 0,
                    StartValue = ownerStartValue,
                    ContributorsContribution = contributorContribution,
                    UpdatedOn = goalKeyAudit?.UpdatedOn ?? item.CreatedOn,
                    IsSource = isSource,
                    LastLoginScore = contributorContribution - contributorlastLoginScore,
                    TeamId = teamDetails == null ? 0 : teamDetails.TeamId,
                    TeamName = teamName,
                    IsExternal = (selfKey.TeamId != 0) && !employeeTeamMappings.Any(x => x.TeamId == selfKey.TeamId && x.EmployeeId == item.EmployeeId),//item.TeamId != itemUser?.OrganisationID,
                    IsSelfCreation = IsSelfCreation(item),
                    ColorCode = teamDetails == null ? "null" : teamDetails.Colorcode,
                    BackGroundColorCode = teamDetails == null ? "null" : teamDetails.BackGroundColorCode,
                    MetricId = item.MetricId ?? 0,
                    CurrencyId = item.CurrencyId ?? 0,
                    IsAlreadyAligned = IsAlreadyAligned,
                    PraiseType = (item.EmployeeId == identity.EmployeeId) ? 0 : GetPraiseType(audits, contributorContribution),
                    OwnStartValue = item.OwnStartValue,
                    OwnTargetValue = item.OwnTargetValue,
                    ValueToBeAcheived = valueToBeAcheived,
                    IsKrOwner = isKrOwner,
                    IsActive = (itemUser == null && item.EmployeeId == 0) ? false : itemUser?.IsActive,
                    MyScore = item.OwnStartValue == item.CurrentValue ? 0 : item.CurrentValue == null ? 0 : (decimal)item.CurrentValue,
                    IsGroupTarget = item.IsGroupTarget,
                    ActualContribution = item.GoalStatusId == (int)GoalStatus.Public && !selfKey.IsGroupTarget && item.GoalKeyId >= selfKey.GoalKeyId ? GetActualContribution(selfKey, item) : 0,
                    RealScore = item.GoalStatusId == (int)GoalStatus.Public && !selfKey.IsGroupTarget ? GetRealScore(item, selfKey) : 0,
                    IsAssigned = item.CreatedBy != item.EmployeeId,
                    IsAligned = item.CreatedBy == item.EmployeeId,
                    OverallScore = selfKey.GoalKeyId == item.GoalKeyId ? Convert.ToDecimal(item?.CurrentValue - item?.StartValue) : Convert.ToDecimal(item?.CurrentValue + item?.ContributorValue) - Convert.ToDecimal(item?.StartValue),
                    ConfidenceId = item.ConfidenceId
                });
            }

            List<ContributorsResponse> parent = contributorsResponse?.Where(x => x.IsSource).ToList();
            List<ContributorsResponse> owner = contributorsResponse?.Where(x => x.EmployeeId == identity.EmployeeId)?.Except(parent).ToList();
            List<ContributorsResponse> accepted = contributorsResponse?.Where(x => x.KrStatusId == (int)KrStatus.Accepted).OrderByDescending(x => x.ContributorsContribution).ThenByDescending(x => x.UpdatedOn).ToList();
            List<ContributorsResponse> excludeAcceptedDuplicates = accepted?.Except(parent).Except(owner).ToList();
            List<ContributorsResponse> pending = contributorsResponse?.Where(x => x.KrStatusId == (int)KrStatus.Pending).Except(owner).ToList();
            List<ContributorsResponse> declined = contributorsResponse?.Where(x => x.KrStatusId == (int)KrStatus.Declined).Except(owner).ToList();

            contributorsResponse = parent;
            contributorsResponse?.AddRange(owner);
            contributorsResponse?.AddRange(excludeAcceptedDuplicates);
            contributorsResponse?.AddRange(pending);
            contributorsResponse?.AddRange(declined);
            List<ContributorsResponse> distinctObjectivesContributors = contributorsResponse.GroupBy(x => x.EmployeeId).Select(x => x.FirstOrDefault()).ToList();
            contributorsResponse = distinctObjectivesContributors.OrderBy(x => x.GoalId).ToList();
            return Task.FromResult(contributorsResponse);
        }

        public async Task<List<GoalKey>> GetKRContributorAsync(int goalType, long goalId)
        {
            return await goalKeyRepo.GetQueryable().Where(x => x.ImportedType == goalType
            && x.ImportedId == goalId && (x.IsActive ?? true)).ToListAsync();
        }

        public List<ContributorsResponse> GetContributor(int goalType, long goalId, List<UserResponse> allEmployee,
            UserIdentity identity, decimal sourceTargetValue = 0)
        {
            if (goalType == (int)GoalType.GoalObjective)
                return GetObjectiveContributor(goalType, goalId, allEmployee);
            else
                return GetKRContributor(goalType, goalId, allEmployee, identity, sourceTargetValue);
        }

        public async Task<List<ContributorsResponse>> GetContributorAsync(int goalType, long goalId, List<UserResponse> allEmployee, decimal sourceTargetValue = 0)
        {
            if (goalType == (int)GoalType.GoalObjective)
            {
                return await GetObjectiveContributorAsync(goalType, goalId, allEmployee);
            }
            else
            {
                return await GetKRContributorAsync(goalType, goalId, allEmployee, sourceTargetValue);
            }
        }

        public List<ContributorPdfResponse> GetContributorForPdf(int goalType, long goalId, List<UserResponse> allEmployee)
        {
            return goalType == (int)GoalType.GoalObjective ? GetObjectiveContributorForPdf(goalType, goalId, allEmployee)
                : GetKRContributorForPdf(goalType, goalId, allEmployee);
        }

        public async Task<CycleLockDate> IsOkrLocked(DateTime startDate, DateTime dueDate,
            long empId, int cycleId, int year, string jwtToken)
        {
            OrganizationDetailsResponse getParentTeamDetails = await GetParentTeamDetails(jwtToken);
            CycleLockDate cycleLockDate = new CycleLockDate();

            DateTime goalSubmitDate = startDate.AddDays(getParentTeamDetails.PlanningPeriod);
            DateTime scoreSubmitDate = dueDate.AddDays(getParentTeamDetails.GracePeriod);

            cycleLockDate.GoalSubmitDate = goalSubmitDate.Date;
            if (goalSubmitDate.Date >= DateTime.UtcNow.Date)
            {
                cycleLockDate.IsGaolLocked = false;
            }
            else if (goalSubmitDate.Date < DateTime.UtcNow.Date)
            {
                UnLockLog data = GetApproveUnlockLog(empId, cycleId, year, 2);
                if (data != null)
                {
                    cycleLockDate.IsGaolLocked = false;
                    cycleLockDate.IsScoreLocked = false;
                }
            }
            if (scoreSubmitDate.Date >= DateTime.UtcNow.Date)
            {
                cycleLockDate.IsScoreLocked = false;
            }

            return cycleLockDate;
        }

        public async Task<CycleLockDate> IsOkrLocked(DateTime startDate, DateTime dueDate, long empId, int cycleId, int year, string jwtToken, List<UnLockLog> unLockLogs)
        {
            OrganizationDetailsResponse getParentTeamDetails = await GetParentTeamDetails(jwtToken);
            CycleLockDate cycleLockDate = new CycleLockDate();

            DateTime goalSubmitDate = startDate.AddDays(getParentTeamDetails.PlanningPeriod);
            DateTime scoreSubmitDate = dueDate.AddDays(getParentTeamDetails.GracePeriod);

            cycleLockDate.GoalSubmitDate = goalSubmitDate.Date;
            if (goalSubmitDate.Date >= DateTime.UtcNow.Date)
            {
                cycleLockDate.IsGaolLocked = false;
            }
            else if (goalSubmitDate.Date < DateTime.UtcNow.Date)
            {
                UnLockLog data = unLockLogs.FirstOrDefault(x => x.Status == 2 && x.LockedTill > DateTime.UtcNow.Date);
                if (data != null)
                {
                    cycleLockDate.IsGaolLocked = false;
                    cycleLockDate.IsScoreLocked = false;
                }
            }
            if (scoreSubmitDate.Date >= DateTime.UtcNow.Date)
            {
                cycleLockDate.IsScoreLocked = false;
            }

            return cycleLockDate;
        }

        public async Task<CycleLockDate> IsOkrOpen(long empId, int cycleId,
            List<UnLockLogResponse> unLockLogs, CycleDashboardResponse cycleDashboardResponse)
        {

            CycleLockDate cycleLockDate = new CycleLockDate();
            DateTime scoreSubmitDate = cycleDashboardResponse.CycleEndDate.AddDays(cycleDashboardResponse.GracePeriod);
            if (scoreSubmitDate.Date >= DateTime.UtcNow.Date)
            {
                cycleLockDate.IsScoreLocked = false;
            }

            return cycleLockDate;
        }

        public UnLockLog GetApproveUnlockLog(long empId, int cycleId, int year, int status)
        {
            return unlockLogRepo.GetQueryable().FirstOrDefault(x => (x.IsActive ?? true) && x.EmployeeId == empId && x.Cycle == cycleId && x.Year == year && x.Status == 2 && x.LockedTill > DateTime.UtcNow.Date);
        }

        public void SaveLog(string pageName, string functionName, string errorDetail)
        {
            ErrorLog errorLog = new ErrorLog
            {
                PageName = pageName,
                FunctionName = functionName,
                ErrorDetail = errorDetail
            };
            errorLogRepo.Add(errorLog);
            UnitOfWorkAsync.SaveChanges();
        }

        public List<PassportEmployeeResponse> GetAllPassportUsers()
        {
            List<PassportEmployeeResponse> employees = new List<PassportEmployeeResponse>();
            HttpClient httpClient = GetHttpClient(_systemService.UserToken);
            HttpResponseMessage response = httpClient.GetAsync($"api/PassportSso/GetAllPassportUsers").Result;
            if (response.IsSuccessStatusCode)
            {
                string apirResponse = response.Content.ReadAsStringAsync().Result;
                PayloadCustom<List<PassportEmployeeResponse>> passportUsers = JsonConvert.DeserializeObject<PayloadCustom<List<PassportEmployeeResponse>>>(apirResponse);
                employees = passportUsers.Entity;
            }
            return employees;
        }

        public async Task<List<GoalUnlockDate>> GetGoalLockDateAsync(long cycleId, string jwtToken = null)
        {
            List<GoalUnlockDate> goalUnlockDates = new List<GoalUnlockDate>();
            HttpClient httpClient = GetHttpClient(jwtToken);
            HttpResponseMessage response = await httpClient.GetAsync($"api/User/GoalLockDate?organisationCycleId=" + cycleId);
            if (response.IsSuccessStatusCode)
            {
                PayloadCustom<GoalUnlockDate> payload = JsonConvert.DeserializeObject<PayloadCustom<GoalUnlockDate>>(await response.Content.ReadAsStringAsync());
                goalUnlockDates = payload.EntityList;
            }

            return goalUnlockDates;
        }

        public async Task<List<FeedbackResponse>> GetAllFeedback(string jwtToken, long employeeId)
        {
            List<FeedbackResponse> feedbackResponse = new List<FeedbackResponse>();
            if (jwtToken != "")
            {
                using HttpClient httpClient = GetHttpClient(jwtToken);
                httpClient.BaseAddress = new Uri(Configuration.GetValue<string>("Feedback:BaseUrl"));
                using HttpResponseMessage response = await httpClient.GetAsync($"api/Feedback/AllFeedbackByUser?employeeId=" + employeeId, HttpCompletionOption.ResponseHeadersRead);
                string apiResponse = await response.Content.ReadAsStringAsync();
                PayloadCustom<FeedbackResponse> user = JsonConvert.DeserializeObject<PayloadCustom<FeedbackResponse>>(apiResponse);
                feedbackResponse = user.EntityList;
            }
            return feedbackResponse;
        }

        public List<long> GetAllLevelContributors(int goalType, long goalId, long empId)
        {

            List<AllLevelObjectiveResponse> allLevelObjectiveResponseList = GetObjectiveSubCascading(goalId);

            List<long> contributorsList = allLevelObjectiveResponseList.Select(x => x.EmployeeId).ToList();

            return contributorsList;
        }

        public List<KrContributors> GetAllLevelKrContributors(int goalType, long goalId, long empId)
        {
            List<AllLevelKrResponse> AllLevelKrResponseList = GetKeySubCascading(goalId);

            List<KrContributors> contributorsList = (from kr in AllLevelKrResponseList
                                                     select new KrContributors
                                                     {
                                                         EmployeeId = kr.EmployeeId.Value,
                                                         GoalId = kr.GoalId,
                                                         StartDate = kr.StartDate,
                                                         DueDate = kr.DueDate,
                                                         Owner = kr.Owner,
                                                         UpdatedOn = kr.UpdatedOn,
                                                         UpdatedBy = kr.UpdatedBy,
                                                         KeyDescription = kr.KeyDescription,
                                                         Score = kr.Score,
                                                         ImportedType = kr.ImportedType,
                                                         CreatedBy = kr.CreatedBy,
                                                         CreatedOn = kr.CreatedOn,
                                                         Progress = kr.Progress,
                                                         Source = kr.Source,
                                                         MetricId = kr.MetricId,
                                                         AssignmentTypeId = kr.AssignmentTypeId,
                                                         CurrencyId = kr.CurrencyId,
                                                         CurrentValue = kr.CurrentValue,
                                                         TargetValue = kr.TargetValue,
                                                         KrStatusId = kr.KrStatusId,
                                                         CycleId = kr.CycleId,
                                                         CurrencyCode = kr.CurrencyCode,
                                                         GoalStatusId = kr.GoalStatusId,
                                                         ContributorValue = kr.ContributorValue,
                                                         StartValue = kr.StartValue,
                                                         KeyNotes = kr.KeyNotes,
                                                         TeamId = kr.TeamId,
                                                         ImportedId = kr.ImportedId,
                                                         GoalObjectiveId = kr.GoalobjectiveId,
                                                         WeightId = kr.WeightId,
                                                         ConfidenceId = kr.ConfidenceId
                                                     }).ToList();
            return contributorsList;
        }

        public List<GoalObjective> GetObjectiveContributorDeleted(int goalType, long goalId)
        {
            return goalObjectiveRepo.GetQueryable().Where(x => x.ImportedType == goalType && x.ImportedId == goalId && !x.IsActive).ToList();
        }

        ///TODO - Obj does not have any KR status.
        public async Task<AlignStatusResponse> GetGoalObjectiveSource(long employeeId, long sourceId)
        {
            AlignStatusResponse alignStatusResponse = new AlignStatusResponse()
            {
                AlignStatus = 0,
                IsAligned = false
            };
            if (sourceId == 0)
            {
                return alignStatusResponse;
            }
            GoalObjective goalObjSource = await goalObjectiveRepo.GetQueryable().FirstOrDefaultAsync(x => x.ImportedType != 2 && x.EmployeeId == employeeId && x.IsActive && (x.Source == sourceId || x.GoalObjectiveId == sourceId));
            if (goalObjSource == null) return alignStatusResponse;
            alignStatusResponse.AlignStatus = (int)KrStatus.Pending;
            alignStatusResponse.IsAligned = true;

            return alignStatusResponse;
        }

        public async Task<AlignStatusResponse> GetGoalKeySource(long employeeId, long sourceId, bool isMetricChange)
        {
            AlignStatusResponse alignStatusResponse = new AlignStatusResponse()
            {
                AlignStatus = 0,
                IsAligned = false
            };
            if (sourceId == 0)
            {
                return alignStatusResponse;
            }
            if (isMetricChange)
            {
                return alignStatusResponse;
            }
            GoalKey goalKeySource = await goalKeyRepo.GetQueryable().FirstOrDefaultAsync(x => x.ImportedType != 1 && x.EmployeeId == employeeId && (x.IsActive ?? true) && (x.Source == sourceId || x.GoalKeyId == sourceId));
            if (goalKeySource == null) return alignStatusResponse;
            alignStatusResponse.AlignStatus = goalKeySource.KrStatusId ?? 0;
            alignStatusResponse.IsAligned = true;

            return alignStatusResponse;
        }

        public async Task<AlignStatusResponse> GetEmployeeViewGoalKeySource(long employeeId,
            long sourceId, List<GoalKeyResponse> allKeyResults)
        {
            AlignStatusResponse alignStatusResponse = new AlignStatusResponse()
            {
                AlignStatus = 0,
                IsAligned = false
            };
            if (sourceId == 0)
            {
                return alignStatusResponse;
            }

            GoalKeyResponse goalKeySource = allKeyResults.FirstOrDefault(x => x.ImportedType != 1 && x.EmployeeId == employeeId && (x.Source == sourceId || x.GoalKeyId == sourceId));
            if (goalKeySource == null) return alignStatusResponse;
            alignStatusResponse.AlignStatus = goalKeySource.KrStatusId ?? 0;
            alignStatusResponse.IsAligned = true;

            return alignStatusResponse;
        }

        public async Task<int> GetStatusType(long employeeId, long sourceId, List<GoalKey> allKeyResults)
        {
            GoalKey goalKeySource = allKeyResults.FirstOrDefault(x => x.ImportedType != 1 && x.EmployeeId == employeeId && (x.IsActive ?? true) && (x.Source == sourceId || x.GoalKeyId == sourceId));
            int statusType = goalKeySource == null ? 0 : goalKeySource.KrStatusId == (int)KrStatus.Pending ? 1 : goalKeySource.KrStatusId == (int)KrStatus.Accepted ? 2 : goalKeySource.KrStatusId == (int)KrStatus.Declined ? 3 : -1;
            return statusType;
        }

        public GoalKeyAudit LatestUpdateGoalKey(long goalKeyId)
        {
            return goalKeyAuditRepo.GetQueryable().OrderByDescending(x => x.UpdatedOn).FirstOrDefault(x => x.UpdatedGoalKeyId == goalKeyId);
        }

        public string MinimumOrganisationThreshold()
        {
            string result = "";
            result = constantRepo.GetQueryable().FirstOrDefault(x => x.ConstantName == Constants.MinimumOrganisationalThreshold && (x.IsActive ?? true)).ConstantValue;
            return result;
        }

        public DateTime DeltaProgressLastDay()
        {
            DateTime deltaDay = new DateTime();
            string result = constantRepo.GetQueryable().FirstOrDefault(x => x.ConstantName == Constants.DeltaDays && (x.IsActive ?? true))?.ConstantValue;
            int data = Convert.ToInt32(result ?? "7");
            deltaDay = DateTime.UtcNow.AddDays(-data).Date;
            return deltaDay;
        }
        public DateTime DeltaProgressLastDay(string timeValue)
        {
            DateTime deltaDay = new DateTime();
            int data = Convert.ToInt32(timeValue ?? "7");
            deltaDay = DateTime.UtcNow.AddDays(-data).Date;
            return deltaDay;
        }

        public int GetKrUpdates(long GoalKeyId)
        {
            return goalKeyAuditRepo.GetQueryable().Count(x => x.UpdatedGoalKeyId == GoalKeyId
            && x.UpdatedColumn == Constants.Score);
        }

        public long GetGoalkeyId(long goalobjective)
        {
            long goalKeyId = 0;
            GoalKey result = goalKeyRepo.GetQueryable().FirstOrDefault(x => x.GoalObjectiveId == goalobjective);
            if (result != null)
                goalKeyId = result.GoalKeyId;

            return goalKeyId;
        }

        public int GetKrCount(long goalObjectiveId)
        {
            int result = 0;
            result = goalKeyRepo.GetQueryable().Count(x => x.GoalObjectiveId == goalObjectiveId);
            return result;
        }

        public int GetObjCount(long goalObjectiveId)
        {
            int result = 0;
            result = goalObjectiveRepo.GetQueryable().Count(x => x.GoalObjectiveId == goalObjectiveId);
            return result;
        }

        public DateTime GetDueDate(long goalkeyId)
        {
            return goalKeyRepo.GetQueryable().FirstOrDefault(x => x.GoalKeyId == goalkeyId).DueDate;
        }

        public async Task<OrganisationCycleResponse> GetCurrentCycleAsync(long orgId, string jwtToken = null)
        {
            OrganisationCycleResponse currentCycle = new OrganisationCycleResponse();
            HttpClient httpClient = GetHttpClient(jwtToken);
            httpClient.BaseAddress = new Uri(Configuration.GetValue<string>("OkrUser:BaseUrl"));
            HttpResponseMessage response = await httpClient.GetAsync($"cycles/currentcycle");
            if (response.IsSuccessStatusCode)
            {
                PayloadCustom<OrganisationCycleResponse> payload = JsonConvert.DeserializeObject<PayloadCustom<OrganisationCycleResponse>>(await response.Content.ReadAsStringAsync());
                currentCycle = payload.Entity;
            }

            return currentCycle;
        }

        public async Task<OrganisationCycleResponse> GetCurrentCycleAsync(long orgId)
        {
            Logger.LogInformation("GetCurrentCycleAsync called");
            bool hasCurrentCycle = _systemService.HttpContext.Request.Headers.TryGetValue("CurrentCycle", out Microsoft.Extensions.Primitives.StringValues currentCycle);
            Logger.LogInformation("is found the current cycle in  header-" + hasCurrentCycle);

            Logger.LogInformation("Path - " + _systemService.HttpContext.Request.Path);
            Logger.LogInformation("Method - " + _systemService.HttpContext.Request.Method);

            if (!hasCurrentCycle) return await GetCurrentCycleAsync(orgId, _systemService.UserToken);
            Logger.LogInformation("Value found the current cycle in  header-" + currentCycle);
            string decryptVal = Encryption.DecryptStringAes(currentCycle, Constants.EncryptionSecretKey, Constants.EncryptionSecretIvKey);
            OrganisationCycleResponse cycle = JsonConvert.DeserializeObject<OrganisationCycleResponse>(decryptVal);
            Logger.LogInformation("Cycle Detail is received for org id" + orgId);
            return await Task.FromResult(cycle).ConfigureAwait(false);
        }

        public long GetSourceId(long importedId, int importedType)
        {
            long sourceGoalId = new long();

            if (importedType == (int)GoalRequest.KeyImportedType)
            {
                do
                {
                    GoalKey goalKeyDetails = GetGoalKeyDetails(importedId);
                    if (goalKeyDetails == null)
                        break;

                    importedId = goalKeyDetails.ImportedId ?? 0;
                    sourceGoalId = goalKeyDetails.GoalKeyId;

                }
                while (importedId != 0);
            }
            else
            {
                do
                {
                    GoalObjective goalObjectiveDetails = GetGoalObjective(importedId);
                    if (goalObjectiveDetails == null)
                        break;

                    importedId = goalObjectiveDetails.ImportedId;
                    sourceGoalId = goalObjectiveDetails.GoalObjectiveId;

                }
                while (importedId != 0);
            }

            return sourceGoalId;

        }

        public GoalKey GetGoalKeyDetails(long goalKeyId)
        {
            return goalKeyRepo.GetQueryable().FirstOrDefault(x => x.GoalKeyId == goalKeyId && (x.IsActive ?? true));
        }

        public TeamDetails GetTeamEmployeeByTeamId(long teamId, string jwtToken)
        {

            TeamDetails teamDetails = new TeamDetails();
            HttpClient httpClient = GetHttpClient(jwtToken);
            httpClient.BaseAddress = _systemService.SystemUri(_servicesAggregateService.Configuration
                .GetValue<string>("OkrUser:BaseUrl"));
            HttpResponseMessage response = httpClient.GetAsync($"teams/teamdetails/" + teamId).Result;
            if (response.IsSuccessStatusCode)
            {
                PayloadCustom<TeamDetails> payload = JsonConvert.DeserializeObject<PayloadCustom<TeamDetails>>(response.Content.ReadAsStringAsync().Result);
                teamDetails = payload.Entity;
            }

            return teamDetails;
        }

        public async Task<List<TeamDetails>> GetTeamEmployeesOld()
        {
            List<TeamDetails> teamDetails = new List<TeamDetails>();
            HttpClient httpClient = GetHttpClient(_systemService.UserToken);
            string cacheKey = _systemService.TenantId + Constants.TeamsDetails;
            string serializedList;
            byte[] redisList = await _distributedCache.GetAsync(cacheKey);
            if (redisList != null)
            {
                serializedList = Encoding.UTF8.GetString(redisList);
                List<TeamDetails> resDeserializeObject = JsonConvert.DeserializeObject<List<TeamDetails>>(serializedList);
                teamDetails = resDeserializeObject;
            }
            else
            {
                HttpResponseMessage response = await httpClient.GetAsync($"api/Organisation/TeamEmployeesDetails");
                if (!response.IsSuccessStatusCode) return teamDetails;
                PayloadCustom<TeamDetails> payload = JsonConvert.DeserializeObject<PayloadCustom<TeamDetails>>(await response.Content.ReadAsStringAsync());
                teamDetails = payload.EntityList;

                serializedList = JsonConvert.SerializeObject(teamDetails);
                redisList = Encoding.UTF8.GetBytes(serializedList);
                DistributedCacheEntryOptions options = new DistributedCacheEntryOptions().SetAbsoluteExpiration(DateTime.Now.AddMinutes(Configuration.GetValue<int>("Redis:ExpiryTime")))
                    .SetSlidingExpiration(TimeSpan.FromMinutes(Configuration.GetValue<int>("Redis:SlidingExpireTime")));
                await _distributedCache.SetAsync(cacheKey, redisList, options);
            }

            return teamDetails;
        }

        public async Task<TeamDetailsWithAllUsersMap> GetTeamEmployeesMap(AllTeamsWithUserRequest allUserMapRequest)
        {
            TeamDetailsWithAllUsersMap teamDetails = new TeamDetailsWithAllUsersMap();
            HttpClient httpClient = GetHttpClient(_systemService.UserToken);
            HttpResponseMessage response = await httpClient.PostAsJsonAsync($"api/Organisation/TeamEmployeesDetailsMap", allUserMapRequest);
            if (!response.IsSuccessStatusCode) return teamDetails;
            PayloadCustom<TeamDetailsWithAllUsersMap> payload = JsonConvert.DeserializeObject<PayloadCustom<TeamDetailsWithAllUsersMap>>(await response.Content.ReadAsStringAsync());
            teamDetails = payload.Entity;
            return teamDetails;
        }

        public async Task<List<TeamDetailsDashboard>> GetAllTeamsByIds(List<long> teamIds)
        {

            List<long> id = teamIds.Where(x => x > 0).ToList();
            List<TeamDetailsDashboard> teamDetails = new List<TeamDetailsDashboard>();
            string cacheKey = _systemService.TenantId + Constants.TeamsDetails;
            string serializedList;
            byte[] redisList = await _distributedCache.GetAsync(cacheKey);
            if (redisList != null)
            {
                serializedList = Encoding.UTF8.GetString(redisList);
                List<TeamDetailsDashboard> resDeserializeObject = JsonConvert.DeserializeObject<List<TeamDetailsDashboard>>(serializedList);
                teamDetails = resDeserializeObject.Where(x => id.Contains(x.TeamId)).ToList();

            }
            else
            {
                PayloadCustom<TeamDetailsDashboard> payload = new PayloadCustom<TeamDetailsDashboard>();
                HttpClient httpClient = GetHttpClient(_systemService.UserToken);
                httpClient.BaseAddress = new Uri(Configuration.GetValue<string>("OkrUser:BaseUrl"));
                HttpResponseMessage response = await httpClient.PostAsJsonAsync($"teams/AllTeamByIds", id);
                if (!response.IsSuccessStatusCode) return payload.EntityList;
                payload = JsonConvert.DeserializeObject<PayloadCustom<TeamDetailsDashboard>>(await response.Content.ReadAsStringAsync());
                teamDetails = payload.EntityList;
            }

            return teamDetails;
        }

        public async Task<OkrStatusMasterDetails> GetAllOkrFiltersAsync(long orgId, string jwtToken = null)
        {
            OkrStatusMasterDetails okrStatus = new OkrStatusMasterDetails();
            HttpClient httpClient = GetHttpClient(jwtToken);
            string cacheKey = _systemService.TenantId + Constants.OkrFilters + orgId;
            string serializedList;
            byte[] redisList = await _distributedCache.GetAsync(cacheKey);
            if (redisList != null)
            {
                serializedList = Encoding.UTF8.GetString(redisList);
                OkrStatusMasterDetails resDeserializeObject = JsonConvert.DeserializeObject<OkrStatusMasterDetails>(serializedList);
                okrStatus = resDeserializeObject;
            }
            else
            {
                HttpResponseMessage response = await httpClient.GetAsync($"api/Master/GetAllOkrFilters?organisationId=" + orgId);
                if (response.IsSuccessStatusCode)
                {
                    PayloadCustom<OkrStatusMasterDetails> payload = JsonConvert.DeserializeObject<PayloadCustom<OkrStatusMasterDetails>>(await response.Content.ReadAsStringAsync());
                    okrStatus = payload.Entity;

                    serializedList = JsonConvert.SerializeObject(payload.Entity);
                    redisList = Encoding.UTF8.GetBytes(serializedList);
                    DistributedCacheEntryOptions options = new DistributedCacheEntryOptions().SetAbsoluteExpiration(DateTime.Now.AddMinutes(Configuration.GetValue<int>("Redis:ExpiryTime")))
                        .SetSlidingExpiration(TimeSpan.FromMinutes(Configuration.GetValue<int>("Redis:SlidingExpireTime")));
                    await _distributedCache.SetAsync(cacheKey, redisList, options);
                }

            }
            return okrStatus;
        }

        public async Task<List<LeaderDetailsResponse>> SearchUserAsync(string finder, string jwtToken = null)
        {
            List<LeaderDetailsResponse> okrStatus = new List<LeaderDetailsResponse>();
            HttpClient httpClient = GetHttpClient(jwtToken);
            HttpResponseMessage response = await httpClient.GetAsync($"api/User/Search?finder=" + finder + "&page=" + 1 + "&pagesize=" + 99999);
            if (response.IsSuccessStatusCode)
            {
                PayloadCustomGenric<LeaderDetailsResponse> payload = JsonConvert.DeserializeObject<PayloadCustomGenric<LeaderDetailsResponse>>(await response.Content.ReadAsStringAsync());
                okrStatus = payload.EntityList;
            }

            return okrStatus;
        }

        public async Task<List<TeamHeadDetails>> GetLeaderOrganizationsAsync(int goalType, string jwtToken = null, long empId = 0, bool isCoach = false)
        {
            List<TeamHeadDetails> headOrganization = new List<TeamHeadDetails>();
            HttpClient httpClient = GetHttpClient(jwtToken);
            httpClient.BaseAddress = new Uri(Configuration.GetValue<string>("OkrUser:BaseUrl"));
            HttpResponseMessage response = await httpClient.GetAsync($"teams/teamdetails?goalType=" + goalType + "&empId=" + empId + "&isCoach=" + isCoach);
            if (response.IsSuccessStatusCode)
            {
                PayloadCustom<TeamHeadDetails> payload = JsonConvert.DeserializeObject<PayloadCustom<TeamHeadDetails>>(await response.Content.ReadAsStringAsync());
                headOrganization = payload.EntityList;
            }

            return headOrganization;
        }

        public async Task<string> GetBase64ImagePath(string imagePath)
        {
            string strBase64 = "";
            if (!string.IsNullOrEmpty(imagePath))
            {
                HttpClient httpClient = new HttpClient();
                Uri url = new Uri(imagePath);
                byte[] bytes = await httpClient.GetByteArrayAsync(url);
                strBase64 = "data:image/png;base64," + Convert.ToBase64String(bytes);

            }

            return strBase64;

        }

        public int GetProgressIdWithFormula(DateTime dueDate, DateTime cycleStartDate, DateTime cycleEndDate, decimal score, long cycleDurationId)
        {

            decimal timeLeft = Math.Round(((decimal)(dueDate - DateTime.UtcNow).TotalDays / (decimal)(cycleEndDate - cycleStartDate).TotalDays) * 100);

            timeLeft = Math.Sign(timeLeft) == -1 ? 0 : timeLeft;
            decimal deviation = (100 - Math.Round(score)) - timeLeft;

            int progress = (int)ProgressMaster.NotStarted;
            if (Math.Round(score) <= 0) return progress;
            if (deviation >= 20 && deviation <= 30)
            {
                progress = (int)ProgressMaster.Lagging;
            }
            else if (deviation > 30)
            {
                progress = (int)ProgressMaster.AtRisk;
            }
            else if (deviation < 20)
            {
                progress = (int)ProgressMaster.OnTrack;
            }
            return progress;
        }

        public async Task<AllOkrMasterData> GetAllOkrMasterData(string jwtToken)
        {
            AllOkrMasterData metricResponse = new AllOkrMasterData();
            if (jwtToken != "")
            {
                using HttpClient httpClient = GetHttpClient(jwtToken);
                using HttpResponseMessage response = await httpClient.PostAsync($"api/Master/OkrMasterData", new StringContent(""));
                string apiResponse = await response.Content.ReadAsStringAsync();
                PayloadCustom<AllOkrMasterData> okrMasterCustom = JsonConvert.DeserializeObject<PayloadCustom<AllOkrMasterData>>(apiResponse);
                metricResponse = okrMasterCustom.Entity;
            }
            return metricResponse;
        }

        public List<KrContributors> GetAllLevelTeamKrContributors(int goalType, long goalId, long empId, long teamId)
        {
            List<KrContributors> contributorsList = new List<KrContributors>();
            using (System.Data.Common.DbCommand command = DBContext.Database.GetDbConnection().CreateCommand())
            {
                command.CommandText = "EXEC sp_GetAllLevelContributors_WithTeam " + goalType + "," + goalId + "," + empId + "," + teamId;
                command.CommandType = CommandType.Text;
                DBContext.Database.OpenConnection();
                System.Data.Common.DbDataReader dataReader = command.ExecuteReader();

                while (dataReader.Read())
                {
                    KrContributors krContributors = new KrContributors
                    {
                        EmployeeId = Convert.ToInt64(dataReader["EmployeeId"].ToString()),
                        GoalId = Convert.ToInt64(dataReader["GoalId"].ToString())
                    };
                    contributorsList.Add(krContributors);
                }
                DBContext.Database.CloseConnection();
            }

            return contributorsList;
        }

        public List<long> GetAllLevelTeamContributors(int goalType, long goalId, long empId, long teamId)
        {
            List<long> contributorsList = new List<long>();
            using (System.Data.Common.DbCommand command = DBContext.Database.GetDbConnection().CreateCommand())
            {
                command.CommandText = "EXEC sp_GetAllLevelContributors_WithTeam " + goalType + "," + goalId + "," + empId + "," + teamId;
                command.CommandType = CommandType.Text;
                DBContext.Database.OpenConnection();
                System.Data.Common.DbDataReader dataReader = command.ExecuteReader();

                while (dataReader.Read())
                {
                    long employeeId = Convert.ToInt64(dataReader["EmployeeId"].ToString());
                    contributorsList.Add(employeeId);
                }
                DBContext.Database.CloseConnection();
            }

            return contributorsList;
        }

        public List<AllLevelObjectiveResponse> GetObjectiveSubCascading(long goalKeyId)
        {
            List<AllLevelObjectiveResponse> cteList = new List<AllLevelObjectiveResponse>();
            List<AllLevelObjectiveResponse> matches = new List<AllLevelObjectiveResponse>();

            List<GoalObjective> goalDetails = goalObjectiveRepo.GetQueryable().AsNoTracking().Where(x => x.GoalObjectiveId == goalKeyId && x.IsActive).ToList();
            if (goalDetails.Count > 0)
            {
                foreach (GoalObjective itemResult in goalDetails)
                {
                    AllLevelObjectiveResponse goalKey = new AllLevelObjectiveResponse
                    {

                        GoalId = itemResult.GoalObjectiveId,
                        EmployeeId = itemResult.EmployeeId,
                        GoalImportedId = itemResult.ImportedId,
                        ObjLevel = 0,
                        ObjectiveName = itemResult.ObjectiveName,
                        ObjectiveDescription = itemResult.ObjectiveDescription,
                        Score = itemResult.Score,
                        Progress = itemResult.Progress,
                        StartDate = itemResult.StartDate,
                        EndDate = itemResult.EndDate,
                        Owner = itemResult.Owner,
                        LinkedObjectiveId = itemResult.LinkedObjectiveId,
                        UpdatedOn = itemResult.UpdatedOn,
                        UpdatedBy = itemResult.UpdatedBy,
                        ImportedType = itemResult.ImportedType,
                        IsActive = itemResult.IsActive,
                        ObjectiveCycleId = itemResult.ObjectiveCycleId,
                        CreatedBy = itemResult.CreatedBy,
                        CreatedOn = itemResult.CreatedOn,
                        Year = itemResult.Year,
                        Source = itemResult.Source,
                        Sequence = itemResult.Sequence,
                        GoalStatusId = itemResult.GoalStatusId,
                        GoalTypeId = itemResult.GoalTypeId,
                        TeamId = itemResult.TeamId,
                        IsCoachCreation = itemResult.IsCoachCreation,
                        ImportedId = itemResult.ImportedId
                    };
                    matches.Add(goalKey);
                }
            }

            if (matches.Any())
            {
                cteList.AddRange(ObjectiveTraverseSubs(matches));
            }

            return cteList;
        }

        public List<AllLevelObjectiveResponse> ObjectiveTraverseSubs(List<AllLevelObjectiveResponse> resultSet)
        {
            int objLevelCount = 1;
            List<AllLevelObjectiveResponse> compList = new List<AllLevelObjectiveResponse>();

            compList.AddRange(resultSet);

            List<AllLevelObjectiveResponse> childrenList = new List<AllLevelObjectiveResponse>();
            for (int i = 0; i < resultSet.Count; i++)
            {
                ////Get all subCompList of each                 

                List<GoalObjective> goalDetails = goalObjectiveRepo.GetQueryable().AsNoTracking().Where(x => x.ImportedId == resultSet[i].GoalId && x.IsActive).ToList();

                if (goalDetails.Count > 0)
                {
                    foreach (GoalObjective itemResult in goalDetails)
                    {
                        AllLevelObjectiveResponse goalKey = new AllLevelObjectiveResponse
                        {
                            GoalId = itemResult.GoalObjectiveId,
                            EmployeeId = itemResult.EmployeeId,
                            GoalImportedId = itemResult.ImportedId,
                            ObjLevel = objLevelCount,
                            ObjectiveName = itemResult.ObjectiveName,
                            ObjectiveDescription = itemResult.ObjectiveDescription,
                            Score = itemResult.Score,
                            Progress = itemResult.Progress,
                            StartDate = itemResult.StartDate,
                            EndDate = itemResult.EndDate,
                            Owner = itemResult.Owner,
                            LinkedObjectiveId = itemResult.LinkedObjectiveId,
                            UpdatedOn = itemResult.UpdatedOn,
                            UpdatedBy = itemResult.UpdatedBy,
                            ImportedType = itemResult.ImportedType,
                            IsActive = itemResult.IsActive,
                            ObjectiveCycleId = itemResult.ObjectiveCycleId,
                            CreatedBy = itemResult.CreatedBy,
                            CreatedOn = itemResult.CreatedOn,
                            Year = itemResult.Year,
                            Source = itemResult.Source,
                            Sequence = itemResult.Sequence,
                            GoalStatusId = itemResult.GoalStatusId,
                            GoalTypeId = itemResult.GoalTypeId,
                            TeamId = itemResult.TeamId,
                            IsCoachCreation = itemResult.IsCoachCreation,
                            ImportedId = itemResult.ImportedId

                        };
                        childrenList.Add(goalKey);
                    }
                }

                if (childrenList.Any())
                {
                    objLevelCount = objLevelCount + 1;
                    compList.AddRange(ObjectiveTraverseSubs(childrenList));
                }
            }

            return compList;
        }

        public List<AllLevelKrResponse> GetKeySubCascading(long goalKeyId)
        {
            List<AllLevelKrResponse> cteList = new List<AllLevelKrResponse>();
            List<AllLevelKrResponse> matches = new List<AllLevelKrResponse>();

            List<GoalKey> goalDetails = goalKeyRepo.GetQueryable().AsTracking().Where(x => x.GoalKeyId == goalKeyId && (x.IsActive ?? true)).ToList();
            if (goalDetails.Count > 0)
            {
                foreach (GoalKey itemResult in goalDetails)
                {
                    AllLevelKrResponse goalKey = new AllLevelKrResponse
                    {

                        GoalId = itemResult.GoalKeyId,
                        EmployeeId = itemResult.EmployeeId,
                        GoalImportedId = itemResult.ImportedId ?? 0,
                        ObjLevel = 0,
                        StartDate = itemResult.StartDate ?? DateTime.UtcNow,
                        DueDate = itemResult.DueDate,
                        Owner = itemResult.Owner ?? 0,
                        GoalobjectiveId = itemResult.GoalObjectiveId,
                        UpdatedOn = itemResult.UpdatedOn,
                        UpdatedBy = itemResult.UpdatedBy,
                        KeyDescription = itemResult.KeyDescription,
                        Score = itemResult.Score,
                        ImportedType = itemResult.ImportedType ?? 0,
                        CreatedBy = itemResult.CreatedBy,
                        CreatedOn = itemResult.CreatedOn,
                        Progress = itemResult.Progress ?? 0,
                        Source = itemResult.Source,
                        MetricId = itemResult.MetricId ?? 0,
                        AssignmentTypeId = itemResult.AssignmentTypeId ?? 0,
                        CurrencyId = itemResult.CurrencyId ?? 0,
                        CurrentValue = itemResult.CurrentValue ?? 0,
                        TargetValue = itemResult.TargetValue ?? 0,
                        KrStatusId = itemResult.KrStatusId ?? 0,
                        CycleId = itemResult.CycleId ?? 0,
                        CurrencyCode = itemResult.CurrencyCode,
                        GoalStatusId = itemResult.GoalStatusId ?? 0,
                        ContributorValue = itemResult.ContributorValue ?? 0,
                        StartValue = itemResult.StartValue ?? 0,
                        KeyNotes = itemResult.KeyNotes,
                        TeamId = itemResult.TeamId ?? 0,
                        ImportedId = itemResult.ImportedId ?? 0,
                        WeightId = itemResult.WeightId,
                        ConfidenceId = itemResult.ConfidenceId
                    };
                    matches.Add(goalKey);
                }
            }

            if (matches.Any())
            {
                cteList.AddRange(KrTraverseSubs(matches));
            }

            return cteList;
        }

        public List<AllLevelKrResponse> KrTraverseSubs(List<AllLevelKrResponse> resultSet)
        {
            int objLevelCount = 1;
            List<AllLevelKrResponse> compList = new List<AllLevelKrResponse>();

            compList.AddRange(resultSet);

            List<AllLevelKrResponse> childrenList = new List<AllLevelKrResponse>();
            for (int i = 0; i < resultSet.Count; i++)
            {
                ////Get all subCompList of each                 

                List<GoalKey> goalDetails = goalKeyRepo.GetQueryable().Where(x => x.ImportedId == resultSet[i].GoalId && (x.IsActive ?? true)).ToList();

                if (goalDetails.Count > 0)
                {
                    foreach (GoalKey itemResult in goalDetails)
                    {
                        AllLevelKrResponse goalKey = new AllLevelKrResponse
                        {
                            GoalId = itemResult.GoalKeyId,
                            EmployeeId = itemResult.EmployeeId,
                            GoalImportedId = itemResult.ImportedId ?? 0,
                            ObjLevel = objLevelCount,
                            StartDate = itemResult.StartDate ?? DateTime.UtcNow,
                            DueDate = itemResult.DueDate,
                            Owner = itemResult.Owner ?? 0,
                            GoalobjectiveId = itemResult.GoalObjectiveId,
                            UpdatedOn = itemResult.UpdatedOn,
                            UpdatedBy = itemResult.UpdatedBy,
                            KeyDescription = itemResult.KeyDescription,
                            Score = itemResult.Score,
                            ImportedType = itemResult.ImportedType ?? 0,
                            CreatedBy = itemResult.CreatedBy,
                            CreatedOn = itemResult.CreatedOn,
                            Progress = itemResult.Progress ?? 0,
                            Source = itemResult.Source,
                            MetricId = itemResult.MetricId ?? 0,
                            AssignmentTypeId = itemResult.AssignmentTypeId ?? 0,
                            CurrencyId = itemResult.CurrencyId ?? 0,
                            CurrentValue = itemResult.CurrentValue ?? 0,
                            TargetValue = itemResult.TargetValue ?? 0,
                            KrStatusId = itemResult.KrStatusId ?? 0,
                            CycleId = itemResult.CycleId ?? 0,
                            CurrencyCode = itemResult.CurrencyCode,
                            GoalStatusId = itemResult.GoalStatusId ?? 0,
                            ContributorValue = itemResult.ContributorValue ?? 0,
                            StartValue = itemResult.StartValue ?? 0,
                            KeyNotes = itemResult.KeyNotes,
                            TeamId = itemResult.TeamId ?? 0,
                            ImportedId = itemResult.ImportedId ?? 0,
                            WeightId = itemResult.WeightId,
                            ConfidenceId = itemResult.ConfidenceId
                        };
                        childrenList.Add(goalKey);
                    }
                }

                if (childrenList.Any())
                {
                    objLevelCount = objLevelCount + 1;
                    compList.AddRange(KrTraverseSubs(childrenList));
                }
            }

            return compList;
        }

        public List<DirectReportsDetails> GetDirectReportsById(long employeeId, string jwtToken)
        {
            List<DirectReportsDetails> reportsDetails = new List<DirectReportsDetails>();

            return reportsDetails;
        }

        public async Task<LastSevenDaysProgressResponse> GetLastSevenDaysProgressTeam(long empId, long teamId, int cycle, bool isTeamOkrDashboard, UserIdentity identity, long teamLeaderEmployeeId, bool isOwner)
        {
            LastSevenDaysProgressResponse progress = new LastSevenDaysProgressResponse();
            List<ScoringKey> result = new List<ScoringKey>();
            List<GoalKey> goalKeyDetails = new List<GoalKey>();
            List<GoalKeyHistory> goalKey = new List<GoalKeyHistory>();
            List<GoalKeyHistory> goalKeyHistory = new List<GoalKeyHistory>();
            List<GoalObjective> distinctObjectives = new List<GoalObjective>();
            decimal avgScore;
            DateTime timeDifference = DeltaProgressLastDay().Date;
            long ownerId;
            if (isTeamOkrDashboard)
            {
                goalKeyDetails = await goalKeyRepo.GetQueryable().Where(x => x.TeamId == teamId && (x.IsActive ?? true) && x.CycleId == cycle && x.ImportedId == 0 && x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public && x.CreatedOn.Date <= timeDifference.Date).ToListAsync();
                ownerId = teamLeaderEmployeeId;
            }
            else
            {
                goalKeyDetails = await goalKeyRepo.GetQueryable().Where(x => x.EmployeeId == empId && (x.IsActive ?? true) && x.CycleId == cycle && x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public && x.CreatedOn.Date <= timeDifference.Date).ToListAsync();
                ownerId = identity.EmployeeId;
            }

            foreach (GoalKey item in goalKeyDetails)
            {
                ScoringKey scoringKey = new ScoringKey();
                if (isOwner)
                {
                    goalKeyHistory = await GetLastSevenUpdateScoreGoalKeyHistoryTeam(item.GoalKeyId, ownerId, true);
                }
                else
                {
                    goalKeyHistory = await GetLastSevenUpdateScoreGoalKeyHistoryTeam(item.GoalKeyId, ownerId, false);
                }

                if (goalKeyHistory.Count > 0)
                {
                    decimal timeDifferenceScore = goalKeyHistory.First().Score; ////currentScore - goalKeyHistory.First().Score;
                    scoringKey.GoalObjectiveId = item.GoalObjectiveId;
                    scoringKey.GoalKeyId = item.GoalKeyId;
                    scoringKey.DeltaScore = timeDifferenceScore;
                    result.Add(scoringKey);
                    goalKey.Add(goalKeyHistory.First());
                }
                else
                {
                    int timeDifferenceScore = 0;
                    scoringKey.GoalObjectiveId = item.GoalObjectiveId;
                    scoringKey.GoalKeyId = item.GoalKeyId;
                    scoringKey.DeltaScore = timeDifferenceScore;
                    result.Add(scoringKey);
                }
            }

            List<ScoringKey> getKeyWithObjective = result.Where(x => x.GoalObjectiveId != 0).ToList();

            List<long> distinctObjectivesId = getKeyWithObjective.Select(x => x.GoalObjectiveId).Distinct().ToList();
            foreach (long objectives in distinctObjectivesId)
            {
                GoalObjective objectivesDetails = goalObjectiveRepo.GetQueryable().FirstOrDefault(x => x.GoalObjectiveId == objectives && x.IsActive && x.ObjectiveCycleId == cycle && x.GoalStatusId == (int)GoalStatus.Public);
                if (objectivesDetails != null)
                {
                    decimal score = getKeyWithObjective.Where(x => x.GoalObjectiveId == objectives).Sum(x => x.DeltaScore);
                    objectivesDetails.Score = score / getKeyWithObjective.Count(x => x.GoalObjectiveId == objectives);
                    distinctObjectives.Add(objectivesDetails);
                }

            }

            avgScore = distinctObjectives.Count > 0 ? distinctObjectives.Select(x => x.Score).Average() : 0;
            progress.Score = KeyScore(avgScore);
            progress.GoalProgressTime = goalKey.Count > 0 ? goalKey.OrderByDescending(x => x.CreatedOn).Select(x => x.CreatedOn).First() : (DateTime?)null;
            return progress;
        }
        public async Task<LastSevenDaysProgressResponse> GetLastSevenDaysProgress(long empId, long teamId, UserIdentity identity, long teamLeaderEmployeeId, bool isOwner, List<DeltaKeyResults> keyResults, List<DeltaGoalKeyHistory> goalKeyHistories, string deltaTimeDifference)
        {
            LastSevenDaysProgressResponse progress = new LastSevenDaysProgressResponse();
            List<ScoringKey> result = new List<ScoringKey>();
            List<DeltaKeyResults> goalKeyDetails = new List<DeltaKeyResults>();
            List<DeltaGoalKeyHistory> goalKey = new List<DeltaGoalKeyHistory>();
            List<DeltaGoalKeyHistory> goalKeyHistory = new List<DeltaGoalKeyHistory>();
            List<GoalObjective> distinctObjectives = new List<GoalObjective>();
            DateTime timeDifference = DeltaProgressLastDay(deltaTimeDifference).Date;
            long ownerId;
            if (teamId > 0)
            {
                goalKeyDetails = keyResults.Where(x => x.TeamId == teamId && x.ImportedId == 0 && x.CreatedOn.Date <= timeDifference.Date).ToList();
                ownerId = teamLeaderEmployeeId;
            }
            else
            {
                goalKeyDetails = keyResults.Where(x => x.EmployeeId == empId && x.CreatedOn.Date <= timeDifference.Date).ToList();
                ownerId = identity.EmployeeId;
            }


            foreach (DeltaKeyResults item in goalKeyDetails)
            {
                ScoringKey scoringKey = new ScoringKey();
                if (isOwner)
                {
                    goalKeyHistory = await GetLastSevenUpdateScoreGoalKeyHistory(item.GoalKeyId, ownerId, true, goalKeyHistories, timeDifference);
                }
                else
                {
                    goalKeyHistory = await GetLastSevenUpdateScoreGoalKeyHistory(item.GoalKeyId, ownerId, false, goalKeyHistories, timeDifference);
                }

                if (goalKeyHistory.Count > 0)
                {
                    decimal timeDifferenceScore = goalKeyHistory.First().Score; ////currentScore - goalKeyHistory.First().Score;
                    scoringKey.GoalObjectiveId = item.GoalObjectiveId;
                    scoringKey.GoalKeyId = item.GoalKeyId;
                    scoringKey.DeltaScore = timeDifferenceScore;
                    result.Add(scoringKey);
                    goalKey.Add(goalKeyHistory.First());
                }
                else
                {
                    int timeDifferenceScore = 0;
                    scoringKey.GoalObjectiveId = item.GoalObjectiveId;
                    scoringKey.GoalKeyId = item.GoalKeyId;
                    scoringKey.DeltaScore = timeDifferenceScore;
                    result.Add(scoringKey);
                }
            }

            progress.Score = AvgScoreForProgressCard(result);
            progress.GoalProgressTime = goalKey.Count > 0 ? goalKey.OrderByDescending(x => x.CreatedOn).Select(x => x.CreatedOn).First() : (DateTime?)null;
            return progress;
        }

        public decimal AvgScoreForProgressCard(List<ScoringKey> result)
        {
            List<GoalObjective> distinctObjectives = new List<GoalObjective>();
            List<decimal> objScore = new List<decimal>();
            List<long> distinctObjectivesId = result.Select(x => x.GoalObjectiveId).Distinct().ToList();
            foreach (long objectiveId in distinctObjectivesId)
            {
                decimal score = result.Where(x => x.GoalObjectiveId == objectiveId).Sum(x => x.DeltaScore);
                decimal avrageScore = score / result.Count(x => x.GoalObjectiveId == objectiveId);
                objScore.Add(avrageScore);
            }
            decimal avgScoreNew = objScore.Count > 0 ? objScore.Average() : 0;
            return KeyScore(avgScoreNew);
        }

        public decimal KeyScore(decimal score)
        {
            decimal keyScore = score;
            if (score < 0)
            {
                keyScore = Constants.MinScore;
            }
            else if (score > 100)
            {
                keyScore = Constants.MaxScore;
            }

            return Math.Round(keyScore, MidpointRounding.AwayFromZero);
        }

        public async Task<List<ContributorsLastSevenDaysProgressResponse>> GetContributorsLastUpdateSevenDaysTeam(long employeeId, long teamId, int cycleId, bool isTeamOkrDashboard, List<UserResponse> userResponses, UserIdentity identity, long teamLeaderEmployeeId, DateTime cycleEndDate)
        {
            List<UserResponse> allEmployee = userResponses;
            int index = Constants.Zero;
            List<ContributorsLastSevenDaysProgressResponse> contributorsKey = new List<ContributorsLastSevenDaysProgressResponse>();
            decimal avgScore;
            List<long> selfKeyResultIds = new List<long>();
            List<long?> contributorsKeyResults = new List<long?>();
            List<long> loginEmpKeyResultIds = new List<long>();
            List<GoalKey> contributingKeyResults = new List<GoalKey>();
            LastSevenDaysProgressResponse scoreDate = new LastSevenDaysProgressResponse();
            DateTime lastDeltaDate = Convert.ToDateTime(DeltaProgressLastDay().ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));
            if (isTeamOkrDashboard)
            {
                selfKeyResultIds = goalKeyRepo.GetQueryable().Where(x => x.TeamId == teamId && (x.IsActive ?? true) && x.CycleId == cycleId && x.ImportedId == 0 && x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public).Select(x => x.GoalKeyId).ToList();
                contributorsKeyResults = goalKeyRepo.GetQueryable().Where(x => (x.IsActive ?? true) && x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public && selfKeyResultIds.Contains(x.ImportedId ?? 0)).Select(x => x.EmployeeId).Distinct().ToList();
                contributorsKeyResults?.Insert(index, employeeId);
            }
            else
            {
                selfKeyResultIds = goalKeyRepo.GetQueryable().Where(x => x.EmployeeId == employeeId && (x.IsActive ?? true) && x.CycleId == cycleId && x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public).Select(x => x.GoalKeyId).ToList();
                contributorsKeyResults = goalKeyRepo.GetQueryable().Where(x => (x.IsActive ?? true) && x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public && selfKeyResultIds.Contains(x.ImportedId ?? 0)).Select(x => x.EmployeeId).Distinct().ToList();
                contributorsKeyResults?.Insert(index, employeeId);
            }

            List<long?> distinctContributorsKeyResults = contributorsKeyResults.Distinct().ToList();

            foreach (long? item in distinctContributorsKeyResults)
            {
                if (allEmployee.Any(x => x.EmployeeId == item))
                {
                    string imagePath = allEmployee.FirstOrDefault(x => x.EmployeeId == item)?.ImagePath;
                    if (isTeamOkrDashboard)
                    {
                        loginEmpKeyResultIds = goalKeyRepo.GetQueryable().Where(x => x.TeamId == teamId && (x.IsActive ?? true) && x.CycleId == cycleId && x.ImportedId == 0 && x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public).Select(x => x.GoalKeyId).ToList();
                    }
                    else
                    {
                        loginEmpKeyResultIds = goalKeyRepo.GetQueryable().Where(x => x.EmployeeId == employeeId && (x.IsActive ?? true) && x.CycleId == cycleId && x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public).Select(x => x.GoalKeyId).ToList();
                    }

                    if (item == employeeId)
                    {
                        contributingKeyResults = goalKeyRepo.GetQueryable().Where(x => x.EmployeeId == item && (x.IsActive ?? true) && x.CycleId == cycleId && x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public).ToList();
                        scoreDate = await GetLastSevenDaysProgressTeam(Convert.ToInt64(item), Constants.ZeroId, cycleId, false, identity, Constants.ZeroId, false);
                    }
                    else
                    {
                        contributingKeyResults = goalKeyRepo.GetQueryable().Where(x => x.EmployeeId == item && (x.IsActive ?? true) && x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public && loginEmpKeyResultIds.Contains(x.ImportedId ?? 0)).ToList();
                        scoreDate = await GetContributorLastSevenDaysProgressTeam(Convert.ToInt64(item), Constants.ZeroId, cycleId, false, identity, teamLeaderEmployeeId, item == identity.EmployeeId || item == teamLeaderEmployeeId, employeeId);
                    }

                    List<GoalKey> getKeyWithObjective = contributingKeyResults.Where(x => x.GoalObjectiveId != 0).ToList();
                    List<long> distinctObjectivesId = getKeyWithObjective.Select(x => x.GoalObjectiveId).Distinct().ToList();
                    List<GoalObjective> distinctObjectives = new List<GoalObjective>();
                    DateTime? lastUpdateTime = new DateTime();
                    foreach (long objectives in distinctObjectivesId)
                    {
                        GoalObjective objectivesDetails = goalObjectiveRepo.GetQueryable().FirstOrDefault(x => x.GoalObjectiveId == objectives && x.IsActive && x.ObjectiveCycleId == cycleId && x.GoalStatusId == (int)GoalStatus.Public);
                        if (objectivesDetails != null)
                        {
                            distinctObjectives.Add(objectivesDetails);
                        }
                    }

                    avgScore = distinctObjectives.Count > 0 ? distinctObjectives.Select(x => x.Score).Average() : 0;
                    lastUpdateTime = distinctObjectives.Count > 0 ? distinctObjectives.OrderByDescending(x => x.UpdatedOn).FirstOrDefault().UpdatedOn : null;

                    decimal contributorCurrentScore = KeyScore(avgScore);
                    DateTime? updateonValue = (scoreDate.GoalProgressTime ?? lastUpdateTime) < lastDeltaDate.Date ? lastDeltaDate.Date : (((scoreDate.GoalProgressTime ?? lastUpdateTime) == null && scoreDate.Score == 0) ? null : scoreDate.GoalProgressTime ?? lastUpdateTime);
                    if (updateonValue == null)
                    {
                        updateonValue = lastDeltaDate.Date;
                    }
                    contributorsKey.Add(new ContributorsLastSevenDaysProgressResponse
                    {
                        FirstName = allEmployee.FirstOrDefault(x => x.EmployeeId == item)?.FirstName,
                        LastName = allEmployee.FirstOrDefault(x => x.EmployeeId == item)?.LastName,
                        ImagePath = imagePath != null ? imagePath.Trim() : imagePath,
                        Designation = allEmployee.FirstOrDefault(x => x.EmployeeId == item)?.Designation,
                        OrganisationId = allEmployee.FirstOrDefault(x => x.EmployeeId == item)?.OrganisationID,
                        EmployeeId = allEmployee.FirstOrDefault(x => x.EmployeeId == item)?.EmployeeId,
                        ContributorsContribution = contributorCurrentScore - scoreDate.Score <= 0 ? 0 : contributorCurrentScore - scoreDate.Score,
                        UpdatedOn = updateonValue,
                        DueDate = cycleEndDate
                    });
                }
            }

            return contributorsKey;
        }

        public async Task<List<ContributorsLastSevenDaysProgressResponse>> GetContributorsLastUpdateSevenDays(long employeeId, long teamId, UserIdentity identity, long teamLeaderEmployeeId, DateTime cycleEndDate, List<DeltaObjectives> objectives, List<UserCommonResponse> users,
            List<DeltaKeyResults> keyResults, List<DeltaGoalKeyHistory> goalKeyHistories, string deltaTimeDifference)
        {
            int index = Constants.Zero;
            List<ContributorsLastSevenDaysProgressResponse> contributorsKey = new List<ContributorsLastSevenDaysProgressResponse>();
            decimal avgScore;
            List<DeltaKeyResults> selfKeyResult = new List<DeltaKeyResults>();
            List<long> contributors = new List<long>();
            List<DeltaKeyResults> contributingKeyResults = new List<DeltaKeyResults>();
            LastSevenDaysProgressResponse scoreDate = new LastSevenDaysProgressResponse();
            DateTime lastDeltaDate = Convert.ToDateTime(DeltaProgressLastDay(deltaTimeDifference).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));
            if (teamId > 0)
            {
                selfKeyResult = keyResults.Where(x => x.TeamId == teamId && x.ImportedId == 0).ToList();
                contributors = keyResults.Where(x => selfKeyResult.Select(x => x.GoalKeyId).ToList().Contains(x.ImportedId)).Select(x => x.EmployeeId).Distinct().ToList();
                contributors?.Insert(index, employeeId);
            }
            else
            {
                selfKeyResult = keyResults.Where(x => x.EmployeeId == employeeId).ToList();
                contributors = keyResults.Where(x => selfKeyResult.Select(x => x.GoalKeyId).ToList().Contains(x.ImportedId)).Select(x => x.EmployeeId).Distinct().ToList();
                contributors?.Insert(index, employeeId);
            }

            foreach (long item in contributors.Distinct().ToList())
            {
                if (users.Any(x => x.EmployeeId == item))
                {
                    string imagePath = users.FirstOrDefault(x => x.EmployeeId == item)?.ImagePath;
                    if (item == employeeId)
                    {
                        contributingKeyResults = selfKeyResult;
                        scoreDate = await GetLastSevenDaysProgress(Convert.ToInt64(item), Constants.ZeroId, identity, Constants.ZeroId, false, keyResults, goalKeyHistories, deltaTimeDifference);
                    }
                    else
                    {
                        contributingKeyResults = keyResults.Where(x => x.EmployeeId == item && selfKeyResult.Select(x => x.GoalKeyId).ToList().Contains(x.ImportedId)).ToList();
                        scoreDate = await GetContributorLastSevenDaysProgress(Convert.ToInt64(item), Constants.ZeroId, identity, teamLeaderEmployeeId, item == identity.EmployeeId || item == teamLeaderEmployeeId, employeeId, keyResults, goalKeyHistories, deltaTimeDifference);
                    }

                    List<long> distinctObjectivesId = contributingKeyResults.Select(x => x.GoalObjectiveId).Distinct().ToList();
                    List<DeltaObjectives> distinctObjectives = new List<DeltaObjectives>();
                    DateTime? lastUpdateTime = new DateTime();
                    foreach (long objectiveId in distinctObjectivesId)
                    {
                        DeltaObjectives objectivesDetails = objectives.FirstOrDefault(x => x.GoalObjectiveId == objectiveId);
                        if (objectivesDetails != null)
                        {
                            distinctObjectives.Add(objectivesDetails);
                        }
                    }

                    avgScore = distinctObjectives.Count > 0 ? distinctObjectives.Select(x => x.Score).Average() : 0;
                    lastUpdateTime = distinctObjectives.Count > 0 ? distinctObjectives.OrderByDescending(x => x.UpdatedOn).FirstOrDefault().UpdatedOn : null;

                    decimal contributorCurrentScore = KeyScore(avgScore);
                    DateTime? updateonValue = (scoreDate.GoalProgressTime ?? lastUpdateTime) < lastDeltaDate.Date ? lastDeltaDate.Date : (((scoreDate.GoalProgressTime ?? lastUpdateTime) == null && scoreDate.Score == 0) ? null : scoreDate.GoalProgressTime ?? lastUpdateTime);
                    if (updateonValue == null)
                    {
                        updateonValue = lastDeltaDate.Date;
                    }
                    contributorsKey.Add(new ContributorsLastSevenDaysProgressResponse
                    {
                        FirstName = users.FirstOrDefault(x => x.EmployeeId == item)?.FirstName,
                        LastName = users.FirstOrDefault(x => x.EmployeeId == item)?.LastName,
                        ImagePath = imagePath != null ? imagePath.Trim() : imagePath,
                        Designation = users.FirstOrDefault(x => x.EmployeeId == item)?.Designation,
                        OrganisationId = users.FirstOrDefault(x => x.EmployeeId == item)?.TeamId,
                        EmployeeId = users.FirstOrDefault(x => x.EmployeeId == item)?.EmployeeId,
                        ContributorsContribution = contributorCurrentScore - scoreDate.Score <= 0 ? 0 : contributorCurrentScore - scoreDate.Score,
                        UpdatedOn = updateonValue,
                        DueDate = cycleEndDate
                    });
                }
            }

            return contributorsKey;
        }

        public EmployeeOrganizationDetails GetOrganizationByEmployeeId(long employeeId, string jwtToken)
        {
            PayloadCustom<EmployeeOrganizationDetails> employeeOrganizationDetails = new PayloadCustom<EmployeeOrganizationDetails>();
            using HttpClient httpClient = GetHttpClient(jwtToken);
            using HttpResponseMessage response = httpClient.GetAsync($"api/Organisation/OrganizationByEmployeeId?employeeId=" + employeeId).Result;
            if (response.IsSuccessStatusCode)
            {
                string apiResponse = response.Content.ReadAsStringAsync().Result;
                employeeOrganizationDetails = JsonConvert.DeserializeObject<PayloadCustom<EmployeeOrganizationDetails>>(apiResponse);

            }
            return employeeOrganizationDetails.Entity;
        }

        public async Task<LastSevenDaysProgressResponse> GetContributorLastSevenDaysProgressTeam(long empId, long teamId, int cycle, bool isTeamOkrDashboard, UserIdentity identity, long teamLeaderEmployeeId, bool isOwner, long sourceEmpId)
        {
            LastSevenDaysProgressResponse progress = new LastSevenDaysProgressResponse();
            List<ScoringKey> result = new List<ScoringKey>();
            List<long> goalKeyDetails = new List<long>();
            List<GoalKeyHistory> goalKey = new List<GoalKeyHistory>();
            List<GoalKeyHistory> goalKeyHistory = new List<GoalKeyHistory>();
            List<GoalObjective> distinctObjectives = new List<GoalObjective>();
            decimal avgScore;
            DateTime timeDifference = DeltaProgressLastDay().Date;
            long ownerId;
            if (isTeamOkrDashboard)
            {
                goalKeyDetails = await goalKeyRepo.GetQueryable().Where(x => x.TeamId == teamId && (x.IsActive ?? true) && x.CycleId == cycle && x.ImportedId == 0 && x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public).Select(x => x.GoalKeyId).ToListAsync();
                ownerId = teamLeaderEmployeeId;
            }
            else
            {
                goalKeyDetails = await goalKeyRepo.GetQueryable().Where(x => x.EmployeeId == sourceEmpId && (x.IsActive ?? true) && x.CycleId == cycle && x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public).Select(x => x.GoalKeyId).ToListAsync();
                ownerId = identity.EmployeeId;
            }

            List<GoalKey> contributingKeyResults = await goalKeyRepo.GetQueryable().Where(x => x.EmployeeId == empId && (x.IsActive ?? true) && x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public && goalKeyDetails.Contains(x.ImportedId ?? 0) && x.CreatedOn.Date <= timeDifference.Date).ToListAsync();

            foreach (GoalKey item in contributingKeyResults)
            {
                ScoringKey scoringKey = new ScoringKey();
                if (isOwner)
                {
                    goalKeyHistory = await GetLastSevenUpdateScoreGoalKeyHistoryTeam(item.GoalKeyId, ownerId, true);
                }
                else
                {
                    goalKeyHistory = await GetLastSevenUpdateScoreGoalKeyHistoryTeam(item.GoalKeyId, ownerId, false);
                }

                if (goalKeyHistory.Count > 0)
                {
                    decimal timeDifferenceScore = goalKeyHistory.First().Score; ////currentScore - goalKeyHistory.First().Score;
                    scoringKey.GoalObjectiveId = item.GoalObjectiveId;
                    scoringKey.GoalKeyId = item.GoalKeyId;
                    scoringKey.DeltaScore = timeDifferenceScore;
                    result.Add(scoringKey);
                    goalKey.Add(goalKeyHistory.First());
                }
                else
                {
                    int timeDifferenceScore = 0;
                    scoringKey.GoalObjectiveId = item.GoalObjectiveId;
                    scoringKey.GoalKeyId = item.GoalKeyId;
                    scoringKey.DeltaScore = timeDifferenceScore;
                    result.Add(scoringKey);
                }
            }

            List<ScoringKey> getKeyWithObjective = result.Where(x => x.GoalObjectiveId != 0).ToList();

            List<long> distinctObjectivesId = getKeyWithObjective.Select(x => x.GoalObjectiveId).Distinct().ToList();
            foreach (long objectives in distinctObjectivesId)
            {
                GoalObjective objectivesDetails = goalObjectiveRepo.GetQueryable().FirstOrDefault(x => x.GoalObjectiveId == objectives && x.IsActive && x.ObjectiveCycleId == cycle && x.GoalStatusId == (int)GoalStatus.Public);
                if (objectivesDetails != null)
                {
                    decimal score = getKeyWithObjective.Where(x => x.GoalObjectiveId == objectives).Sum(x => x.DeltaScore);
                    objectivesDetails.Score = score / getKeyWithObjective.Count(x => x.GoalObjectiveId == objectives);
                    distinctObjectives.Add(objectivesDetails);
                }
            }

            avgScore = distinctObjectives.Count > 0 ? distinctObjectives.Select(x => x.Score).Average() : 0;
            progress.Score = KeyScore(avgScore);
            progress.GoalProgressTime = goalKey.Count > 0 ? goalKey.OrderByDescending(x => x.CreatedOn).Select(x => x.CreatedOn).First() : (DateTime?)null;
            return progress;
        }
        public async Task<LastSevenDaysProgressResponse> GetContributorLastSevenDaysProgress(long empId, long teamId, UserIdentity identity, long teamLeaderEmployeeId, bool isOwner, long sourceEmpId, List<DeltaKeyResults> keyResults, List<DeltaGoalKeyHistory> goalKeyHistories, string deltaTimeDifference)
        {
            LastSevenDaysProgressResponse progress = new LastSevenDaysProgressResponse();
            List<ScoringKey> result = new List<ScoringKey>();
            List<long> goalKeyDetails = new List<long>();
            List<DeltaGoalKeyHistory> goalKey = new List<DeltaGoalKeyHistory>();
            List<DeltaGoalKeyHistory> goalKeyHistory = new List<DeltaGoalKeyHistory>();
            List<GoalObjective> distinctObjectives = new List<GoalObjective>();
            DateTime timeDifference = DeltaProgressLastDay(deltaTimeDifference).Date;
            long ownerId;
            if (teamId > 0)
            {
                goalKeyDetails = keyResults.Where(x => x.TeamId == teamId && x.ImportedId == 0).Select(x => x.GoalKeyId).ToList();
                ownerId = teamLeaderEmployeeId;
            }
            else
            {
                goalKeyDetails = keyResults.Where(x => x.EmployeeId == sourceEmpId).Select(x => x.GoalKeyId).ToList();
                ownerId = identity.EmployeeId;
            }

            List<DeltaKeyResults> contributingKeyResults = keyResults.Where(x => x.EmployeeId == empId && goalKeyDetails.Contains(x.ImportedId) && x.CreatedOn.Date <= timeDifference.Date).ToList();

            foreach (DeltaKeyResults item in contributingKeyResults)
            {
                ScoringKey scoringKey = new ScoringKey();
                if (isOwner)
                {
                    goalKeyHistory = await GetLastSevenUpdateScoreGoalKeyHistory(item.GoalKeyId, ownerId, true, goalKeyHistories, timeDifference);
                }
                else
                {
                    goalKeyHistory = await GetLastSevenUpdateScoreGoalKeyHistory(item.GoalKeyId, ownerId, false, goalKeyHistories, timeDifference);
                }

                if (goalKeyHistory.Count > 0)
                {
                    decimal timeDifferenceScore = goalKeyHistory.First().Score; ////currentScore - goalKeyHistory.First().Score;
                    scoringKey.GoalObjectiveId = item.GoalObjectiveId;
                    scoringKey.GoalKeyId = item.GoalKeyId;
                    scoringKey.DeltaScore = timeDifferenceScore;
                    result.Add(scoringKey);
                    goalKey.Add(goalKeyHistory.First());
                }
                else
                {
                    int timeDifferenceScore = 0;
                    scoringKey.GoalObjectiveId = item.GoalObjectiveId;
                    scoringKey.GoalKeyId = item.GoalKeyId;
                    scoringKey.DeltaScore = timeDifferenceScore;
                    result.Add(scoringKey);
                }
            }


            progress.Score = AvgScoreForProgressCard(result);
            progress.GoalProgressTime = goalKey.Count > 0 ? goalKey.OrderByDescending(x => x.CreatedOn).Select(x => x.CreatedOn).First() : (DateTime?)null;
            return progress;
        }

        public async Task<LastSevenDaysStatusCardProgress> GetLastSevenDaysStatusCardProgressTeam(long empId, long teamId, int cycle, bool isTeamOkrDashboard, QuarterDetails quarterDetails, OrganisationCycleDetails cycleDurationDetails, UserIdentity identity, long teamLeaderEmployeeId)
        {
            LastSevenDaysStatusCardProgress progress = new LastSevenDaysStatusCardProgress();
            List<ScoringKey> result = new List<ScoringKey>();
            List<GoalKey> goalKeyDetails = new List<GoalKey>();
            List<decimal> okrAtRisk = new List<decimal>();
            List<decimal> okrLagging = new List<decimal>();
            List<decimal> okrOnTrack = new List<decimal>();
            decimal timeDifferenceScore = 0.0M;
            DateTime timeDifference = DeltaProgressLastDay().Date;
            long ownerId;
            List<GoalKeyHistory> goalKeyHistory = new List<GoalKeyHistory>();
            if (isTeamOkrDashboard)
            {
                goalKeyDetails = await goalKeyRepo.GetQueryable().Where(x => x.TeamId == teamId && x.CreatedOn.Date <= timeDifference.Date && (x.IsActive ?? true) && x.CycleId == cycle && x.ImportedId == 0 && x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public).ToListAsync();
                ownerId = teamLeaderEmployeeId;
            }
            else
            {
                goalKeyDetails = await goalKeyRepo.GetQueryable().Where(x => x.EmployeeId == empId && x.CreatedOn.Date <= timeDifference.Date && (x.IsActive ?? true) && x.CycleId == cycle && x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public).ToListAsync();
                ownerId = identity.EmployeeId;
            }

            foreach (GoalKey item in goalKeyDetails)
            {
                ScoringKey scoringKey = new ScoringKey();
                decimal currentScore = item.Score;

                if (isTeamOkrDashboard)
                {
                    goalKeyHistory = await GetLastSevenUpdateScoreGoalKeyHistoryTeam(item.GoalKeyId, ownerId, false);
                }
                else
                {
                    goalKeyHistory = await GetLastSevenUpdateScoreGoalKeyHistoryTeam(item.GoalKeyId, ownerId, true);
                }
                int? okrProgressId = item.Progress;
                if (goalKeyHistory.Count > 0)
                {
                    timeDifferenceScore = goalKeyHistory.First().Score;

                }
                else
                {
                    timeDifferenceScore = 0;
                }

                if (okrProgressId == (int)ProgressMaster.AtRisk)
                {
                    scoringKey.GoalKeyId = item.GoalKeyId;
                    scoringKey.GoalObjectiveId = item.GoalObjectiveId;
                    scoringKey.DeltaScore = timeDifferenceScore;
                    scoringKey.ProgressId = okrProgressId ?? 0;
                    scoringKey.CurrentScore = currentScore;
                    okrAtRisk.Add(timeDifferenceScore);

                }
                else if (okrProgressId == (int)ProgressMaster.Lagging)
                {
                    scoringKey.GoalKeyId = item.GoalKeyId;
                    scoringKey.GoalObjectiveId = item.GoalObjectiveId;
                    scoringKey.DeltaScore = timeDifferenceScore;
                    scoringKey.ProgressId = okrProgressId ?? 0;
                    scoringKey.CurrentScore = currentScore;
                    okrLagging.Add(timeDifferenceScore);
                }
                else if (okrProgressId == (int)ProgressMaster.OnTrack)
                {
                    scoringKey.GoalKeyId = item.GoalKeyId;
                    scoringKey.GoalObjectiveId = item.GoalObjectiveId;
                    scoringKey.DeltaScore = timeDifferenceScore;
                    scoringKey.ProgressId = okrProgressId ?? 0;
                    scoringKey.CurrentScore = currentScore;
                    okrOnTrack.Add(timeDifferenceScore);
                }
                result.Add(scoringKey);

            }

            progress.LastSevenDaysProgressAtRisk = AvgScoreForProgressCard(result.Where(x => x.ProgressId == (int)ProgressMaster.AtRisk).ToList());////AvgCurrentScoreForProgressCard(result, cycle, (int)ProgressMaster.AtRisk) - AvgScoreForProgressCard(result, cycle, (int) ProgressMaster.AtRisk);//okrAtRisk.Count > 0 ? KeyScore(okrAtRisk.Average()) : 0;
            progress.LastSevenDaysProgressLagging = AvgScoreForProgressCard(result.Where(x => x.ProgressId == (int)ProgressMaster.Lagging).ToList());////AvgCurrentScoreForProgressCard(result, cycle, (int)ProgressMaster.Lagging) - AvgScoreForProgressCard(result, cycle, (int)ProgressMaster.Lagging);//okrLagging.Count > 0 ? KeyScore(okrLagging.Average()) : 0;
            progress.LastSevenDaysProgressOnTrack = AvgScoreForProgressCard(result.Where(x => x.ProgressId == (int)ProgressMaster.OnTrack).ToList());////AvgCurrentScoreForProgressCard(result, cycle, (int)ProgressMaster.OnTrack) - AvgScoreForProgressCard(result, cycle, (int)ProgressMaster.OnTrack);//okrOnTrack.Count > 0 ? KeyScore(okrOnTrack.Average()) : 0;

            return progress;
        }

        public async Task<LastSevenDaysStatusCardProgress> GetLastSevenDaysStatusCardProgress(long empId,
            long teamId, UserIdentity identity, long teamLeaderEmployeeId, List<DeltaKeyResults> keyResults,
            List<DeltaGoalKeyHistory> goalKeyHistories, string deltaTimeDifference)
        {
            LastSevenDaysStatusCardProgress progress = new LastSevenDaysStatusCardProgress();
            List<ScoringKey> result = new List<ScoringKey>();
            List<DeltaKeyResults> goalKeyDetails = new List<DeltaKeyResults>();
            List<decimal> okrAtRisk = new List<decimal>();
            List<decimal> okrLagging = new List<decimal>();
            List<decimal> okrOnTrack = new List<decimal>();
            decimal timeDifferenceScore = 0.0M;
            DateTime timeDifference = DeltaProgressLastDay(deltaTimeDifference).Date;
            long ownerId;
            List<DeltaGoalKeyHistory> goalKeyHistory = new List<DeltaGoalKeyHistory>();
            if (teamId > 0)
            {
                goalKeyDetails = keyResults.Where(x => x.TeamId == teamId && x.CreatedOn.Date <= timeDifference.Date && x.ImportedId == 0).ToList();
                ownerId = teamLeaderEmployeeId;
            }
            else
            {
                goalKeyDetails = keyResults.Where(x => x.EmployeeId == empId && x.CreatedOn.Date <= timeDifference.Date).ToList();
                ownerId = identity.EmployeeId;
            }

            foreach (DeltaKeyResults item in goalKeyDetails)
            {
                ScoringKey scoringKey = new ScoringKey();
                decimal currentScore = item.Score;

                if (teamId > 0)
                {
                    goalKeyHistory = await GetLastSevenUpdateScoreGoalKeyHistory(item.GoalKeyId, ownerId, false, goalKeyHistories, timeDifference);
                }
                else
                {
                    goalKeyHistory = await GetLastSevenUpdateScoreGoalKeyHistory(item.GoalKeyId, ownerId, true, goalKeyHistories, timeDifference);
                }
                int okrProgressId = item.Progress;
                if (goalKeyHistory.Count > 0)
                {
                    timeDifferenceScore = goalKeyHistory.First().Score;

                }
                else
                {
                    timeDifferenceScore = 0;
                }



                if (okrProgressId == (int)ProgressMaster.AtRisk)
                {
                    scoringKey.GoalKeyId = item.GoalKeyId;
                    scoringKey.GoalObjectiveId = item.GoalObjectiveId;
                    scoringKey.DeltaScore = timeDifferenceScore;
                    scoringKey.ProgressId = okrProgressId;
                    scoringKey.CurrentScore = currentScore;
                    okrAtRisk.Add(timeDifferenceScore);

                }
                else if (okrProgressId == (int)ProgressMaster.Lagging)
                {
                    scoringKey.GoalKeyId = item.GoalKeyId;
                    scoringKey.GoalObjectiveId = item.GoalObjectiveId;
                    scoringKey.DeltaScore = timeDifferenceScore;
                    scoringKey.ProgressId = okrProgressId;
                    scoringKey.CurrentScore = currentScore;
                    okrLagging.Add(timeDifferenceScore);
                }
                else if (okrProgressId == (int)ProgressMaster.OnTrack)
                {
                    scoringKey.GoalKeyId = item.GoalKeyId;
                    scoringKey.GoalObjectiveId = item.GoalObjectiveId;
                    scoringKey.DeltaScore = timeDifferenceScore;
                    scoringKey.ProgressId = okrProgressId;
                    scoringKey.CurrentScore = currentScore;
                    okrOnTrack.Add(timeDifferenceScore);
                }
                result.Add(scoringKey);

            }

            progress.LastSevenDaysProgressAtRisk = AvgScoreForProgressCard(result.Where(x => x.ProgressId == (int)ProgressMaster.AtRisk).ToList());
            progress.LastSevenDaysProgressLagging = AvgScoreForProgressCard(result.Where(x => x.ProgressId == (int)ProgressMaster.Lagging).ToList());
            progress.LastSevenDaysProgressOnTrack = AvgScoreForProgressCard(result.Where(x => x.ProgressId == (int)ProgressMaster.OnTrack).ToList());

            return progress;
        }

        public async Task<List<GoalKeyHistory>> GetLastSevenUpdateScoreGoalKeyHistoryTeam(long goalKeyId, long ownerId, bool isOwner)
        {
            List<GoalKeyHistory> goalKeyHistoryList = new List<GoalKeyHistory>();


            DateTime timeDifference = DeltaProgressLastDay().Date;
            if (isOwner)
            {
                goalKeyHistoryList = await goalKeyHistoryRepo.GetQueryable().Where(x => x.GoalKeyId == goalKeyId
                        && x.CreatedOn.Date == timeDifference.Date && x.CreatedBy == ownerId)
                    .OrderByDescending(x => x.CreatedOn).ToListAsync();

                if (goalKeyHistoryList.Count == 0)
                {
                    goalKeyHistoryList = await goalKeyHistoryRepo.GetQueryable().Where(x => x.GoalKeyId == goalKeyId
                            && x.CreatedOn.Date < timeDifference.Date && x.CreatedBy == ownerId && x.Score != 0).OrderByDescending(x => x.CreatedOn)
                        .ThenByDescending(x => x.HistoryId).ToListAsync();

                }
            }
            else
            {
                goalKeyHistoryList = await goalKeyHistoryRepo.GetQueryable().Where(x => x.GoalKeyId == goalKeyId && x.CreatedOn.Date == timeDifference.Date).OrderByDescending(x => x.CreatedOn).ToListAsync();

                if (goalKeyHistoryList.Count == 0)
                {
                    goalKeyHistoryList = await goalKeyHistoryRepo.GetQueryable().Where(x => x.GoalKeyId == goalKeyId && x.CreatedOn.Date < timeDifference.Date && x.Score != 0).OrderByDescending(x => x.CreatedOn).ThenByDescending(x => x.HistoryId).ToListAsync();
                }

            }



            return goalKeyHistoryList;

        }
        public async Task<List<DeltaGoalKeyHistory>> GetLastSevenUpdateScoreGoalKeyHistory(long goalKeyId, long ownerId, bool isOwner, List<DeltaGoalKeyHistory> goalKeyHistories, DateTime timeDifference)
        {
            List<DeltaGoalKeyHistory> goalKeyHistoryList = new List<DeltaGoalKeyHistory>();
            if (isOwner)
            {


                goalKeyHistoryList = goalKeyHistories.Where(x => x.GoalKeyId == goalKeyId
                        && x.CreatedOn.Date == timeDifference.Date && x.CreatedBy == ownerId)
                    .OrderByDescending(x => x.CreatedOn).ToList();

                if (goalKeyHistoryList.Count == 0)
                {

                    goalKeyHistoryList = goalKeyHistories.Where(x => x.GoalKeyId == goalKeyId
                            && x.CreatedOn.Date < timeDifference.Date && x.CreatedBy == ownerId && x.Score != 0).OrderByDescending(x => x.CreatedOn)
                        .ThenByDescending(x => x.HistoryId).ToList();

                }
            }
            else
            {
                goalKeyHistoryList = goalKeyHistories.Where(x => x.GoalKeyId == goalKeyId && x.CreatedOn.Date == timeDifference.Date).OrderByDescending(x => x.CreatedOn).ToList();

                if (goalKeyHistoryList.Count == 0)
                {
                    goalKeyHistoryList = goalKeyHistories.Where(x => x.GoalKeyId == goalKeyId && x.CreatedOn.Date < timeDifference.Date && x.Score != 0).OrderByDescending(x => x.CreatedOn).ThenByDescending(x => x.HistoryId).ToList();
                }

            }



            return goalKeyHistoryList;

        }

        public async Task<decimal> GetGoalKeyRecentProgress(long goalKeyId, DateTime? lastLoginTime)
        {


            DateTime? timeDifference = lastLoginTime;
            List<GoalKeyHistory> goalKeyHistoryList = await goalKeyHistoryRepo.GetQueryable().Where(x => x.GoalKeyId == goalKeyId
                       && x.CreatedOn == timeDifference)
                   .OrderByDescending(x => x.CreatedOn).ToListAsync();

            if (goalKeyHistoryList.Count == 0)
            {
                goalKeyHistoryList = await goalKeyHistoryRepo.GetQueryable().Where(x => x.GoalKeyId == goalKeyId
                        && x.CreatedOn < timeDifference && x.Score != 0).OrderByDescending(x => x.CreatedOn)
                    .ThenByDescending(x => x.HistoryId).ToListAsync();

            }

            return goalKeyHistoryList.Count > 0 ? goalKeyHistoryList.First().Score : 0;

        }

        public async Task<decimal> GetGoalKeyRecentContributorValue(long goalKeyId, DateTime? lastLoginTime)
        {


            DateTime? timeDifference = lastLoginTime;
            List<GoalKeyHistory> goalKeyHistoryList = await goalKeyHistoryRepo.GetQueryable().Where(x => x.GoalKeyId == goalKeyId
                    && x.CreatedOn == timeDifference)
                .OrderByDescending(x => x.CreatedOn).ToListAsync();

            if (goalKeyHistoryList.Count == 0)
            {
                goalKeyHistoryList = await goalKeyHistoryRepo.GetQueryable().Where(x => x.GoalKeyId == goalKeyId
                        && x.CreatedOn < timeDifference && x.ContributorValue != 0).OrderByDescending(x => x.CreatedOn)
                    .ThenByDescending(x => x.HistoryId).ToListAsync();

            }

            return goalKeyHistoryList.Count > 0 ? (goalKeyHistoryList.First().ContributorValue ?? 0) : 0;

        }

        public async Task<List<ContributorsLastSevenDaysProgressResponse>> GetContributorRecentProgress(long goalKeyId,
            DateTime? lastLoginTime, UserIdentity identity, DeltaScoreData deltaScoreData)
        {
            List<ContributorsLastSevenDaysProgressResponse> result = new List<ContributorsLastSevenDaysProgressResponse>();
            List<DeltaKeyResults> getContributorKr = deltaScoreData.KeyResults.Where(x => x.ImportedId == goalKeyId).ToList();
            DateTime? timeDifference = lastLoginTime;

            foreach (DeltaKeyResults key in getContributorKr)
            {
                UserCommonResponse contributor = deltaScoreData.Users.FirstOrDefault(x => x.EmployeeId == key.EmployeeId);
                ContributorsLastSevenDaysProgressResponse data = new ContributorsLastSevenDaysProgressResponse();
                List<DeltaGoalKeyHistory> goalKeyHistoryList = deltaScoreData.Histories.Where(x => x.GoalKeyId == key.GoalKeyId
                        && x.CreatedOn == timeDifference).OrderByDescending(x => x.CreatedOn).ToList();



                if (key.MetricId == (int)MetricType.Boolean)
                {
                    if (goalKeyHistoryList.Count == 0)
                    {
                        goalKeyHistoryList = deltaScoreData.Histories.Where(x => x.GoalKeyId == key.GoalKeyId
                                && x.CreatedOn > timeDifference).OrderByDescending(x => x.CreatedOn).ThenByDescending(x => x.HistoryId).ToList();

                    }
                    data.ContributorsContribution = goalKeyHistoryList.Any() ? goalKeyHistoryList.First().Score : key.Score;
                }
                else
                {
                    if (goalKeyHistoryList.Count == 0)
                    {
                        goalKeyHistoryList = deltaScoreData.Histories.Where(x => x.GoalKeyId == key.GoalKeyId
                                && x.CreatedOn < timeDifference && x.Score != 0).OrderByDescending(x => x.CreatedOn).ThenByDescending(x => x.HistoryId).ToList();
                    }
                    data.ContributorsContribution = goalKeyHistoryList.Any() ? key.Score - goalKeyHistoryList.First().Score : key.Score;
                }

                data.EmployeeId = key.EmployeeId;
                if (contributor != null)
                {
                    data.OrganisationId = contributor.TeamId;
                    data.FirstName = contributor.FirstName;
                    data.LastName = contributor.LastName;
                    data.ImagePath = contributor.ImagePath;
                    data.Designation = contributor.Designation;
                }

                result.Add(data);
            }
            return result;
        }

        public async Task<bool> GetReadFeedbackResponse(long okrId, string jwtToken = null)
        {
            bool isAnyFeedback = new bool();
            if (jwtToken != "")
            {
                using HttpClient httpClient = GetHttpClient(jwtToken);
                httpClient.BaseAddress = new Uri(Configuration.GetValue<string>("Feedback:BaseUrl"));
                using HttpResponseMessage response = await httpClient.GetAsync($"api/Feedback/ReadFeedbackResponse?okrId=" + okrId, HttpCompletionOption.ResponseHeadersRead);
                PayloadCustom<bool> payload = JsonConvert.DeserializeObject<PayloadCustom<bool>>(await response.Content.ReadAsStringAsync());
                isAnyFeedback = payload.Entity;
            }
            return isAnyFeedback;
        }

        public async Task<List<NotificationOkrResponse>> GetAllUnreadFeedbackResponse(NotificationKrRequest notificationKrRequest, string jwtToken)
        {
            List<NotificationOkrResponse> notificationList = new List<NotificationOkrResponse>();
            if (jwtToken == "") return notificationList;
            using HttpClient httpClient = GetHttpClient(jwtToken);
            httpClient.BaseAddress = new Uri(Configuration.GetSection("Notifications:BaseUrl").Value);
            HttpResponseMessage response = await httpClient.PostAsJsonAsync($"api/v2/OkrNotifications/GetAllNotificationsByKr", notificationKrRequest);
            if (!response.IsSuccessStatusCode) return notificationList;
            PayloadCustom<NotificationOkrResponse> payload = JsonConvert.DeserializeObject<PayloadCustom<NotificationOkrResponse>>(await response.Content.ReadAsStringAsync());
            return payload.EntityList;
        }

        public async Task<List<ActiveOrganisations>> GetAllActiveOrganisations(string jwtToken = null)
        {
            List<ActiveOrganisations> activeOrganization = new List<ActiveOrganisations>();
            HttpClient httpClient = GetHttpClient(jwtToken);
            HttpResponseMessage response = await httpClient.GetAsync($"api/Organisation/GetAllActiveOrganisations");
            if (response.IsSuccessStatusCode)
            {
                PayloadCustom<ActiveOrganisations> payload = JsonConvert.DeserializeObject<PayloadCustom<ActiveOrganisations>>(await response.Content.ReadAsStringAsync());
                activeOrganization = payload.EntityList;
            }

            return activeOrganization;
        }

        public async Task<OnBoardingControlResponse> OnBoardingControlDetailById(string jwtToken = null)
        {
            OnBoardingControlResponse onBoardingControlResponse = new OnBoardingControlResponse();
            if (jwtToken != "")
            {
                using HttpClient httpClient = GetHttpClient(jwtToken);
                httpClient.BaseAddress = new Uri(Configuration.GetValue<string>("OnBoarding:BaseUrl"));
                using HttpResponseMessage response = await httpClient.GetAsync($"api/OnBoarding/OnBoardingControlDetailById");
                PayloadCustom<OnBoardingControlResponse> payload = JsonConvert.DeserializeObject<PayloadCustom<OnBoardingControlResponse>>(await response.Content.ReadAsStringAsync());
                onBoardingControlResponse = payload.Entity;
            }

            return onBoardingControlResponse;
        }

        public List<ContributorsResponse> GetDistinctObjContributor(List<UserResponse> allEmployee, long empId, List<AllOkrDashboardKeyResponse> keyResponse, bool isCoach, long ownerId)
        {
            List<ContributorsResponse> contributorsResponse = new List<ContributorsResponse>();
            int index = Constants.Zero;
            if (isCoach)
            {
                UserResponse ownerDetails = allEmployee.FirstOrDefault(x => x.EmployeeId == ownerId);
                ContributorsResponse contri = new ContributorsResponse()
                {
                    EmployeeId = ownerDetails?.EmployeeId,
                    FirstName = ownerDetails?.FirstName,
                    LastName = ownerDetails?.LastName,
                    Designation = ownerDetails?.Designation,
                    ImagePath = ownerDetails?.ImagePath
                };
                contributorsResponse?.Insert(index, contri);
            }
            else
            {
                foreach (AllOkrDashboardKeyResponse item in keyResponse)
                {
                    List<ContributorsResponse> contributors = RemoveParentFromContributorList(item.Contributors, empId);
                    foreach (ContributorsResponse contri in contributors)
                    {
                        if (contri.EmployeeId == empId && (contributorsResponse.Count == 0 || !contributorsResponse.Any(x => x.EmployeeId == contri.EmployeeId)))
                        {
                            contributorsResponse?.Insert(index, contri);
                        }
                        else if (contri.KrStatusId == (int)KrStatus.Accepted && contri.GoalStatusId == (int)GoalStatus.Public
                            && (contributorsResponse.Count == 0 || !contributorsResponse.Any(x => x.EmployeeId == contri.EmployeeId)))
                        {
                            contributorsResponse.Add(contri);
                        }
                    }
                }
            }
            return contributorsResponse;
        }

        public List<ContributorsResponse> GetDistinctObjContributorDashboard(List<UserDashboardResponse> allEmployee, long empId, List<AllOkrDashboardKeyResponse> keyResponse, bool isCoach, long ownerId)
        {
            List<ContributorsResponse> contributorsResponse = new List<ContributorsResponse>();
            foreach (AllOkrDashboardKeyResponse item in keyResponse)
            {
                foreach (ContributorsResponse contri in item.Contributors)
                {
                    if (contri.KrStatusId == (int)KrStatus.Accepted
                       && (contributorsResponse.Count == 0 || !contributorsResponse.Any(x => x.EmployeeId == contri.EmployeeId)))
                    {
                        contributorsResponse.Add(contri);
                    }
                }
            }
            return contributorsResponse.OrderBy(x => x.GoalId).ToList();
        }

        public List<ContributorsResponse> GetDistinctObjContributorEmployeeView(List<PeopleKeyResponse> keyResponse)
        {
            List<ContributorsResponse> contributorsResponse = new List<ContributorsResponse>();
            foreach (PeopleKeyResponse item in keyResponse)
            {
                foreach (ContributorsResponse contri in item.Contributors)
                {
                    if (contri.KrStatusId == (int)KrStatus.Accepted
                       && (contributorsResponse.Count == 0 || !contributorsResponse.Any(x => x.EmployeeId == contri.EmployeeId)))
                    {
                        contributorsResponse.Add(contri);
                    }
                }
            }
            return contributorsResponse.OrderBy(x => x.GoalId).ToList();
        }

        public List<ContributorsResponse> GetDistinctObjContributorTeamView(List<TeamViewKeyResponse> keyResponse)
        {
            List<ContributorsResponse> contributorsResponse = new List<ContributorsResponse>();
            foreach (TeamViewKeyResponse item in keyResponse)
            {
                foreach (ContributorsResponse contri in item.Contributors)
                {
                    if (contri.KrStatusId == (int)KrStatus.Accepted
                       && (contributorsResponse.Count == 0 || !contributorsResponse.Any(x => x.EmployeeId == contri.EmployeeId)))
                    {
                        contributorsResponse.Add(contri);
                    }
                }
            }
            return contributorsResponse.OrderBy(x => x.GoalId).ToList();
        }

        public List<ContributorsResponse> GetDistinctObjContributorTeamDashBoard(List<DashboardKeyResponse> keyResponse)
        {
            List<ContributorsResponse> contributorsResponse = new List<ContributorsResponse>();
            foreach (DashboardKeyResponse item in keyResponse)
            {
                foreach (ContributorsResponse contri in item.Contributors)
                {
                    if (contri.KrStatusId == (int)KrStatus.Accepted
                       && (contributorsResponse.Count == 0 || !contributorsResponse.Any(x => x.EmployeeId == contri.EmployeeId)))
                    {
                        contributorsResponse.Add(contri);
                    }
                }
            }
            return contributorsResponse.OrderBy(x => x.GoalId).ToList();
        }

        public ParentTeamDetails ParentTeamDetails(int goalType, long goalId, List<TeamDetails> teamDetails, long teamId)
        {
            ParentTeamDetails parentTeamDetail = new ParentTeamDetails();
            long parentTeamId = 0;
            if (goalId != 0)
            {
                if (goalType == (int)GoalType.GoalObjective)
                {
                    GoalObjective parentGoal = goalObjectiveRepo.GetQueryable().FirstOrDefault(x => x.GoalObjectiveId == goalId);
                    if (parentGoal != null) parentTeamId = parentGoal.TeamId;
                }
                else
                {
                    GoalKey parentGoal = goalKeyRepo.GetQueryable().FirstOrDefault(x => x.GoalKeyId == goalId);
                    if (parentGoal != null) parentTeamId = parentGoal.TeamId ?? 0;
                }

                if (teamId != parentTeamId)
                {
                    TeamDetails parentTeam = teamDetails.FirstOrDefault(x => x.OrganisationId == parentTeamId);
                    if (parentTeam != null)
                    {
                        parentTeamDetail.TeamId = parentTeam.OrganisationId;
                        parentTeamDetail.TeamName = parentTeam.OrganisationName;
                        parentTeamDetail.ColorCode = parentTeam.ColorCode;
                        parentTeamDetail.BackGroundColorCode = parentTeam.BackGroundColorCode;
                        parentTeamDetail.ImagePath = parentTeam.ImagePath;
                    }
                }
            }

            return parentTeamDetail;
        }

        public ParentTeamDetails ParentTeamDetailsMap(long goalId, List<TeamMapResponse> teamDetails, long teamId, List<GoalObjective> allGoalObjectives)
        {
            ParentTeamDetails parentTeamDetail = new ParentTeamDetails();
            long parentTeamId = 0;
            if (goalId != 0)
            {
                GoalObjective parentGoal = allGoalObjectives.FirstOrDefault(x => x.GoalObjectiveId == goalId);
                if (parentGoal != null) parentTeamId = parentGoal.TeamId;

                if (teamId != parentTeamId)
                {
                    TeamMapResponse parentTeam = teamDetails.FirstOrDefault(x => x.TeamId == parentTeamId);
                    if (parentTeam != null)
                    {
                        parentTeamDetail.TeamId = parentTeam.TeamId;
                        parentTeamDetail.TeamName = parentTeam.TeamName;
                        parentTeamDetail.ColorCode = parentTeam.Colorcode;
                        parentTeamDetail.BackGroundColorCode = parentTeam.BackGroundColorCode;
                        parentTeamDetail.ImagePath = parentTeam.LogoImagePath;
                    }
                }
            }

            return parentTeamDetail;
        }

        public ParentTeamDetails ParentTeamDetailsDashboard(int goalType, long goalId,
            List<TeamDashboardResponse> teamDetails, long teamId, List<GoalKey> allKeyResults,
            List<GoalObjective> allGoalObjectives)
        {
            ParentTeamDetails parentTeamDetail = new ParentTeamDetails();
            long parentTeamId = 0;
            if (goalId != 0)
            {
                if (goalType == (int)GoalType.GoalObjective)
                {
                    GoalObjective parentGoal = allGoalObjectives.FirstOrDefault(x => x.GoalObjectiveId == goalId);
                    if (parentGoal != null)
                        parentTeamId = parentGoal.TeamId;
                }
                else
                {
                    GoalKey parentGoalKey = allKeyResults.FirstOrDefault(x => x.GoalKeyId == goalId);
                    if (parentGoalKey != null)
                        parentTeamId = parentGoalKey.TeamId ?? 0;
                }

                if (teamId != parentTeamId)
                {
                    TeamDashboardResponse parentTeam = teamDetails.FirstOrDefault(x => x.TeamId == parentTeamId);
                    if (parentTeam != null)
                    {
                        parentTeamDetail.TeamId = parentTeam.TeamId;
                        parentTeamDetail.TeamName = parentTeam.TeamName;
                        parentTeamDetail.ColorCode = parentTeam.Colorcode;
                        parentTeamDetail.BackGroundColorCode = parentTeam.BackGroundColorCode;
                        parentTeamDetail.ImagePath = parentTeam.LogoImagePath;
                    }
                }
            }
            return parentTeamDetail;
        }
        public ParentTeamDetails ParentTeamDetailsImportOkr(int goalType, long goalId, List<Teams> teamDetails, long teamId, List<GoalKey> allKeyResults, List<GoalObjective> allGoalObjectives)
        {
            ParentTeamDetails parentTeamDetail = new ParentTeamDetails();
            long parentTeamId = 0;
            if (goalId != 0)
            {
                if (goalType == (int)GoalType.GoalObjective)
                {
                    GoalObjective parentGoal = allGoalObjectives.FirstOrDefault(x => x.GoalObjectiveId == goalId);
                    if (parentGoal != null)
                        parentTeamId = parentGoal.TeamId;
                }
                else
                {
                    GoalKey parentGoalKey = allKeyResults.FirstOrDefault(x => x.GoalKeyId == goalId);
                    if (parentGoalKey != null)
                        parentTeamId = parentGoalKey.TeamId ?? 0;
                }

                if (teamId != parentTeamId)
                {
                    Teams parentTeam = teamDetails.FirstOrDefault(x => x.TeamId == parentTeamId);
                    if (parentTeam != null)
                    {
                        parentTeamDetail.TeamId = parentTeam.TeamId;
                        parentTeamDetail.TeamName = parentTeam.TeamName;
                        parentTeamDetail.ColorCode = parentTeam.Colorcode;
                        parentTeamDetail.BackGroundColorCode = parentTeam.BackGroundColorCode;
                        parentTeamDetail.ImagePath = parentTeam.LogoImagePath;
                    }
                }
            }
            return parentTeamDetail;
        }
        public async Task<int> GetKeyCount(long empId, int cycleId)
        {
            return await goalKeyRepo.GetQueryable().CountAsync(x => x.EmployeeId == empId && x.CycleId == cycleId && (x.IsActive ?? true) && x.GoalStatusId == (int)GoalStatus.Public && x.KrStatusId == (int)KrStatus.Accepted);
        }

        public List<ContributorsResponse> GetDistinctArchiveObjContributor(List<UserDashboardResponse> allEmployee, long empId, List<ArchiveDashboardKeyResponse> keyResponse, bool isCoach, long ownerId)
        {
            List<ContributorsResponse> contributorsResponse = new List<ContributorsResponse>();
            int index = Constants.Zero;
            if (isCoach)
            {
                UserDashboardResponse ownerDetails = allEmployee.FirstOrDefault(x => x.EmployeeId == ownerId);
                ContributorsResponse contri = new ContributorsResponse()
                {
                    EmployeeId = ownerDetails?.EmployeeId,
                    FirstName = ownerDetails?.FirstName,
                    LastName = ownerDetails?.LastName,
                    Designation = ownerDetails?.Designation,
                    ImagePath = ownerDetails?.ImagePath
                };
                contributorsResponse?.Insert(index, contri);
            }
            else
            {
                foreach (ArchiveDashboardKeyResponse item in keyResponse)
                {
                    List<ContributorsResponse> contributors = RemoveParentFromContributorList(item.Contributors, empId);
                    foreach (ContributorsResponse contri in contributors)
                    {
                        if (contri.EmployeeId == empId && (contributorsResponse.Count == 0 || !contributorsResponse.Any(x => x.EmployeeId == contri.EmployeeId)))
                        {
                            contributorsResponse?.Insert(index, contri);
                        }
                        else if (contri.KrStatusId == (int)KrStatus.Accepted && contri.GoalStatusId == (int)GoalStatus.Public
                            && (contributorsResponse.Count == 0 || !contributorsResponse.Any(x => x.EmployeeId == contri.EmployeeId)))
                        {
                            contributorsResponse.Add(contri);
                        }
                    }
                }
            }
            return contributorsResponse;
        }

        public async Task<List<DashboardContributorsResponse>> GetAllDashboardContributorAsync(int goalType, long goalId, List<UserResponse> allEmployee, UserIdentity identity, string token)
        {
            List<DashboardContributorsResponse> contributorsResponse = new List<DashboardContributorsResponse>();
            List<GoalKey> contributors = await GetKRContributorAsync(goalType, goalId);

            int index = Constants.Zero;
            long sourceKeyId = Constants.ZeroId;
            GoalKey goalKey = await goalKeyRepo.FindOneAsync(x => x.GoalKeyId == goalId);
            sourceKeyId = goalKey.GoalKeyId;
            if (goalKey.ImportedId > Constants.Zero)
            {
                GoalKey sourceKey = await goalKeyRepo.FindOneAsync(x => x.GoalKeyId == goalKey.ImportedId);
                contributors?.Insert(index, sourceKey);
                sourceKeyId = sourceKey.GoalKeyId;
                index++;
            }

            contributors?.Insert(index, goalKey);

            foreach (GoalKey item in contributors)
            {
                if (allEmployee.Any(x => x.EmployeeId == item.EmployeeId))
                {
                    UserResponse itemUser = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId);
                    string imagePath = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.ImagePath;
                    decimal contributorContribution = item.Score > 100 ? 100.00m : item.Score < 0 ? 0.00m : item.Score;
                    decimal contributorlastLoginScore = 0.0m;

                    if (identity.LastLoginDateTime != null)
                    {
                        GoalKeyHistory goalKeyHistory = goalKeyHistoryRepo.GetQueryable().Where(x => x.CreatedOn <= identity.LastLoginDateTime && x.GoalKeyId == item.GoalKeyId).OrderByDescending(x => x.HistoryId).FirstOrDefault();
                        if (goalKeyHistory != null)
                            contributorlastLoginScore = goalKeyHistory.Score;
                    }

                    contributorsResponse.Add(new DashboardContributorsResponse
                    {
                        GoalId = item.GoalKeyId,
                        EmployeeId = item.EmployeeId,
                        FirstName = itemUser?.FirstName,
                        LastName = itemUser?.LastName,
                        ImagePath = imagePath != null ? imagePath.Trim() : imagePath,
                        Designation = itemUser?.Designation,
                        TargetValue = item.TargetValue ?? 0,
                        CurrentValue = item.CurrentValue ?? 0,
                        KrStatusId = item.KrStatusId ?? 0,
                        GoalStatusId = item.GoalStatusId ?? 0,
                        StartValue = item.StartValue ?? 0,
                        ContributorsContribution = contributorContribution,
                        UpdatedOn = LatestUpdateGoalKey(item.GoalKeyId) == null ? item.CreatedOn : LatestUpdateGoalKey(item.GoalKeyId)?.UpdatedOn,
                        IsSource = item.GoalKeyId == sourceKeyId,
                        LastLoginScore = contributorContribution - contributorlastLoginScore,
                        MetricId = item.MetricId ?? 0,
                        CurrencyId = item.CurrencyId ?? 0,
                        KrStatusName = item.KrStatusId == (int)KrStatus.Accepted ? Constants.Accepted : item.KrStatusId == (int)KrStatus.Declined ? Constants.Declined :
                        item.KrStatusId == (int)KrStatus.Pending ? Constants.Pending : IsSelfCreation(item) ? Constants.SelfAligned : "null",
                        DueDate = item.DueDate
                    });
                }
            }

            List<DashboardContributorsResponse> parent = contributorsResponse?.Where(x => x.IsSource).ToList();
            List<DashboardContributorsResponse> owner = contributorsResponse?.Where(x => x.EmployeeId == identity.EmployeeId)?.Except(parent).ToList();
            List<DashboardContributorsResponse> accepted = contributorsResponse?.Where(x => x.KrStatusId == (int)KrStatus.Accepted).OrderByDescending(x => x.ContributorsContribution).ThenByDescending(x => x.UpdatedOn).ToList();
            List<DashboardContributorsResponse> excludeAcceptedDuplicates = accepted?.Except(parent).Except(owner).ToList();
            List<DashboardContributorsResponse> pending = contributorsResponse?.Where(x => x.KrStatusId == (int)KrStatus.Pending).Except(owner).ToList();
            List<DashboardContributorsResponse> declined = contributorsResponse?.Where(x => x.KrStatusId == (int)KrStatus.Declined).Except(owner).ToList();

            contributorsResponse = parent;
            contributorsResponse?.AddRange(owner);
            contributorsResponse?.AddRange(excludeAcceptedDuplicates);
            contributorsResponse?.AddRange(pending);
            contributorsResponse?.AddRange(declined);
            return contributorsResponse;
        }

        public Task<List<DashboardContributorsResponse>> GetAllContributorMapAsync(List<GoalKey> contributors, GoalKey selfKey, GoalKey sourceKey, UserIdentity identity, AlignmentMapsData alignmentMapsData)
        {
            List<DashboardContributorsResponse> contributorsResponse = new List<DashboardContributorsResponse>();
            int index = Constants.Zero;
            long sourceKeyId = selfKey.GoalKeyId;
            if (selfKey.ImportedId > Constants.Zero && sourceKey != null)
            {
                contributors?.Insert(index, sourceKey);
                sourceKeyId = sourceKey.GoalKeyId;
                index++;
            }

            contributors?.Insert(index, selfKey);
            if (contributors != null)
            {
                foreach (GoalKey item in contributors)
                {
                    UserMapResponse itemUser = alignmentMapsData.UserResponse.FirstOrDefault(x => x.EmployeeId == item.EmployeeId);
                    string imagePath = alignmentMapsData.UserResponse.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.ImagePath;
                    decimal contributorContribution = item.Score > 100 ? 100.00m : item.Score < 0 ? 0.00m : item.Score;
                    decimal contributorlastLoginScore = 0.0m;

                    GoalKeyHistoryMapResponse goalKeyHistory = alignmentMapsData.HistoryMapResponse?.FirstOrDefault(x => x.GoalKeyId == item.GoalKeyId);

                    if (goalKeyHistory != null)
                        contributorlastLoginScore = goalKeyHistory.Score;

                    GoalKeyAuditMapResponse goalKeyAudit = alignmentMapsData.AuditMapResponse?.FirstOrDefault(x => x.UpdatedGoalKeyId == item.GoalKeyId);

                    contributorsResponse.Add(new DashboardContributorsResponse
                    {
                        GoalId = item.GoalKeyId,
                        EmployeeId = (itemUser == null && item.EmployeeId == 0) ? Constants.Zero : itemUser?.EmployeeId,
                        FirstName = (itemUser == null && item.EmployeeId == 0) ? Constants.DummyUserFirstName : itemUser?.FirstName,
                        LastName = (itemUser == null && item.EmployeeId == 0) ? Constants.DummyUserLastName : itemUser?.LastName,
                        ImagePath = (itemUser == null && item.EmployeeId == 0) ? null : imagePath != null ? imagePath.Trim() : imagePath,
                        Designation = (itemUser == null && item.EmployeeId == 0) ? Constants.DummyUserDesignation : itemUser?.Designation,
                        TargetValue = item.TargetValue ?? 0,
                        CurrentValue = item.CurrentValue ?? 0,
                        KrStatusId = item.KrStatusId ?? 0,
                        GoalStatusId = item.GoalStatusId ?? 0,
                        StartValue = item.StartValue ?? 0,
                        ContributorsContribution = contributorContribution,
                        UpdatedOn = goalKeyAudit?.UpdatedOn ?? item.CreatedOn,
                        IsSource = item.GoalKeyId == sourceKeyId,
                        LastLoginScore = contributorContribution - contributorlastLoginScore,
                        MetricId = item.MetricId ?? 0,
                        CurrencyId = item.CurrencyId ?? 0,
                        KrStatusName = item.KrStatusId == (int)KrStatus.Accepted ? Constants.Accepted :
                            item.KrStatusId == (int)KrStatus.Declined ? Constants.Declined :
                            item.KrStatusId == (int)KrStatus.Pending ? Constants.Pending :
                            IsSelfCreation(item) ? Constants.SelfAligned : "null",
                        DueDate = item.DueDate,
                        IsActive = (itemUser == null && item.EmployeeId == 0) ? false : itemUser?.IsActive,
                        MyScore = item.OwnStartValue == item.CurrentValue ? 0 : item.CurrentValue == null ? 0 : (decimal)item.CurrentValue,
                    });
                }
            }


            List<DashboardContributorsResponse> parent = contributorsResponse?.Where(x => x.IsSource).ToList();
            List<DashboardContributorsResponse> owner = contributorsResponse?.Where(x => x.EmployeeId == identity.EmployeeId)?.Except(parent).ToList();
            List<DashboardContributorsResponse> accepted = contributorsResponse?.Where(x => x.KrStatusId == (int)KrStatus.Accepted).OrderByDescending(x => x.ContributorsContribution).ThenByDescending(x => x.UpdatedOn).ToList();
            List<DashboardContributorsResponse> excludeAcceptedDuplicates = accepted?.Except(parent).Except(owner).ToList();
            List<DashboardContributorsResponse> pending = contributorsResponse?.Where(x => x.KrStatusId == (int)KrStatus.Pending).Except(owner).ToList();
            List<DashboardContributorsResponse> declined = contributorsResponse?.Where(x => x.KrStatusId == (int)KrStatus.Declined).Except(owner).ToList();

            contributorsResponse = parent;
            contributorsResponse?.AddRange(owner);
            contributorsResponse?.AddRange(excludeAcceptedDuplicates);
            contributorsResponse?.AddRange(pending);
            contributorsResponse?.AddRange(declined);
            return Task.FromResult(contributorsResponse);
        }

        public async Task<bool> IsTeamKrAlreadyAligned(long contribtorId, long sourceId, long goalKeyId)
        {
            if (goalKeyId == 0)
            {
                AlignStatusResponse alignedStatus = await GetGoalKeySource(contribtorId, sourceId, false);
                return alignedStatus.IsAligned;
            }
            else
            {
                List<GoalKey> goalKeySource = await goalKeyRepo.GetQueryable().Where(x => x.EmployeeId == contribtorId && (x.IsActive ?? true) && (x.Source == sourceId || x.GoalKeyId == sourceId)).ToListAsync();
                return goalKeySource.Any();
            }
        }

        public Task<List<GoalObjective>> GetTeamObjectives(long empId, int cycleId, long teamId)
        {
            List<GoalObjective> objectives = (from goalObj in goalObjectiveRepo.GetQueryable()
                                              where goalObj.IsActive && goalObj.GoalStatusId == (int)GoalStatus.Public &&
                                              (from goalKey in goalKeyRepo.GetQueryable()
                                               where goalKey.GoalStatusId == (int)GoalStatus.Public && (goalKey.IsActive ?? true) && goalKey.KrStatusId != (int)KrStatus.Declined &&
                                               (
                                               (goalKey.CycleId == cycleId && goalKey.TeamId == teamId)
                                               || (from goalKeyContri in goalKeyRepo.GetQueryable() where goalKeyContri.TeamId == teamId && goalKeyContri.GoalStatusId == (int)GoalStatus.Public && (goalKeyContri.IsActive ?? true) && goalKeyContri.KrStatusId != (int)KrStatus.Declined && goalKeyContri.CycleId == cycleId select goalKeyContri.GoalKeyId).Contains(goalKey.Source) && goalKey.KrStatusId != (int)KrStatus.Declined && goalKey.GoalStatusId == (int)GoalStatus.Public
                                               || (from goalKeyDirectContri in goalKeyRepo.GetQueryable() where goalKeyDirectContri.TeamId == teamId && goalKeyDirectContri.GoalStatusId == (int)GoalStatus.Public && (goalKeyDirectContri.IsActive ?? true) && goalKeyDirectContri.KrStatusId != (int)KrStatus.Declined && goalKeyDirectContri.Source > 0 && goalKeyDirectContri.CycleId == cycleId select goalKeyDirectContri.Source).Contains(goalKey.Source) && goalKey.KrStatusId != (int)KrStatus.Declined && goalKey.GoalStatusId == (int)GoalStatus.Public
                                               || (from goalKeySource in goalKeyRepo.GetQueryable() where goalKeySource.TeamId == teamId && goalKeySource.GoalStatusId == (int)GoalStatus.Public && (goalKeySource.IsActive ?? true) && goalKeySource.KrStatusId != (int)KrStatus.Declined && goalKeySource.Source > 0 && goalKeySource.CycleId == cycleId select goalKeySource.Source).Contains(goalKey.GoalKeyId)
                                               )
                                               select goalKey.GoalObjectiveId).Distinct().Contains(goalObj.GoalObjectiveId)
                                              select new GoalObjective
                                              {
                                                  GoalObjectiveId = goalObj.GoalObjectiveId,
                                                  EmployeeId = goalObj.EmployeeId,
                                                  IsPrivate = goalObj.IsPrivate,
                                                  ObjectiveName = goalObj.ObjectiveName,
                                                  ObjectiveDescription = goalObj.ObjectiveDescription,
                                                  ObjectiveCycleId = goalObj.ObjectiveCycleId,
                                                  StartDate = goalObj.StartDate,
                                                  EndDate = goalObj.EndDate,
                                                  ImportedType = goalObj.ImportedType,
                                                  ImportedId = goalObj.ImportedId,
                                                  Score = goalObj.Score,
                                                  CreatedBy = goalObj.CreatedBy,
                                                  CreatedOn = goalObj.CreatedOn,
                                                  UpdatedBy = goalObj.UpdatedBy,
                                                  UpdatedOn = goalObj.UpdatedOn,
                                                  IsActive = goalObj.IsActive,
                                                  Year = goalObj.Year,
                                                  Progress = goalObj.Progress,
                                                  Source = goalObj.Source,
                                                  Sequence = goalObj.Sequence,
                                                  GoalStatusId = goalObj.GoalStatusId,
                                                  GoalTypeId = goalObj.GoalTypeId,
                                                  Owner = goalObj.Owner,
                                                  TeamId = goalObj.TeamId,
                                                  LinkedObjectiveId = goalObj.LinkedObjectiveId,
                                                  IsCoachCreation = goalObj.IsCoachCreation,
                                                  GoalNatureId = goalObj.GoalNatureId,
                                                  GoalKey = goalObj.GoalKey.Where(x => (x.IsActive ?? true) && x.KrStatusId != (int)KrStatus.Declined && x.GoalStatusId == (int)GoalStatus.Public).ToList()
                                              }).AsEnumerable().DistinctBy(x => x.GoalObjectiveId).OrderByDescending(x => x.GoalObjectiveId).ThenBy(x => x.Sequence).ToList();

            return Task.FromResult(objectives);
        }

        public async Task<List<GoalObjective>> GetObjectives(long empId, int cycleId)
        {
            return await goalObjectiveRepo.GetQueryable()
                        .Where(x => x.ObjectiveCycleId == cycleId && x.EmployeeId == empId && x.IsActive &&
                                    x.GoalStatusId == (int)GoalStatus.Public)
                        .OrderByDescending(x => x.GoalObjectiveId).OrderBy(x => x.Sequence).ToListAsync();
        }

        public async Task<List<long>> GetCollaboratorKeys(int cycleId, long teamId, int year)
        {
            return await goalObjectiveRepo.GetQueryable().Where(x => x.ObjectiveCycleId == cycleId && x.ImportedId == 0 && x.IsActive && x.Year == year && x.TeamId == teamId && x.GoalStatusId == (int)GoalStatus.Public).Select(x => x.GoalObjectiveId).ToListAsync();
        }

        public Task<List<GoalObjective>> GetCollaboratorOkr(int cycleId, long teamId, int year)
        {
            List<GoalObjective> objectives = (from goalObj in goalObjectiveRepo.GetQueryable()
                                              join goalKey in goalKeyRepo.GetQueryable() on goalObj.GoalObjectiveId equals goalKey.GoalObjectiveId
                                              where goalObj.ObjectiveCycleId == cycleId && goalObj.ImportedId == 0 && goalObj.IsActive && goalObj.Year == year && goalObj.GoalStatusId == (int)GoalStatus.Public && goalObj.TeamId == teamId && (goalKey.IsActive ?? true) && goalKey.KrStatusId != (int)KrStatus.Declined
                                              select new GoalObjective
                                              {
                                                  GoalObjectiveId = goalObj.GoalObjectiveId,
                                                  EmployeeId = goalObj.EmployeeId,
                                                  IsPrivate = goalObj.IsPrivate,
                                                  ObjectiveName = goalObj.ObjectiveName,
                                                  ObjectiveDescription = goalObj.ObjectiveDescription,
                                                  ObjectiveCycleId = goalObj.ObjectiveCycleId,
                                                  StartDate = goalObj.StartDate,
                                                  EndDate = goalObj.EndDate,
                                                  ImportedType = goalObj.ImportedType,
                                                  ImportedId = goalObj.ImportedId,
                                                  Score = goalObj.Score,
                                                  CreatedBy = goalObj.CreatedBy,
                                                  CreatedOn = goalObj.CreatedOn,
                                                  UpdatedBy = goalObj.UpdatedBy,
                                                  UpdatedOn = goalObj.UpdatedOn,
                                                  IsActive = goalObj.IsActive,
                                                  Year = goalObj.Year,
                                                  Progress = goalObj.Progress,
                                                  Source = goalObj.Source,
                                                  Sequence = goalObj.Sequence,
                                                  GoalStatusId = goalObj.GoalStatusId,
                                                  GoalTypeId = goalObj.GoalTypeId,
                                                  Owner = goalObj.Owner,
                                                  TeamId = goalObj.TeamId,
                                                  LinkedObjectiveId = goalObj.LinkedObjectiveId,
                                                  IsCoachCreation = goalObj.IsCoachCreation,
                                                  GoalNatureId = goalObj.GoalNatureId,
                                                  GoalKey = goalObj.GoalKey.Where(x => (x.IsActive ?? true) && x.KrStatusId != (int)KrStatus.Declined).ToList()
                                              }).AsEnumerable().DistinctBy(x => x.GoalObjectiveId).OrderByDescending(x => x.GoalObjectiveId).ThenBy(x => x.Sequence).ToList();

            return Task.FromResult(objectives);
        }

        public async Task<List<UnLockLog>> UnlockLogResponseAsync(UnLockRequest unLockRequest)
        {
            return await unlockLogRepo.GetQueryable().Where(x => (x.IsActive ?? true) && x.EmployeeId == unLockRequest.EmployeeId && x.Cycle == unLockRequest.Cycle && x.Year == unLockRequest.Year).ToListAsync();
        }

        public decimal KeySourceRoundOff(decimal score)
        {
            decimal keyScore = score;
            if (score < 0)
                return 0.00m;
            else if (score > 100)
                return 100.00m;

            return Math.Round(keyScore, MidpointRounding.AwayFromZero);
        }

        public async Task<List<ContributorsResponse>> GetAllContributorOfGoalKeyAsync(int goalType, GoalKey goalKey, UserIdentity identity, List<GoalKey> contributors)
        {

            bool isExternal = false;
            List<ContributorsResponse> contributorsResponse = new List<ContributorsResponse>();
            List<ContributorEmployeeResponse> allEmployee = new List<ContributorEmployeeResponse>();
            List<Teams> allTeams = new List<Teams>();
            List<GoalKeyHistory> goalkeyHistorys = new List<GoalKeyHistory>();

            int index = Constants.Zero;
            long sourceKeyId = Constants.ZeroId;

            sourceKeyId = goalKey.GoalKeyId;
            if (goalKey.ImportedId > Constants.Zero)
            {
                GoalKey sourceKey = await goalKeyRepo.FindOneAsync(x => x.GoalKeyId == goalKey.ImportedId);
                contributors?.Insert(index, sourceKey);
                sourceKeyId = sourceKey.GoalKeyId;
                index++;
            }

            contributors?.Insert(index, goalKey);

            if (contributors != null)
            {
                List<long> listTeamIds = new List<long>();

                List<long> listEmpIds = contributors.Select(x => (long)x.EmployeeId).Distinct().ToList();
                allEmployee = GetContributorEmployeeResponse(listEmpIds);

                List<long> listKrTeamIds = contributors.Select(x => x.TeamId ?? 0).Distinct().ToList();
                List<long> listEmployeeTeamIds = allEmployee.Select(x => x.TeamId).Distinct().ToList();
                listTeamIds.AddRange(listKrTeamIds);
                listTeamIds.AddRange(listEmployeeTeamIds);
                allTeams = _teamsRepo.GetQueryable().Where(x => listTeamIds.Contains(x.TeamId)).ToList();

                List<long> listkrIds = contributors.Select(x => x.GoalKeyId).Distinct().ToList();
                goalkeyHistorys = goalKeyHistoryRepo.GetQueryable().Where(x => listkrIds.Contains(x.GoalKeyId)).ToList();
            }

            foreach (GoalKey item in contributors)
            {
                if (allEmployee.Any(x => x.EmployeeId == item.EmployeeId))
                {
                    ContributorEmployeeResponse itemUser = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId);
                    string imagePath = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.ImagePath;
                    decimal contributorContribution = item.Score > 100 ? 100.00m : item.Score < 0 ? 0.00m : item.Score;
                    decimal contributorlastLoginScore = 0.0m;
                    Teams teamDetails = new Teams();
                    string teamName = string.Empty;
                    if (item.TeamId > 0)
                    {
                        isExternal = item.TeamId != itemUser?.TeamId;
                        teamDetails = allTeams.FirstOrDefault(x => x.TeamId == (isExternal ? Convert.ToInt64(itemUser?.TeamId) : item.TeamId));
                        teamName = teamDetails == null ? " " : teamDetails.TeamName;
                    }

                    if (identity.LastLoginDateTime != null)
                    {
                        GoalKeyHistory goalKeyHistory = goalkeyHistorys.Where(x => x.CreatedOn <= identity.LastLoginDateTime && x.GoalKeyId == item.GoalKeyId).OrderByDescending(x => x.HistoryId).FirstOrDefault();
                        if (goalKeyHistory != null)
                            contributorlastLoginScore = goalKeyHistory.Score;
                    }

                    contributorsResponse.Add(new ContributorsResponse
                    {
                        GoalType = goalType,
                        GoalId = item.GoalKeyId,
                        EmployeeId = item.EmployeeId,
                        FirstName = itemUser?.FirstName,
                        LastName = itemUser?.LastName,
                        ImagePath = imagePath != null ? imagePath.Trim() : imagePath,
                        Designation = itemUser?.Designation,
                        DueDate = item.DueDate,
                        TargetValue = item.TargetValue ?? 0,
                        CurrentValue = item.CurrentValue ?? 0,
                        KeyResult = item.KeyDescription,
                        ObjectiveName = item.GoalObjectiveId != 0 ? GetGoalObjective(item.GoalObjectiveId)?.ObjectiveName : null,
                        KrStatusId = item.KrStatusId ?? 0,
                        AssignmentTypeId = item.AssignmentTypeId ?? 0,
                        StartDate = item.StartDate ?? DateTime.UtcNow,
                        GoalStatusId = item.GoalStatusId ?? 0,
                        StartValue = item.StartValue ?? 0,
                        ContributorsContribution = contributorContribution,
                        UpdatedOn = LatestUpdateGoalKey(item.GoalKeyId) == null ? item.CreatedOn : LatestUpdateGoalKey(item.GoalKeyId)?.UpdatedOn,
                        IsSource = item.GoalKeyId == sourceKeyId,
                        LastLoginScore = contributorContribution - contributorlastLoginScore,
                        TeamId = teamDetails == null ? 0 : teamDetails.TeamId,
                        TeamName = teamName,
                        IsExternal = item.TeamId != itemUser?.TeamId,
                        IsSelfCreation = IsSelfCreation(item),
                        ColorCode = teamDetails == null ? "null" : teamDetails.Colorcode,
                        BackGroundColorCode = teamDetails == null ? "null" : teamDetails.BackGroundColorCode,
                        MetricId = item.MetricId ?? 0,
                        CurrencyId = item.CurrencyId ?? 0,
                        KrStatusName = item.KrStatusId == (int)KrStatus.Accepted ? Constants.Accepted : item.KrStatusId == (int)KrStatus.Declined ? Constants.Declined :
                        item.KrStatusId == (int)KrStatus.Pending ? Constants.Pending : IsSelfCreation(item) ? Constants.SelfAligned : "null",
                        IsAlreadyAligned = await IsTeamKrAlreadyAligned(Convert.ToInt64(item.EmployeeId), item.Source, item.GoalKeyId)
                    });
                }
            }
            List<ContributorsResponse> parent = contributorsResponse?.Where(x => x.IsSource).ToList();
            List<ContributorsResponse> owner = contributorsResponse?.Where(x => x.EmployeeId == identity.EmployeeId)?.Except(parent).ToList();
            List<ContributorsResponse> accepted = contributorsResponse?.Where(x => x.KrStatusId == (int)KrStatus.Accepted).OrderByDescending(x => x.ContributorsContribution).ThenByDescending(x => x.UpdatedOn).ToList();
            List<ContributorsResponse> excludeAcceptedDuplicates = accepted?.Except(parent).Except(owner).ToList();
            List<ContributorsResponse> pending = contributorsResponse?.Where(x => x.KrStatusId == (int)KrStatus.Pending).Except(owner).ToList();
            List<ContributorsResponse> declined = contributorsResponse?.Where(x => x.KrStatusId == (int)KrStatus.Declined).Except(owner).ToList();

            contributorsResponse = parent;
            contributorsResponse?.AddRange(owner);
            contributorsResponse?.AddRange(excludeAcceptedDuplicates);
            contributorsResponse?.AddRange(pending);
            contributorsResponse?.AddRange(declined);
            List<ContributorsResponse> distinctObjectivesContributors = contributorsResponse.GroupBy(x => x.EmployeeId).Select(x => x.FirstOrDefault()).ToList();
            contributorsResponse = distinctObjectivesContributors;

            return contributorsResponse;
        }
        public async Task<bool> KrProgressAudit(KRProgressAuditRequest request, UserIdentity userIdentity)
        {
            DateTime updateDate = DateTime.UtcNow;
            TeamCycleDetails cycleDetails = _teamCycleDetailsRepo.GetQueryable().FirstOrDefault(x => x.TeamCycleDetailId == request.CycleId);
            if (cycleDetails != null)
            {
                if (cycleDetails.CycleEndDate <= DateTime.UtcNow)
                    updateDate = cycleDetails.CycleEndDate;
            }
            ProgressAudit progressAudit = ProgressAuditRepo.GetQueryable().AsTracking().
                FirstOrDefault(x => x.GoalKeyId == request.GoalKeyId && x.ImportedId == request.ImportedId
                && x.EmployeeId == request.EmployeeId && x.UpdatedOn.Date == updateDate.Date);
            int progressAvg = GetContributorProgressAverage(request.GoalKeyId).Result;
            if (progressAudit == null)
            {
                ProgressAudit progress = new ProgressAudit
                {
                    GoalKeyId = request.GoalKeyId,
                    ImportedId = request.ImportedId,
                    EmployeeId = request.EmployeeId,
                    Score = Math.Round(request.MyScore, MidpointRounding.AwayFromZero),
                    CurrentValue = request.CurrentValue,
                    ContributorValue = request.ContributorValue,
                    ContributorAverage = progressAvg,
                    UpdatedBy = userIdentity.EmployeeId,
                    CycleId = request.CycleId,
                    UpdatedOn = updateDate
                };
                ProgressAuditRepo.Add(progress);
            }
            else
            {
                progressAudit.Score = Math.Round(request.MyScore, MidpointRounding.AwayFromZero);
                progressAudit.CurrentValue = request.CurrentValue;
                progressAudit.ContributorValue = request.ContributorValue;
                progressAudit.UpdatedBy = userIdentity.EmployeeId;
                progressAudit.ContributorAverage = progressAvg;
                progressAudit.UpdatedOn = updateDate;
                progressAudit.CycleId = request.CycleId;
                ProgressAuditRepo.Update(progressAudit);
            }
            UnitOfWorkAsync.SaveChanges();
            return true;
        }
        public async Task<int> GetContributorConfidenceAverage(long goalKeyId)
        {
            List<GoalKey> allContributors = await goalKeyRepo.GetQueryable().Where(x => (x.GoalKeyId == goalKeyId || x.ImportedId == goalKeyId) && x.KrStatusId == (int)KrStatus.Accepted && (x.IsActive ?? true)).ToListAsync();
            int confidenceAvg = allContributors.Count == 0 ? 0 : (int)Math.Round(allContributors.Average(x => x.ConfidenceId), MidpointRounding.AwayFromZero);
            return confidenceAvg;
        }
        public async Task<int> GetContributorProgressAverage(long goalKeyId)
        {
            List<GoalKey> allContributors = await goalKeyRepo.GetQueryable().Where(x => (x.GoalKeyId == goalKeyId || x.ImportedId == goalKeyId) && x.KrStatusId == (int)KrStatus.Accepted && (x.IsActive ?? true)).ToListAsync();
            int progressAvg = allContributors.Count == 0 ? 0 : (int)Math.Round(allContributors.Average(x => (decimal)x.MyScore), MidpointRounding.AwayFromZero);
            return progressAvg;
        }

        #region Private Methods
        private List<ContributorsDotResponse> SeparationContributors_GetContributors(List<GoalObjective> contributors, List<UserResponse> allEmployee, long organisationId, string MinimumOrganisationThreshold)
        {
            List<ContributorsDotResponse> contributorsResponse = new List<ContributorsDotResponse>();
            foreach (GoalObjective item in contributors)
            {
                if (allEmployee.Any(x => x.EmployeeId == item.EmployeeId))
                {
                    string imagePath = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.ImagePath;
                    long GoalkeyId = GetGoalkeyId(item.GoalObjectiveId);
                    contributorsResponse.Add(new ContributorsDotResponse
                    {
                        GoalObjectiveId = item.GoalObjectiveId,
                        EmployeeId = item.EmployeeId,
                        FirstName = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.FirstName,
                        LastName = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.LastName,
                        ImagePath = imagePath != null ? imagePath.Trim() : imagePath,
                        Designation = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.Designation,
                        Score = item.Score,
                        ScoreRange = item.Score < Convert.ToDecimal(MinimumOrganisationThreshold) ? Constants.Lowest : Constants.Highest,
                        Progress = item.Progress,
                        ObjectiveDescription = item.ObjectiveDescription,
                        ObjectiveName = item.ObjectiveName,
                        KrCount = GetKrCount(item.GoalObjectiveId),
                        OrganisationId = organisationId,
                        ObjCount = GetObjCount(item.GoalObjectiveId),
                        DueDate = GoalkeyId != 0 ? GetDueDate(GoalkeyId) : DateTime.UtcNow
                    });
                }
            }

            return contributorsResponse;
        }

        private bool IsSelfCreation(GoalKey goalKey)
        {
            bool isSelfCreated = true;

            if (goalKey.ImportedId > 0)
            {
                isSelfCreated = goalKey.CreatedBy == Convert.ToInt64(goalKey.EmployeeId);
            }

            return isSelfCreated;
        }

        private List<ContributorsResponse> RemoveParentFromContributorList(List<ContributorsResponse> contributorsResponses, long empId)
        {
            List<ContributorsResponse> item = new List<ContributorsResponse>(contributorsResponses);
            if (item.Count > 0 && item[0].EmployeeId != empId)
            {
                item.Remove(item[0]);
            }

            return item;
        }

        private List<ContributorEmployeeResponse> GetContributorEmployeeResponse(List<long> empIds)
        {
            List<ContributorEmployeeResponse> contributorEmployeeResponses = new List<ContributorEmployeeResponse>();

            contributorEmployeeResponses = (from p in _employeeRepo.GetQueryable().Where(x => empIds.Contains(x.EmployeeId))
                                            join q in _employeeTeamMappingsRepo.GetQueryable()
                                            on p.EmployeeId equals q.EmployeeId
                                            select new ContributorEmployeeResponse
                                            {
                                                FirstName = p.FirstName,
                                                LastName = p.LastName,
                                                Designation = p.Designation,
                                                EmailId = p.EmailId,
                                                EmployeeCode = p.EmployeeCode,
                                                EmployeeId = p.EmployeeId,
                                                ImagePath = p.ImagePath,
                                                TeamId = q.TeamId
                                            }).ToList();

            return contributorEmployeeResponses;
        }

        private int GetPraiseType(List<RecognitionAudit> audits, decimal score)
        {
            int praiseType = 0;
            if (score < 100)
            {
                praiseType = 0;
            }
            else if (score >= 100 && audits.Count() == 0)
            {
                praiseType = 1;
            }
            else if (score >= 100 && audits.Any())
            {
                praiseType = 2;
            }
            return praiseType;
        }
        #endregion Private Methods

        #region Teams
        public async Task<OrganizationDetailsResponse> GetParentTeamDetails(string jwtToken = null)
        {
            OrganizationDetailsResponse deatils = new OrganizationDetailsResponse();
            HttpClient httpClient = GetHttpClient(jwtToken);
            httpClient.BaseAddress = new Uri(Configuration.GetSection("OkrUser:BaseUrl").Value);
            HttpResponseMessage response = await httpClient.GetAsync($"organization/parent");
            if (response.IsSuccessStatusCode)
            {
                PayloadCustom<OrganizationDetailsResponse> payload = JsonConvert.DeserializeObject<PayloadCustom<OrganizationDetailsResponse>>(await response.Content.ReadAsStringAsync());
                deatils = payload.Entity;
            }

            return deatils;
        }

        public OrganisationCycleDetails GetOrganisationCycleDurationId(long orgId, string jwtToken)
        {
            OrganisationCycleDetails organizationCycle = new OrganisationCycleDetails();
            if (jwtToken != "")
            {
                using HttpClient httpClient = GetHttpClient(jwtToken);

                httpClient.BaseAddress = new Uri(Configuration.GetSection("OkrUser:BaseUrl").Value);
                HttpResponseMessage response = httpClient.GetAsync($"cycles/TeamCycleDetails").Result;
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = response.Content.ReadAsStringAsync().Result;
                    PayloadCustom<OrganisationCycleDetails> organizationCycleDetails = JsonConvert.DeserializeObject<PayloadCustom<OrganisationCycleDetails>>(apiResponse);
                    organizationCycle = organizationCycleDetails.Entity;

                }

            }

            return organizationCycle;
        }

        public async Task<List<TeamDetails>> GetTeamEmployees()
        {

            List<TeamDetails> teamDetails = new List<TeamDetails>();
            HttpClient httpClient = GetHttpClient(_systemService.UserToken);
            httpClient.BaseAddress = new Uri(Configuration.GetSection("OkrUser:BaseUrl").Value);
            HttpResponseMessage response = httpClient.GetAsync($"employeeTeam/TeamEmployeesDetails").Result;
            if (!response.IsSuccessStatusCode) return teamDetails;
            PayloadCustom<TeamDetails> payload = JsonConvert.DeserializeObject<PayloadCustom<TeamDetails>>(await response.Content.ReadAsStringAsync());
            teamDetails = payload.EntityList;
            return teamDetails;
        }

        public async Task<List<TeamResponse>> GetParentDetails(string jwtToken = null)
        {

            List<TeamResponse> deatils = new List<TeamResponse>();
            HttpClient httpClient = GetHttpClient(jwtToken);

            string cacheKey = _systemService.TenantId + Constants.TeamsDetails;
            string serializedList;
            byte[] redisList = _distributedCache.Get(cacheKey);
            if (redisList != null)
            {
                serializedList = Encoding.UTF8.GetString(redisList);
                List<TeamResponse> resDeserializeObject = JsonConvert.DeserializeObject<List<TeamResponse>>(serializedList);
                deatils = resDeserializeObject;
            }
            else
            {
                httpClient.BaseAddress = new Uri(Configuration.GetSection("OkrUser:BaseUrl").Value);
                HttpResponseMessage response = await httpClient.GetAsync($"teams?pageIndex=1&pageSize=9999");
                if (response.IsSuccessStatusCode)
                {
                    PayloadCustom<TeamResponse> payload = JsonConvert.DeserializeObject<PayloadCustom<TeamResponse>>(await response.Content.ReadAsStringAsync());
                    deatils = payload.EntityList;

                    serializedList = JsonConvert.SerializeObject(payload.EntityList);
                    redisList = Encoding.UTF8.GetBytes(serializedList);
                    DistributedCacheEntryOptions options = new DistributedCacheEntryOptions().SetAbsoluteExpiration(DateTime.Now.AddMinutes(Configuration.GetValue<int>("Redis:ExpiryTime")))
                        .SetSlidingExpiration(TimeSpan.FromMinutes(Configuration.GetValue<int>("Redis:SlidingExpireTime")));
                    _distributedCache.Set(cacheKey, redisList, options);
                }

            }
            return deatils;
        }

        public async Task<List<TeamResponse>> GetAllTeams()
        {
            PayloadCustom<TeamResponse> payload = new PayloadCustom<TeamResponse>();
            HttpClient httpClient = GetHttpClient(_systemService.UserToken);
            httpClient.BaseAddress = new Uri(Configuration.GetValue<string>("OkrUser:BaseUrl"));
            HttpResponseMessage response = await httpClient.GetAsync($"teams?pageIndex=1&pageSize=99999");
            if (!response.IsSuccessStatusCode) return payload.EntityList;
            payload = JsonConvert.DeserializeObject<PayloadCustom<TeamResponse>>(await response.Content.ReadAsStringAsync());
            return payload.EntityList;
        }

        public async Task<SubTeamDetails> GetTeamDetailsById(long teamId)
        {
            PayloadCustom<SubTeamDetails> payload = new PayloadCustom<SubTeamDetails>();
            HttpClient httpClient = GetHttpClient(_systemService.UserToken);
            httpClient.BaseAddress = new Uri(Configuration.GetValue<string>("OkrUser:BaseUrl"));
            HttpResponseMessage response = httpClient.GetAsync($"teams/teamdetails/" + teamId).Result;
            if (!response.IsSuccessStatusCode) return payload.Entity;
            payload = JsonConvert.DeserializeObject<PayloadCustom<SubTeamDetails>>(await response.Content.ReadAsStringAsync());
            return payload.Entity;
        }

        #endregion

        #region Logger
        public void LoggingInfo(LogModel logModel)
        {
            StringBuilder msg = new StringBuilder(" TenantId: " + logModel.CommonLogModel.TenantId + " Origin: " + logModel.CommonLogModel.Origin + " Service: Okr-Service" + " Action: " + logModel.CommonLogModel.Action + " EmailId: " + logModel.CommonLogModel.EmailId + " UniqueId: " + logModel.UniqueId);
            switch (logModel.UniqueId)
            {
                case Constants.ObjCreated:
                    msg.Append(" CustomMsg : " + Constants.ObjStatus + logModel.ObjStatus + Constants.ObjCycle + logModel.ObjCycle);
                    Logger.LogInformation(Convert.ToString(msg));
                    break;
                case Constants.ObjUpdated:
                    msg.Append(" CustomMsg : " + Constants.ObjStatus + logModel.ObjStatus + Constants.ObjCycle + logModel.ObjCycle);
                    Logger.LogInformation(Convert.ToString(msg));
                    break;
                case Constants.ObjDeleted:
                    Logger.LogInformation(Convert.ToString(msg));
                    break;
                case Constants.SearchUser:
                    msg.Append(" CustomMsg : " + Constants.SearchUserId + logModel.SearchUserId);
                    Logger.LogInformation(Convert.ToString(msg));
                    break;
                default:
                    Logger.LogInformation(Convert.ToString(msg));
                    break;
            }
        }
        #endregion

        #region Report
        public async Task AuditEngagementReport(CreateEngagementReportRequest request)
        {
            ServiceSettingUrlResponse settings = _systemService.KeyVaultService.GetSettingsAndUrls().Result;
            ClientDetail clientDetail = SetClientDetail();
            clientDetail.BaseUrl = settings.ReportBaseAddress;
            AzureBusPayload<CreateEngagementReportRequest> payload = new AzureBusPayload<CreateEngagementReportRequest>
            {
                Data = request,
                AzureBusServiceName = AzureBusServiceName.Report,
                ClientDetail = clientDetail,
                QueueName = Constants.QueueReport
            };
            _client = new ServiceBusClient(settings.AzureConnectionString);
            _clientSender = _client.CreateSender(Constants.EmailTopicName);
            ServiceBusMessage message = new ServiceBusMessage(JsonSerializer.Serialize(payload));
            await _clientSender.SendMessageAsync(message).ConfigureAwait(false);
        }
        #endregion

        #region Conversation
        public async Task<List<UnreadConversationResponse>> GetUnreadConversation(long empId)
        {
            PayloadCustom<UnreadConversationResponse> payload = new PayloadCustom<UnreadConversationResponse>();
            HttpClient httpClient = GetHttpClient(_systemService.UserToken);
            httpClient.BaseAddress = new Uri(Configuration.GetValue<string>("ConversationService:BaseUrl"));
            HttpResponseMessage response = await httpClient.GetAsync($"conversation/unreadConversation?empId=" + empId);
            if (!response.IsSuccessStatusCode) return payload.EntityList;
            payload = JsonConvert.DeserializeObject<PayloadCustom<UnreadConversationResponse>>(await response.Content.ReadAsStringAsync());
            return payload.EntityList;
        }

        #endregion

        #region Email and notification

        public async Task UpdateNotificationText(UpdateNotificationUrlRequest updateNotificationUrlRequest)
        {
            HttpClient httpClient = GetHttpClient(_systemService.UserToken);
            httpClient.BaseAddress = new Uri(Configuration.GetSection("Notifications:BaseUrl").Value);
            HttpResponseMessage response = await httpClient.PutAsJsonAsync($"api/v2/OkrNotifications/UpdateNotificationURL", updateNotificationUrlRequest);
            Console.Write(response.IsSuccessStatusCode ? "Success" : "Error");
        }

        public async Task<NotificationsDetailsResponse> GetNotifications(long id, string jwtToken = null)
        {
            NotificationsDetailsResponse details = new NotificationsDetailsResponse();
            HttpClient httpClient = GetHttpClient(jwtToken);
            httpClient.BaseAddress = new Uri(Configuration.GetSection("Notifications:BaseUrl").Value);
            HttpResponseMessage response = await httpClient.GetAsync($"api/v2/OkrNotifications/GetNotifications?id=" + id);
            if (response.IsSuccessStatusCode)
            {
                PayloadCustom<NotificationsDetailsResponse> payload = JsonConvert.DeserializeObject<PayloadCustom<NotificationsDetailsResponse>>(await response.Content.ReadAsStringAsync());
                details = payload.Entity;
            }

            return details;
        }

        public void Notifications(NotificationsCommonRequest request, ServiceSettingUrlResponse settings)
        {
            NotificationsRequest notificationsRequest = new NotificationsRequest()
            {
                By = request.By,
                Url = request.Url,
                Text = request.NotificationText,
                AppId = request.AppId,
                NotificationType = request.NotificationType,
                MessageType = request.MessageType,
                To = request.NotificationToList ?? new List<long>() { request.To },
                Actionable = request.Actionable,
                NotificationOnId = request.NotificationOnId,
                NotificationOnTypeId = request.NotificationOnTypeId
            };
            SaveNotification(notificationsRequest, settings);
        }

        public void SaveNotification(NotificationsRequest request, ServiceSettingUrlResponse settings)
        {
            ClientDetail clientDetail = SetClientDetail();
            clientDetail.BaseUrl = settings.NotificationBaseAddress;
            AzureBusPayload<NotificationsRequest> payload = new AzureBusPayload<NotificationsRequest>
            {
                Data = request,
                AzureBusServiceName = AzureBusServiceName.Notification,
                ClientDetail = clientDetail
            };
            _client = new ServiceBusClient(settings.AzureConnectionString);
            _clientSender = _client.CreateSender(Constants.NotificationTopicName);
            ServiceBusMessage message = new ServiceBusMessage(JsonSerializer.Serialize(payload));
            _clientSender.SendMessageAsync(message);
        }

        public void SendEmail(MailRequest mailRequest, ServiceSettingUrlResponse settings)
        {
            bool isLicense = false;
            PayloadCustom<TenantMasterResponse> tenantMasterResponse = GetTenantMaster(_systemService.TenantId).Result;
            if (tenantMasterResponse.Entity != null)
            {
                isLicense = tenantMasterResponse.Entity.IsLicensed ?? false;
            }
            if (isLicense)
            {
                ClientDetail clientDetail = SetClientDetail();
                clientDetail.BaseUrl = settings.NotificationBaseAddress;
                AzureBusPayload<MailRequest> payload = new AzureBusPayload<MailRequest>
                {
                    Data = mailRequest,
                    AzureBusServiceName = AzureBusServiceName.Email,
                    ClientDetail = clientDetail,
                    QueueName = Constants.QueueEmail
                };
                _client = new ServiceBusClient(settings.AzureConnectionString);
                _clientSender = _client.CreateSender(Constants.EmailTopicName);
                ServiceBusMessage message = new ServiceBusMessage(JsonSerializer.Serialize(payload));
                _clientSender.SendMessageAsync(message);
            }
        }

        public async Task<MailerTemplateRequest> GetMailerTemplate(string templateCode, string jwtToken = null)
        {
            MailerTemplateRequest template = new MailerTemplateRequest();
            HttpClient httpClient = GetHttpClient(jwtToken);
            httpClient.BaseAddress = new Uri(Configuration.GetSection("Notifications:BaseUrl").Value);
            HttpResponseMessage response = await httpClient.GetAsync($"api/v2/OkrNotifications/GetTemplate?templateCode=" + templateCode);
            if (response.IsSuccessStatusCode)
            {
                PayloadCustom<MailerTemplateRequest> payload = JsonConvert.DeserializeObject<PayloadCustom<MailerTemplateRequest>>(await response.Content.ReadAsStringAsync());
                template = payload.Entity;
            }

            return template;
        }

        public async Task<bool> DraftToPublicUserNotificationsAndEmails(List<NoteDraftEmailRequest> goal, string jwtToken = null)
        {
            HttpClient httpClient = GetHttpClient(jwtToken);
            httpClient.BaseAddress = new Uri(Configuration.GetSection("ConversationService:BaseUrl").Value);
            PayloadCustom<bool> payload = new PayloadCustom<bool>();
            HttpResponseMessage response = await httpClient.PostAsJsonAsync($"notes/PublicOKRSendNotificationsAndEmailsTagUser", goal);
            if (response.IsSuccessStatusCode)
                payload = JsonConvert.DeserializeObject<PayloadCustom<bool>>(await response.Content.ReadAsStringAsync());

            return payload is { IsSuccess: true };
        }
        #endregion

        #region SignalR
        public async Task<bool> CallSignalRFunctionForContributors(SignalrRequestModel signalrRequestModel)
        {
            bool result = false;
            if (!string.IsNullOrWhiteSpace(signalrRequestModel.BroadcastTopic))
            {
                if (signalrRequestModel.BroadcastValue != null || signalrRequestModel.EmployeeId > 0)
                {
                    string url = Configuration.GetSection("SignalR:SignalRAzureFunctionEndpoint").Value;
                    using HttpClient httpClient = new HttpClient();
                    httpClient.DefaultRequestHeaders
                       .Accept
                       .Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    using HttpResponseMessage response = await httpClient.
                        PostAsJsonAsync(url, signalrRequestModel);

                    if (response.IsSuccessStatusCode)
                    {
                        result = response.IsSuccessStatusCode;
                    }
                }
            }
            return result;
        }
        #endregion

        public HttpClient GetHttpClient(string jwtToken)
        {
            HttpClient httpClient = _systemService.SystemHttpClient();

            string identity = string.Empty;
            bool hasIdentity = _systemService.HttpContext.Request.Headers.TryGetValue("UserIdentity", out Microsoft.Extensions.Primitives.StringValues userIdentity);
            if (hasIdentity)
            {
                identity = userIdentity;
            }
            bool hasTenant = _systemService.HttpContext.Request.Headers.TryGetValue("TenantId", out Microsoft.Extensions.Primitives.StringValues tenantId);
            if ((!hasTenant && _systemService.HttpContext.Request.Host.Value.Contains("localhost")))
                tenantId = _servicesAggregateService.Configuration.GetValue<string>("TenantId");
            string domain;
            bool hasOrigin = _systemService.HttpContext.Request.Headers.TryGetValue("OriginHost", out Microsoft.Extensions.Primitives.StringValues origin);
            if (!hasOrigin && _systemService.HttpContext.Request.Host.Value.Contains("localhost"))
                domain = _servicesAggregateService.Configuration.GetValue<string>("FrontEndUrl").ToString();
            else
                domain = string.IsNullOrEmpty(origin) ? string.Empty : origin.ToString();
            string res = _servicesAggregateService.Configuration.GetSection("User:BaseUrl").Value;
            httpClient.BaseAddress = _systemService.SystemUri(res);

            string token = !string.IsNullOrEmpty(jwtToken) ? jwtToken : _systemService.UserToken;
            httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
            httpClient.DefaultRequestHeaders.Add("TenantId", tenantId.ToString());
            httpClient.DefaultRequestHeaders.Add("OriginHost", domain);
            httpClient.DefaultRequestHeaders.Add("UserIdentity", identity);
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return httpClient;
        }

        public ClientDetail SetClientDetail()
        {
            string identity = string.Empty;
            bool hasIdentity = _systemService.HttpContext.Request.Headers.TryGetValue("UserIdentity", out Microsoft.Extensions.Primitives.StringValues userIdentity);
            if (hasIdentity)
            {
                identity = userIdentity;
            }
            string domain;
            bool hasOrigin = _systemService.HttpContext.Request.Headers.TryGetValue("OriginHost", out Microsoft.Extensions.Primitives.StringValues origin);
            if (!hasOrigin && _systemService.HttpContext.Request.Host.Value.Contains("localhost"))
                domain = _servicesAggregateService.Configuration.GetValue<string>("FrontEndUrl").ToString();
            else
                domain = string.IsNullOrEmpty(origin) ? string.Empty : origin.ToString();

            bool hasTenant = _systemService.HttpContext.Request.Headers.TryGetValue("TenantId", out Microsoft.Extensions.Primitives.StringValues tenantId);
            if ((!hasTenant && _systemService.HttpContext.Request.Host.Value.Contains("localhost")))
                tenantId = _servicesAggregateService.Configuration.GetValue<string>("TenantId");

            ClientDetail clientDetail = new ClientDetail()
            {
                OriginHost = domain,
                Token = _systemService.UserToken,
                TenantId = tenantId,
                UserIdentity = identity
            };
            return clientDetail;
        }

        #region ImpersonateAuditLog
        public async Task ImpersonateAuditLog(AuditLogRequest auditLogRequest)
        {
            ServiceSettingUrlResponse settings = _systemService.KeyVaultService.GetSettingsAndUrls().Result;
            ClientDetail clientDetail = SetClientDetail();
            clientDetail.BaseUrl = settings.ReportBaseAddress;
            AzureBusPayload<AuditLogRequest> payload = new AzureBusPayload<AuditLogRequest>
            {
                Data = auditLogRequest,
                AzureBusServiceName = AzureBusServiceName.AuditLog,
                ClientDetail = clientDetail,
                QueueName = Constants.QueueAuditLog
            };
            _client = new ServiceBusClient(settings.AzureConnectionString);
            _clientSender = _client.CreateSender(Constants.EmailTopicName);
            ServiceBusMessage message = new ServiceBusMessage(JsonSerializer.Serialize(payload));
            await _clientSender.SendMessageAsync(message).ConfigureAwait(false);
        }
        #endregion

        public async Task<PayloadCustom<TenantMasterResponse>> GetTenantMaster(string tenantId)
        {
            PayloadCustom<TenantMasterResponse> tenantMaster = new PayloadCustom<TenantMasterResponse>();
            HttpClient httpClient = GetHttpClient(_systemService.UserToken);
            httpClient.BaseAddress = _systemService.SystemUri(_systemService.KeyVaultService.GetSettingsAndUrls().Result.TenantBaseAddress);
            HttpResponseMessage response = await httpClient.GetAsync($"Tenant/" + tenantId);
            if (response.IsSuccessStatusCode)
            {
                PayloadCustom<TenantMasterResponse> payload = JsonConvert.DeserializeObject<PayloadCustom<TenantMasterResponse>>(await response.Content.ReadAsStringAsync());
                tenantMaster = payload;
            }
            else
            {
                tenantMaster.Status = (int)response.StatusCode;
                tenantMaster.MessageList.Add("Message", response.ReasonPhrase);

            }
            return tenantMaster;
        }

        public async Task<PayloadCustom<string>> GetTenantIndustryType(string tenantId)
        {
            PayloadCustom<string> tenantMaster = new PayloadCustom<string>();
            HttpClient httpClient = GetHttpClient(_systemService.UserToken);
            httpClient.BaseAddress = _systemService.SystemUri(_systemService.KeyVaultService.GetSettingsAndUrls().Result.TenantBaseAddress);
            HttpResponseMessage response = await httpClient.GetAsync($"GetIndustryType?tenantId=" + tenantId);
            if (response.IsSuccessStatusCode)
            {
                PayloadCustom<string> payload = JsonConvert.DeserializeObject<PayloadCustom<string>>(await response.Content.ReadAsStringAsync());
                tenantMaster = payload;
            }
            else
            {
                tenantMaster.Status = (int)response.StatusCode;
                tenantMaster.MessageList.Add("Message", response.ReasonPhrase);

            }
            return tenantMaster;
        }

        public decimal GetActualScore(decimal curentValue, decimal contributorValue, decimal score, int metricType)
        {
            decimal actualScore = 0;
            if (metricType == (int)MetricType.Percentage)
            {
                actualScore = score;
            }
            else
            {
                actualScore = (curentValue + contributorValue);
            }

            return actualScore;
        }

        public async Task CreateRecentSearches(CreateRecentSearchRequest request, UserIdentity userIdentity)
        {
            RecentSearchDetails recentsearch = new RecentSearchDetails
            {
                SearchId = request.SearchId,
                SearchText = request.SearchText,
                ModuleId = request.ModuleId,
                SearchType = request.SearchType,
                CreatedOn = DateTime.UtcNow,
                CreatedBy = userIdentity.EmployeeId,
                IsActive = true
            };
            await recentSearchDetailsRepo.AddAsync(recentsearch);
            await UnitOfWorkAsync.SaveChangesAsync();
        }

        public async Task<List<RecentSearchResponse>> RecentSearches(long empId)
        {
            List<RecentSearchResponse> recentDetails = new List<RecentSearchResponse>();
            List<RecentSearchDetails> recentSearch = await recentSearchDetailsRepo.GetQueryable().Where(x => x.CreatedBy == empId && x.IsActive && x.ModuleId == (int)RecentSearchModule.Alignment).OrderByDescending(x => x.RecentSearchDetailsId).ToListAsync();
            List<long> empIds = recentSearch.Select(x => x.SearchId).ToList();
            List<Employees> userDetails = await _employeeRepo.GetQueryable().Where(x => empIds.Contains(x.EmployeeId)).ToListAsync();
            if (recentSearch.Count > 0)
            {
                foreach (RecentSearchDetails recent in recentSearch)
                {
                    recentDetails.Add(new RecentSearchResponse
                    {
                        FirstName = userDetails.FirstOrDefault(x => x.EmployeeId == recent.SearchId).FirstName,
                        LastName = userDetails.FirstOrDefault(x => x.EmployeeId == recent.SearchId).LastName,
                        Name = recent.SearchText,
                        ImagePath = userDetails.FirstOrDefault(x => x.EmployeeId == recent.SearchId).ImagePath,
                        EmployeeId = recent.SearchId,
                        EmailId = userDetails.FirstOrDefault(x => x.EmployeeId == recent.SearchId).EmailId,
                        Designation = userDetails.FirstOrDefault(x => x.EmployeeId == recent.SearchId).Designation
                    });
                }

            }
            List<RecentSearchResponse> details = recentDetails.GroupBy(x => x.EmployeeId).Select(x => x.FirstOrDefault()).Take(5).ToList();
            return details;

        }

        public async Task<List<TimeframeResponse>> GetAllTimeframe()
        {
            List<TimeframeResponse> payload = new List<TimeframeResponse>();
            List<TimeframeResponse> soTimeFrames = await (from rec in _soTimeframe.GetQueryable().Where(x => x.IsActive)

                                                          select new TimeframeResponse
                                                          {
                                                              SoTimeframeId = rec.SoTimeframeId,
                                                              EndDate = rec.EndDate.Date.Date,
                                                              StartDate = rec.StartDate,
                                                              Status = rec.StartDate.Date > DateTime.UtcNow.Date ? (int)TimeFrameStatus.Future :
                                                              rec.EndDate.Date < DateTime.UtcNow.Date ? (int)TimeFrameStatus.Past : (int)TimeFrameStatus.Current

                                                          }).OrderBy(x => x.SoTimeframeId).ToListAsync();


            List<SoTimeframeResponse> soDetails = await (from rec in _soTimeframe.GetQueryable().Where(x => x.IsActive)
                                                         join det in _soDetails.GetQueryable().Where(x => x.IsActive)
                                                         on rec.SoTimeframeId equals det.SoTimeframeId
                                                         select new SoTimeframeResponse
                                                         {
                                                             SoTimeframeId = rec.SoTimeframeId,
                                                             EndDate = rec.EndDate.Date,
                                                             StartDate = rec.StartDate.Date,
                                                             Status = rec.StartDate.Date > DateTime.UtcNow.Date ? (int)TimeFrameStatus.Future :
                                                                rec.EndDate.Date < DateTime.UtcNow.Date ? (int)TimeFrameStatus.Past : (int)TimeFrameStatus.Current
                                                             ,
                                                             SoCreatedOn = det.CreatedOn
                                                         }).OrderBy(x => x.SoCreatedOn).ToListAsync();


            List<SoTimeframeResponse> currentSoDetails = new List<SoTimeframeResponse>();
            List<SoTimeframeResponse> pastSoDetails = new List<SoTimeframeResponse>();
            List<SoTimeframeResponse> futureSoDetails = new List<SoTimeframeResponse>();
            //filter
            currentSoDetails = soDetails.Where(x => x.Status == (int)TimeFrameStatus.Current).ToList();
            pastSoDetails = soDetails.Where(x => x.Status == (int)TimeFrameStatus.Past).ToList();
            futureSoDetails = soDetails.Where(x => x.Status == (int)TimeFrameStatus.Future).ToList();

            int timeFrameType = (int)TimeFrameStatus.Current;
            int soTimeFrameSelectedId = 0;
            bool isOnlyPast = false;
            SoTimeframeResponse topOneSelected = new SoTimeframeResponse();
            //if (currentSoDetails.Any())//1  14218
            //    timeFrameType = (int)TimeFrameStatus.Current;

            if (currentSoDetails.Any()) // case 1
            {
                timeFrameType = (int)TimeFrameStatus.Current;
                topOneSelected = currentSoDetails.OrderBy(x => x.SoCreatedOn).FirstOrDefault();
                if (topOneSelected != null)
                    soTimeFrameSelectedId = topOneSelected.SoTimeframeId;

            }
            else
            {
                if (!currentSoDetails.Any() && pastSoDetails.Any() && !futureSoDetails.Any())// Only Past show latest Past case 2 
                {
                    timeFrameType = (int)TimeFrameStatus.Past;
                    topOneSelected = pastSoDetails.OrderByDescending(x => x.SoCreatedOn).FirstOrDefault();
                    if (topOneSelected != null)
                        soTimeFrameSelectedId = topOneSelected.SoTimeframeId;

                    isOnlyPast = true;
                }
                else
                {
                    if (!currentSoDetails.Any() && !pastSoDetails.Any() && futureSoDetails.Any()) //3 Only Future Nearest Future
                    {
                        timeFrameType = (int)TimeFrameStatus.Future;  //.Where(d => d >= DateTime.Today)
                        topOneSelected = futureSoDetails.OrderBy(x => x.SoCreatedOn).FirstOrDefault();
                        if (topOneSelected != null)
                            soTimeFrameSelectedId = topOneSelected.SoTimeframeId;
                    }
                    else
                    {
                        if (currentSoDetails.Any() && pastSoDetails.Any() && futureSoDetails.Any()) // case 4 Current then FirstCreated
                        {
                            timeFrameType = (int)TimeFrameStatus.Current;
                            topOneSelected = currentSoDetails.OrderBy(x => x.SoCreatedOn).FirstOrDefault();
                            if (topOneSelected != null)
                                soTimeFrameSelectedId = topOneSelected.SoTimeframeId;

                        }
                        else
                        {

                            if (!currentSoDetails.Any() && pastSoDetails.Any() && futureSoDetails.Any())//5
                            {
                                timeFrameType = (int)TimeFrameStatus.Future;  //.Where(d => d >= DateTime.Today)
                                topOneSelected = futureSoDetails.OrderBy(x => x.SoCreatedOn).FirstOrDefault();
                                if (topOneSelected != null)
                                    soTimeFrameSelectedId = topOneSelected.SoTimeframeId;
                            }
                        }
                    }
                }

            }

            foreach (TimeframeResponse timeframe in soTimeFrames.Where(x => x.Status == timeFrameType && x.SoTimeframeId == soTimeFrameSelectedId)) //6
            {
                timeframe.IsSelectedTimeFrame = true;
                if (isOnlyPast) //For UI Only
                    timeframe.Status = (int)TimeFrameStatus.Current;
                break;
            }

            if (soTimeFrames.Any())
            {
                soTimeFrames = soTimeFrames.OrderBy(x => x.StartDate).ThenBy(x => x.EndDate).ToList();
                payload = soTimeFrames;
            }
            return payload;

        }

        public List<CteResponse> GetSubCascadingGroupAlignment(long goalKeyId)
        {
            List<CteResponse> cteList = new List<CteResponse>();
            List<CteResponse> matches = new List<CteResponse>();

            List<GoalKey> keyDetails = goalKeyRepo.GetQueryable()
                .Where(x => x.GoalKeyId == goalKeyId
                && (x.IsActive ?? true)).ToList();

            if (keyDetails.Count > 0)
            {
                foreach (GoalKey itemResult in keyDetails)
                {
                    CteResponse goalKey = new CteResponse
                    {
                        GoalKeyId = itemResult.GoalKeyId,
                        GoalObjectiveId = itemResult.GoalObjectiveId,
                        ImportedId = itemResult.ImportedId ?? 0,
                        Source = itemResult.Source,
                    };
                    matches.Add(goalKey);
                }
            }
            if (matches.Any())
                cteList.AddRange(TraverseSubsGroupAlignment(matches));

            return cteList;
        }

        public List<CteResponse> TraverseSubsGroupAlignment(List<CteResponse> resultSet)
        {
            List<CteResponse> compList = new List<CteResponse>();
            compList.AddRange(resultSet);
            List<CteResponse> childrenList = new List<CteResponse>();
            for (int i = 0; i < resultSet.Count; i++)
            {
                // Get all subCompList of each                 
                List<GoalKey> keyDetails = goalKeyRepo.GetQueryable()
                    .Where(x => x.ImportedId == resultSet[i].GoalKeyId
                && (x.IsActive ?? true) && x.IsGroupTarget).ToList();

                if (keyDetails.Count > 0)
                {
                    foreach (GoalKey itemResult in keyDetails)
                    {
                        CteResponse goalKey = new CteResponse
                        {
                            GoalKeyId = itemResult.GoalKeyId,
                            GoalObjectiveId = itemResult.GoalObjectiveId,
                            ImportedId = itemResult.ImportedId ?? 0,
                            Source = itemResult.Source,

                        };
                        childrenList.Add(goalKey);
                    }
                }

                if (childrenList.Any())
                    compList.AddRange(TraverseSubsGroupAlignment(childrenList));
            }
            return compList;
        }

        public string GetProgressColorCode(int progress)
        {
            if (progress == (int)ProgressMaster.NotStarted)
                return "D5DAE1";
            else if (progress == (int)ProgressMaster.AtRisk)
                return "FF0000";
            else if (progress == (int)ProgressMaster.Lagging)
                return "FF9401";
            else if (progress == (int)ProgressMaster.OnTrack)
                return "07A363";
            else return "";
        }

        public decimal GetActualContribution(GoalKey selfKr, GoalKey contributorGoalKey)
        {
            decimal actualContribution = 0.00M;
            decimal ownerValueToBeAchive = selfKr.TargetValue > selfKr.StartValue ? (decimal)(selfKr.TargetValue - selfKr.StartValue) : (decimal)(selfKr.StartValue - selfKr.TargetValue);


            if (selfKr.EmployeeId == contributorGoalKey.EmployeeId)
            {
                // decimal ContributorValue = selfKr.MetricId == (int)Metrics.Percentage ? 0 : (decimal)selfKr.ContributorValue;

                decimal actualProgress = selfKr.TargetValue > selfKr.StartValue ? (decimal)(selfKr.CurrentValue - selfKr.StartValue) : (decimal)(selfKr.StartValue - selfKr.CurrentValue);
                actualContribution = ownerValueToBeAchive == 0 ? 0 : (actualProgress / ownerValueToBeAchive) * 100;
            }
            else
            {
                decimal actualProgress = contributorGoalKey.TargetValue > contributorGoalKey.StartValue ? (decimal)(contributorGoalKey.CurrentValue - contributorGoalKey.StartValue) + (decimal)contributorGoalKey.ContributorValue : (decimal)(contributorGoalKey.StartValue - contributorGoalKey.CurrentValue) + (decimal)contributorGoalKey.ContributorValue;
                actualContribution = ownerValueToBeAchive == 0 ? 0 : (actualProgress / ownerValueToBeAchive) * 100;
            }
            return Math.Round(actualContribution, MidpointRounding.AwayFromZero);
        }

        public decimal GetRealScore(GoalKey contributorGoalKey, GoalKey selfKey)
        {
            decimal MyownProgress = 0.00M;
            decimal MytotalProgressToAchive = 0.00M;
            decimal myscore = 0.00M;
            if (contributorGoalKey.MetricId != (int)Metrics.Percentage)
            {
                bool isAnyScore = contributorGoalKey.CurrentValue != contributorGoalKey.StartValue;
                if (selfKey.GoalKeyId == contributorGoalKey.GoalKeyId)
                {
                    MyownProgress = contributorGoalKey.TargetValue > contributorGoalKey.StartValue ? Convert.ToDecimal(contributorGoalKey.CurrentValue - contributorGoalKey.OwnStartValue) : !isAnyScore ? 0 : Convert.ToDecimal(contributorGoalKey.OwnStartValue - contributorGoalKey.CurrentValue);
                    MytotalProgressToAchive = contributorGoalKey.TargetValue > contributorGoalKey.StartValue ? Convert.ToDecimal(contributorGoalKey.OwnTargetValue - contributorGoalKey.OwnStartValue) : Convert.ToDecimal(contributorGoalKey.OwnStartValue - contributorGoalKey.OwnTargetValue);
                }
                else
                {
                    MyownProgress = contributorGoalKey.TargetValue > contributorGoalKey.StartValue ? Convert.ToDecimal(contributorGoalKey.CurrentValue - contributorGoalKey.OwnStartValue) + Convert.ToDecimal(contributorGoalKey.ContributorValue) : !isAnyScore ? 0 + Convert.ToDecimal(contributorGoalKey.ContributorValue) : Convert.ToDecimal(contributorGoalKey.OwnStartValue - contributorGoalKey.CurrentValue) + Convert.ToDecimal(contributorGoalKey.ContributorValue);
                    MytotalProgressToAchive = contributorGoalKey.TargetValue > contributorGoalKey.StartValue ? Convert.ToDecimal(contributorGoalKey.TargetValue - contributorGoalKey.StartValue) : Convert.ToDecimal(contributorGoalKey.StartValue - contributorGoalKey.TargetValue);
                }
                myscore = MytotalProgressToAchive == 0 ? 0 : (MyownProgress / MytotalProgressToAchive) * 100;
            }
            else
            {

                if (selfKey.GoalKeyId == contributorGoalKey.GoalKeyId)
                {
                    //MytotalProgressToAchive = contributorGoalKey.OwnTargetValue > contributorGoalKey.OwnStartValue ? Convert.ToDecimal(contributorGoalKey.OwnTargetValue - contributorGoalKey.OwnStartValue) : Convert.ToDecimal(contributorGoalKey.OwnStartValue - contributorGoalKey.OwnTargetValue);
                    //MyownProgress = contributorGoalKey.OwnTargetValue > contributorGoalKey.OwnStartValue ? Convert.ToDecimal(contributorGoalKey.CurrentValue - contributorGoalKey.OwnStartValue) : Convert.ToDecimal(contributorGoalKey.OwnStartValue - contributorGoalKey.CurrentValue);
                    myscore = contributorGoalKey.MyScore;
                }
                else
                {
                    // MytotalProgressToAchive = contributorGoalKey.TargetValue > contributorGoalKey.StartValue ? Convert.ToDecimal(contributorGoalKey.TargetValue - contributorGoalKey.StartValue) : Convert.ToDecimal(contributorGoalKey.StartValue - contributorGoalKey.TargetValue);
                    // MyownProgress = contributorGoalKey.OwnTargetValue > contributorGoalKey.OwnStartValue ? Convert.ToDecimal(contributorGoalKey.CurrentValue - contributorGoalKey.StartValue) + Convert.ToDecimal(contributorGoalKey.ContributorValue) : Convert.ToDecimal(contributorGoalKey.StartValue - contributorGoalKey.CurrentValue) + Convert.ToDecimal(contributorGoalKey.ContributorValue);
                    myscore = contributorGoalKey.Score;
                }


            }


            return Math.Round(myscore, MidpointRounding.AwayFromZero);
        }

        public decimal GetOverallScorePercentage(GoalKey GoalKey)
        {
            decimal MyownProgress = GoalKey.TargetValue > GoalKey.StartValue ? Convert.ToDecimal(GoalKey.CurrentValue - GoalKey.StartValue) + Convert.ToDecimal(GoalKey.ContributorValue) : Convert.ToDecimal(GoalKey.StartValue - GoalKey.CurrentValue) + Convert.ToDecimal(GoalKey.ContributorValue);
            //decimal MytotalProgressToAchive = GoalKey.OwnTargetValue > GoalKey.OwnStartValue ? Convert.ToDecimal(GoalKey.OwnTargetValue - GoalKey.OwnStartValue) : Convert.ToDecimal(GoalKey.StartValue - GoalKey.TargetValue);
            decimal MytotalProgressToAchive = GoalKey.TargetValue > GoalKey.StartValue ? Convert.ToDecimal(GoalKey.TargetValue - GoalKey.StartValue) : Convert.ToDecimal(GoalKey.StartValue - GoalKey.TargetValue);
            decimal myscore = MytotalProgressToAchive == 0 ? 0 : (MyownProgress / MytotalProgressToAchive) * 100;
            return Math.Round(myscore, MidpointRounding.AwayFromZero);
        }

        public PayloadCustom<bool> PublishOkrs(PublishOkrRequest request)
        {
            PayloadCustom<bool> payload = new PayloadCustom<bool>();
            HttpClient httpClient = GetHttpClientAzureFunction();
            string azureFunctionName = _servicesAggregateService.Configuration.GetValue<string>("AzureFunction:FnctionName");
            httpClient.PostAsJsonAsync(azureFunctionName, request);
            return payload;
        }

        public PayloadCustom<bool> RepublishGoalsForAllEmployees(RepublishDefaultOkrRequest request)
        {
            PayloadCustom<bool> payload = new PayloadCustom<bool>();
            HttpClient httpClient = GetHttpClientAzureFunction();
            string azureFunctionName = _servicesAggregateService.Configuration.GetValue<string>("AzureFunction:RepublishGoalsForAllEmployeesFnctionName");
            httpClient.PostAsJsonAsync(azureFunctionName, request);
            return payload;
        }

        public PayloadCustom<bool> RepublishGoalsForDesignation(RepublishDefaultOkrRequest request)
        {
            PayloadCustom<bool> payload = new PayloadCustom<bool>();
            HttpClient httpClient = GetHttpClientAzureFunction();
            string azureFunctionName = _servicesAggregateService.Configuration.GetValue<string>("AzureFunction:RepublishGoalsForDesignationFnctionName");
            httpClient.PostAsJsonAsync(azureFunctionName, request);
            return payload;
        }

        public PayloadCustom<bool> RepublishGoalsForJobLevel(RepublishDefaultOkrRequest request)
        {
            PayloadCustom<bool> payload = new PayloadCustom<bool>();
            HttpClient httpClient = GetHttpClientAzureFunction();
            string azureFunctionName = _servicesAggregateService.Configuration.GetValue<string>("AzureFunction:RepublishGoalsForJobLevelFnctionName");
            httpClient.PostAsJsonAsync(azureFunctionName, request);
            return payload;
        }

        public PayloadCustom<bool> RepublishGoalsForUserType(RepublishDefaultOkrRequest request)
        {
            PayloadCustom<bool> payload = new PayloadCustom<bool>();
            HttpClient httpClient = GetHttpClientAzureFunction();
            string azureFunctionName = _servicesAggregateService.Configuration.GetValue<string>("AzureFunction:RepublishGoalsForUserTypeFnctionName");
            httpClient.PostAsJsonAsync(azureFunctionName, request);
            return payload;
        }

        public PayloadCustom<bool> RepublishOkrs(RepublishRequest request)
        {
            PayloadCustom<bool> payload = new PayloadCustom<bool>();
            HttpClient httpClient = GetHttpClientAzureFunction();
            string azureFunctionName = _servicesAggregateService.Configuration.GetValue<string>("AzureFunction:RepublishOkrsFnctionName");
            httpClient.PostAsJsonAsync(azureFunctionName, request);
            return payload;
        }

        public HttpClient GetHttpClientAzureFunction()
        {
            HttpClient httpClient = new HttpClient
            {
                BaseAddress = new Uri(Configuration.GetValue<string>("AzureFunction:BaseUrl"))
            };
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return httpClient;
        }


    }
}
