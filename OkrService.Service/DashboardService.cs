using Azure;
using Azure.Core;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office2016.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
//using MoreLinq;
using OKRService.Common;
using OKRService.EF;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace OKRService.Service
{
    public class DashboardService : BaseService, IDashboardService
    {
        private readonly IRepositoryAsync<GoalObjective> goalObjectiveRepo;
        private readonly IRepositoryAsync<MessageMaster> messageMaster;
        private readonly IRepositoryAsync<GoalKey> goalKeyRepo;
        private readonly ICommonService commonService;
        private readonly IRepositoryAsync<GoalSequence> goalSequenceRepo;
        private readonly INotificationService notificationService;
        private readonly IRepositoryAsync<TeamSequence> teamSequenceRepo;
        private readonly IRepositoryAsync<TaskDetail> taskDetailRepo;
        private readonly IRepositoryAsync<Note> noteRepo;
        private readonly IRepositoryAsync<Employees> _employeeRepo;
        private readonly IRepositoryAsync<TeamCycleDetails> _teamCycleDetailsRepo;
        private readonly IRepositoryAsync<EmployeeTeamMappings> _employeeTeamMappingsRepo;
        private readonly IRepositoryAsync<Teams> _teamsRepo;
        private readonly IRepositoryAsync<OkrstatusMaster> _okrStatusRepo;
        private readonly IDapper _dapperService;
        private readonly IRepositoryAsync<CycleSymbols> _cycleSymbolsRepo;
        private readonly IRepositoryAsync<RecognitionAudit> _recognitionAuditRepo;
        private readonly IRepositoryAsync<SoSettings> _soSettings;
        private readonly IRepositoryAsync<SoDetails> _soDetails;
        private readonly IRepositoryAsync<SoGoalMapping> _soGoalMapping;
        private readonly IRepositoryAsync<TeamCycles> _teamCycles;
        private readonly IRepositoryAsync<UnLockLog> _unlockLogRepo;
        public ILogger<DashboardService> logger { get; set; }

        public DashboardService(IServicesAggregator servicesAggregateService,
            ILogger<DashboardService> _logger, IMyGoalsService myGoalsServices,
            ICommonService commonServices, INotificationService notificationServices,
            IDapper dapperSerive) : base(servicesAggregateService, _logger)
        {
            goalObjectiveRepo = UnitOfWorkAsync.RepositoryAsync<GoalObjective>();
            messageMaster = UnitOfWorkAsync.RepositoryAsync<MessageMaster>();

            goalKeyRepo = UnitOfWorkAsync.RepositoryAsync<GoalKey>();
            commonService = commonServices;
            goalSequenceRepo = UnitOfWorkAsync.RepositoryAsync<GoalSequence>();
            notificationService = notificationServices;
            teamSequenceRepo = UnitOfWorkAsync.RepositoryAsync<TeamSequence>();
            logger = _logger;
            taskDetailRepo = UnitOfWorkAsync.RepositoryAsync<TaskDetail>();
            noteRepo = UnitOfWorkAsync.RepositoryAsync<Note>();
            _employeeRepo = UnitOfWorkAsync.RepositoryAsync<Employees>();
            _teamCycleDetailsRepo = UnitOfWorkAsync.RepositoryAsync<TeamCycleDetails>();
            _employeeTeamMappingsRepo = UnitOfWorkAsync.RepositoryAsync<EmployeeTeamMappings>();
            _teamsRepo = UnitOfWorkAsync.RepositoryAsync<Teams>();
            _okrStatusRepo = UnitOfWorkAsync.RepositoryAsync<OkrstatusMaster>();
            _dapperService = dapperSerive;
            _cycleSymbolsRepo = UnitOfWorkAsync.RepositoryAsync<CycleSymbols>();
            _recognitionAuditRepo = UnitOfWorkAsync.RepositoryAsync<RecognitionAudit>();
            _soSettings = UnitOfWorkAsync.RepositoryAsync<SoSettings>();
            _soGoalMapping = UnitOfWorkAsync.RepositoryAsync<SoGoalMapping>();
            _soDetails = UnitOfWorkAsync.RepositoryAsync<SoDetails>();
            _teamCycles = UnitOfWorkAsync.RepositoryAsync<TeamCycles>();
            _unlockLogRepo = UnitOfWorkAsync.RepositoryAsync<UnLockLog>();
        }

        public async Task<DashboardOkrResponse> GetGoalDetailById(long goalObjectiveId,
            int cycle, int year, string token, UserIdentity identity)
        {
            DashboardOkrResponse dashboardOkrResponse = new DashboardOkrResponse();
            GoalObjective goalObjective = await GetGoalObjective(goalObjectiveId);
            if (goalObjective != null)
            {
                TeamCycleDetails quarterDetails = await _teamCycleDetailsRepo.GetQueryable().FirstOrDefaultAsync(x => x.TeamCycleDetailId == cycle && x.IsActive);
                if (quarterDetails != null)
                {
                    CycleSymbols cycleSymbol = await _cycleSymbolsRepo.GetQueryable().FirstOrDefaultAsync(x => x.CycleId == quarterDetails.CycleId && x.IsActive);
                    List<DashboardKeyResponse> dashboardKeyResponses = new List<DashboardKeyResponse>();
                    EmployeeResult allEmployee = commonService.GetAllUserFromUsers(token);
                    List<GoalKey> keyDetail = await GetGoalKey(goalObjectiveId);

                    foreach (GoalKey key in keyDetail)
                    {
                        int keyProgressId = commonService.GetProgressIdWithFormula(key.DueDate, Convert.ToDateTime(quarterDetails.CycleStartDate), Convert.ToDateTime(quarterDetails.CycleEndDate), key.Score, quarterDetails.CycleId);
                        GoalKeyAudit keyScoreUpdateDetail = commonService.LatestUpdateGoalKey(key.GoalKeyId);

                        dashboardKeyResponses.Add(new DashboardKeyResponse
                        {
                            GoalKeyId = key.GoalKeyId,
                            DueDate = key.DueDate,
                            Progress = keyProgressId,
                            Score = key.Score,
                            KeyProgressTime = keyScoreUpdateDetail == null ? key.CreatedOn : (keyScoreUpdateDetail.UpdatedOn ?? DateTime.UtcNow),
                            Source = key.Source,
                            ImportedType = key.ImportedType ?? 0,
                            ImportedId = key.ImportedId ?? 0,
                            KeyDescription = key.KeyDescription,
                            IsAnyFeedback = false,
                            Contributors = await commonService.GetContributorAsync((int)GoalType.GoalKey, key.GoalKeyId, allEmployee.Results)
                        });
                    }

                    UserResponse objUser = allEmployee.Results.FirstOrDefault(x => x.EmployeeId == goalObjective.EmployeeId);
                    int objProgressId = commonService.GetProgressIdWithFormula(goalObjective.EndDate, Convert.ToDateTime(quarterDetails.CycleStartDate), Convert.ToDateTime(quarterDetails.CycleEndDate), goalObjective.Score, quarterDetails.CycleId);
                    dashboardOkrResponse.MyGoalsDetails = dashboardKeyResponses;
                    dashboardOkrResponse.GoalObjectiveId = goalObjective.GoalObjectiveId;
                    dashboardOkrResponse.Year = goalObjective.Year;
                    dashboardOkrResponse.ObjectiveDescription = goalObjective.ObjectiveDescription;
                    dashboardOkrResponse.EmployeeId = goalObjective.EmployeeId;
                    dashboardOkrResponse.FirstName = objUser == null ? "N" : objUser.FirstName;
                    dashboardOkrResponse.LastName = objUser == null ? "A" : objUser.LastName;
                    dashboardOkrResponse.ImagePath = objUser?.ImagePath?.Trim();
                    dashboardOkrResponse.ObjectiveName = goalObjective.ObjectiveName;
                    dashboardOkrResponse.StartDate = goalObjective.StartDate;
                    dashboardOkrResponse.EndDate = goalObjective.EndDate;
                    dashboardOkrResponse.DueCycle = cycleSymbol.SymbolName + " - " + year;
                    dashboardOkrResponse.Progress = objProgressId;
                    dashboardOkrResponse.GoalProgressTime = dashboardKeyResponses.Count <= 0 ? goalObjective.CreatedOn : dashboardKeyResponses.OrderByDescending(x => x.KeyProgressTime).FirstOrDefault().KeyProgressTime;
                    dashboardOkrResponse.Score = goalObjective.Score;
                    dashboardOkrResponse.DueDate = goalObjective.EndDate;
                    dashboardOkrResponse.Source = goalObjective.Source;
                    dashboardOkrResponse.IsAnyFeedback = false;
                    dashboardOkrResponse.Contributors = await commonService.GetContributorAsync((int)GoalType.GoalObjective, goalObjective.GoalObjectiveId, allEmployee.Results);
                }
            }

            return dashboardOkrResponse;
        }

        public async Task<GoalObjective> GetDeletedGoalObjective(long goalObjectiveId)
        {
            return await goalObjectiveRepo.GetQueryable().Where(x => x.GoalObjectiveId == goalObjectiveId && !x.IsActive).FirstOrDefaultAsync();
        }

        public async Task<GoalKey> GetGoalKeyById(long goalKeyId)
        {
            return await goalKeyRepo.GetQueryable().FirstOrDefaultAsync(x => x.GoalKeyId == goalKeyId && (x.IsActive ?? true));
        }

        public async Task<List<GoalObjective>> GetEmployeeOkrByCycleId(long empId, int cycleId, int year)
        {
            return await goalObjectiveRepo.GetQueryable().Where(x => x.ObjectiveCycleId == cycleId && x.EmployeeId == empId && x.IsActive && x.Year == year).OrderByDescending(x => x.GoalObjectiveId).ToListAsync();
        }

        public Task<List<GoalObjective>> GetGoalObjectives(long empId, int cycleId, int year)
        {
            List<GoalObjective> objectives;
            objectives = (from goalObj in goalObjectiveRepo.GetQueryable()
                          where (goalObj.ObjectiveCycleId == cycleId && goalObj.EmployeeId == empId
                          && goalObj.IsActive && goalObj.Year == year && goalObj.GoalStatusId != (int)GoalStatus.Archived
                          && goalObj.Year == year)
                          || (from goalObjContri in goalObjectiveRepo.GetQueryable() where goalObjContri.GoalStatusId != (int)GoalStatus.Archived && goalObjContri.IsActive && goalObjContri.EmployeeId == empId && goalObjContri.ObjectiveCycleId == cycleId select goalObjContri.GoalObjectiveId).Contains(goalObj.ImportedId) && goalObj.GoalStatusId != (int)GoalStatus.Archived && goalObj.IsActive
                          || (from goalObjParent in goalObjectiveRepo.GetQueryable() where goalObjParent.GoalStatusId != (int)GoalStatus.Archived && goalObjParent.IsActive && goalObjParent.EmployeeId == empId && goalObjParent.ObjectiveCycleId == cycleId select goalObjParent.ImportedId).Contains(goalObj.GoalObjectiveId)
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
                              GoalKey = goalObj.GoalKey.Where(x => (x.IsActive ?? true) && x.GoalStatusId != (int)GoalStatus.Archived).ToList()
                          }).AsEnumerable().DistinctBy(x => x.GoalObjectiveId).OrderByDescending(x => x.GoalObjectiveId).ToList();


            return Task.FromResult(objectives);
        }

        public async Task<List<GoalObjective>> GetEmployeeOkrByTeamId(long teamId, long empId, int cycleId, int year)
        {
            return await goalObjectiveRepo.GetQueryable().Where(x => x.ObjectiveCycleId == cycleId && x.EmployeeId == empId && x.IsActive && x.Year == year && x.TeamId == teamId).OrderByDescending(x => x.GoalObjectiveId).OrderBy(x => x.Sequence).ToListAsync();
        }

        public async Task<List<GoalKey>> GetGoalKey(long goalObjectiveId)
        {
            return await goalKeyRepo.GetQueryable().Where(x => x.GoalObjectiveId == goalObjectiveId && (x.IsActive ?? true) && x.KrStatusId != (int)KrStatus.Declined).ToListAsync();
        }

        public async Task<List<GoalKey>> GetGoalKeyByTeamId(long teamId, long goalObjectiveId)
        {
            return await goalKeyRepo.GetQueryable().Where(x => x.GoalObjectiveId == goalObjectiveId && (x.IsActive ?? true) && x.KrStatusId != (int)KrStatus.Declined && x.TeamId == teamId).ToListAsync();
        }

        public async Task<List<GoalKey>> GetOrphanKey(long employeeId, int cycleId)
        {
            return await goalKeyRepo.GetQueryable().Where(x => x.GoalObjectiveId == 0 && x.CycleId == cycleId && (x.IsActive ?? true) && x.KrStatusId != 3 && x.EmployeeId == employeeId).ToListAsync();
        }

        public async Task<GoalObjective> GetGoalObjective(long goalObjectiveId)
        {
            return await goalObjectiveRepo.GetQueryable().Where(x => x.GoalObjectiveId == goalObjectiveId && x.IsActive).FirstOrDefaultAsync();
        }

        public async Task<List<string>> GetAllMessage()
        {
            return await messageMaster.GetQueryable().Select(x => x.MessageDesc).ToListAsync();

        }

        public async Task<List<GoalSequence>> GetGoalSequence(long empId, int cycleId)
        {
            return await goalSequenceRepo.GetQueryable().Where(x => x.GoalCycleId == cycleId && x.EmployeeId == empId && x.IsActive).ToListAsync();
        }

        public async Task<List<GoalObjective>> GetCollaboratorOkrByTeamId(long teamId, long empId, int cycleId, int year)
        {
            List<GoalObjective> allTeamGoalObjective = await goalObjectiveRepo.GetQueryable().Where(x => x.ObjectiveCycleId == cycleId && x.ImportedId == 0 && x.IsActive && x.Year == year && x.TeamId == teamId && x.Owner != empId).OrderByDescending(x => x.GoalObjectiveId).ThenBy(x => x.Sequence).ToListAsync();

            List<long> empObjectives = await goalObjectiveRepo.GetQueryable().Where(x => x.ObjectiveCycleId == cycleId && x.EmployeeId == empId && x.IsActive && x.Year == year && x.TeamId == teamId).Select(x => x.ImportedId).ToListAsync();

            List<GoalObjective> collaboratorList = (from teamObj in allTeamGoalObjective
                                                    where !empObjectives.Contains(teamObj.GoalObjectiveId)
                                                    select teamObj).ToList();

            return collaboratorList.ToList();
        }

        public async Task<List<TeamOkrCardResponse>> GetTeamOkrCardDetails(long empId, int cycle, int year)
        {
            List<TeamOkrCardResponse> teamOkrCardList = new List<TeamOkrCardResponse>();
            TeamCycleDetails quarterDetails = await _teamCycleDetailsRepo.GetQueryable().FirstOrDefaultAsync(x => x.TeamCycleDetailId == cycle && x.IsActive);
            if (quarterDetails == null) return teamOkrCardList.OrderBy(x => x.Progress).ToList();
            {
                List<long> okrTeamIds = new List<long>();
                List<long> collaboratorDetails = await _employeeTeamMappingsRepo.GetQueryable().Where(x => x.EmployeeId == empId && x.IsActive).Select(x => x.TeamId).ToListAsync();
                List<Teams> teamDetails = _teamsRepo.GetQueryable().Where(x => (x.TeamHead == empId && x.IsActive) || collaboratorDetails.Contains(x.TeamId)).ToList();
                okrTeamIds = teamDetails.Select(x => x.TeamId).ToList();
                List<GoalObjective> teamObjectives = await goalObjectiveRepo.GetQueryable().Where(x => x.ObjectiveCycleId == cycle && okrTeamIds.Contains(x.TeamId) && x.IsActive && x.GoalStatusId == (int)GoalStatus.Public).ToListAsync();
                List<EmployeeTeamMappings> teamMemberCount = await _employeeTeamMappingsRepo.GetQueryable().Where(x => x.IsActive && okrTeamIds.Contains(x.TeamId)).ToListAsync();
                IEnumerable<OkrstatusMaster> okrStatusMaster = await _okrStatusRepo.GetAllAsync();
                foreach (Teams team in teamDetails)
                {
                    List<GoalObjective> allTeamOKrById = teamObjectives.Where(x => x.TeamId == team.TeamId && x.EmployeeId == x.Owner).ToList();
                    Teams teamDetailsById = teamDetails.FirstOrDefault(x => x.TeamId == team.TeamId);
                    if (teamDetailsById.TeamId != 0)
                    {
                        decimal avgScore = allTeamOKrById.Count > 0 ? allTeamOKrById.Select(x => x.Score).Average() : 0;
                        int teamProgressId = commonService.GetProgressIdWithFormula(Convert.ToDateTime(quarterDetails.CycleEndDate), Convert.ToDateTime(quarterDetails.CycleStartDate), Convert.ToDateTime(quarterDetails.CycleEndDate), avgScore, quarterDetails.CycleId);
                        OkrstatusMaster okrStatusCode = okrStatusMaster.Where(x => x.Id == teamProgressId).FirstOrDefault();
                        TeamOkrCardResponse teamOkrCard = new TeamOkrCardResponse()
                        {
                            TeamId = team.TeamId,
                            TeamName = teamDetailsById.TeamName,
                            ColorCode = teamDetailsById.Colorcode,
                            BackGroundColorCode = teamDetailsById.BackGroundColorCode,
                            TeamLogo = teamDetailsById.LogoImagePath,
                            TeamScore = commonService.KeyScore(avgScore),
                            Progress = teamProgressId,
                            ProgressCode = okrStatusCode == null ? "" : okrStatusCode.Color,
                            KeyCount = allTeamOKrById.Count,
                            MembersCount = teamMemberCount.Count(x => x.TeamId == team.TeamId)

                        };
                        teamOkrCardList.Add(teamOkrCard);
                    }
                }
            }

            return teamOkrCardList.OrderBy(x => x.Progress).ToList();
        }


        public async Task<TeamOkrResponse> GetTeamOkrGoalDetailsById(long teamId, long empId, int cycle, int year, string token, UserIdentity identity)
        {
            TeamOkrResponse teamResponse = new TeamOkrResponse();
            OrganisationCycleDetails cycleDurationDetails = commonService.GetOrganisationCycleDurationId(identity.OrganisationId, token);
            CycleDetails cycleDetail = cycleDurationDetails.CycleDetails.FirstOrDefault(x => Convert.ToInt32(x.Year) == year);
            QuarterDetails quarterDetails = cycleDetail?.QuarterDetails.FirstOrDefault(x => x.OrganisationCycleId == cycle);

            List<DashboardOkrKRResponse> teamOkrResponses = new List<DashboardOkrKRResponse>();
            EmployeeResult allEmployee = commonService.GetAllUserFromUsers(token);
            List<FeedbackResponse> allFeedback = await commonService.GetAllFeedback(token, empId);
            List<TeamDetails> allTeamEmployees = await commonService.GetTeamEmployees();
            TeamDetails teamDetailsById = commonService.GetTeamEmployeeByTeamId(teamId, token);
            List<TaskDetail> taskDetail = taskDetailRepo.GetQueryable().Where(x => x.IsActive).ToList();
            List<Note> note = noteRepo.GetQueryable().Where(x => x.IsActive).ToList();

            if (teamDetailsById != null && quarterDetails != null)
            {
                List<TeamResponse> activeOrganisations = await commonService.GetParentDetails(token);
                DateTime timeDifference = commonService.DeltaProgressLastDay().Date;
                TeamResponse teamHeadDetailsById = activeOrganisations.FirstOrDefault(x => x.TeamId == teamId);
                UserResponse leaderDetails = allEmployee.Results.FirstOrDefault(x => x.EmployeeId == Convert.ToInt64(teamHeadDetailsById.TeamHeadId));
                if (leaderDetails == null) return teamResponse;
                List<GoalObjective> allTeamGoalObjective = await goalObjectiveRepo.GetQueryable().Where(x => x.ObjectiveCycleId == cycle && x.IsActive && x.Year == year && x.TeamId == teamId && x.GoalStatusId == (int)GoalStatus.Public && x.EmployeeId == leaderDetails.EmployeeId).OrderByDescending(x => x.GoalObjectiveId).ThenBy(x => x.Sequence).ToListAsync();
                List<UnreadConversationResponse> getConversation = await commonService.GetUnreadConversation(empId);
                if (allTeamGoalObjective.Count != 0)
                {
                    List<long> goalObjectiveIds = allTeamGoalObjective.Select(x => x.GoalObjectiveId).ToList();
                    List<GoalKey> getAllGoalKey = await goalKeyRepo.GetQueryable().Where(x => (x.IsActive ?? true) && x.KrStatusId != (int)KrStatus.Declined && x.TeamId == teamId &&
                        goalObjectiveIds.Contains(x.GoalObjectiveId)).ToListAsync();
                    foreach (GoalObjective obj in allTeamGoalObjective)
                    {
                        List<DashboardKeyResponse> dashboardKeyResponses = new List<DashboardKeyResponse>();

                        List<GoalKey> keyDetail = getAllGoalKey.Where(x => x.GoalObjectiveId == obj.GoalObjectiveId).ToList();

                        foreach (GoalKey key in keyDetail)
                        {
                            if ((key.GoalStatusId == (int)GoalStatus.Draft && key.ImportedId == 0) || (key.GoalStatusId != (int)GoalStatus.Draft && key.ImportedId >= 0))
                            {
                                if (!teamResponse.IsDeltaVisible)
                                {
                                    teamResponse.IsDeltaVisible = key.CreatedOn.Date <= timeDifference.Date;
                                }
                                int keyProgressId = commonService.GetProgressIdWithFormula(key.DueDate, Convert.ToDateTime(quarterDetails.StartDate), Convert.ToDateTime(quarterDetails.EndDate), key.Score, cycleDurationDetails.CycleDurationId);
                                GoalKeyAudit keyScoreUpdateDetail = commonService.LatestUpdateGoalKey(key.GoalKeyId);
                                UserResponse ownerKeyDetails = allEmployee.Results.FirstOrDefault(x => x.EmployeeId == key.Owner);
                                Task<AlignStatusResponse> alignDetails = commonService.GetGoalKeySource(identity.EmployeeId, key.Source == 0 ? key.GoalKeyId : key.Source, false);
                                dashboardKeyResponses.Add(new DashboardKeyResponse
                                {
                                    GoalKeyId = key.GoalKeyId,
                                    DueDate = key.DueDate,
                                    Progress = keyProgressId,
                                    Score = commonService.KeyScore(key.Score),
                                    KeyProgressTime = keyScoreUpdateDetail == null ? key.CreatedOn : keyScoreUpdateDetail.UpdatedOn ?? DateTime.UtcNow,
                                    Source = key.Source,
                                    ImportedType = key.ImportedType ?? 0,
                                    ImportedId = key.ImportedId ?? 0,
                                    KeyDescription = key.KeyDescription,
                                    IsAnyFeedback = (allFeedback != null) && allFeedback.Any(x => x.FeedbackOnTypeId == Constants.KeyFeedbackOnTypeId && x.FeedbackOnId == key.GoalKeyId),
                                    Contributors = await commonService.GetAllContributorAsync((int)GoalType.GoalKey, key.GoalKeyId, allEmployee.Results, identity, token),
                                    StartDate = key.StartDate ?? DateTime.UtcNow,
                                    MetricId = key.MetricId ?? 0,
                                    AssignmentTypeId = key.AssignmentTypeId ?? 0,
                                    CurrencyId = key.CurrencyId ?? 0,
                                    CurrentValue = key.CurrentValue ?? 0,
                                    TargetValue = key.TargetValue ?? 0,
                                    KrStatusId = key.KrStatusId ?? 0,
                                    CurrencyCode = key.CurrencyCode,
                                    GoalStatusId = key.GoalStatusId ?? 0,
                                    ContributorValue = key.ContributorValue ?? 0,
                                    StartValue = key.StartValue ?? 0,
                                    KeyNotes = key.KeyNotes,
                                    IsLastStatusDraft = key.GoalStatusId == (int)GoalStatus.Archived && key.KrStatusId == (int)KrStatus.Accepted,
                                    TeamId = key.TeamId ?? 0,
                                    TeamName = teamDetailsById.OrganisationName,
                                    ColorCode = teamDetailsById.ColorCode,
                                    BackGroundColorCode = teamDetailsById.BackGroundColorCode,
                                    Owner = key.Owner ?? 0,
                                    OwnerDesignation = key.Owner != 0 ? ownerKeyDetails?.Designation : "",
                                    OwnerEmailId = key.Owner != 0 ? ownerKeyDetails?.EmailId : "",
                                    OwnerEmployeeCode = key.Owner != 0 ? ownerKeyDetails?.EmployeeCode : "",
                                    OwnerFirstName = key.Owner != 0 ? ownerKeyDetails?.FirstName : "",
                                    OwnerImagePath = key.Owner != 0 ? ownerKeyDetails?.ImagePath : "",
                                    OwnerLastName = key.Owner != 0 ? ownerKeyDetails?.LastName : "",
                                    IsCollaborator = !alignDetails.Result.IsAligned,///!commonService.GetGoalKeySource(identity.EmployeeId, key.Source == 0 ? key.GoalKeyId : key.Source).Result.IsAligned, /*!(empGoalKey != null || empId == key.Owner),*/
                                    IsAligned = key.CreatedBy == key.EmployeeId && key.ImportedId > 0,
                                    IsAssigned = key.CreatedBy != key.EmployeeId && key.ImportedId > 0,
                                    TeamMembersCount = teamDetailsById.MembersCount,
                                    TeamLogo = teamHeadDetailsById.LogoImagePath,
                                    ParentTeamDetail = key.ImportedId > 0 ? commonService.ParentTeamDetails((int)GoalType.GoalKey, key.ImportedId ?? 0, allTeamEmployees, key.TeamId ?? 0) : null,
                                    IsUnreadConversation = key.Source > 0 ? getConversation.Any(x => x.GoalSourceId == key.Source && x.GoalTypeId == (int)GoalType.GoalKey) : getConversation.Any(x => x.GoalSourceId == key.GoalKeyId && x.GoalTypeId == (int)GoalType.GoalKey),
                                    IsContributor = alignDetails.Result.IsAligned,
                                    ActualValue = commonService.GetActualScore(key.CurrentValue ?? 0, key.ContributorValue ?? 0, key.Score, key.MetricId ?? 0)
                                });
                            }
                        }

                        UserResponse objUser = allEmployee.Results.FirstOrDefault(x => x.EmployeeId == obj.EmployeeId);
                        UserResponse ownerObjDetails = allEmployee.Results.FirstOrDefault(x => x.EmployeeId == obj.Owner);

                        if ((keyDetail.Count > 0 && keyDetail.Any(x => x.KrStatusId != (int)KrStatus.Declined && x.GoalStatusId != (int)GoalStatus.Draft)) || (obj.GoalStatusId == (int)GoalStatus.Draft && obj.ImportedId == 0))
                        {
                            int objProgressId = commonService.GetProgressIdWithFormula(obj.EndDate, Convert.ToDateTime(quarterDetails.StartDate), Convert.ToDateTime(quarterDetails.EndDate), obj.Score, cycleDurationDetails.CycleDurationId);

                            GoalObjective linkedObjectiveDetails = await goalObjectiveRepo.GetQueryable().FirstOrDefaultAsync(x => x.GoalObjectiveId == obj.LinkedObjectiveId && x.IsActive);
                            string linkObjTeamName = string.Empty;
                            string linkObjTeamColor = string.Empty;
                            string linkObjLabelColor = string.Empty;
                            if (linkedObjectiveDetails != null && linkedObjectiveDetails.TeamId > 0)
                            {
                                TeamDetails teamDetails = commonService.GetTeamEmployeeByTeamId(linkedObjectiveDetails.TeamId, token);
                                linkObjTeamName = teamDetails == null ? "" : teamDetails.OrganisationName;
                                linkObjTeamColor = teamDetails == null ? "" : teamDetails.ColorCode;
                                linkObjLabelColor = teamDetails == null ? "" : teamDetails.BackGroundColorCode;
                            }

                            List<GoalSequence> objSequences = await GetGoalSequence(obj.EmployeeId, cycle);

                            teamOkrResponses.Add(new DashboardOkrKRResponse()
                            {
                                MyGoalsDetails = dashboardKeyResponses,
                                GoalObjectiveId = obj.GoalObjectiveId,
                                Year = obj.Year,
                                ObjectiveDescription = obj.ObjectiveDescription,
                                EmployeeId = obj.EmployeeId,
                                FirstName = objUser == null ? Constants.DummyUserFirstName : objUser.FirstName,
                                LastName = objUser == null ? Constants.DummyUserLastName : objUser.LastName,
                                ImagePath = objUser?.ImagePath?.Trim(),
                                ObjectiveName = obj.ObjectiveName,
                                StartDate = obj.StartDate,
                                EndDate = obj.EndDate,
                                DueCycle = quarterDetails == null ? "" : quarterDetails.Symbol + ", " + year,
                                Progress = objProgressId,
                                GoalProgressTime = dashboardKeyResponses.Count <= 0 ? obj.CreatedOn : dashboardKeyResponses.OrderByDescending(x => x.KeyProgressTime).FirstOrDefault().KeyProgressTime,
                                Score = commonService.KeyScore(obj.Score),
                                DueDate = obj.EndDate,
                                Source = obj.Source,
                                Sequence = objSequences.Where(x => x.GoalType == GoalType.GoalObjective.GetHashCode() && x.GoalId == obj.GoalObjectiveId).OrderByDescending(x => x.SequenceId).Select(x => x.Sequence).FirstOrDefault(),
                                IsAnyFeedback = (allFeedback != null) && allFeedback.Any(x => x.FeedbackOnTypeId == Constants.ObjFeedbackOnTypeId && x.FeedbackOnId == obj.GoalObjectiveId),
                                Contributors = new List<ContributorsResponse>(),
                                GoalStatusId = obj.GoalStatusId,
                                GoalTypeId = obj.GoalTypeId,
                                AssignmentTypeId = (int)AssignmentType.WithParentObjective,
                                KrStatusId = (int)KrStatus.Accepted,
                                IsLastStatusDraft = obj.GoalStatusId == (int)GoalStatus.Archived && dashboardKeyResponses.Any(x => x.IsLastStatusDraft),
                                TeamId = obj.TeamId,
                                TeamName = teamDetailsById.OrganisationName,
                                ColorCode = teamDetailsById.ColorCode,
                                BackGroundColorCode = teamDetailsById.BackGroundColorCode,
                                Owner = obj.Owner,
                                OwnerDesignation = obj.Owner != 0 ? ownerObjDetails?.Designation : "",
                                OwnerEmailId = obj.Owner != 0 ? ownerObjDetails?.EmailId : "",
                                OwnerEmployeeCode = obj.Owner != 0 ? ownerObjDetails?.EmployeeCode : "",
                                OwnerFirstName = obj.Owner != 0 ? ownerObjDetails?.FirstName : "",
                                OwnerImagePath = obj.Owner != 0 ? ownerObjDetails?.ImagePath : "",
                                OwnerLastName = obj.Owner != 0 ? ownerObjDetails?.LastName : "",
                                TeamOkrRequests = new List<TeamOkrRequest>() { new TeamOkrRequest() { TeamId = obj.TeamId } },
                                LinkedObjective = linkedObjectiveDetails == null ? new LinkedObjectiveResponse() : new LinkedObjectiveResponse() { ObjectiveId = linkedObjectiveDetails.GoalObjectiveId, ObjectiveName = linkedObjectiveDetails.ObjectiveName, DueCycle = quarterDetails.Symbol + " - " + year, TeamId = linkedObjectiveDetails.TeamId, TeamName = linkObjTeamName, ColorCode = linkObjTeamColor, BackGroundColorCode = linkObjLabelColor },
                                CreatedBy = obj.CreatedBy,
                                IsAligned = dashboardKeyResponses.Any(x => x.IsAligned),
                                IsAssigned = dashboardKeyResponses.Any(x => x.IsAssigned),
                                ParentTeamDetail = obj.ImportedId > 0 ? commonService.ParentTeamDetails((int)GoalType.GoalObjective, obj.ImportedId, allTeamEmployees, obj.TeamId) : null,
                                TeamMembersCount = teamDetailsById.MembersCount,
                                TeamLogo = teamHeadDetailsById.LogoImagePath,
                                CreatedOn = obj.CreatedOn,
                                IsCollaborator = dashboardKeyResponses.Any(x => x.IsCollaborator),
                                GoalNatureId = obj.GoalNatureId,
                                IsUnreadConversation = obj.Source > 0 ? getConversation.Any(x => x.GoalSourceId == obj.Source && x.GoalTypeId == (int)GoalType.GoalObjective) : getConversation.Any(x => x.GoalSourceId == obj.GoalObjectiveId && x.GoalTypeId == (int)GoalType.GoalObjective),
                                ObjectiveCycleId = obj.ObjectiveCycleId
                            });
                        }
                    }
                }

                teamResponse.MyGoalOkrResponses = teamOkrResponses;
                LastSevenDaysProgressResponse getProgress = await commonService.GetLastSevenDaysProgressTeam(Constants.ZeroId, teamId, cycle, true, identity, Convert.ToInt64(teamDetailsById.OrganisationHead), false);
                teamResponse.LastSevenDaysProgress = teamResponse.TeamAvgScore - getProgress.Score <= 0 ? 0 : teamResponse.TeamAvgScore - getProgress.Score;
                teamResponse.ContributorsLastSevenDaysProgress = await commonService.GetContributorsLastUpdateSevenDaysTeam(Convert.ToInt64(teamDetailsById.OrganisationHead), teamId, cycle, true, allEmployee.Results, identity, Convert.ToInt64(teamDetailsById.OrganisationHead), Convert.ToDateTime(quarterDetails.EndDate));
                LastSevenDaysStatusCardProgress sevenDaysStatusCardProgress = await commonService.GetLastSevenDaysStatusCardProgressTeam(Constants.ZeroId, teamId, cycle, true, quarterDetails, cycleDurationDetails, identity, Convert.ToInt64(teamDetailsById.OrganisationHead));
                teamResponse.AtRisk = new List<ProgressDetail>() { new ProgressDetail()
                {
                    LastSevenDaysProgress = sevenDaysStatusCardProgress.LastSevenDaysProgressAtRisk
                }};
                teamResponse.Lagging = new List<ProgressDetail>() { new ProgressDetail()
                {
                    LastSevenDaysProgress = sevenDaysStatusCardProgress.LastSevenDaysProgressLagging
                }};
                teamResponse.OnTrack = new List<ProgressDetail>() { new ProgressDetail()
                {
                    LastSevenDaysProgress = sevenDaysStatusCardProgress.LastSevenDaysProgressOnTrack
                }};
            }

            //call AuditEngagementReport
            await commonService.AuditEngagementReport(new CreateEngagementReportRequest { EmployeeId = identity.EmployeeId, EngagementTypeId = Constants.Engagement_TeamDashboard }).ConfigureAwait(false);
            return teamResponse;
        }

        public Task<List<GoalObjective>> GetTeamGoalObjectives(long empId, long cycleId, int year, long teamId)
        {
            List<GoalObjective> objectives;
            objectives = (from goalObj in goalObjectiveRepo.GetQueryable()
                          where (goalObj.ObjectiveCycleId == cycleId && goalObj.EmployeeId == empId && goalObj.IsActive && goalObj.Year == year && goalObj.GoalStatusId != (int)GoalStatus.Archived && goalObj.Year == year && goalObj.TeamId == teamId)
                          || (from goalObjContri in goalObjectiveRepo.GetQueryable() where goalObjContri.GoalStatusId != (int)GoalStatus.Archived && goalObjContri.IsActive && goalObjContri.EmployeeId == empId && goalObjContri.ObjectiveCycleId == cycleId select goalObjContri.GoalObjectiveId).Contains(goalObj.ImportedId) && goalObj.GoalStatusId != (int)GoalStatus.Archived && goalObj.IsActive
                          || (from goalObjParent in goalObjectiveRepo.GetQueryable() where goalObjParent.GoalStatusId != (int)GoalStatus.Archived && goalObjParent.IsActive && goalObjParent.EmployeeId == empId && goalObjParent.ObjectiveCycleId == cycleId select goalObjParent.ImportedId).Contains(goalObj.GoalObjectiveId)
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
                              GoalKey = goalObj.GoalKey.Where(x => (x.IsActive ?? true)
                              && x.KrStatusId != (int)KrStatus.Declined
                              && x.GoalStatusId != (int)GoalStatus.Archived).ToList()
                          }).AsEnumerable().DistinctBy(x => x.GoalObjectiveId).OrderByDescending(x => x.GoalObjectiveId).ToList();


            return Task.FromResult(objectives);
        }

        public async Task<TeamSequence> GetTeamSequence(UpdateTeamSequenceRequest sequenceRequest, long employeeId)
        {
            return await teamSequenceRepo.GetQueryable().FirstOrDefaultAsync(x => x.TeamId == sequenceRequest.TeamId && x.EmployeeId == employeeId && x.CycleId == sequenceRequest.CycleId && x.IsActive);
        }

        public async Task<TeamSequence> UpdateTeamSequence(TeamSequence teamSequence)
        {
            teamSequenceRepo.Update(teamSequence);
            await UnitOfWorkAsync.SaveChangesAsync();
            return teamSequence;
        }

        public async Task<TeamSequence> InsertTeamSequence(TeamSequence teamSequence)
        {
            teamSequenceRepo.Add(teamSequence);
            await UnitOfWorkAsync.SaveChangesAsync();
            return teamSequence;
        }

        public async Task<List<TeamSequence>> GetTeamSequenceById(long empId, int cycleId)
        {
            return await teamSequenceRepo.GetQueryable().Where(x => x.CycleId == cycleId && x.EmployeeId == empId && x.IsActive).ToListAsync();
        }

        public async Task<bool> UpdateTeamOkrCardSequence(List<UpdateTeamSequenceRequest> updateTeamSequenceRequests,
            UserIdentity userIdentity)
        {
            bool result = false;
            foreach (UpdateTeamSequenceRequest item in updateTeamSequenceRequests)
            {
                TeamSequence obj = await GetTeamSequence(item, userIdentity.EmployeeId);
                if (obj != null)
                {
                    obj.Sequence = item.Sequence;
                    obj.UpdatedOn = DateTime.UtcNow;
                    await UpdateTeamSequence(obj);
                    result = true;
                }
                else
                {
                    TeamSequence teamSequence = new TeamSequence()
                    {
                        CycleId = item.CycleId,
                        TeamId = item.TeamId,
                        EmployeeId = userIdentity.EmployeeId,
                        Sequence = item.Sequence,
                        UpdatedOn = DateTime.UtcNow,
                        IsActive = true
                    };

                    await InsertTeamSequence(teamSequence);
                    result = true;
                }
            }

            return result;
        }


        public async Task<List<DirectReportsResponse>> AllDirectReportsResponseAsync(long empId,
            List<string> searchTexts, int cycle, int year, string token, UserIdentity identity, string sortBy)
        {
            List<DirectReportsResponse> directReportsResponseList = new List<DirectReportsResponse>();
            DirectReportData directReportData = _dapperService.GetDirectReportData(empId, cycle);
            List<DirectReportsDetails> users = directReportData.DirectReportedUser.GroupBy(x => x.EmployeeId).Select(x => x.FirstOrDefault()).ToList();
            if (directReportData.CycleResponse != null)
            {
                List<GoalKeyDirectReport> headKeyResult = directReportData.GoalKeyResponse.Where(x => x.EmployeeId == empId).ToList();
                DateTime timeDifference = commonService.DeltaProgressLastDay(directReportData.Constant.ConstantValue);

                foreach (DirectReportsDetails item in users.Where(x => x.EmployeeId != empId))
                {
                    DirectReportsResponse directResponseDto = new()
                    {
                        EmployeeId = item.EmployeeId,
                        FirstName = item.FirstName,
                        LastName = item.LastName,
                        ImagePath = item.ImagePath,
                        Designation = item.Designation,
                    };
                    decimal avgScore;

                    List<GoalKeyDirectReport> headContributors = directReportData.GoalKeyResponse.Where(x => x.EmployeeId == item.EmployeeId && headKeyResult.Select(x => x.GoalKeyId).ToList().Contains(x.ImportedId)).ToList();
                    List<GoalKeyDirectReport> userKeyResults = directReportData.GoalKeyResponse.Where(x => x.EmployeeId == item.EmployeeId).ToList();
                    List<long> userAllContributors = directReportData.GoalKeyResponse.Where(x => userKeyResults.Select(x => x.GoalKeyId).ToList().Contains(x.ImportedId))?.Select(x => x.EmployeeId)?.Distinct()?.ToList();
                    if (!directResponseDto.IsDeltaVisible)
                    {
                        directResponseDto.IsDeltaVisible = userKeyResults.Any(x => x.CreatedOn.Date <= timeDifference.Date);
                        bool isCurrentCycle = (directReportData.CycleResponse.CycleStartDate <= DateTime.UtcNow.Date && directReportData.CycleResponse.CycleEndDate.Date >= DateTime.UtcNow.Date);
                        if (!isCurrentCycle)
                            directResponseDto.IsDeltaVisible = false;
                    }
                    List<GoalObjectiveDirectReport> distinctObjectives = directReportData.GoalObjectivesResponse.Where(x => x.EmployeeId == item.EmployeeId)?.ToList();
                    directResponseDto.ObjectivesCount = distinctObjectives.Count;
                    directResponseDto.KeyResultCount = userKeyResults.Count;
                    directResponseDto.Contributions = headContributors.Count;
                    directResponseDto.ContributorsCount = userAllContributors.Count;

                    List<DirectReportsObjectives> contributionObjectives = new List<DirectReportsObjectives>();

                    foreach (GoalKeyDirectReport key in headContributors)
                    {
                        List<DirectReportsKeyResult> contKeysList = new List<DirectReportsKeyResult>();
                        key.Progress = commonService.GetProgressIdWithFormula(key.DueDate, Convert.ToDateTime(directReportData.CycleResponse.CycleStartDate), Convert.ToDateTime(directReportData.CycleResponse.CycleEndDate), key.Score, directReportData.CycleResponse.CycleId);
                        DirectReportsKeyResult contKeysDto = new()
                        {
                            KrId = key.GoalKeyId,
                            KrName = key.KeyDescription,
                            DueDate = key.DueDate,
                            KrScore = key.Score,
                            TeamId = key.TeamId,
                            CreatedOn = key.CreatedOn,
                        };
                        contKeysList.Add(contKeysDto);

                        GoalObjectiveDirectReport contObjectives = directReportData.GoalObjectivesResponse.FirstOrDefault(x => x.GoalObjectiveId == key.GoalObjectiveId);

                        if (contObjectives != null)
                        {
                            if (contributionObjectives.Any(x => x.GoalObjectiveId == contObjectives.GoalObjectiveId))
                                contributionObjectives.FirstOrDefault(x => x.GoalObjectiveId == contObjectives.GoalObjectiveId)?.DirectReportsKeyResults?.Add(contKeysDto);
                            else
                            {
                                contObjectives.Progress = commonService.GetProgressIdWithFormula(contObjectives.EndDate, Convert.ToDateTime(directReportData.CycleResponse?.CycleStartDate), Convert.ToDateTime(directReportData.CycleResponse?.CycleEndDate), contObjectives.Score, directReportData.CycleResponse.CycleId);
                                DirectReportsObjectives contObjectivesDto = new()
                                {
                                    GoalObjectiveId = contObjectives.GoalObjectiveId,
                                    Score = contObjectives.Score,
                                    Progress = contObjectives.Progress,
                                    EndDate = contObjectives.EndDate,
                                    ObjectiveName = contObjectives.ObjectiveName,
                                    DirectReportsKeyResults = contKeysList,
                                    ObjectiveType = (int)GoalType.GoalObjective
                                };
                                contributionObjectives.Add(contObjectivesDto);
                            }
                        }
                    }
                    List<DirectReportsDetails> teamResponse = directReportData.DirectReportedUser.Where(x => x.EmployeeId == item.EmployeeId).ToList();
                    List<DirectReportsTeamResponse> directReportTeamResponse = new List<DirectReportsTeamResponse>();
                    foreach (DirectReportsDetails teams in teamResponse)
                    {
                        List<TeamDirectReport> allTeamOkrById = directReportData.TeamResponse.Where(x => x.TeamId == teams.TeamId)?.ToList();
                        List<TeamDirectReport> ownerOkr = allTeamOkrById.Where(x => x.EmployeeId == x.Owner).ToList();
                        decimal teamScore = ownerOkr.Count > 0 ? ownerOkr.Select(x => x.Score).Average() : 0;
                        int teamProgress = commonService.GetProgressIdWithFormula(Convert.ToDateTime(directReportData.CycleResponse.CycleEndDate), Convert.ToDateTime(directReportData.CycleResponse?.CycleStartDate), Convert.ToDateTime(directReportData.CycleResponse?.CycleEndDate), commonService.KeyScore(teamScore), directReportData.CycleResponse.CycleId);
                        OkrStatusMasterDirectReport okrTeamStatusCode = directReportData.OkrStatusResponse.FirstOrDefault(x => x.Id == teamProgress);
                        DirectReportsTeamResponse directReportsTeam = new DirectReportsTeamResponse
                        {
                            BackGroundColorCode = teams.BackGroundColorCode,
                            ColorCode = teams.Colorcode,
                            TeamId = teams.TeamId,
                            TeamName = teams.TeamName,
                            ProgressCode = okrTeamStatusCode == null ? "" : okrTeamStatusCode.Color,
                            TeamScore = commonService.KeyScore(teamScore),
                            TeamProgress = teamProgress
                        };
                        directReportTeamResponse.Add(directReportsTeam);
                    }
                    directResponseDto.DirectReportsTeamResponse = directReportTeamResponse;
                    directResponseDto.DirectReportsObjectives = contributionObjectives;
                    avgScore = distinctObjectives.Count > 0 ? distinctObjectives.Select(x => x.Score).Average() : 0;
                    directResponseDto.Score = commonService.KeyScore(avgScore);
                    directResponseDto.Progress = commonService.GetProgressIdWithFormula(Convert.ToDateTime(directReportData.CycleResponse.CycleEndDate), Convert.ToDateTime(directReportData.CycleResponse?.CycleStartDate), Convert.ToDateTime(directReportData.CycleResponse?.CycleEndDate), directResponseDto.Score, directReportData.CycleResponse.CycleId);
                    OkrStatusMasterDirectReport okrStatusCode = directReportData.OkrStatusResponse.FirstOrDefault(x => x.Id == directResponseDto.Progress);
                    directResponseDto.DirectReportColorCode = okrStatusCode == null ? "" : okrStatusCode.Color;
                    List<DeltaKeyResults> deltaKeyResults = directReportData.GoalKeyResponse.Select(obj => new DeltaKeyResults
                    {
                        GoalKeyId = obj.GoalKeyId,
                        GoalObjectiveId = obj.GoalObjectiveId,
                        EmployeeId = obj.EmployeeId,
                        ImportedId = obj.ImportedId,
                        Score = obj.Score,
                        Progress = obj.Progress,
                        TeamId = obj.TeamId,
                        CreatedOn = obj.CreatedOn
                    }).ToList();

                    List<UserCommonResponse> deltaUsers = directReportData.DirectReportedUser.Select(obj => new UserCommonResponse
                    {
                        EmployeeId = obj.EmployeeId,
                        FirstName = obj.FirstName,
                        LastName = obj.LastName,
                        ImagePath = obj.ImagePath,
                        Designation = obj.Designation,
                        TeamId = obj.TeamId
                    }).ToList();
                    List<DeltaObjectives> deltaObjectives = directReportData.GoalObjectivesResponse.Select(obj => new DeltaObjectives
                    {
                        GoalObjectiveId = obj.GoalObjectiveId,
                        EmployeeId = obj.EmployeeId,
                        Score = obj.Score
                    }).ToList();
                    LastSevenDaysProgressResponse getProgress = await commonService.GetLastSevenDaysProgress(item.EmployeeId, Constants.ZeroId, identity, Constants.ZeroId, false, deltaKeyResults, directReportData.Histories, directReportData.Constant.ConstantValue);
                    directResponseDto.LastSevenDaysProgress = directResponseDto.Score - getProgress.Score <= 0 ? 0 : directResponseDto.Score - getProgress.Score;
                    directResponseDto.ContributorsLastSevenDaysProgress = await commonService.GetContributorsLastUpdateSevenDays(item.EmployeeId, Constants.ZeroId, identity, Constants.ZeroId, Convert.ToDateTime(directReportData.CycleResponse?.CycleEndDate), deltaObjectives, deltaUsers, deltaKeyResults, directReportData.Histories, directReportData.Constant.ConstantValue);
                    directReportsResponseList.Add(directResponseDto);
                }
                int index = Constants.Zero;
                DirectReportsDetails employeeDetail = users.FirstOrDefault(x => x.EmployeeId == empId);
                if (employeeDetail != null)
                {
                    DirectReportsResponse loginUserDetails = new()
                    {
                        EmployeeId = employeeDetail.EmployeeId,
                        FirstName = employeeDetail.FirstName,
                        LastName = employeeDetail.LastName,
                        ImagePath = employeeDetail.ImagePath,
                        Designation = employeeDetail.Designation
                    };
                    directReportsResponseList?.Insert(index, loginUserDetails);
                }

            }
            List<DirectReportsResponse> finalResponse = new List<DirectReportsResponse>();

            if (searchTexts.Count > 0)
            {
                foreach (string search in searchTexts)
                {
                    if (search.ToLower() == Constants.AtRisk)
                        finalResponse.AddRange(directReportsResponseList.Where(x => x.Progress == (int)ProgressMaster.AtRisk));
                    else if (search.ToLower() == Constants.Lagging)
                        finalResponse.AddRange(directReportsResponseList.Where(x => x.Progress == (int)ProgressMaster.Lagging));
                    else if (search.ToLower() == Constants.OnTrack)
                        finalResponse.AddRange(directReportsResponseList.Where(x => x.Progress == (int)ProgressMaster.OnTrack));
                    else if (search.ToLower() == Constants.NotStarted)
                        finalResponse.AddRange(directReportsResponseList.Where(x => x.Progress == (int)ProgressMaster.NotStarted));
                }
                finalResponse.AddRange(directReportsResponseList.Where(x => x.EmployeeId == empId));
            }
            else
                finalResponse = directReportsResponseList;


            if (sortBy != null)
            {
                if (sortBy.ToLower() == Constants.MostContribution)
                    finalResponse = finalResponse.OrderByDescending(x => x.Contributions).ThenBy(x => x.FirstName).ToList();

                else if (sortBy.ToLower() == Constants.LeastContribution)
                    finalResponse = finalResponse.OrderBy(x => x.Contributions).ThenBy(x => x.FirstName).ToList();

                else if (sortBy.ToLower() == Constants.MostProgress)
                    finalResponse = finalResponse.OrderByDescending(x => x.Score).ThenBy(x => x.FirstName).ToList();

                else if (sortBy.ToLower() == Constants.LeastProgress)
                    finalResponse = finalResponse.OrderBy(x => x.Score).ThenBy(x => x.FirstName).ToList();
            }
            else
            {
                finalResponse = finalResponse.OrderBy(x => x.Score).ThenBy(x => x.FirstName).ToList();
            }

            // Impersonate Audit Log
            if (identity.IsImpersonatedUser)
            {
                AuditLogRequest auditLogRequest = new AuditLogRequest
                {
                    ActivityName = Constants.ViewDirectReport,
                    ActivityDescription = "Viewed Direct Report",
                    TransactionId = 0
                };
                await commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
            }

            return finalResponse;
        }

        public async Task<AllOkrDashboardResponse> AllOkrDashboardAsync(long empId, int cycle, int year, string token, UserIdentity identity)
        {
            List<AllOkrDashboardOkrKRResponse> dashboardOkrResponses = new List<AllOkrDashboardOkrKRResponse>();
            AllOkrDashboardResponse dashboardResponse = new AllOkrDashboardResponse();
            bool isLocked = true;
            if (cycle == 0) return dashboardResponse;

            DashboardDatabaseResponse dashboardDataResponse = _dapperService.GetAllGoalObjectives(empId, cycle, year, identity);
            List<GoalObjective> objectives = dashboardDataResponse.GoalObjectives;
            List<GoalObjective> userObjectives = objectives.Where(x => x.EmployeeId == empId).ToList();
            List<GoalKey> allKeyResults = (from b in objectives from a in b.GoalKey select a).Distinct().ToList();

            List<long> krIds = allKeyResults.Select(x => x.GoalKeyId).ToList();
            List<RecognitionAudit> recognitionAudit = _recognitionAuditRepo.GetQueryable().Where(x => krIds.Contains(x.GoalKeyId) || krIds.Contains(x.SourceId) && x.IsActive && x.CreatedBy == identity.EmployeeId).ToList();
            List<GoalObjective> userLinkObjectives = dashboardDataResponse.LinkObjectives;
            SoSettings dbSoSetting = await _soSettings.GetQueryable().FirstOrDefaultAsync();
            if (dbSoSetting != null && dbSoSetting.SoCreatorEmployeeId == identity.EmployeeId)
                dashboardResponse.IsSoCreation = true;
            DashboardDatabaseResponse dbResponse = dashboardDataResponse;
            if (dbResponse.CycleDashboardResponse == null) return dashboardResponse;

            CycleLockDate lockDate = await commonService.IsOkrOpen(empId, cycle, new List<UnLockLogResponse>(), dbResponse.CycleDashboardResponse);
            //var submitLog = await _unlockLogRepo.GetQueryable().FirstOrDefaultAsync(x => x.EmployeeId == empId && x.Cycle == cycle && x.Year == year && x.IsActive == true && x.LockedTill.GetValueOrDefault().Date >= DateTime.Now.Date);
            var submitLog = await _unlockLogRepo.GetQueryable().FirstOrDefaultAsync(x => x.EmployeeId == empId && x.Cycle == cycle
                                   && x.Year == year
                                   && x.IsActive == true
                                   && (x.LockedTill.HasValue && x.LockedTill.Value.Date >= DateTime.Now.Date));

            if (submitLog != null)
                isLocked = false;

            var planningPeriod = _teamCycles.GetQueryable().FirstOrDefault().PlanningPeriod;
            DateTime cycleLockDate = dbResponse.CycleDashboardResponse.CycleStartDate.Date.AddDays(planningPeriod);
            dashboardResponse.IsLocked = (cycleLockDate.Date >= DateTime.Now.Date) ? false : (isLocked == false) ? false : true;
            dashboardResponse.IsScoreLocked = lockDate.IsScoreLocked;
            dashboardResponse.IsTeamLeader = _teamsRepo.GetQueryable().FirstOrDefault(x => x.TeamHead == identity.EmployeeId) != null;

            List<string> messageList = dbResponse.MessageMasterResponses.Select(x => x.MessageDesc).ToList();
            int index = new Random().Next(messageList.Count);
            dashboardResponse.WelcomeMessage = messageList[index];

            if (userObjectives.Count == 0) return dashboardResponse;

            int date = Convert.ToInt32(dbResponse.ConstantResponse.ConstantValue ?? "7");
            DateTime timeDifference = DateTime.UtcNow.AddDays(-date).Date;

            bool isCurrentCycle = (dbResponse.CycleDashboardResponse.CycleStartDate.Date <= DateTime.UtcNow.Date && dbResponse.CycleDashboardResponse.CycleEndDate.Date >= DateTime.UtcNow.Date);
            List<EmployeeTeamMappings> employeeTeamMapping = _employeeTeamMappingsRepo.GetQueryable().Where(x => x.IsActive).ToList();
            foreach (GoalObjective obj in userObjectives)
            {
                List<AllOkrDashboardKeyResponse> dashboardKeyResponses = new List<AllOkrDashboardKeyResponse>();

                List<GoalKey> keyDetail = allKeyResults.Where(x => x.GoalObjectiveId == obj.GoalObjectiveId && x.KrStatusId != (int)KrStatus.Declined).ToList();

                foreach (GoalKey key in keyDetail)
                {
                    decimal? keyValueToBeAcheived = key.StartValue < key.TargetValue ? (key.TargetValue - key.StartValue) : (key.StartValue - key.TargetValue);
                    keyValueToBeAcheived = keyValueToBeAcheived == null ? 0 : keyValueToBeAcheived;
                    if (!dashboardResponse.IsDeltaVisible)
                        dashboardResponse.IsDeltaVisible = key.CreatedOn.Date <= timeDifference.Date;

                    if ((key.GoalStatusId == (int)GoalStatus.Draft && key.ImportedId == 0) || (key.GoalStatusId == (int)GoalStatus.Public && key.ImportedId >= 0))
                    {
                        TeamDashboardResponse teamDetails = new TeamDashboardResponse();
                        if (key.TeamId > 0)
                            teamDetails = dbResponse.TeamDashboardResponses.FirstOrDefault(x => x.TeamId == key.TeamId);

                        int keyProgressId = commonService.GetProgressIdWithFormula(key.DueDate, Convert.ToDateTime(dbResponse.CycleDashboardResponse.CycleStartDate), Convert.ToDateTime(dbResponse.CycleDashboardResponse.CycleEndDate), key.Score, Constants.Zero);
                        GoalKeyAuditDashboardResponse keyScoreUpdateDetail = dbResponse.goalKeyAuditDashboardResponses.FirstOrDefault(x => x.UpdatedGoalKeyId == key.GoalKeyId);

                        //show alert in dashboard

                        List<ContributorsResponse> contributorDetails = await commonService.GetAllContributorAsyncDashboard(allKeyResults, objectives, dbResponse.GoalKeys, key, (int)GoalType.GoalKey, key.GoalKeyId, dbResponse.UserDashboardResponses, identity, token, dbResponse.KrStatusMessageResponse, dbResponse.goalKeyAuditDashboardResponses, dbResponse.goalKeyHistoryDashboardResponses, dbResponse.TeamDashboardResponses, employeeTeamMapping, recognitionAudit);
                        decimal contributorAssignValue = contributorDetails.Count == 0 ? 0 : (key.ImportedId == 0 ? contributorDetails.Sum(x => x.ValueToBeAcheived) : contributorDetails.Where(x => !x.IsSource).Sum(x => x.ValueToBeAcheived));
                        decimal devialtionValue = (decimal)(contributorAssignValue - keyValueToBeAcheived);
                        dashboardKeyResponses.Add(new AllOkrDashboardKeyResponse
                        {
                            GoalKeyId = key.GoalKeyId,
                            DueDate = key.DueDate,
                            StartDate = key.StartDate ?? DateTime.UtcNow,
                            Progress = keyProgressId,
                            Score = commonService.KeySourceRoundOff(key.Score),
                            KeyProgressTime = keyScoreUpdateDetail == null ? key.CreatedOn : keyScoreUpdateDetail.UpdatedOn,
                            ImportedType = key.ImportedType ?? 0,
                            ImportedId = key.ImportedId ?? 0,
                            Source = key.Source,
                            KeyDescription = key.KeyDescription,
                            Contributors = contributorDetails,
                            MetricId = key.MetricId ?? 0,
                            AssignmentTypeId = key.AssignmentTypeId ?? 0,
                            CurrencyId = key.CurrencyId ?? 0,
                            CurrentValue = key.CurrentValue ?? 0,
                            TargetValue = key.TargetValue ?? 0,
                            KrStatusId = key.KrStatusId ?? 0,
                            CurrencyCode = key.CurrencyCode,
                            GoalStatusId = key.GoalStatusId ?? 0,
                            ContributorValue = key.ContributorValue ?? 0,
                            StartValue = key.StartValue ?? 0,
                            KeyNotes = key.KeyNotes,
                            IsLastStatusDraft = key.GoalStatusId == (int)GoalStatus.Archived && key.KrStatusId == (int)KrStatus.Accepted,
                            TeamId = key.TeamId ?? 0,
                            TeamName = teamDetails == null ? "" : teamDetails.TeamName,
                            ColorCode = teamDetails == null ? "" : teamDetails.Colorcode,
                            BackGroundColorCode = teamDetails == null ? "" : teamDetails.BackGroundColorCode,
                            Owner = key.Owner ?? 0,
                            OwnerDesignation = key.Owner != 0 ? dbResponse.UserDashboardResponses.FirstOrDefault(x => x.EmployeeId == key.Owner)?.Designation : "",
                            OwnerFirstName = key.Owner != 0 ? dbResponse.UserDashboardResponses.FirstOrDefault(x => x.EmployeeId == key.Owner)?.FirstName : "",
                            OwnerImagePath = key.Owner != 0 ? dbResponse.UserDashboardResponses.FirstOrDefault(x => x.EmployeeId == key.Owner)?.ImagePath : "",
                            OwnerLastName = key.Owner != 0 ? dbResponse.UserDashboardResponses.FirstOrDefault(x => x.EmployeeId == key.Owner)?.LastName : "",
                            IsAligned = key.CreatedBy == key.EmployeeId && key.ImportedId > 0,
                            IsAssigned = key.CreatedBy != key.EmployeeId && key.ImportedId > 0,
                            ParentTeamDetail = key.ImportedId > 0 ? commonService.ParentTeamDetailsDashboard((int)GoalType.GoalKey, key.ImportedId ?? 0, dbResponse.TeamDashboardResponses, key.TeamId ?? 0, allKeyResults, objectives) : null,
                            TeamMembersCount = teamDetails == null ? 0 : teamDetails.EmployeeCount,
                            TeamLogo = teamDetails == null ? "" : teamDetails.LogoImagePath,
                            IsUnreadConversation = key.Source > 0 ? dbResponse.ConversationDashboardResponse.Any(x => x.GoalSourceId == key.Source && x.GoalTypeId == (int)GoalType.GoalKey) : dbResponse.ConversationDashboardResponse.Any(x => x.GoalSourceId == key.GoalKeyId && x.GoalTypeId == (int)GoalType.GoalKey),
                            WeightId = key.WeightId,
                            ConfidenceId = key.ConfidenceId,
                            MyScore = commonService.KeySourceRoundOff(key.MyScore),
                            IsScored = key.IsScored,
                            KeyValueToBeAcheived = (decimal)keyValueToBeAcheived,
                            KeyValueDeviation = key.IsGroupTarget ? 0 : devialtionValue,
                            AssignStatusMessage = await AssignStatusMessage(devialtionValue, key),
                            OwnStartValue = key.OwnStartValue,
                            OwnTargetValue = key.OwnTargetValue,
                            ActualValue = commonService.GetActualScore(key.CurrentValue ?? 0, key.ContributorValue ?? 0, key.Score, key.MetricId ?? 0),
                            IsLinkedSo = dashboardDataResponse.SoGoalMappings.FirstOrDefault(x => x.GoalId == key.GoalKeyId && x.GoalTypeId == (int)GoalType.GoalKey) == null ? false : true,
                            IsGroupTarget = key.IsGroupTarget,
                            ProgressColorCode = key.IsGroupTarget ? commonService.GetProgressColorCode((int)key.Progress) : "",
                            OverallScore = Convert.ToDecimal(key?.CurrentValue + key?.ContributorValue) - Convert.ToDecimal(key?.StartValue),
                            OverallScorePercentage = key.MetricId == (int)MetricType.Percentage ? key.Score : key.IsGroupTarget ? key.Score : commonService.GetOverallScorePercentage(key),
                            IsDefaultGoalKey = key.IsDefaultGoalKey,
                            DefaultGoalKeyId = key.DefaultGoalKeyId
                        });
                    }
                }
                if ((keyDetail.Count > 0 && keyDetail.Any(x => x.KrStatusId != (int)KrStatus.Declined && x.GoalStatusId == (int)GoalStatus.Public)) || (obj.GoalStatusId == (int)GoalStatus.Draft && obj.ImportedId == 0))
                {
                    UserDashboardResponse objUser = dbResponse.UserDashboardResponses.FirstOrDefault(x => x.EmployeeId == obj.EmployeeId);

                    TeamDashboardResponse teamDetails = new TeamDashboardResponse();
                    if (obj.TeamId > 0)
                        teamDetails = dbResponse.TeamDashboardResponses.FirstOrDefault(x => x.TeamId == obj.TeamId);

                    GoalObjective linkedObjectiveDetails = userLinkObjectives.FirstOrDefault(x => x.GoalObjectiveId == obj.LinkedObjectiveId);
                    string linkObjTeamName = string.Empty;
                    string linkObjTeamColor = string.Empty;
                    string linkObjLabelColor = string.Empty;
                    if (linkedObjectiveDetails != null && linkedObjectiveDetails.TeamId > 0)
                    {
                        TeamDashboardResponse linkObjTeamDetail = dbResponse.TeamDashboardResponses.FirstOrDefault(x => x.TeamId == linkedObjectiveDetails.TeamId);
                        linkObjTeamName = linkObjTeamDetail == null ? "" : linkObjTeamDetail.TeamName;
                        linkObjTeamColor = linkObjTeamDetail == null ? "" : linkObjTeamDetail.Colorcode;
                        linkObjLabelColor = linkObjTeamDetail == null ? "" : linkObjTeamDetail.BackGroundColorCode;
                    }

                    int objProgressId = commonService.GetProgressIdWithFormula(obj.EndDate, Convert.ToDateTime(dbResponse.CycleDashboardResponse.CycleStartDate), Convert.ToDateTime(dbResponse.CycleDashboardResponse.CycleEndDate), obj.Score, Constants.Zero);

                    List<GoalObjective> virtualAlignment = userLinkObjectives.Where(x => x.LinkedObjectiveId == obj.GoalObjectiveId).ToList();
                    GoalObjective parentObj = new GoalObjective();
                    if (obj.ImportedId > 0)
                        parentObj = objectives.FirstOrDefault(x => x.GoalObjectiveId == obj.ImportedId);

                    dashboardOkrResponses.Add(new AllOkrDashboardOkrKRResponse()
                    {
                        MyGoalsDetails = dashboardKeyResponses.OrderByDescending(x => x.WeightId).ToList(),
                        GoalObjectiveId = obj.GoalObjectiveId,
                        Year = obj.Year,
                        ObjectiveDescription = obj.ObjectiveDescription,
                        EmployeeId = obj.EmployeeId,
                        FirstName = objUser == null ? "N" : objUser.FirstName,
                        LastName = objUser == null ? "A" : objUser.LastName,
                        ImagePath = objUser?.ImagePath?.Trim(),
                        ObjectiveName = obj.ObjectiveName,
                        DueCycle = dbResponse.CycleDashboardResponse.SymbolName + ", " + year,
                        Progress = objProgressId,
                        GoalProgressTime = dashboardKeyResponses.Count <= 0 ? obj.CreatedOn : dashboardKeyResponses.OrderByDescending(x => x.KeyProgressTime).FirstOrDefault().KeyProgressTime,
                        Score = commonService.KeySourceRoundOff(obj.Score),
                        DueDate = obj.EndDate,
                        EndDate = obj.EndDate,
                        StartDate = obj.StartDate,
                        Source = obj.Source,
                        Sequence = dbResponse.GoalSequenceResponses.Where(x => x.GoalType == (int)GoalType.GoalObjective && x.GoalId == obj.GoalObjectiveId).OrderByDescending(x => x.SequenceId).Select(x => x.Sequence).FirstOrDefault(),
                        Contributors = commonService.GetDistinctObjContributorDashboard(dbResponse.UserDashboardResponses, empId, dashboardKeyResponses, obj.IsCoachCreation, obj.Owner),
                        GoalStatusId = obj.GoalStatusId,
                        GoalTypeId = obj.GoalTypeId,
                        AssignmentTypeId = (int)AssignmentType.WithParentObjective,
                        KrStatusId = (int)KrStatus.Accepted,
                        IsLastStatusDraft = obj.GoalStatusId == (int)GoalStatus.Archived && (dashboardKeyResponses.Count == 0 || dashboardKeyResponses.Any(x => x.IsLastStatusDraft)),
                        TeamId = obj.TeamId,
                        TeamName = teamDetails == null ? "" : teamDetails.TeamName,
                        ColorCode = teamDetails == null ? "" : teamDetails.Colorcode,
                        BackGroundColorCode = teamDetails == null ? "" : teamDetails.BackGroundColorCode,
                        Owner = obj.Owner,
                        OwnerDesignation = obj.Owner != 0 ? dbResponse.UserDashboardResponses.FirstOrDefault(x => x.EmployeeId == obj.Owner)?.Designation : Constants.DummyUserDesignation,
                        OwnerFirstName = obj.Owner != 0 ? dbResponse.UserDashboardResponses.FirstOrDefault(x => x.EmployeeId == obj.Owner)?.FirstName : Constants.DummyUserFirstName,
                        OwnerImagePath = obj.Owner != 0 ? dbResponse.UserDashboardResponses.FirstOrDefault(x => x.EmployeeId == obj.Owner)?.ImagePath : "",
                        OwnerLastName = obj.Owner != 0 ? dbResponse.UserDashboardResponses.FirstOrDefault(x => x.EmployeeId == obj.Owner)?.LastName : Constants.DummyUserLastName,
                        TeamOkrRequests = new List<TeamOkrRequest>() { new TeamOkrRequest() { TeamId = obj.TeamId } },
                        IsAligned = dashboardKeyResponses.Any(x => x.IsAligned),
                        IsAssigned = dashboardKeyResponses.Any(x => x.IsAssigned),
                        ImportedId = obj.ImportedId,
                        ImportedType = obj.ImportedType,
                        IsCoach = obj.IsCoachCreation,
                        IsVirtualAlignment = virtualAlignment.Count > 0,
                        VirtualAlignmentCount = virtualAlignment.Count,
                        ParentTeamDetail = obj.ImportedId > 0 ? commonService.ParentTeamDetailsDashboard((int)GoalType.GoalObjective, obj.ImportedId, dbResponse.TeamDashboardResponses, obj.TeamId, allKeyResults, objectives) : null,
                        ParentStartDate = parentObj?.StartDate,
                        ParentDueDate = parentObj?.EndDate,
                        GoalNatureId = obj.GoalNatureId,
                        CreatedBy = obj.CreatedBy,
                        LinkedObjective = linkedObjectiveDetails == null ? new LinkedObjectiveResponse() : new LinkedObjectiveResponse() { ObjectiveId = linkedObjectiveDetails.GoalObjectiveId, ObjectiveName = linkedObjectiveDetails.ObjectiveName, DueCycle = dbResponse.CycleDashboardResponse.SymbolName + " - " + obj.Year, TeamId = linkedObjectiveDetails.TeamId, TeamName = linkObjTeamName, ColorCode = linkObjTeamColor, BackGroundColorCode = linkObjLabelColor },
                        TeamMembersCount = teamDetails == null ? 0 : teamDetails.EmployeeCount,
                        TeamLogo = teamDetails == null ? "" : teamDetails.LogoImagePath,
                        IsCoachCreated = obj.TeamId > 0 && obj.CreatedBy != obj.EmployeeId,
                        IsUnreadConversation = obj.Source > 0 ? dbResponse.ConversationDashboardResponse.Any(x => x.GoalSourceId == obj.Source && x.GoalTypeId == (int)GoalType.GoalObjective) : dbResponse.ConversationDashboardResponse.Any(x => x.GoalSourceId == obj.GoalObjectiveId && x.GoalTypeId == (int)GoalType.GoalObjective),
                        IsMyTeamOkr = obj.GoalTypeId == (int)GoalTypeId.Individual ? true : (obj.TeamId != 0 && obj.Owner == identity.EmployeeId),
                        IsMyDraftTeamOkr = (obj.TeamId != 0 && obj.Owner == identity.EmployeeId && obj.GoalStatusId == (int)GoalStatus.Draft),
                        IsOkrPending = dashboardKeyResponses.Any(x => x.KrStatusId == (int)KrStatus.Pending),
                        ObjectiveCycleId = obj.ObjectiveCycleId,
                        IsAnyNonPendingOkr = dashboardKeyResponses.Any(x => x.KrStatusId != (int)KrStatus.Pending),
                        IsLinkedSo = dashboardDataResponse.SoGoalMappings.FirstOrDefault(x => x.GoalId == obj.GoalObjectiveId && x.GoalTypeId == (int)GoalType.GoalObjective) == null ? false : true,
                        IsDefaultGoalObjective = obj.IsDefaultGoalObjective,
                        DefaultGoalObjectiveId = obj.DefaultGoalObjectiveId
                    });
                }
            }

            dashboardResponse.MyGoalOkrResponses = dashboardOkrResponses;
            dashboardResponse.IsFirstTimeUser = allKeyResults.FirstOrDefault(x => x.CreatedBy == empId) == null;
            int lastSequence = 0;
            List<AllOkrDashboardOkrKRResponse> okrSequence = dashboardResponse.MyGoalOkrResponses?.Where(x => x.GoalStatusId != (int)GoalStatus.Archived).ToList();
            if (okrSequence != null)
                lastSequence = okrSequence.Count > 0 ? okrSequence.Count(x => x.Sequence != 0) : 0;

            if (lastSequence > 0)
                dashboardResponse.MyGoalOkrResponses = dashboardResponse.MyGoalOkrResponses?.OrderBy(x => x.Sequence).ThenByDescending(x => x.GoalObjectiveId).ToList();
            else
            {
                List<AllOkrDashboardOkrKRResponse> pendingStandaloneKr = dashboardResponse.MyGoalOkrResponses?.Where(x => x.KrStatusId == (int)KrStatus.Pending && x.GoalStatusId == (int)GoalStatus.Public && x.GoalObjectiveId == 0 && x.AssignmentTypeId == (int)AssignmentType.StandAlone && x.ImportedId > 0).ToList();
                List<AllOkrDashboardOkrKRResponse> pendingWithParentKr = dashboardResponse.MyGoalOkrResponses?.Where(x => x.GoalObjectiveId > 0 && x.MyGoalsDetails.Any(y => y.KrStatusId == (int)KrStatus.Pending && y.GoalStatusId == (int)GoalStatus.Public && (y.AssignmentTypeId == (int)AssignmentType.WithParentObjective || y.ImportedId > 0)) && x.GoalStatusId == (int)GoalStatus.Public).ToList();
                List<AllOkrDashboardOkrKRResponse> draftKr = dashboardResponse.MyGoalOkrResponses?.Where(x => x.GoalStatusId == (int)GoalStatus.Draft).ToList();
                List<AllOkrDashboardOkrKRResponse> newlyCreated = dashboardResponse.MyGoalOkrResponses?.Where(x => x.GoalStatusId == (int)GoalStatus.Public && x.ImportedId == 0 && x.MyGoalsDetails.All(y => y.ImportedId == 0)).OrderByDescending(x => x.GoalObjectiveId).ToList();
                List<AllOkrDashboardOkrKRResponse> acceptedStandaloneKr = dashboardResponse.MyGoalOkrResponses?.Where(x => x.KrStatusId == (int)KrStatus.Accepted && x.AssignmentTypeId == (int)AssignmentType.StandAlone && x.GoalStatusId == (int)GoalStatus.Public && x.ImportedId > 0).ToList();
                List<AllOkrDashboardOkrKRResponse> acceptedWithParentKr = dashboardResponse.MyGoalOkrResponses?.Where(x => x.GoalObjectiveId > 0 && x.MyGoalsDetails.Any(y => y.KrStatusId == (int)KrStatus.Accepted && y.GoalStatusId == (int)GoalStatus.Public && (y.AssignmentTypeId == (int)AssignmentType.WithParentObjective || y.ImportedId > 0)) && x.GoalStatusId == (int)GoalStatus.Public).ToList();
                List<AllOkrDashboardOkrKRResponse> archiveKr = dashboardResponse.MyGoalOkrResponses?.Where(x => x.GoalStatusId == (int)GoalStatus.Archived).ToList();
                List<AllOkrDashboardOkrKRResponse> excludeDuplicateKr = acceptedWithParentKr?.Except(newlyCreated).Except(pendingWithParentKr).ToList();

                dashboardResponse.MyGoalOkrResponses = pendingStandaloneKr;
                dashboardResponse.MyGoalOkrResponses?.AddRange(pendingWithParentKr);
                dashboardResponse.MyGoalOkrResponses?.AddRange(draftKr);
                dashboardResponse.MyGoalOkrResponses?.AddRange(newlyCreated);
                dashboardResponse.MyGoalOkrResponses?.AddRange(acceptedStandaloneKr);
                dashboardResponse.MyGoalOkrResponses?.AddRange(excludeDuplicateKr);
                dashboardResponse.MyGoalOkrResponses?.AddRange(archiveKr);
            }

            if (dashboardResponse.IsDeltaVisible && !isCurrentCycle)
                dashboardResponse.IsDeltaVisible = false;

            return dashboardResponse;
        }



        public async Task<DeltaResponse> DeltaScore(long empId, int cycle, UserIdentity identity)
        {
            DeltaResponse deltaResponse = new DeltaResponse();
            DeltaScoreData deltaScoreData = _dapperService.GetDeltaScoreData(empId, cycle, Constants.ZeroId);
            LastSevenDaysProgressResponse prviousData = await commonService.GetLastSevenDaysProgress(empId, Constants.ZeroId, identity, Constants.ZeroId, false, deltaScoreData.KeyResults, deltaScoreData.Histories, deltaScoreData.Constant.ConstantValue);
            deltaResponse.LastSevenDaysProgress = prviousData.Score;
            LastSevenDaysStatusCardProgress sevenDaysStatusCardProgress = await commonService.GetLastSevenDaysStatusCardProgress(empId, Constants.ZeroId, identity, Constants.ZeroId, deltaScoreData.KeyResults, deltaScoreData.Histories, deltaScoreData.Constant.ConstantValue);
            deltaResponse.OnTrack = sevenDaysStatusCardProgress.LastSevenDaysProgressOnTrack;
            deltaResponse.AtRisk = sevenDaysStatusCardProgress.LastSevenDaysProgressAtRisk;
            deltaResponse.Lagging = sevenDaysStatusCardProgress.LastSevenDaysProgressLagging;
            deltaResponse.ContributorsLastSevenDaysProgress = await commonService.GetContributorsLastUpdateSevenDays(empId, Constants.ZeroId, identity, Constants.ZeroId, Convert.ToDateTime(deltaScoreData.Cycle.CycleEndDate), deltaScoreData.Objectives, deltaScoreData.Users, deltaScoreData.KeyResults, deltaScoreData.Histories, deltaScoreData.Constant.ConstantValue);

            return deltaResponse;
        }

        public async Task<List<RecentContributionResponse>> RecentContribution(long empId, int cycle,
            int year, UserIdentity identity)
        {
            DateTime? lastLoginTime = identity.LastLoginDateTime == null ? DateTime.UtcNow : identity.LastLoginDateTime;
            List<RecentContributionResponse> result = new List<RecentContributionResponse>();
            TeamCycleDetails cycleDetails = _teamCycleDetailsRepo.GetQueryable().FirstOrDefault(x => x.TeamCycleDetailId == cycle);
            bool isCurrentCycle = (cycleDetails != null) && cycleDetails.CycleStartDate <= DateTime.UtcNow.Date && cycleDetails.CycleEndDate.Date >= DateTime.UtcNow.Date;
            if (!isCurrentCycle) return result;
            DeltaScoreData recentContributorData = _dapperService.GetRecentContributorData(empId, cycle);
            List<DeltaKeyResults> keyDetail = recentContributorData.KeyResults.Where(x => x.EmployeeId == empId).ToList();
            foreach (DeltaKeyResults key in keyDetail)
            {
                RecentContributionResponse keyDetails = new RecentContributionResponse();
                keyDetails.GoalKeyId = key.GoalKeyId;
                List<ContributorsLastSevenDaysProgressResponse> contributorRecentProgress = await commonService.GetContributorRecentProgress(key.GoalKeyId, lastLoginTime, identity, recentContributorData);
                keyDetails.ContributorsRecentProgress = contributorRecentProgress.Where(x => x.ContributorsContribution > 0).ToList();
                if (key.MetricId == (int)MetricType.Boolean)
                    keyDetails.RecentContribution = keyDetails.ContributorsRecentProgress.Any(x => x.ContributorsContribution == 100) ? 100 : 0;
                else
                    keyDetails.RecentContribution = keyDetails.ContributorsRecentProgress.Sum(x => x.ContributorsContribution);
                result.Add(keyDetails);
            }

            return result;
        }

        public async Task<List<EmailTeamLeaderResponse>> GetTeamGoals(long teamId, int cycle, int year)
        {
            List<EmailTeamLeaderResponse> goalList = new List<EmailTeamLeaderResponse>();
            List<GoalObjective> goalDetails = await goalObjectiveRepo.GetQueryable().Where(x => x.ObjectiveCycleId == cycle && x.ImportedType == 1 && x.IsActive && x.Year == year && x.TeamId == teamId && x.GoalStatusId == (int)GoalStatus.Public).OrderByDescending(x => x.GoalObjectiveId).ThenBy(x => x.Sequence).ToListAsync();
            if (goalDetails.Count > 0)
            {
                foreach (GoalObjective itemResult in goalDetails)
                {
                    EmailTeamLeaderResponse goalKey = new EmailTeamLeaderResponse
                    {
                        GoalId = itemResult.GoalObjectiveId,
                        EmployeeId = itemResult.EmployeeId,
                        ObjectiveName = itemResult.ObjectiveName

                    };
                    goalList.Add(goalKey);
                }
            }
            return goalList;
        }

        public async Task<VirtualAlignmentResponse> GetVirtualAlignment(long goalObjectiveId,
            UserIdentity identity, string token)
        {
            VirtualAlignmentResponse virtualAlignmentResponse = new VirtualAlignmentResponse();
            List<VirtualDetail> virtualDetails = new List<VirtualDetail>();
            GoalObjective getObjectiveDetail = await goalObjectiveRepo.GetQueryable().FirstOrDefaultAsync(x => x.GoalObjectiveId == goalObjectiveId && x.IsActive);
            if (getObjectiveDetail == null) return virtualAlignmentResponse;
            {
                List<TeamDetails> allTeamEmployees = await commonService.GetTeamEmployees();
                TeamCycleDetails quarterDetails = await _teamCycleDetailsRepo.GetQueryable().FirstOrDefaultAsync(x => x.TeamCycleDetailId == getObjectiveDetail.ObjectiveCycleId && x.IsActive);
                string cycleSymbol = _cycleSymbolsRepo.GetQueryable().FirstOrDefault(x => x.CycleId == quarterDetails.CycleId && x.IsActive)?.SymbolName;
                virtualAlignmentResponse.GoalObjectiveId = getObjectiveDetail.GoalObjectiveId;
                virtualAlignmentResponse.ObjectiveName = getObjectiveDetail.ObjectiveName;
                virtualAlignmentResponse.ObjectiveDescription = getObjectiveDetail.ObjectiveDescription;
                virtualAlignmentResponse.DueYear = getObjectiveDetail.Year;
                virtualAlignmentResponse.DueCycle = quarterDetails == null ? getObjectiveDetail.Year.ToString() : cycleSymbol + " - " + getObjectiveDetail.Year;
                virtualAlignmentResponse.TeamId = getObjectiveDetail.TeamId;

                if (getObjectiveDetail.TeamId > 0)
                {
                    TeamDetails teamDetails = allTeamEmployees.FirstOrDefault(x => x.OrganisationId == getObjectiveDetail.TeamId);
                    virtualAlignmentResponse.ColorCode = teamDetails == null ? "" : teamDetails.ColorCode;
                    virtualAlignmentResponse.BackGroundColorCode = teamDetails == null ? "" : teamDetails.BackGroundColorCode;
                    virtualAlignmentResponse.TeamName = teamDetails == null ? "" : teamDetails.OrganisationName;
                }

                List<GoalObjective> virtualObjective = goalObjectiveRepo.GetQueryable().Where(x => x.LinkedObjectiveId == goalObjectiveId && x.IsActive).ToList();
                List<UserResponse> allEmployee = commonService.GetAllUserFromUsers(token).Results;
                foreach (GoalObjective item in virtualObjective)
                {
                    VirtualDetail detail = new VirtualDetail();
                    UserResponse virtualEmp = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId);
                    if (virtualEmp != null)
                    {
                        detail.FirstName = virtualEmp.FirstName;
                        detail.LastName = virtualEmp.LastName;
                        detail.EmployeeId = virtualEmp.EmployeeId;
                        detail.ImagePath = virtualEmp.ImagePath == null ? "" : virtualEmp.ImagePath.Trim();
                        detail.Designation = virtualEmp.Designation;
                        detail.GoalObjectiveId = item.GoalObjectiveId;
                        detail.ObjectiveName = item.ObjectiveName;
                        detail.ObjectiveDescription = item.ObjectiveDescription;
                        detail.DueYear = item.Year;
                        detail.DueDate = item.EndDate;
                        detail.DueCycle = quarterDetails == null ? item.Year.ToString() : cycleSymbol + " - " + item.Year;
                        detail.TeamId = virtualEmp.OrganisationID;
                        if (virtualEmp.OrganisationID > 0)
                        {
                            TeamDetails empTeamDetails = allTeamEmployees.FirstOrDefault(x => x.OrganisationId == virtualEmp.OrganisationID);
                            detail.ColorCode = empTeamDetails == null ? "" : empTeamDetails.ColorCode;
                            detail.BackGroundColorCode = empTeamDetails == null ? "" : empTeamDetails.BackGroundColorCode;
                            detail.TeamName = empTeamDetails == null ? "" : empTeamDetails.OrganisationName;
                        }
                        virtualDetails.Add(detail);
                    }
                }

                virtualAlignmentResponse.VirtualDetails = virtualDetails;
            }
            return virtualAlignmentResponse;
        }

        public async Task<TeamDetails> TeamDetailsById(long teamId, long sourceId,
            long goalKeyId, string jwtToken, bool isMetricChanged)
        {
            if (teamId == 0)
                return new TeamDetails();

            TeamDetails teamDetails = commonService.GetTeamEmployeeByTeamId(teamId, jwtToken);
            foreach (TeamEmployeeDetails item in teamDetails.TeamEmployees)
            {
                item.IsAlreadyAligned = isMetricChanged ? false : await commonService.IsTeamKrAlreadyAligned(item.EmployeeId, sourceId, goalKeyId);
                if (item.IsAlreadyAligned && goalKeyId > 0 && sourceId > 0 && sourceId != goalKeyId)
                {
                    GoalKey parentKr = await goalKeyRepo.GetQueryable().FirstOrDefaultAsync(x => x.EmployeeId == item.EmployeeId && (x.IsActive ?? true) && (x.Source == sourceId || x.GoalKeyId == sourceId));
                    if (parentKr != null && parentKr.GoalKeyId < goalKeyId)
                    {
                        item.IsParent = true;
                    }
                }
            }
            return teamDetails;
        }

        public async Task<ArchiveDashboardResponse> ArchiveDashboardAsync(long empId, int cycle, int year,
            string token, UserIdentity identity)
        {
            ArchiveDashboardResponse dashboardResponse = new ArchiveDashboardResponse();
            if (cycle == 0) return dashboardResponse;
            {
                List<GoalObjective> objectives = GetArcheiveGoalObjectives(empId, cycle, year).Result;
                List<GoalObjective> userObjectives = objectives.Where(x => x.EmployeeId == empId).ToList();
                List<GoalKey> allKeyResults = (from b in objectives from a in b.GoalKey select a)
                    .Where(x => x.GoalStatusId == (int)GoalStatus.Archived).Distinct().ToList();
                List<long> allKrIds = (from a in allKeyResults select a.GoalKeyId).Distinct().ToList();
                List<long> allUserIds = (from a in allKeyResults select a.EmployeeId ?? 0).Distinct().ToList();
                List<long> allkrOwnerId = (from a in allKeyResults select a.Owner ?? 0).Distinct().ToList();
                List<long> allOkrOwnerId = (from a in objectives select a.Owner).Distinct().ToList();
                allUserIds.AddRange(allkrOwnerId);
                allUserIds.AddRange(allOkrOwnerId);

                List<long> myObjIds = (from b in userObjectives select b.GoalObjectiveId).Distinct().ToList();
                List<long> allTeamIds = allKeyResults.Select(x => x.TeamId ?? 0)?.Distinct()?.ToList();
                List<long> allObjTeamId = objectives.Select(x => x.TeamId)?.Distinct()?.ToList();
                allUserIds.Add(empId);
                allTeamIds.Add(identity.OrganisationId);
                allTeamIds.AddRange(allObjTeamId);

                DashboardDatabaseResponse dashboardDatabaseResponse = _dapperService.GetAllDataFromDBForDashboard(cycle, empId, identity.LastLoginDateTime, string.Join(",", allKrIds), string.Join(",", allTeamIds), string.Join(",", allUserIds), string.Join(",", myObjIds));

                CycleDashboardResponse quarterDetails = dashboardDatabaseResponse.CycleDashboardResponse;
                if (quarterDetails == null) return dashboardResponse;
                List<UserDashboardResponse> allEmployee = dashboardDatabaseResponse.UserDashboardResponses;
                List<UnLockLogResponse> unlocklogResponse = dashboardDatabaseResponse.UnLockLogResponse;
                List<TeamDashboardResponse> allTeams = dashboardDatabaseResponse.TeamDashboardResponses;
                CycleLockDate lockDate = await commonService.IsOkrOpen(empId, cycle, unlocklogResponse, quarterDetails);
                dashboardResponse.GoalSubmitDate = lockDate.GoalSubmitDate;

                List<ArchiveDashboardOkrKRResponse> dashboardOkrResponses = new List<ArchiveDashboardOkrKRResponse>();

                if (userObjectives.Count == 0) return dashboardResponse;
                List<GoalKeyAuditDashboardResponse> allKrAudits = dashboardDatabaseResponse.goalKeyAuditDashboardResponses;
                List<GoalKeyHistoryDashboardResponse> allKrHistory = dashboardDatabaseResponse.goalKeyHistoryDashboardResponses;
                List<KrStatusMessageResponse> allKrStatusMessages = dashboardDatabaseResponse.KrStatusMessageResponse;
                List<EmployeeTeamMappings> employeeTeamMapping = _employeeTeamMappingsRepo.GetQueryable().Where(x => x.IsActive).ToList();
                foreach (GoalObjective obj in userObjectives)
                {
                    List<ArchiveDashboardKeyResponse> dashboardKeyResponses = new List<ArchiveDashboardKeyResponse>();
                    List<GoalKey> keyDetail = allKeyResults.Where(x => x.GoalObjectiveId == obj.GoalObjectiveId && (x.IsActive ?? true)
                    && x.KrStatusId != (int)KrStatus.Declined && x.GoalStatusId == (int)GoalStatus.Archived).ToList();
                    foreach (GoalKey key in keyDetail)
                    {
                        TeamDashboardResponse teamDetails = new TeamDashboardResponse();
                        if (key.TeamId > 0)
                            teamDetails = allTeams.FirstOrDefault(x => x.TeamId == key.TeamId);

                        dashboardKeyResponses.Add(new ArchiveDashboardKeyResponse
                        {
                            GoalKeyId = key.GoalKeyId,
                            DueDate = key.DueDate,
                            Progress = (int)ProgressMaster.NotStarted,
                            KeyDescription = key.KeyDescription,
                            Contributors = await commonService.GetAllContributorAsyncDashboard(allKeyResults, objectives, dashboardDatabaseResponse.GoalKeys, key, (int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity, token, allKrStatusMessages, allKrAudits, allKrHistory, allTeams, employeeTeamMapping),
                            StartDate = key.StartDate ?? DateTime.UtcNow,
                            MetricId = key.MetricId ?? 0,
                            AssignmentTypeId = key.AssignmentTypeId ?? 0,
                            CurrencyId = key.CurrencyId ?? 0,
                            CurrentValue = key.CurrentValue ?? 0,
                            TargetValue = key.TargetValue ?? 0,
                            KrStatusId = key.KrStatusId ?? 0,
                            CurrencyCode = key.CurrencyCode,
                            GoalStatusId = key.GoalStatusId ?? 0,
                            ContributorValue = key.ContributorValue ?? 0,
                            StartValue = key.StartValue ?? 0,
                            KeyNotes = key.KeyNotes,
                            IsLastStatusDraft = key.GoalStatusId == (int)GoalStatus.Archived && key.KrStatusId == (int)KrStatus.Accepted,
                            TeamId = key.TeamId ?? 0,
                            TeamName = teamDetails == null ? "" : teamDetails.TeamName,
                            ColorCode = teamDetails == null ? "" : teamDetails.Colorcode,
                            BackGroundColorCode = teamDetails == null ? "" : teamDetails.BackGroundColorCode,
                            ParentTeamDetail = key.ImportedId > 0 ? commonService.ParentTeamDetailsDashboard((int)GoalType.GoalKey, (key.ImportedId ?? 0), allTeams, (key.TeamId ?? 0), allKeyResults, objectives) : null,
                            ImportedType = key.ImportedType ?? 0,
                            ImportedId = key.ImportedId ?? 0,
                            ConfidenceId = key.ConfidenceId,
                            WeightId = key.WeightId
                        });
                    }

                    if (keyDetail?.Count > 0 || (obj.GoalStatusId == (int)GoalStatus.Archived && obj.ImportedId == 0))
                    {
                        UserDashboardResponse objUser = allEmployee.FirstOrDefault(x => x.EmployeeId == obj.EmployeeId);
                        TeamDashboardResponse teamDetails = new TeamDashboardResponse();
                        if (obj.TeamId > 0)
                            teamDetails = allTeams.FirstOrDefault(x => x.TeamId == obj.TeamId);

                        dashboardOkrResponses.Add(new ArchiveDashboardOkrKRResponse()
                        {
                            MyGoalsDetails = dashboardKeyResponses.OrderByDescending(x => x.WeightId).ToList(),
                            GoalObjectiveId = obj.GoalObjectiveId,
                            Year = obj.Year,
                            ObjectiveDescription = obj.ObjectiveDescription,
                            EmployeeId = obj.EmployeeId,
                            FirstName = objUser == null ? "N" : objUser.FirstName,
                            LastName = objUser == null ? "A" : objUser.LastName,
                            ImagePath = objUser?.ImagePath?.Trim(),
                            ObjectiveName = obj.ObjectiveName,
                            StartDate = obj.StartDate,
                            EndDate = obj.EndDate,
                            DueCycle = quarterDetails.SymbolName + ", " + year,
                            Progress = (int)ProgressMaster.NotStarted,
                            DueDate = obj.EndDate,
                            Contributors = commonService.GetDistinctArchiveObjContributor(allEmployee, empId, dashboardKeyResponses, obj.IsCoachCreation, obj.Owner),
                            GoalStatusId = (int)GoalStatus.Archived,
                            GoalTypeId = obj.GoalTypeId,
                            AssignmentTypeId = (int)AssignmentType.WithParentObjective,
                            KrStatusId = (int)KrStatus.Accepted,
                            IsLastStatusDraft = obj.GoalStatusId == (int)GoalStatus.Archived && (dashboardKeyResponses.Count == 0 || dashboardKeyResponses.Any(x => x.IsLastStatusDraft)),
                            TeamId = obj.TeamId,
                            TeamName = teamDetails == null ? "" : teamDetails.TeamName,
                            ColorCode = teamDetails == null ? "" : teamDetails.Colorcode,
                            BackGroundColorCode = teamDetails == null ? "" : teamDetails.BackGroundColorCode,
                            ParentTeamDetail = obj.ImportedId > 0 ? commonService.ParentTeamDetailsDashboard((int)GoalType.GoalObjective, obj.ImportedId, allTeams, obj.TeamId, allKeyResults, objectives) : null,
                            TeamOkrRequests = new List<TeamOkrRequest>() { new TeamOkrRequest() { TeamId = obj.TeamId } },
                            ImportedType = obj.ImportedType,
                            ImportedId = obj.ImportedId,
                            GoalNatureId = obj.GoalNatureId
                        });
                    }
                }
                dashboardResponse.MyGoalOkrResponses = dashboardOkrResponses;
            }
            return dashboardResponse;
        }

        public async Task<EmployeeScoreResponse> GetEmployeeScoreDetails(long empId, int cycle, int year,
            string token, UserIdentity identity)
        {
            EmployeeScoreResponse employeeScore = new EmployeeScoreResponse();
            TeamCycleDetails quarterDetails = _teamCycleDetailsRepo.GetQueryable().FirstOrDefaultAsync(x => x.TeamCycleDetailId == cycle).Result;
            if (quarterDetails != null)
            {
                List<GoalObjective> goalObjectives = await goalObjectiveRepo.GetQueryable().Where(x => x.ObjectiveCycleId == cycle && x.EmployeeId == empId && x.IsActive && x.Year == year).OrderByDescending(x => x.GoalObjectiveId).ToListAsync();
                List<GoalKey> goalKeys = await goalKeyRepo.GetQueryable().Where(x => x.CycleId == cycle && (x.IsActive ?? true) && x.EmployeeId == empId).ToListAsync();

                int keyCount = goalKeys.Count(x => x.GoalStatusId == (int)GoalStatus.Public && x.KrStatusId == (int)KrStatus.Accepted);
                List<GoalKey> orphanKey = goalKeys.Where(x => x.GoalObjectiveId == 0 && x.KrStatusId != (int)KrStatus.Declined).ToList();
                List<GoalObjective> objectives = goalObjectives;
                List<long> obj = objectives.Where(x => x.GoalStatusId == (int)GoalStatus.Public).Select(x => x.GoalObjectiveId).ToList();
                List<long> okrCount = goalKeys.Where(x => obj.Contains(x.GoalObjectiveId) && x.GoalStatusId == (int)GoalStatus.Public && x.KrStatusId == (int)KrStatus.Accepted && (x.IsActive ?? true)).Select(x => x.GoalObjectiveId).Distinct().ToList();
                List<GoalObjective> count = objectives.Where(x => x.GoalStatusId == (int)GoalStatus.Public && okrCount.Contains(x.GoalObjectiveId)).ToList();
                int totalGoalCount = okrCount.Count + orphanKey.Count;
                decimal publicOrphanKrAvgScore = orphanKey.Count > 0 ? orphanKey.Select(x => x.Score).Sum() : 0;
                decimal publicOkrAvgScore = okrCount.Count > 0 ? count.Select(x => x.Score).Sum() : 0;
                employeeScore.AvgScore = totalGoalCount > 0 ? commonService.KeyScore((publicOkrAvgScore + publicOrphanKrAvgScore) / totalGoalCount) : 0;
                employeeScore.OkrCount = okrCount.Count;
                employeeScore.KrCount = keyCount;
            }
            return employeeScore;
        }

        public async Task<AllOkrProgressResponse> AllOkrProgressAsync(long empId, int cycle, int year,
            string token, UserIdentity identity)
        {
            AllOkrProgressResponse dashboardResponse = new AllOkrProgressResponse();
            AllOkrDashboardCardDataResponse dashboardDatabaseResponse = _dapperService.GetAllOkrDashboardCardData(empId, cycle, year);
            CycleDashboardResponse quarterDetails = dashboardDatabaseResponse.CycleDashboardResponse;

            if (quarterDetails == null) return dashboardResponse;
            {
                int keyCount = 0;
                int keyNotStartedCount = 0;
                int keyAtRiskCount = 0;
                int keyLaggingCount = 0;
                int keyOnTrackCount = 0;
                int objNotStartedCount = 0;
                int objAtRiskCount = 0;
                int objLaggingCount = 0;
                int objOnTrackCount = 0;
                int publicOkrNotStarted = 0;
                List<AllOkrProgressOkrKRResponse> dashboardOkrResponses = new List<AllOkrProgressOkrKRResponse>();
                List<CardGoalObjectiveResponse> objectives = dashboardDatabaseResponse.CardGoalObjectiveResponse;
                List<ProgressRecordResponse> okrStatusDetail = dashboardDatabaseResponse.ProgressRecordResponse;
                List<CardGoalKeyResponse> allKeys = dashboardDatabaseResponse.CardGoalKeyResponse;
                List<AllOkrProgressOkrKRResponse> okrAtRisk;
                List<AllOkrProgressOkrKRResponse> okrLagging;
                List<AllOkrProgressOkrKRResponse> okrOnTrack;
                decimal atRiskAvgScore = 0.0M;
                decimal laggingAvgScore = 0.0M;
                decimal onTrackAvgScore = 0.0M;


                if (objectives.Count != 0)
                {
                    foreach (CardGoalObjectiveResponse obj in objectives)
                    {
                        List<AllOkrDshboardProgressKeyResponse> dashboardKeyResponses = new List<AllOkrDshboardProgressKeyResponse>();

                        List<CardGoalKeyResponse> keyDetail = allKeys.Where(x => x.GoalObjectiveId == obj.GoalObjectiveId).ToList();
                        foreach (CardGoalKeyResponse key in keyDetail)
                        {
                            if ((key.GoalStatusId == (int)GoalStatus.Draft && key.ImportedId == 0)
                                || (key.GoalStatusId == (int)GoalStatus.Public && key.ImportedId >= 0))
                            {
                                int keyProgressId = commonService.GetProgressIdWithFormula(key.DueDate, Convert.ToDateTime(quarterDetails.CycleStartDate), Convert.ToDateTime(quarterDetails.CycleEndDate), key.Score, Constants.Zero);
                                SeparationKRStatusCount_DashboardAsync(keyProgressId, ref keyNotStartedCount, ref keyAtRiskCount, ref keyLaggingCount, ref keyOnTrackCount);

                                dashboardKeyResponses.Add(new AllOkrDshboardProgressKeyResponse
                                {
                                    GoalKeyId = key.GoalKeyId,
                                    Progress = keyProgressId,
                                    Score = commonService.KeyScore(key.Score),
                                    KrStatusId = key.KrStatusId,
                                    GoalStatusId = key.GoalStatusId,

                                });
                            }
                        }

                        keyCount += dashboardKeyResponses.Count(x => x.GoalStatusId == (int)GoalStatus.Public && x.KrStatusId == (int)KrStatus.Accepted);

                        if ((keyDetail.Count > 0 && keyDetail.Any(x => x.KrStatusId != (int)KrStatus.Declined && x.GoalStatusId == (int)GoalStatus.Public)) || (obj.GoalStatusId == (int)GoalStatus.Draft && obj.ImportedId == 0))
                        {
                            int objProgressId = commonService.GetProgressIdWithFormula(obj.EndDate, Convert.ToDateTime(quarterDetails.CycleStartDate), Convert.ToDateTime(quarterDetails.CycleEndDate), obj.Score, Constants.Zero);
                            SeparationOkrStatusCount_DashboardAsync(objProgressId, ref objNotStartedCount,
                                ref objAtRiskCount, ref objLaggingCount, ref objOnTrackCount);

                            dashboardOkrResponses.Add(new AllOkrProgressOkrKRResponse()
                            {
                                MyGoalsDetails = dashboardKeyResponses,
                                GoalObjectiveId = obj.GoalObjectiveId,
                                Progress = objProgressId,
                                Score = commonService.KeyScore(obj.Score),
                                GoalStatusId = obj.GoalStatusId,
                                KrStatusId = (int)KrStatus.Accepted
                            });
                        }
                    }

                    List<AllOkrProgressOkrKRResponse> publicOkr = dashboardOkrResponses.Where(x => x.MyGoalsDetails.Any(y => y.GoalStatusId == (int)GoalStatus.Public && y.KrStatusId == (int)KrStatus.Accepted)).ToList();

                    dashboardResponse.AvgScore = publicOkr.Count > 0 ? commonService.KeySourceRoundOff(publicOkr.Select(x => x.Score).Average()) : 0;
                    int progress = commonService.GetProgressIdWithFormula(Convert.ToDateTime(quarterDetails.CycleEndDate), Convert.ToDateTime(quarterDetails.CycleStartDate), Convert.ToDateTime(quarterDetails.CycleEndDate), dashboardResponse.AvgScore, Constants.Zero);
                    ProgressRecordResponse okrStatusCode = okrStatusDetail?.FirstOrDefault(x => x.Id == progress);
                    dashboardResponse.ProgressCode = okrStatusCode == null ? "" : okrStatusCode.Color;
                    dashboardResponse.OkrCount = publicOkr.Count;

                    okrAtRisk = publicOkr.Where(x => x.Progress == (int)ProgressMaster.AtRisk).ToList();
                    okrLagging = publicOkr.Where(x => x.Progress == (int)ProgressMaster.Lagging).ToList();
                    okrOnTrack = publicOkr.Where(x => x.Progress == (int)ProgressMaster.OnTrack).ToList();

                    atRiskAvgScore = okrAtRisk.Count > 0 ? commonService.KeySourceRoundOff(okrAtRisk.Select(x => x.Score).Sum() / publicOkr.Count) : 0;
                    laggingAvgScore = okrLagging.Count > 0 ? commonService.KeySourceRoundOff(okrLagging.Select(x => x.Score).Sum() / publicOkr.Count) : 0;
                    onTrackAvgScore = okrOnTrack.Count > 0 ? commonService.KeySourceRoundOff(okrOnTrack.Select(x => x.Score).Sum() / publicOkr.Count) : 0;

                    publicOkrNotStarted = publicOkr.Count(x => x.Progress == (int)ProgressMaster.NotStarted);
                }
                dashboardResponse.KeyCount = keyCount;
                dashboardResponse.ContributorsCount = GetDistinctContributorsCount(empId, cycle);
                dashboardResponse.NotStarted = new List<AllOkrDashboardProgressDetail>() { new AllOkrDashboardProgressDetail()
                {
                    ObjectiveCount = publicOkrNotStarted,
                    KeyResultCount = keyNotStartedCount,
                    Description = okrStatusDetail?.FirstOrDefault(x => x.Id == (int)ProgressMaster.NotStarted)?.Description
                } };
                dashboardResponse.AtRisk = new List<AllOkrDashboardProgressDetail>() { new AllOkrDashboardProgressDetail()
                {
                    ObjectiveCount = objAtRiskCount,
                    KeyResultCount = keyAtRiskCount,
                    Score = atRiskAvgScore,
                    Description = okrStatusDetail?.FirstOrDefault(x => x.Id == (int)ProgressMaster.AtRisk)?.Description
                } };
                dashboardResponse.Lagging = new List<AllOkrDashboardProgressDetail>() { new AllOkrDashboardProgressDetail()
                {
                    ObjectiveCount = objLaggingCount,
                    KeyResultCount = keyLaggingCount,
                    Score = laggingAvgScore,
                    Description = okrStatusDetail?.FirstOrDefault(x => x.Id == (int)ProgressMaster.Lagging)?.Description
                } };
                dashboardResponse.OnTrack = new List<AllOkrDashboardProgressDetail>() { new AllOkrDashboardProgressDetail()
                {
                    ObjectiveCount = objOnTrackCount,
                    KeyResultCount = keyOnTrackCount,
                    Score = onTrackAvgScore,
                    Description = okrStatusDetail?.FirstOrDefault(x => x.Id == (int)ProgressMaster.OnTrack)?.Description
                } };

                bool isCurrentCycle = (quarterDetails.CycleStartDate <= DateTime.UtcNow.Date && quarterDetails.CycleEndDate.Date >= DateTime.UtcNow.Date);
                int cycleStartDays = Convert.ToInt32((DateTime.Now.Date - quarterDetails.CycleStartDate.Date).TotalDays);

                if (isCurrentCycle && cycleStartDays > 7)
                {
                    dashboardResponse.IsDeltaVisible = true;
                    int date = Convert.ToInt32(dashboardDatabaseResponse.ConstantResponse.ConstantValue ?? "7");
                    DateTime timeDifference = DateTime.UtcNow.AddDays(-date).Date;
                    decimal deltaDaysScore = dashboardDatabaseResponse.CardEmployeeProgressResponse.FirstOrDefault(x => x.CreatedOn.Date == timeDifference) == null ? 0 : dashboardDatabaseResponse.CardEmployeeProgressResponse.FirstOrDefault(x => x.CreatedOn.Date == timeDifference).Score;

                    decimal score = Math.Round(dashboardResponse.AvgScore - deltaDaysScore, MidpointRounding.AwayFromZero);
                    dashboardResponse.DeltaProgress = score > 100 ? 100 : score < -100 ? -100 : score;
                }
            }

            return dashboardResponse;
        }

        public async Task<TeamOkrProgressCardResponse> GetTeamOkrProgressCardById(long teamId, long empId,
            int cycle, int year, string token, UserIdentity identity)
        {
            TeamOkrProgressCardResponse teamResponse = new TeamOkrProgressCardResponse();
            TeamOkrProgressCardDataResponse dashboardDatabaseResponse = _dapperService.TeamOkrProgressCardData(cycle, teamId, year);
            CycleDashboardResponse quarterDetails = dashboardDatabaseResponse.CycleDashboardResponse;
            TeamWithLeaderDetailsResponse teamDetails = dashboardDatabaseResponse.TeamWithLeaderDetailsResponse;
            List<OkrStatusDetails> okrStatusDetail = dashboardDatabaseResponse.OkrStatusDetails;
            if (quarterDetails == null || teamDetails == null || okrStatusDetail.Count == 0)
                return teamResponse;

            int keyCount = 0;
            int keyNotStartedCount = 0;
            int keyAtRiskCount = 0;
            int keyLaggingCount = 0;
            int keyOnTrackCount = 0;
            int objNotStartedCount = 0;
            int objAtRiskCount = 0;
            int objLaggingCount = 0;
            int objOnTrackCount = 0;
            List<TeamProgressGoalScore> teamOkrResponses = new List<TeamProgressGoalScore>();
            teamResponse.TeamId = teamDetails.TeamId;
            teamResponse.TeamName = teamDetails.TeamName;
            teamResponse.TeamLogo = teamDetails.LogoImagePath;
            teamResponse.LeaderEmployeeId = teamDetails.EmployeeId ?? 0;
            teamResponse.LeaderName = teamDetails.FirstName == null ? Constants.DummyUserFirstName + " " + Constants.DummyUserLastName : teamDetails.FirstName + " " + teamDetails.LastName;
            teamResponse.FirstName = teamDetails.FirstName ?? Constants.DummyUserFirstName;
            teamResponse.LastName = teamDetails.LastName ?? Constants.DummyUserLastName;
            teamResponse.ImagePath = teamDetails.ImagePath ?? "";
            teamResponse.TeamEmployeeCount = teamDetails.MembersCount;
            teamResponse.ColorCode = teamDetails.Colorcode;
            teamResponse.BackGroundColorCode = teamDetails.BackGroundColorCode;

            List<CardGoalObjectiveResponse> allTeamGoalObjective = dashboardDatabaseResponse.CardGoalObjectiveResponse;
            List<decimal> teamOkrAtRisk = new List<decimal>();
            List<decimal> teamOkrLagging = new List<decimal>();
            List<decimal> teamOkrOnTrack = new List<decimal>();

            if (allTeamGoalObjective.Count != 0)
            {
                List<CardGoalKeyResponse> allTeamkrs = dashboardDatabaseResponse.CardGoalKeyResponse;
                foreach (CardGoalObjectiveResponse obj in allTeamGoalObjective)
                {
                    List<CardGoalKeyResponse> keyDetail = allTeamkrs.Where(x => x.GoalObjectiveId == obj.GoalObjectiveId).ToList();
                    foreach (CardGoalKeyResponse key in keyDetail)
                    {
                        if ((key.GoalStatusId == (int)GoalStatus.Draft && key.ImportedId == 0) ||
                            (key.GoalStatusId != (int)GoalStatus.Draft && key.ImportedId >= 0))
                        {
                            keyCount += 1;
                            int keyProgressId = commonService.GetProgressIdWithFormula(key.DueDate, Convert.ToDateTime(quarterDetails.CycleStartDate), Convert.ToDateTime(quarterDetails.CycleEndDate), key.Score, Constants.Zero);
                            SeparationKRStatusCount_DashboardAsync(keyProgressId, ref keyNotStartedCount, ref keyAtRiskCount, ref keyLaggingCount, ref keyOnTrackCount);
                        }
                    }

                    if ((keyDetail.Count > 0 && keyDetail.Any(x => x.KrStatusId != (int)KrStatus.Declined && x.GoalStatusId != (int)GoalStatus.Draft)) || (obj.GoalStatusId == (int)GoalStatus.Draft && obj.ImportedId == 0))
                    {
                        int objProgressId = commonService.GetProgressIdWithFormula(obj.EndDate, Convert.ToDateTime(quarterDetails.CycleStartDate), Convert.ToDateTime(quarterDetails.CycleEndDate), obj.Score, Constants.Zero);
                        SeparationOkrStatusCount_DashboardAsync(objProgressId, ref objNotStartedCount, ref objAtRiskCount, ref objLaggingCount, ref objOnTrackCount);
                        if (objProgressId == (int)ProgressMaster.AtRisk)
                            teamOkrAtRisk.Add(obj.Score);
                        else if (objProgressId == (int)ProgressMaster.Lagging)
                            teamOkrLagging.Add(obj.Score);
                        else if (objProgressId == (int)ProgressMaster.OnTrack)
                            teamOkrOnTrack.Add(obj.Score);

                        teamOkrResponses.Add(new TeamProgressGoalScore()
                        {
                            Score = commonService.KeyScore(obj.Score)
                        });
                    }
                }
            }

            decimal atRiskAvgScore = teamOkrAtRisk.Count > 0 ? commonService.KeyScore(teamOkrAtRisk.Sum() / teamOkrResponses.Count) : 0;
            decimal laggingAvgScore = teamOkrLagging.Count > 0 ? commonService.KeyScore(teamOkrLagging.Sum() / teamOkrResponses.Count) : 0;
            decimal onTrackAvgScore = teamOkrOnTrack.Count > 0 ? commonService.KeyScore(teamOkrOnTrack.Sum() / teamOkrResponses.Count) : 0;

            decimal avgScore = teamOkrResponses.Count > 0 ? teamOkrResponses.Select(x => x.Score).Average() : 0;
            teamResponse.TeamAvgScore = commonService.KeyScore(avgScore);
            teamResponse.TeamProgress = commonService.GetProgressIdWithFormula(Convert.ToDateTime(quarterDetails.CycleEndDate), Convert.ToDateTime(quarterDetails.CycleStartDate), Convert.ToDateTime(quarterDetails.CycleEndDate), teamResponse.TeamAvgScore, Constants.Zero);

            OkrStatusDetails okrStatusCode = okrStatusDetail.FirstOrDefault(x => x.Id == teamResponse.TeamProgress);
            teamResponse.ProgressCode = okrStatusCode == null ? "" : okrStatusCode.Color;
            teamResponse.OkrCount = teamOkrResponses.Count;
            teamResponse.KeyCount = keyCount;


            teamResponse.NotStarted = new List<ProgressDetail>() { new ProgressDetail()
                {
                    ObjectiveCount = objNotStartedCount,
                    KeyResultCount = keyNotStartedCount,
                    Description = okrStatusDetail.FirstOrDefault(x => x.Id == (int)ProgressMaster.NotStarted)?.Description
                }};
            teamResponse.AtRisk = new List<ProgressDetail>() { new ProgressDetail()
                {
                    ObjectiveCount = objAtRiskCount,
                    KeyResultCount = keyAtRiskCount,
                    Score = atRiskAvgScore,
                    Description = okrStatusDetail.FirstOrDefault(x => x.Id == (int)ProgressMaster.AtRisk)?.Description
                }};
            teamResponse.Lagging = new List<ProgressDetail>() { new ProgressDetail()
                {
                    ObjectiveCount = objLaggingCount,
                    KeyResultCount = keyLaggingCount,
                    Score = laggingAvgScore,
                    Description = okrStatusDetail.FirstOrDefault(x => x.Id == (int)ProgressMaster.Lagging)?.Description
                }};
            teamResponse.OnTrack = new List<ProgressDetail>() { new ProgressDetail()
                {
                    ObjectiveCount = objOnTrackCount,
                    KeyResultCount = keyOnTrackCount,
                    Score = onTrackAvgScore,
                    Description = okrStatusDetail.FirstOrDefault(x => x.Id == (int)ProgressMaster.OnTrack)?.Description
                }};

            bool isCurrentCycle = (quarterDetails.CycleStartDate <= DateTime.UtcNow.Date && quarterDetails.CycleEndDate.Date >= DateTime.UtcNow.Date);
            int cycleStartDays = Convert.ToInt32((DateTime.Now.Date - quarterDetails.CycleStartDate.Date).TotalDays);

            if (isCurrentCycle && cycleStartDays > 7)
            {
                teamResponse.IsDeltaVisible = true;
                int date = Convert.ToInt32(dashboardDatabaseResponse.ConstantResponse.ConstantValue ?? "7");
                DateTime timeDifference = DateTime.UtcNow.AddDays(-date).Date;
                decimal deltaDaysScore = dashboardDatabaseResponse.CardTeamProgressResponses.FirstOrDefault(x => x.CreatedOn.Date == timeDifference) == null ? 0 : dashboardDatabaseResponse.CardTeamProgressResponses.FirstOrDefault(x => x.CreatedOn.Date == timeDifference).Score;
                decimal score = Math.Round(teamResponse.TeamAvgScore - deltaDaysScore, MidpointRounding.AwayFromZero);
                teamResponse.DeltaProgress = score > 100 ? 100 : score < -100 ? -100 : score;

            }

            return teamResponse;
        }

        public async Task<CoachDashboardResponse> CoachViewAsync(long empId, int cycle, int year,
            string token, UserIdentity identity)
        {
            CoachDashboardResponse dashboardResponse = new CoachDashboardResponse();
            TeamCycleDetails quarterDetails = await _teamCycleDetailsRepo.FirstOrDefaultAsync(x => x.TeamCycleDetailId == cycle && x.IsActive);
            if (quarterDetails == null) return dashboardResponse;
            {
                CycleLockDate lockDate = await commonService.IsOkrLocked(Convert.ToDateTime(quarterDetails.CycleStartDate), Convert.ToDateTime(quarterDetails.CycleEndDate), empId, cycle, year, token);
                dashboardResponse.GoalSubmitDate = lockDate.GoalSubmitDate;
                string cycleSymbol = _cycleSymbolsRepo.GetQueryable().FirstOrDefault(x => x.CycleId == quarterDetails.CycleId && x.IsActive)?.SymbolName;
                List<AllOkrDashboardOkrKRResponse> dashboardOkrResponses = new List<AllOkrDashboardOkrKRResponse>();
                EmployeeResult allEmployee = commonService.GetAllUserFromUsers(token);
                List<GoalObjective> objectives = await goalObjectiveRepo.GetQueryable().Where(x => x.ObjectiveCycleId == cycle
                && x.CreatedBy == empId && x.IsActive && x.Year == year
                && x.GoalStatusId != (int)GoalStatus.Archived && x.IsCoachCreation
                && x.Owner != empId).OrderByDescending(x => x.GoalObjectiveId).ToListAsync();
                List<TeamDetails> allTeamEmployees = await commonService.GetTeamEmployees();

                if (objectives.Count != 0)
                {
                    foreach (GoalObjective obj in objectives)
                    {
                        List<AllOkrDashboardKeyResponse> dashboardKeyResponses = new List<AllOkrDashboardKeyResponse>();
                        List<GoalKey> keyDetail = await goalKeyRepo.GetQueryable().Where(x => x.GoalObjectiveId == obj.GoalObjectiveId && (x.IsActive ?? true) && x.KrStatusId != (int)KrStatus.Declined).ToListAsync();
                        foreach (GoalKey key in keyDetail)
                        {
                            TeamDetails teamDetails = new TeamDetails();
                            if (key.TeamId > 0)
                                teamDetails = allTeamEmployees.FirstOrDefault(x => x.OrganisationId == key.TeamId);

                            int keyProgressId = commonService.GetProgressIdWithFormula(key.DueDate, Convert.ToDateTime(quarterDetails.CycleStartDate), Convert.ToDateTime(quarterDetails.CycleEndDate), key.Score, quarterDetails.CycleId);
                            GoalKeyAudit keyScoreUpdateDetail = commonService.LatestUpdateGoalKey(key.GoalKeyId);
                            dashboardKeyResponses.Add(new AllOkrDashboardKeyResponse
                            {
                                GoalKeyId = key.GoalKeyId,
                                DueDate = key.DueDate,
                                Progress = keyProgressId,
                                Score = commonService.KeyScore(key.Score),
                                KeyProgressTime = keyScoreUpdateDetail == null ? key.CreatedOn : keyScoreUpdateDetail.UpdatedOn ?? DateTime.UtcNow,
                                Source = key.Source,
                                ImportedType = key.ImportedType ?? 0,
                                ImportedId = key.ImportedId ?? 0,
                                KeyDescription = key.KeyDescription,
                                Contributors = await commonService.GetAllContributorAsync((int)GoalType.GoalKey, key.GoalKeyId, allEmployee.Results, identity, token),
                                MetricId = key.MetricId ?? 0,
                                AssignmentTypeId = key.AssignmentTypeId ?? 0,
                                CurrencyId = key.CurrencyId ?? 0,
                                CurrentValue = key.CurrentValue ?? 0,
                                TargetValue = key.TargetValue ?? 0,
                                KrStatusId = key.KrStatusId ?? 0,
                                CurrencyCode = key.CurrencyCode,
                                GoalStatusId = key.GoalStatusId ?? 0,
                                ContributorValue = key.ContributorValue ?? 0,
                                StartValue = key.StartValue ?? 0,
                                KeyNotes = key.KeyNotes,
                                IsLastStatusDraft = key.GoalStatusId == (int)GoalStatus.Archived && key.KrStatusId == (int)KrStatus.Accepted,
                                TeamId = key.TeamId ?? 0,
                                TeamName = teamDetails == null ? "" : teamDetails.OrganisationName,
                                ColorCode = teamDetails == null ? "" : teamDetails.ColorCode,
                                BackGroundColorCode = teamDetails == null ? "" : teamDetails.BackGroundColorCode,
                                Owner = key.Owner ?? 0,
                                OwnerDesignation = key.Owner != 0 ? allEmployee.Results.FirstOrDefault(x => x.EmployeeId == key.Owner)?.Designation : "",
                                OwnerFirstName = key.Owner != 0 ? allEmployee.Results.FirstOrDefault(x => x.EmployeeId == key.Owner)?.FirstName : "",
                                OwnerImagePath = key.Owner != 0 ? allEmployee.Results.FirstOrDefault(x => x.EmployeeId == key.Owner)?.ImagePath : "",
                                OwnerLastName = key.Owner != 0 ? allEmployee.Results.FirstOrDefault(x => x.EmployeeId == key.Owner)?.LastName : "",
                                IsAligned = key.CreatedBy == key.EmployeeId && key.ImportedId > 0,
                                IsAssigned = key.CreatedBy != key.EmployeeId && key.ImportedId > 0,
                                ParentTeamDetail = key.ImportedId > 0 ? commonService.ParentTeamDetails((int)GoalType.GoalKey, key.ImportedId ?? 0, allTeamEmployees, key.TeamId ?? 0) : null
                            });
                        }

                        if (keyDetail?.Count > 0 || (obj.GoalStatusId == (int)GoalStatus.Draft && obj.ImportedId == 0))
                        {
                            UserResponse objUser = allEmployee.Results.FirstOrDefault(x => x.EmployeeId == obj.EmployeeId);
                            TeamDetails teamDetails = new TeamDetails();
                            if (obj.TeamId > 0)
                                teamDetails = allTeamEmployees.FirstOrDefault(x => x.OrganisationId == obj.TeamId);

                            int objProgressId = commonService.GetProgressIdWithFormula(obj.EndDate, Convert.ToDateTime(quarterDetails.CycleStartDate), Convert.ToDateTime(quarterDetails.CycleEndDate), obj.Score, quarterDetails.CycleId);

                            List<GoalObjective> virtualAlignment = await goalObjectiveRepo.GetQueryable().Where(x => x.LinkedObjectiveId == obj.GoalObjectiveId && x.IsActive).ToListAsync();
                            dashboardOkrResponses.Add(new AllOkrDashboardOkrKRResponse()
                            {
                                MyGoalsDetails = dashboardKeyResponses,
                                GoalObjectiveId = obj.GoalObjectiveId,
                                Year = obj.Year,
                                ObjectiveDescription = obj.ObjectiveDescription,
                                EmployeeId = obj.EmployeeId,
                                FirstName = objUser == null ? "N" : objUser.FirstName,
                                LastName = objUser == null ? "A" : objUser.LastName,
                                ImagePath = objUser?.ImagePath?.Trim(),
                                ObjectiveName = obj.ObjectiveName,
                                DueCycle = cycleSymbol + ", " + year,
                                Progress = objProgressId,
                                GoalProgressTime = dashboardKeyResponses.Count <= 0 ? obj.CreatedOn : dashboardKeyResponses.OrderByDescending(x => x.KeyProgressTime).FirstOrDefault().KeyProgressTime,
                                Score = commonService.KeyScore(obj.Score),
                                DueDate = obj.EndDate,
                                Source = obj.Source,
                                Contributors = commonService.GetDistinctObjContributor(allEmployee.Results, empId, dashboardKeyResponses, obj.IsCoachCreation, obj.Owner),
                                GoalStatusId = obj.GoalStatusId,
                                GoalTypeId = obj.GoalTypeId,
                                AssignmentTypeId = (int)AssignmentType.WithParentObjective,
                                KrStatusId = (int)KrStatus.Accepted,
                                IsLastStatusDraft = obj.GoalStatusId == (int)GoalStatus.Archived && (dashboardKeyResponses.Count == 0 || dashboardKeyResponses.Any(x => x.IsLastStatusDraft)),
                                TeamId = obj.TeamId,
                                TeamName = teamDetails == null ? "" : teamDetails.OrganisationName,
                                ColorCode = teamDetails == null ? "" : teamDetails.ColorCode,
                                BackGroundColorCode = teamDetails == null ? "" : teamDetails.BackGroundColorCode,
                                Owner = obj.Owner,
                                OwnerDesignation = obj.Owner != 0 ? allEmployee.Results.FirstOrDefault(x => x.EmployeeId == obj.Owner)?.Designation : "",
                                OwnerFirstName = obj.Owner != 0 ? allEmployee.Results.FirstOrDefault(x => x.EmployeeId == obj.Owner)?.FirstName : "",
                                OwnerImagePath = obj.Owner != 0 ? allEmployee.Results.FirstOrDefault(x => x.EmployeeId == obj.Owner)?.ImagePath : "",
                                OwnerLastName = obj.Owner != 0 ? allEmployee.Results.FirstOrDefault(x => x.EmployeeId == obj.Owner)?.LastName : "",
                                TeamOkrRequests = new List<TeamOkrRequest>() { new TeamOkrRequest() { TeamId = obj.TeamId } },
                                IsAligned = dashboardKeyResponses.Any(x => x.IsAligned),
                                IsAssigned = dashboardKeyResponses.Any(x => x.IsAssigned),
                                ImportedId = obj.ImportedId,
                                ImportedType = obj.ImportedType,
                                IsCoach = obj.IsCoachCreation,
                                IsVirtualAlignment = virtualAlignment.Count > 0,
                                VirtualAlignmentCount = virtualAlignment.Count,
                                ParentTeamDetail = obj.ImportedId > 0 ? commonService.ParentTeamDetails((int)GoalType.GoalObjective, obj.ImportedId, allTeamEmployees, obj.TeamId) : null,
                                GoalNatureId = obj.GoalNatureId
                            });
                        }
                    }

                    dashboardResponse.MyGoalOkrResponses = dashboardOkrResponses;
                }

                List<AllOkrDashboardOkrKRResponse> draftKr = dashboardResponse.MyGoalOkrResponses?.Where(x => x.GoalStatusId == (int)GoalStatus.Draft).ToList();
                List<AllOkrDashboardOkrKRResponse> newlyCreated = dashboardResponse.MyGoalOkrResponses?.Where(x => x.GoalStatusId == (int)GoalStatus.Public && x.ImportedId == 0 && x.MyGoalsDetails.All(y => y.ImportedId == 0)).OrderByDescending(x => x.GoalObjectiveId).ToList();
                dashboardResponse.MyGoalOkrResponses = draftKr;
                dashboardResponse.MyGoalOkrResponses?.AddRange(newlyCreated);
            }

            return dashboardResponse;
        }
        public async Task<bool> IsAlreadyCreatedOkr(long employeeId)
        {
            GoalObjective isAnyOkr = await goalObjectiveRepo.GetQueryable().FirstOrDefaultAsync(x => x.CreatedBy == employeeId);
            if (isAnyOkr != null)
                return true;
            else
                return false;
        }
        public async Task<TeamViewResponse> TeamView(long teamId, int cycle, int year, string token, UserIdentity identity)
        {
            TeamViewResponse teamResponse = new TeamViewResponse();

            Teams teamDetailsById = _teamsRepo.FirstOrDefaultAsync(x => x.TeamId == teamId).Result;
            if (teamDetailsById == null) return teamResponse;
            long teamHeadId = (long)teamDetailsById.TeamHead;

            List<GoalObjective> objectives = GetTeamGoalObjectives(teamHeadId, cycle, year, teamId).Result;

            List<GoalObjective> userObjectives = objectives.Where(x => x.EmployeeId == teamHeadId && x.GoalStatusId != (int)GoalStatus.Archived && x.TeamId == teamId).ToList();
            List<GoalKey> allKeyResults = (from b in objectives from a in b.GoalKey select a).Distinct().ToList();
            List<long> allKrIds = (from a in allKeyResults select a.GoalKeyId).Distinct().ToList();
            List<long> allUserIds = (from a in allKeyResults select a.EmployeeId ?? 0).Distinct().ToList();
            List<RecognitionAudit> recognitionAudit = _recognitionAuditRepo.GetQueryable().Where(x => allKrIds.Contains(x.GoalKeyId) || allKrIds.Contains(x.SourceId) && x.IsActive && x.CreatedBy == identity.EmployeeId).ToList();
            List<long> myObjIds = (from b in userObjectives select b.GoalObjectiveId).Distinct().ToList();
            List<long> myObjLinkIds = (from b in userObjectives select b.LinkedObjectiveId).Distinct().ToList();
            List<GoalObjective> userLinkObjectives = GetLinkFromToObjectives(myObjLinkIds, myObjIds).Result;

            List<long> allLinkUserIds = (from b in userLinkObjectives from a in b.GoalKey select a.EmployeeId ?? 0)?.Distinct()?.ToList();
            List<long?> allTeamIds = allKeyResults.Select(x => x.TeamId)?.Distinct()?.ToList();
            List<long?> allLinkTeamIds = (from b in userLinkObjectives from a in b.GoalKey select a.TeamId)?.Distinct()?.ToList();
            allUserIds.AddRange(allLinkUserIds);
            allUserIds.Add(identity.EmployeeId);
            allTeamIds.Add(teamId);
            allTeamIds.Add(identity.OrganisationId);
            allTeamIds.AddRange(allLinkTeamIds);

            DashboardDatabaseResponse dashboardDatabaseResponse = _dapperService.GetAllDataFromDBForDashboard(cycle, identity.EmployeeId, identity.LastLoginDateTime, string.Join(",", allKrIds), string.Join(",", allTeamIds), string.Join(",", allUserIds), string.Join(",", myObjIds));

            CycleDashboardResponse quarterDetails = dashboardDatabaseResponse.CycleDashboardResponse;

            if (quarterDetails == null) return teamResponse;

            List<UserDashboardResponse> allEmployee = dashboardDatabaseResponse.UserDashboardResponses;
            List<TaskDashboardResponse> taskDetail = dashboardDatabaseResponse.TaskDashboardResponses;
            List<NoteDashboardResponse> note = dashboardDatabaseResponse.NoteDashboardResponses;
            List<UnLockLogResponse> unlocklogResponse = dashboardDatabaseResponse.UnLockLogResponse;
            List<TeamDashboardResponse> activeOrganisations = dashboardDatabaseResponse.TeamDashboardResponses;
            List<KrStatusMessageResponse> allKrStatusMessages = dashboardDatabaseResponse.KrStatusMessageResponse;
            List<GoalKeyAuditDashboardResponse> allKrAudits = dashboardDatabaseResponse.goalKeyAuditDashboardResponses;
            List<GoalKeyHistoryDashboardResponse> allKrHistory = dashboardDatabaseResponse.goalKeyHistoryDashboardResponses;
            List<GoalSequenceResponse> objSequences = dashboardDatabaseResponse.GoalSequenceResponses;

            List<TeamViewOkrKRResponse> teamOkrResponses = new List<TeamViewOkrKRResponse>();

            int keyCount = 0;
            int keyNotStartedCount = 0;
            int keyAtRiskCount = 0;
            int keyLaggingCount = 0;
            int keyOnTrackCount = 0;
            int objNotStartedCount = 0;
            int objAtRiskCount = 0;
            int objLaggingCount = 0;
            int objOnTrackCount = 0;
            List<TeamProgressGoalScore> teamProgressGoalScore = new List<TeamProgressGoalScore>();

            if (quarterDetails != null)
            {
                TeamDashboardResponse teamDetails = activeOrganisations.FirstOrDefault(x => x.TeamId == teamId);
                UserDashboardResponse leaderDetails = allEmployee.FirstOrDefault(x => x.EmployeeId == (teamDetails == null ? 0 : teamDetails.TeamHead));
                teamResponse.TeamId = teamDetails.TeamId;
                teamResponse.TeamName = teamDetails.TeamName;
                teamResponse.TeamLogo = teamDetails.LogoImagePath;
                teamResponse.LeaderEmployeeId = leaderDetails == null ? 0 : leaderDetails.EmployeeId;
                teamResponse.LeaderName = leaderDetails == null ? Constants.DummyUserFirstName + " " + Constants.DummyUserLastName : leaderDetails.FirstName + " " + leaderDetails.LastName;
                teamResponse.FirstName = leaderDetails == null ? Constants.DummyUserFirstName : leaderDetails.FirstName;
                teamResponse.LastName = leaderDetails == null ? Constants.DummyUserLastName : leaderDetails.LastName;
                teamResponse.ImagePath = leaderDetails == null ? "" : leaderDetails.ImagePath;
                teamResponse.TeamEmployeeCount = teamDetails.EmployeeCount;
                teamResponse.ColorCode = teamDetails.Colorcode;
                teamResponse.BackGroundColorCode = teamDetails.BackGroundColorCode;
                List<GoalObjective> teamOkrAtRisk = new List<GoalObjective>();
                List<GoalObjective> teamOkrLagging = new List<GoalObjective>();
                List<GoalObjective> teamOkrOnTrack = new List<GoalObjective>();
                if (userObjectives.Count != 0)
                {
                    foreach (GoalObjective obj in userObjectives)
                    {
                        List<TeamViewKeyResponse> teamKeyResponses = new List<TeamViewKeyResponse>();
                        List<GoalKey> keyDetail = allKeyResults.Where(x => x.GoalObjectiveId == obj.GoalObjectiveId).ToList();
                        foreach (GoalKey key in keyDetail)
                        {
                            if ((key.GoalStatusId == (int)GoalStatus.Draft && key.ImportedId == 0) || (key.GoalStatusId != (int)GoalStatus.Draft && key.ImportedId >= 0))
                            {
                                keyCount += 1;
                                int keyProgressId = commonService.GetProgressIdWithFormula(key.DueDate, Convert.ToDateTime(quarterDetails.CycleStartDate), Convert.ToDateTime(quarterDetails.CycleEndDate), key.Score, Constants.Zero);
                                SeparationKRStatusCount_DashboardAsync(keyProgressId, ref keyNotStartedCount, ref keyAtRiskCount, ref keyLaggingCount, ref keyOnTrackCount);
                                List<ContributorsResponse> contributorDetails = await commonService.GetAllContributorAsyncDashboard(allKeyResults, objectives, dashboardDatabaseResponse.GoalKeys, key, (int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity, token, allKrStatusMessages, allKrAudits, allKrHistory, activeOrganisations, new List<EmployeeTeamMappings>(), recognitionAudit);
                                teamKeyResponses.Add(new TeamViewKeyResponse
                                {
                                    GoalKeyId = key.GoalKeyId,
                                    DueDate = key.DueDate,
                                    Progress = keyProgressId,
                                    Score = commonService.KeyScore(key.Score),
                                    Source = key.Source,
                                    ImportedType = key.ImportedType ?? 0,
                                    ImportedId = key.ImportedId ?? 0,
                                    KeyDescription = key.KeyDescription,
                                    Contributors = contributorDetails,
                                    StartDate = key.StartDate ?? DateTime.UtcNow,
                                    MetricId = key.MetricId ?? 0,
                                    AssignmentTypeId = key.AssignmentTypeId ?? 0,
                                    CurrencyId = key.CurrencyId ?? 0,
                                    CurrentValue = key.CurrentValue ?? 0,
                                    TargetValue = key.TargetValue ?? 0,
                                    KrStatusId = key.KrStatusId ?? 0,
                                    CurrencyCode = key.CurrencyCode,
                                    GoalStatusId = key.GoalStatusId ?? 0,
                                    ContributorValue = key.ContributorValue ?? 0,
                                    StartValue = key.StartValue ?? 0,
                                    KeyNotes = key.KeyNotes,
                                    TeamId = key.TeamId ?? 0,
                                    TeamName = teamDetails.TeamName,
                                    ColorCode = teamDetails.Colorcode,
                                    BackGroundColorCode = teamDetails.BackGroundColorCode,
                                    Owner = key.Owner ?? 0,
                                    OwnerDesignation = key.Owner != 0 ? allEmployee.FirstOrDefault(x => x.EmployeeId == key.Owner)?.Designation : Constants.DummyUserDesignation,
                                    OwnerFirstName = key.Owner != 0 ? allEmployee.FirstOrDefault(x => x.EmployeeId == key.Owner)?.FirstName : Constants.DummyUserFirstName,
                                    OwnerImagePath = key.Owner != 0 ? allEmployee.FirstOrDefault(x => x.EmployeeId == key.Owner)?.ImagePath : "",
                                    OwnerLastName = key.Owner != 0 ? allEmployee.FirstOrDefault(x => x.EmployeeId == key.Owner)?.LastName : Constants.DummyUserLastName,
                                    IsCollaborator = false,
                                    IsAligned = false,
                                    IsAssigned = false,
                                    ConfidenceId = key.ConfidenceId,
                                    WeightId = key.WeightId,
                                    ActualValue = commonService.GetActualScore(key.CurrentValue ?? 0, key.ContributorValue ?? 0, key.Score, key.MetricId ?? 0),
                                    IsGroupTarget = key.IsGroupTarget,
                                    ProgressColorCode = key.IsGroupTarget ? commonService.GetProgressColorCode((int)key.Progress) : "",
                                    OverallScore = Convert.ToDecimal(key?.CurrentValue + key?.ContributorValue) - Convert.ToDecimal(key?.StartValue),
                                    IsContributor = identity.IsSystemUser ? true : (commonService.GetEmployeeViewGoalKeySource(identity.EmployeeId, key.Source == 0 ? key.GoalKeyId : key.Source, dashboardDatabaseResponse.GoalKeys).Result.IsAligned),
                                    OverallScorePercentage = key.MetricId == (int)MetricType.Percentage ? key.Score : key.IsGroupTarget ? key.Score : commonService.GetOverallScorePercentage(key)

                                });
                            }
                        }

                        UserDashboardResponse objUser = allEmployee.FirstOrDefault(x => x.EmployeeId == obj.EmployeeId);

                        if ((keyDetail.Count > 0 && keyDetail.Any(x => x.KrStatusId != (int)KrStatus.Declined
                        && x.GoalStatusId != (int)GoalStatus.Draft))
                        || (obj.GoalStatusId == (int)GoalStatus.Draft && obj.ImportedId == 0))
                        {
                            int objProgressId = commonService.GetProgressIdWithFormula(obj.EndDate, Convert.ToDateTime(quarterDetails.CycleStartDate), Convert.ToDateTime(quarterDetails.CycleEndDate), obj.Score, Constants.Zero);
                            SeparationOkrStatusCount_DashboardAsync(objProgressId, ref objNotStartedCount, ref objAtRiskCount, ref objLaggingCount, ref objOnTrackCount);

                            if (objProgressId == (int)ProgressMaster.AtRisk)
                                teamOkrAtRisk.Add(obj);
                            else if (objProgressId == (int)ProgressMaster.Lagging)
                                teamOkrLagging.Add(obj);
                            else if (objProgressId == (int)ProgressMaster.OnTrack)
                                teamOkrOnTrack.Add(obj);

                            teamProgressGoalScore.Add(new TeamProgressGoalScore()
                            {
                                Score = commonService.KeyScore(obj.Score)
                            });

                            teamOkrResponses.Add(new TeamViewOkrKRResponse()
                            {
                                MyGoalsDetails = teamKeyResponses.OrderByDescending(x => x.WeightId).ToList(),
                                GoalObjectiveId = obj.GoalObjectiveId,
                                Year = obj.Year,
                                ObjectiveDescription = obj.ObjectiveDescription,
                                EmployeeId = obj.EmployeeId,
                                FirstName = objUser == null ? Constants.DummyUserFirstName : objUser.FirstName,
                                LastName = objUser == null ? Constants.DummyUserLastName : objUser.LastName,
                                ImagePath = objUser?.ImagePath?.Trim(),
                                ObjectiveName = obj.ObjectiveName,
                                StartDate = obj.StartDate,
                                EndDate = obj.EndDate,
                                DueCycle = quarterDetails == null ? "" : quarterDetails.SymbolName + ", " + year,
                                Progress = objProgressId,
                                Score = commonService.KeyScore(obj.Score),
                                DueDate = obj.EndDate,
                                Source = obj.Source,
                                Sequence = objSequences.Where(x => x.GoalType == GoalType.GoalObjective.GetHashCode() && x.GoalId == obj.GoalObjectiveId).OrderByDescending(x => x.SequenceId).Select(x => x.Sequence).FirstOrDefault(),
                                Contributors = commonService.GetDistinctObjContributorTeamView(teamKeyResponses),
                                GoalStatusId = obj.GoalStatusId,
                                GoalTypeId = obj.GoalTypeId,
                                AssignmentTypeId = (int)AssignmentType.WithParentObjective,
                                KrStatusId = (int)KrStatus.Accepted,
                                TeamId = obj.TeamId,
                                TeamName = teamDetails.TeamName,
                                ColorCode = teamDetails.Colorcode,
                                BackGroundColorCode = teamDetails.BackGroundColorCode,
                                Owner = obj.Owner,
                                OwnerDesignation = obj.Owner != 0 ? allEmployee.FirstOrDefault(x => x.EmployeeId == obj.Owner)?.Designation : Constants.DummyUserDesignation,
                                OwnerFirstName = obj.Owner != 0 ? allEmployee.FirstOrDefault(x => x.EmployeeId == obj.Owner)?.FirstName : Constants.DummyUserFirstName,
                                OwnerImagePath = obj.Owner != 0 ? allEmployee.FirstOrDefault(x => x.EmployeeId == obj.Owner)?.ImagePath : "",
                                OwnerLastName = obj.Owner != 0 ? allEmployee.FirstOrDefault(x => x.EmployeeId == obj.Owner)?.LastName : Constants.DummyUserLastName,
                                GoalNatureId = obj.GoalNatureId,
                                ImportedId = obj.ImportedId

                            });
                        }
                    }
                }
                decimal avgScore = teamOkrResponses.Count > 0 ? teamOkrResponses.Select(x => x.Score).Average() : 0;
                teamResponse.TeamAvgScore = commonService.KeyScore(avgScore);

                teamResponse.TeamProgress = commonService.GetProgressIdWithFormula(Convert.ToDateTime(quarterDetails.CycleEndDate), Convert.ToDateTime(quarterDetails.CycleStartDate), Convert.ToDateTime(quarterDetails.CycleEndDate), teamResponse.TeamAvgScore, Constants.Zero);

                IEnumerable<OkrstatusMaster> okrStatusDetail = await _okrStatusRepo.GetAllAsync();
                OkrstatusMaster okrStatusCode = okrStatusDetail?.FirstOrDefault(x => x.Id == teamResponse.TeamProgress);
                teamResponse.ProgressCode = okrStatusCode == null ? "" : okrStatusCode.Color;
                teamResponse.OkrCount = teamOkrResponses.Count;
                teamResponse.KeyCount = keyCount;
                teamResponse.NotStarted = objNotStartedCount;
                teamResponse.AtRisk = objAtRiskCount;
                teamResponse.Lagging = objLaggingCount;
                teamResponse.OnTrack = objOnTrackCount;
                teamResponse.MyGoalOkrResponses = teamOkrResponses;
                int lastSequence = 0;
                List<TeamViewOkrKRResponse> okrSequence = teamResponse.MyGoalOkrResponses?.Where(x => x.GoalStatusId != (int)GoalStatus.Archived).ToList();
                if (okrSequence != null)
                    lastSequence = okrSequence.Count > 0 ? okrSequence.Count(x => x.Sequence != 0) : 0;

                if (lastSequence > 0)
                    teamResponse.MyGoalOkrResponses = teamResponse.MyGoalOkrResponses?.OrderBy(x => x.Sequence).ThenByDescending(x => x.GoalObjectiveId).ToList();
                else
                {
                    List<TeamViewOkrKRResponse> pendingStandaloneKr = teamResponse.MyGoalOkrResponses?.Where(x => x.KrStatusId == (int)KrStatus.Pending && x.GoalStatusId == (int)GoalStatus.Public && x.GoalObjectiveId == 0 && x.AssignmentTypeId == (int)AssignmentType.StandAlone && x.ImportedId > 0).ToList();
                    List<TeamViewOkrKRResponse> pendingWithParentKr = teamResponse.MyGoalOkrResponses?.Where(x => x.GoalObjectiveId > 0 && x.MyGoalsDetails.Any(y => y.KrStatusId == (int)KrStatus.Pending && y.GoalStatusId == (int)GoalStatus.Public && (y.AssignmentTypeId == (int)AssignmentType.WithParentObjective || y.ImportedId > 0)) && x.GoalStatusId == (int)GoalStatus.Public).ToList();
                    List<TeamViewOkrKRResponse> draftKr = teamResponse.MyGoalOkrResponses?.Where(x => x.GoalStatusId == (int)GoalStatus.Draft).ToList();
                    List<TeamViewOkrKRResponse> newlyCreated = teamResponse.MyGoalOkrResponses?.Where(x => x.GoalStatusId == (int)GoalStatus.Public && x.ImportedId == 0 && x.MyGoalsDetails.All(y => y.ImportedId == 0)).OrderByDescending(x => x.GoalObjectiveId).ToList();
                    List<TeamViewOkrKRResponse> acceptedStandaloneKr = teamResponse.MyGoalOkrResponses?.Where(x => x.KrStatusId == (int)KrStatus.Accepted && x.AssignmentTypeId == (int)AssignmentType.StandAlone && x.GoalStatusId == (int)GoalStatus.Public && x.ImportedId > 0).ToList();
                    List<TeamViewOkrKRResponse> acceptedWithParentKr = teamResponse.MyGoalOkrResponses?.Where(x => x.GoalObjectiveId > 0 && x.MyGoalsDetails.Any(y => y.KrStatusId == (int)KrStatus.Accepted && y.GoalStatusId == (int)GoalStatus.Public && (y.AssignmentTypeId == (int)AssignmentType.WithParentObjective || y.ImportedId > 0)) && x.GoalStatusId == (int)GoalStatus.Public).ToList();
                    List<TeamViewOkrKRResponse> archiveKr = teamResponse.MyGoalOkrResponses?.Where(x => x.GoalStatusId == (int)GoalStatus.Archived).ToList();
                    List<TeamViewOkrKRResponse> excludeDuplicateKr = acceptedWithParentKr?.Except(newlyCreated).Except(pendingWithParentKr).ToList();

                    teamResponse.MyGoalOkrResponses = pendingStandaloneKr;
                    teamResponse.MyGoalOkrResponses?.AddRange(pendingWithParentKr);
                    teamResponse.MyGoalOkrResponses?.AddRange(draftKr);
                    teamResponse.MyGoalOkrResponses?.AddRange(newlyCreated);
                    teamResponse.MyGoalOkrResponses?.AddRange(acceptedStandaloneKr);
                    teamResponse.MyGoalOkrResponses?.AddRange(excludeDuplicateKr);
                    teamResponse.MyGoalOkrResponses?.AddRange(archiveKr);
                }
            }

            return teamResponse;
        }

        public async Task<TeamOkrResponse> GetTeamOkrDashboardById(long teamId, long empId,
            int cycle, int year, string token, UserIdentity identity)
        {
            TeamOkrResponse teamResponse = new TeamOkrResponse();
            SoSettings dbSoSetting = await _soSettings.GetQueryable().FirstOrDefaultAsync();
            if (dbSoSetting != null && dbSoSetting.SoCreatorEmployeeId == identity.EmployeeId)
                teamResponse.IsSoCreation = true;
            Teams teamDetailsById = _teamsRepo.FirstOrDefaultAsync(x => x.TeamId == teamId).Result;
            if (teamDetailsById == null) return teamResponse;
            long teamHeadId = (long)teamDetailsById.TeamHead;

            List<GoalObjective> objectives = GetTeamGoalObjectives(teamHeadId, cycle, year, teamId).Result;

            List<GoalObjective> userObjectives = objectives.Where(x => x.EmployeeId == teamHeadId && x.TeamId == teamId).ToList();
            List<GoalKey> allKeyResults = (from b in objectives from a in b.GoalKey select a).Distinct().ToList();
            List<long> allKrIds = (from a in allKeyResults select a.GoalKeyId).Distinct().ToList();
            List<RecognitionAudit> recognitionAudit = _recognitionAuditRepo.GetQueryable().Where(x => allKrIds.Contains(x.GoalKeyId) || allKrIds.Contains(x.SourceId) && x.IsActive && x.CreatedBy == teamHeadId).ToList();
            List<long> allUserIds = (from a in allKeyResults select a.EmployeeId ?? 0).Distinct().ToList();
            List<long> myObjIds = (from b in userObjectives select b.GoalObjectiveId).Distinct().ToList();
            List<long> myObjLinkIds = (from b in userObjectives select b.LinkedObjectiveId).Distinct().ToList();
            List<GoalObjective> userLinkObjectives = GetLinkFromToObjectives(myObjLinkIds, myObjIds).Result;

            List<long> allLinkUserIds = (from b in userLinkObjectives from a in b.GoalKey select a.EmployeeId ?? 0)?.Distinct()?.ToList();
            List<long?> allTeamIds = allKeyResults.Select(x => x.TeamId)?.Distinct()?.ToList();
            List<long?> allLinkTeamIds = (from b in userLinkObjectives from a in b.GoalKey select a.TeamId)?.Distinct()?.ToList();
            allUserIds.AddRange(allLinkUserIds);
            allUserIds.Add(empId);
            allTeamIds.Add(identity.OrganisationId);
            allTeamIds.AddRange(allLinkTeamIds);

            DashboardDatabaseResponse dashboardDatabaseResponse = _dapperService.GetAllDataFromDBForDashboard(cycle, empId, identity.LastLoginDateTime, string.Join(",", allKrIds), string.Join(",", allTeamIds), string.Join(",", allUserIds), string.Join(",", myObjIds));

            CycleDashboardResponse quarterDetails = dashboardDatabaseResponse.CycleDashboardResponse;

            if (quarterDetails == null) return teamResponse;

            List<UserDashboardResponse> allEmployee = dashboardDatabaseResponse.UserDashboardResponses;
            List<TaskDashboardResponse> taskDetail = dashboardDatabaseResponse.TaskDashboardResponses;
            List<NoteDashboardResponse> note = dashboardDatabaseResponse.NoteDashboardResponses;
            List<TeamDashboardResponse> activeOrganisations = dashboardDatabaseResponse.TeamDashboardResponses;
            List<KrStatusMessageResponse> allKrStatusMessages = dashboardDatabaseResponse.KrStatusMessageResponse;
            List<GoalKeyAuditDashboardResponse> allKrAudits = dashboardDatabaseResponse.goalKeyAuditDashboardResponses;
            List<GoalKeyHistoryDashboardResponse> allKrHistory = dashboardDatabaseResponse.goalKeyHistoryDashboardResponses;
            List<GoalSequenceResponse> objSequences = dashboardDatabaseResponse.GoalSequenceResponses;


            List<DashboardOkrKRResponse> teamOkrResponses = new List<DashboardOkrKRResponse>();

            if (quarterDetails != null)
            {
                int date = Convert.ToInt32(dashboardDatabaseResponse.ConstantResponse.ConstantValue ?? "7");
                DateTime timeDifference = DateTime.UtcNow.AddDays(-date).Date;

                TeamDashboardResponse teamHeadDetailsById = activeOrganisations.FirstOrDefault(x => x.TeamId == teamId);

                List<ConversationDashboardResponse> getConversation = dashboardDatabaseResponse.ConversationDashboardResponse;
                if (userObjectives.Count != 0)
                {
                    foreach (GoalObjective obj in userObjectives)
                    {
                        IEnumerable<GoalKey> getAllGoalKey = allKeyResults.Where(x => x.GoalObjectiveId == obj.GoalObjectiveId);
                        List<DashboardKeyResponse> dashboardKeyResponses = new List<DashboardKeyResponse>();

                        List<GoalKey> keyDetail = getAllGoalKey.Where(x => x.GoalObjectiveId == obj.GoalObjectiveId).ToList();
                        List<EmployeeTeamMappings> employeeTeamMapping = _employeeTeamMappingsRepo.GetQueryable().Where(x => x.IsActive).ToList();
                        foreach (GoalKey key in keyDetail)
                        {
                            if ((key.GoalStatusId == (int)GoalStatus.Draft && key.ImportedId == 0) || (key.GoalStatusId != (int)GoalStatus.Draft && key.ImportedId >= 0))
                            {
                                if (!teamResponse.IsDeltaVisible)
                                {
                                    teamResponse.IsDeltaVisible = key.CreatedOn.Date <= timeDifference.Date;
                                }
                                int keyProgressId = commonService.GetProgressIdWithFormula(key.DueDate, Convert.ToDateTime(quarterDetails.CycleStartDate), Convert.ToDateTime(quarterDetails.CycleEndDate), key.Score, Constants.Zero);
                                GoalKeyAuditDashboardResponse keyScoreUpdateDetail = allKrAudits.FirstOrDefault(x => x.UpdatedGoalKeyId == key.GoalKeyId);
                                UserDashboardResponse ownerKeyDetails = allEmployee.FirstOrDefault(x => x.EmployeeId == key.Owner);
                                Task<AlignStatusResponse> aligndetails = commonService.GetGoalKeySource(identity.EmployeeId, key.Source == 0 ? key.GoalKeyId : key.Source, false);
                                List<ContributorsResponse> contributorDetails = await commonService.GetAllContributorAsyncDashboard(allKeyResults, objectives, dashboardDatabaseResponse.GoalKeys, key, (int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity, token, allKrStatusMessages, allKrAudits, allKrHistory, activeOrganisations, employeeTeamMapping, recognitionAudit);
                                dashboardKeyResponses.Add(new DashboardKeyResponse
                                {
                                    GoalKeyId = key.GoalKeyId,
                                    DueDate = key.DueDate,
                                    Progress = keyProgressId,
                                    Score = commonService.KeyScore(key.Score),
                                    KeyProgressTime = keyScoreUpdateDetail == null ? key.CreatedOn : keyScoreUpdateDetail.UpdatedOn,
                                    Source = key.Source,
                                    ImportedType = key.ImportedType ?? 0,
                                    ImportedId = key.ImportedId ?? 0,
                                    KeyDescription = key.KeyDescription,
                                    Contributors = contributorDetails,
                                    StartDate = key.StartDate ?? DateTime.UtcNow,
                                    MetricId = key.MetricId ?? 0,
                                    AssignmentTypeId = key.AssignmentTypeId ?? 0,
                                    CurrencyId = key.CurrencyId ?? 0,
                                    CurrentValue = key.CurrentValue ?? 0,
                                    TargetValue = key.TargetValue ?? 0,
                                    KrStatusId = key.KrStatusId ?? 0,
                                    CurrencyCode = key.CurrencyCode,
                                    GoalStatusId = key.GoalStatusId ?? 0,
                                    ContributorValue = key.ContributorValue ?? 0,
                                    StartValue = key.StartValue ?? 0,
                                    KeyNotes = key.KeyNotes,
                                    IsLastStatusDraft = key.GoalStatusId == (int)GoalStatus.Archived && key.KrStatusId == (int)KrStatus.Accepted,
                                    TeamId = key.TeamId ?? 0,
                                    TeamName = teamDetailsById.TeamName,
                                    ColorCode = teamDetailsById.Colorcode,
                                    BackGroundColorCode = teamDetailsById.BackGroundColorCode,
                                    Owner = key.Owner ?? 0,
                                    OwnerDesignation = key.Owner != 0 ? ownerKeyDetails?.Designation : Constants.DummyUserDesignation,
                                    OwnerFirstName = key.Owner != 0 ? ownerKeyDetails?.FirstName : Constants.DummyUserFirstName,
                                    OwnerImagePath = key.Owner != 0 ? ownerKeyDetails?.ImagePath : "",
                                    OwnerLastName = key.Owner != 0 ? ownerKeyDetails?.LastName : Constants.DummyUserLastName,
                                    IsCollaborator = !aligndetails.Result.IsAligned,
                                    IsContributor = identity.EmployeeId == teamHeadId ? false : aligndetails.Result.IsAligned,
                                    IsAligned = key.CreatedBy == key.EmployeeId && key.ImportedId > 0,
                                    IsAssigned = key.CreatedBy != key.EmployeeId && key.ImportedId > 0,
                                    TeamMembersCount = teamHeadDetailsById.EmployeeCount,
                                    TeamLogo = teamHeadDetailsById.LogoImagePath,
                                    ParentTeamDetail = key.ImportedId > 0 ? commonService.ParentTeamDetailsDashboard((int)GoalType.GoalKey, key.ImportedId ?? 0, activeOrganisations, key.TeamId ?? 0, allKeyResults, objectives) : null,
                                    IsUnreadConversation = key.Source > 0 ? getConversation.Any(x => x.GoalSourceId == key.Source && x.GoalTypeId == (int)GoalType.GoalKey) : getConversation.Any(x => x.GoalSourceId == key.GoalKeyId && x.GoalTypeId == (int)GoalType.GoalKey),
                                    ConfidenceId = key.ConfidenceId,
                                    WeightId = key.WeightId,
                                    MyScore = commonService.KeySourceRoundOff(key.MyScore),
                                    IsScored = key.IsScored,
                                    OwnStartValue = key.OwnStartValue,
                                    OwnTargetValue = key.OwnTargetValue,
                                    ActualValue = commonService.GetActualScore(key.CurrentValue ?? 0, key.ContributorValue ?? 0, key.Score, key.MetricId ?? 0),
                                    IsLinkedSo = dashboardDatabaseResponse.SoGoalMappings.FirstOrDefault(x => x.GoalId == key.GoalKeyId && x.GoalTypeId == (int)GoalType.GoalKey) == null ? false : true,
                                    IsGroupTarget = key.IsGroupTarget,
                                    ProgressColorCode = key.IsGroupTarget ? commonService.GetProgressColorCode((int)key.Progress) : "",
                                    OverallScore = Convert.ToDecimal(key?.CurrentValue + key?.ContributorValue) - Convert.ToDecimal(key?.StartValue),
                                    OverallScorePercentage = key.MetricId == (int)MetricType.Percentage ? key.Score : key.IsGroupTarget ? key.Score : commonService.GetOverallScorePercentage(key)
                                });
                            }
                        }

                        UserDashboardResponse objUser = allEmployee.FirstOrDefault(x => x.EmployeeId == obj.EmployeeId);
                        UserDashboardResponse ownerObjDetails = allEmployee.FirstOrDefault(x => x.EmployeeId == obj.Owner);

                        if ((keyDetail.Count > 0 && keyDetail.Any(x => x.KrStatusId != (int)KrStatus.Declined && x.GoalStatusId != (int)GoalStatus.Draft)) || (obj.GoalStatusId == (int)GoalStatus.Draft && obj.ImportedId == 0))
                        {
                            int objProgressId = commonService.GetProgressIdWithFormula(obj.EndDate, Convert.ToDateTime(quarterDetails.CycleStartDate), Convert.ToDateTime(quarterDetails.CycleEndDate), obj.Score, Constants.Zero);

                            GoalObjective linkedObjectiveDetails = userLinkObjectives.FirstOrDefault(x => x.GoalObjectiveId == obj.LinkedObjectiveId);
                            string linkObjTeamName = string.Empty;
                            string linkObjTeamColor = string.Empty;
                            string linkObjLabelColor = string.Empty;
                            if (linkedObjectiveDetails != null && linkedObjectiveDetails.TeamId > 0)
                            {
                                TeamDashboardResponse teamDetails = activeOrganisations.FirstOrDefault(x => x.TeamId == linkedObjectiveDetails.TeamId);
                                linkObjTeamName = teamDetails == null ? "" : teamDetails.TeamName;
                                linkObjTeamColor = teamDetails == null ? "" : teamDetails.Colorcode;
                                linkObjLabelColor = teamDetails == null ? "" : teamDetails.BackGroundColorCode;
                            }

                            teamOkrResponses.Add(new DashboardOkrKRResponse()
                            {
                                MyGoalsDetails = dashboardKeyResponses.OrderByDescending(x => x.WeightId).ToList(),
                                GoalObjectiveId = obj.GoalObjectiveId,
                                Year = obj.Year,
                                ObjectiveDescription = obj.ObjectiveDescription,
                                EmployeeId = obj.EmployeeId,
                                FirstName = objUser == null ? Constants.DummyUserFirstName : objUser.FirstName,
                                LastName = objUser == null ? Constants.DummyUserLastName : objUser.LastName,
                                ImagePath = objUser?.ImagePath?.Trim(),
                                ObjectiveName = obj.ObjectiveName,
                                StartDate = obj.StartDate,
                                EndDate = obj.EndDate,
                                DueCycle = quarterDetails == null ? "" : quarterDetails.SymbolName + ", " + year,
                                Progress = objProgressId,
                                GoalProgressTime = dashboardKeyResponses.Count <= 0 ? obj.CreatedOn : dashboardKeyResponses.OrderByDescending(x => x.KeyProgressTime).FirstOrDefault().KeyProgressTime,
                                Score = commonService.KeyScore(obj.Score),
                                DueDate = obj.EndDate,
                                Source = obj.Source,
                                Sequence = objSequences.Where(x => x.GoalType == GoalType.GoalObjective.GetHashCode() && x.GoalId == obj.GoalObjectiveId).OrderByDescending(x => x.SequenceId).Select(x => x.Sequence).FirstOrDefault(),
                                Contributors = commonService.GetDistinctObjContributorTeamDashBoard(dashboardKeyResponses),
                                GoalStatusId = obj.GoalStatusId,
                                GoalTypeId = obj.GoalTypeId,
                                AssignmentTypeId = (int)AssignmentType.WithParentObjective,
                                KrStatusId = (int)KrStatus.Accepted,
                                IsLastStatusDraft = obj.GoalStatusId == (int)GoalStatus.Archived && dashboardKeyResponses.Any(x => x.IsLastStatusDraft),
                                TeamId = obj.TeamId,
                                TeamName = teamDetailsById.TeamName,
                                ColorCode = teamDetailsById.Colorcode,
                                BackGroundColorCode = teamDetailsById.BackGroundColorCode,
                                Owner = obj.Owner,
                                OwnerDesignation = obj.Owner != 0 ? ownerObjDetails?.Designation : Constants.DummyUserDesignation,
                                OwnerFirstName = obj.Owner != 0 ? ownerObjDetails?.FirstName : Constants.DummyUserFirstName,
                                OwnerImagePath = obj.Owner != 0 ? ownerObjDetails?.ImagePath : "",
                                OwnerLastName = obj.Owner != 0 ? ownerObjDetails?.LastName : Constants.DummyUserLastName,
                                TeamOkrRequests = new List<TeamOkrRequest>() { new TeamOkrRequest() { TeamId = obj.TeamId } },
                                LinkedObjective = linkedObjectiveDetails == null ? new LinkedObjectiveResponse() : new LinkedObjectiveResponse() { ObjectiveId = linkedObjectiveDetails.GoalObjectiveId, ObjectiveName = linkedObjectiveDetails.ObjectiveName, DueCycle = quarterDetails.SymbolName + " - " + year, TeamId = linkedObjectiveDetails.TeamId, TeamName = linkObjTeamName, ColorCode = linkObjTeamColor, BackGroundColorCode = linkObjLabelColor },
                                CreatedBy = obj.CreatedBy,
                                IsAligned = dashboardKeyResponses.Any(x => x.IsAligned),
                                IsAssigned = dashboardKeyResponses.Any(x => x.IsAssigned),
                                ParentTeamDetail = obj.ImportedId > 0 ? commonService.ParentTeamDetailsDashboard((int)GoalType.GoalObjective, obj.ImportedId, activeOrganisations, obj.TeamId, allKeyResults, objectives) : null,
                                TeamMembersCount = teamHeadDetailsById.EmployeeCount,
                                TeamLogo = teamHeadDetailsById.LogoImagePath,
                                CreatedOn = obj.CreatedOn,
                                IsCollaborator = dashboardKeyResponses.Any(x => x.IsCollaborator),
                                GoalNatureId = obj.GoalNatureId,
                                IsUnreadConversation = obj.Source > 0 ? getConversation.Any(x => x.GoalSourceId == obj.Source && x.GoalTypeId == (int)GoalType.GoalObjective) : getConversation.Any(x => x.GoalSourceId == obj.GoalObjectiveId && x.GoalTypeId == (int)GoalType.GoalObjective),
                                IsMyTeamOkr = obj.TeamId != 0 && obj.Owner == identity.EmployeeId,
                                IsMyDraftTeamOkr = obj.TeamId != 0 && obj.Owner == identity.EmployeeId && obj.GoalStatusId == (int)GoalStatus.Draft,
                                IsOkrPending = dashboardKeyResponses.Any(x => x.KrStatusId == (int)KrStatus.Pending),
                                ObjectiveCycleId = obj.ObjectiveCycleId,
                                IsAnyNonPendingOkr = dashboardKeyResponses.Any(x => x.KrStatusId != (int)KrStatus.Pending),
                                IsLinkedSo = dashboardDatabaseResponse.SoGoalMappings.FirstOrDefault(x => x.GoalId == obj.GoalObjectiveId && x.GoalTypeId == (int)GoalType.GoalObjective) != null,
                                ImportedId = obj.ImportedId
                            });
                        }
                    }
                }
                if (teamResponse.IsDeltaVisible)
                {
                    bool isCurrentCycle = (quarterDetails.CycleStartDate <= DateTime.UtcNow.Date && quarterDetails.CycleEndDate.Date >= DateTime.UtcNow.Date);
                    if (!isCurrentCycle)
                        teamResponse.IsDeltaVisible = false;
                }
                teamResponse.MyGoalOkrResponses = teamOkrResponses;
                int lastSequence = 0;
                List<DashboardOkrKRResponse> okrSequence = teamResponse.MyGoalOkrResponses?.Where(x => x.GoalStatusId != (int)GoalStatus.Archived).ToList();
                if (okrSequence != null)
                    lastSequence = okrSequence.Count > 0 ? okrSequence.Count(x => x.Sequence != 0) : 0;

                if (lastSequence > 0)
                    teamResponse.MyGoalOkrResponses = teamResponse.MyGoalOkrResponses?.OrderBy(x => x.Sequence).ThenByDescending(x => x.GoalObjectiveId).ToList();
                else
                {
                    List<DashboardOkrKRResponse> pendingStandaloneKr = teamResponse.MyGoalOkrResponses?.Where(x => x.KrStatusId == (int)KrStatus.Pending && x.GoalStatusId == (int)GoalStatus.Public && x.GoalObjectiveId == 0 && x.AssignmentTypeId == (int)AssignmentType.StandAlone && x.ImportedId > 0).ToList();
                    List<DashboardOkrKRResponse> pendingWithParentKr = teamResponse.MyGoalOkrResponses?.Where(x => x.GoalObjectiveId > 0 && x.MyGoalsDetails.Any(y => y.KrStatusId == (int)KrStatus.Pending && y.GoalStatusId == (int)GoalStatus.Public && (y.AssignmentTypeId == (int)AssignmentType.WithParentObjective || y.ImportedId > 0)) && x.GoalStatusId == (int)GoalStatus.Public).ToList();
                    List<DashboardOkrKRResponse> draftKr = teamResponse.MyGoalOkrResponses?.Where(x => x.GoalStatusId == (int)GoalStatus.Draft).ToList();
                    List<DashboardOkrKRResponse> newlyCreated = teamResponse.MyGoalOkrResponses?.Where(x => x.GoalStatusId == (int)GoalStatus.Public && x.ImportedId == 0 && x.MyGoalsDetails.All(y => y.ImportedId == 0)).OrderByDescending(x => x.GoalObjectiveId).ToList();
                    List<DashboardOkrKRResponse> acceptedStandaloneKr = teamResponse.MyGoalOkrResponses?.Where(x => x.KrStatusId == (int)KrStatus.Accepted && x.AssignmentTypeId == (int)AssignmentType.StandAlone && x.GoalStatusId == (int)GoalStatus.Public && x.ImportedId > 0).ToList();
                    List<DashboardOkrKRResponse> acceptedWithParentKr = teamResponse.MyGoalOkrResponses?.Where(x => x.GoalObjectiveId > 0 && x.MyGoalsDetails.Any(y => y.KrStatusId == (int)KrStatus.Accepted && y.GoalStatusId == (int)GoalStatus.Public && (y.AssignmentTypeId == (int)AssignmentType.WithParentObjective || y.ImportedId > 0)) && x.GoalStatusId == (int)GoalStatus.Public).ToList();
                    List<DashboardOkrKRResponse> archiveKr = teamResponse.MyGoalOkrResponses?.Where(x => x.GoalStatusId == (int)GoalStatus.Archived).ToList();
                    List<DashboardOkrKRResponse> excludeDuplicateKr = acceptedWithParentKr?.Except(newlyCreated).Except(pendingWithParentKr).ToList();

                    teamResponse.MyGoalOkrResponses = pendingStandaloneKr;
                    teamResponse.MyGoalOkrResponses?.AddRange(pendingWithParentKr);
                    teamResponse.MyGoalOkrResponses?.AddRange(draftKr);
                    teamResponse.MyGoalOkrResponses?.AddRange(newlyCreated);
                    teamResponse.MyGoalOkrResponses?.AddRange(acceptedStandaloneKr);
                    teamResponse.MyGoalOkrResponses?.AddRange(excludeDuplicateKr);
                    teamResponse.MyGoalOkrResponses?.AddRange(archiveKr);
                }
            }
            return teamResponse;
        }

        public Task<List<GoalObjective>> GetArcheiveGoalObjectives(long empId, int cycleId, int year)
        {
            List<GoalObjective> objectives;
            objectives = (from goalObj in goalObjectiveRepo.GetQueryable()
                          where (goalObj.ObjectiveCycleId == cycleId && goalObj.EmployeeId == empId && goalObj.IsActive && goalObj.Year == year && goalObj.Year == year)
                          || (from goalObjContri in goalObjectiveRepo.GetQueryable() where goalObjContri.IsActive && goalObjContri.EmployeeId == empId && goalObjContri.ObjectiveCycleId == cycleId select goalObjContri.GoalObjectiveId).Contains(goalObj.ImportedId) && goalObj.IsActive
                          || (from goalObjParent in goalObjectiveRepo.GetQueryable() where goalObjParent.IsActive && goalObjParent.EmployeeId == empId && goalObjParent.ObjectiveCycleId == cycleId select goalObjParent.ImportedId).Contains(goalObj.GoalObjectiveId)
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
                              GoalKey = goalObj.GoalKey.Where(x => (x.IsActive ?? true)).ToList()
                          }).AsEnumerable().DistinctBy(x => x.GoalObjectiveId).OrderByDescending(x => x.GoalObjectiveId).ToList();


            return Task.FromResult(objectives);
        }
        public async Task<TeamCycleDetails> GetTeamCycle(long orgCycleId)
        {
            return await _teamCycleDetailsRepo.GetQueryable().FirstOrDefaultAsync(x => x.TeamCycleDetailId == orgCycleId && x.IsActive);
        }

        public int GetDistinctContributorsCount(long employeeId, int cycleId)
        {
            List<long> directReportsKeyResultIds = goalKeyRepo.GetQueryable().Where(x => x.EmployeeId == employeeId && (x.IsActive ?? true) && x.CycleId == cycleId && x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public).Select(x => x.GoalKeyId).ToList();
            List<GoalKey> directReportsContributorsKeyResults = goalKeyRepo.GetQueryable().Where(x => (x.IsActive ?? true) && x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public && directReportsKeyResultIds.Contains(x.ImportedId ?? 0)).ToList();
            List<long?> distinctContributors = directReportsContributorsKeyResults.Select(x => x.EmployeeId).Distinct().ToList();
            return distinctContributors.Count;
        }

        public void SeparationKRStatusCount_DashboardAsync(int keyProgressId, ref int keyNotStartedCount,
            ref int keyAtRiskCount, ref int keyLaggingCount, ref int keyOnTrackCount)
        {
            if (keyProgressId == (int)ProgressMaster.NotStarted)
                keyNotStartedCount++;
            else if (keyProgressId == (int)ProgressMaster.AtRisk)
                keyAtRiskCount++;
            else if (keyProgressId == (int)ProgressMaster.Lagging)
                keyLaggingCount++;
            else if (keyProgressId == (int)ProgressMaster.OnTrack)
                keyOnTrackCount++;
        }

        public void SeparationOkrStatusCount_DashboardAsync(int objProgressId, ref int objNotStartedCount,
            ref int objAtRiskCount, ref int objLaggingCount, ref int objOnTrackCount)
        {
            if (objProgressId == (int)ProgressMaster.NotStarted)
                objNotStartedCount++;
            else if (objProgressId == (int)ProgressMaster.AtRisk)
                objAtRiskCount++;
            else if (objProgressId == (int)ProgressMaster.Lagging)
                objLaggingCount++;
            else if (objProgressId == (int)ProgressMaster.OnTrack)
                objOnTrackCount++;
        }
        public Task<List<GoalObjective>> GetLinkFromToObjectives(ICollection<long> objLinkIds, ICollection<long> objIds)
        {
            List<GoalObjective> objectives = (from goalObj in goalObjectiveRepo.GetQueryable()
                                              where objLinkIds.Contains(goalObj.GoalObjectiveId) || objIds.Contains(goalObj.LinkedObjectiveId) && goalObj.IsActive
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
                                              }).AsEnumerable().DistinctBy(x => x.GoalObjectiveId).ToList();

            return Task.FromResult(objectives);
        }
        public async Task<AllOkrProgressLandingResponse> AllOkrProgressLanding(long empId, int cycle, int year)
        {
            List<GoalObjective> goalObjectiveList = await goalObjectiveRepo.GetQueryable().Where(x => x.ObjectiveCycleId == cycle && x.GoalStatusId == (int)GoalStatus.Public && x.EmployeeId == empId && x.IsActive).ToListAsync();
            List<GoalKey> goalKeyList = new List<GoalKey>();
            string progressColor = "";
            //call AuditEngagementReport

            await commonService.AuditEngagementReport(new CreateEngagementReportRequest { EmployeeId = empId, EngagementTypeId = Constants.Engagement_AllOkrDashboard }).ConfigureAwait(false);

            if (goalObjectiveList.Count > 0)
            {
                goalObjectiveList.ToList().ForEach(s => s.Score = commonService.KeyScore(s.Score));
                decimal score = commonService.KeySourceRoundOff(goalObjectiveList.Average(x => x.Score));
                TeamCycleDetails quarterDetails = await _teamCycleDetailsRepo.GetQueryable().FirstOrDefaultAsync(x => x.TeamCycleDetailId == cycle && x.IsActive);
                int teamProgressId = commonService.GetProgressIdWithFormula(Convert.ToDateTime(quarterDetails.CycleEndDate), Convert.ToDateTime(quarterDetails.CycleStartDate), Convert.ToDateTime(quarterDetails.CycleEndDate), score, quarterDetails.CycleId);
                IEnumerable<OkrstatusMaster> okrStatusMaster = await _okrStatusRepo.GetAllAsync();
                OkrstatusMaster okrStatusCode = okrStatusMaster.FirstOrDefault(x => x.Id == teamProgressId);
                progressColor = okrStatusCode == null ? "" : okrStatusCode.Color;
                List<long> objectiveIds = goalObjectiveList.Select(x => x.GoalObjectiveId).ToList();
                goalKeyList = await goalKeyRepo.GetQueryable().Where(x => objectiveIds.Contains(x.GoalObjectiveId) && x.KrStatusId != (int)KrStatus.Declined && x.EmployeeId == empId && x.IsActive == true).ToListAsync();
            }
            AllOkrProgressLandingResponse landingDashboardResponse = new AllOkrProgressLandingResponse()
            {
                AvgScore = goalObjectiveList.Count > 0 ? commonService.KeySourceRoundOff(goalObjectiveList.Average(x => x.Score)) : 0,
                OkrCount = goalObjectiveList.Count,
                KeyCount = goalKeyList.Count,
                AtRisk = goalObjectiveList.Count(x => x.Progress == (int)ProgressMaster.AtRisk),
                Lagging = goalObjectiveList.Count(x => x.Progress == (int)ProgressMaster.Lagging),
                NotStarted = goalObjectiveList.Count(x => x.Progress == (int)ProgressMaster.NotStarted),
                OnTrack = goalObjectiveList.Count(x => x.Progress == (int)ProgressMaster.OnTrack),
                ProgressCode = progressColor,
                High = goalKeyList.Count(x => x.ConfidenceId == (int)ConfidenceName.High),
                Low = goalKeyList.Count(x => x.ConfidenceId == (int)ConfidenceName.Low),
                Medium = goalKeyList.Count(x => x.ConfidenceId == (int)ConfidenceName.Medium),
                NotSet = goalKeyList.Count(x => x.ConfidenceId == 0)
            };
            return landingDashboardResponse;
        }

        public async Task<TeamAndDrEmployeeResponse> TeamAndDrEmployee(TeamAndDrEmployeeRequest teamAndDrEmployeeRequest)
        {
            TeamAndDrEmployeeResponse Response = new TeamAndDrEmployeeResponse();
            List<TeamAndDrEmployee> data = new List<TeamAndDrEmployee>();
            var dashboardDataResponse = _dapperService.GetTeamAndDrEmployeeData(teamAndDrEmployeeRequest.EmployeeId, teamAndDrEmployeeRequest.CycleId, teamAndDrEmployeeRequest.TeamToFilter);

            if (dashboardDataResponse != null)
            {
                var allteams = dashboardDataResponse.EmployeeTeamDbRequests.ToList();
                var cycleData = dashboardDataResponse.cycleDetailsDb;
                foreach (var emp in dashboardDataResponse.TeamAndDrEmployeeDbRequests)
                {
                    var empTeam = allteams.Where(x => x.EmployeeId == emp.EmployeeId).ToList();
                    int progressId = emp.Score == 0 ? (int)ProgressMaster.NotStarted : commonService.GetProgressIdWithFormula(cycleData.CycleEndDate, Convert.ToDateTime(cycleData.CycleStartDate), Convert.ToDateTime(cycleData.CycleEndDate), emp.Score, Constants.Zero);
                    TeamAndDrEmployee result = new TeamAndDrEmployee
                    {
                        EmployeeId = emp.EmployeeId,
                        FirstName = emp.FirstName,
                        LastName = emp.LastName,
                        Name = emp.FullName,
                        EmailId = emp.EmailId,
                        ImagePath = emp.ImagePath,
                        LastProgressDate = emp.OkrCount == 0 ? "No OKRs created" : emp.LastProgressDate == null ? "No Progress made" : emp.LastProgressDate.ToString(),
                        IsLastProgressDateType = (emp.OkrCount == 0 || emp.LastProgressDate == null) ? false : true,
                        OkrCount = emp.OkrCount,
                        KrCount = emp.KrCount,
                        employeeTeams = empTeam,
                        Score = emp.Score,
                        Progress = progressId

                    };
                    data.Add(result);
                }

                data = ApplyFilterOnEmployee(data, teamAndDrEmployeeRequest.Finder);

                //data sorting
                List<TeamAndDrEmployee> finalData = new List<TeamAndDrEmployee>();


                if (teamAndDrEmployeeRequest.SortingType == 1) // Order by score asec
                {
                    finalData.AddRange(data.OrderBy(x => x.Score).ToList());
                }
                else if (teamAndDrEmployeeRequest.SortingType == 2) // Order by score desc
                {
                    finalData.AddRange(data.OrderByDescending(x => x.Score).ToList());
                }
                if (teamAndDrEmployeeRequest.SortingType == 3) // order by date aesc
                {
                    finalData.AddRange(data.Where(x => x.LastProgressDate == "No OKRs created").ToList());
                    finalData.AddRange(data.Where(x => x.LastProgressDate == "No Progress made").ToList());
                    finalData.AddRange(data.Where(x => x.LastProgressDate != "No Progress made" && x.LastProgressDate != "No OKRs created").OrderBy(x => DateTime.Parse(x.LastProgressDate))
    .ToList());
                }
                if (teamAndDrEmployeeRequest.SortingType == 4) // order by date desc
                {
                    finalData.AddRange(data.Where(x => x.LastProgressDate != "No Progress made" && x.LastProgressDate != "No OKRs created").OrderByDescending(x => DateTime.Parse(x.LastProgressDate)).ToList());
                    finalData.AddRange(data.Where(x => x.LastProgressDate == "No Progress made").ToList());
                    finalData.AddRange(data.Where(x => x.LastProgressDate == "No OKRs created").ToList());
                }
                else if (teamAndDrEmployeeRequest.SortingType == 5) //Order by name A_Z
                {
                    finalData.AddRange(data.OrderBy(x => x.Name).ToList());
                }
                else if (teamAndDrEmployeeRequest.SortingType == 6) //Order by name Z-A
                {
                    finalData.AddRange(data.OrderByDescending(x => x.Name).ToList());
                }

                ///Paggination
                teamAndDrEmployeeRequest.PageIndex = teamAndDrEmployeeRequest.PageIndex <= 0 ? 1 : teamAndDrEmployeeRequest.PageIndex;
                int skipAmount = teamAndDrEmployeeRequest.PageSize * (teamAndDrEmployeeRequest.PageIndex - 1);
                int totalRecords = finalData.Count;
                int totalPages = totalRecords / teamAndDrEmployeeRequest.PageSize;

                if (totalRecords % teamAndDrEmployeeRequest.PageSize > 0)
                    totalPages++;
                Response.PageIndex = teamAndDrEmployeeRequest.PageIndex;
                Response.PageSize = teamAndDrEmployeeRequest.PageSize;
                Response.TotalRecords = totalRecords;
                Response.TotalPages = totalPages;
                Response.teamAndDrEmployees = finalData.Skip(skipAmount).Take(teamAndDrEmployeeRequest.PageSize).ToList();

            }
            return Response;

        }
        private async Task<string> AssignStatusMessage(decimal devialtionValue, GoalKey keyDetails)
        {
            string result = "";
            if (keyDetails.MetricId == (int)Metrics.Currency)
            {
                result = keyDetails.CurrencyId == 1 ? "$" : keyDetails.CurrencyId == 2 ? "€" : keyDetails.CurrencyId == 3 ? "₹" : keyDetails.CurrencyId == 4 ? "¥" : "£";
            }
            else if (keyDetails.MetricId == (int)Metrics.Numbers)
            {
                result = "#";
            }
            else if (keyDetails.MetricId == (int)Metrics.Percentage)
            {
                result = "%";
            }
            string message = devialtionValue < 0 ? "Under Assigned target:" + " " + result + devialtionValue : (devialtionValue > 0 ? "Over Assigned target:" + " " + result + devialtionValue : "");
            return message;
        }
        public async Task<EmployeeTeamResponse> EmployeeTeam(EmployeeTeamRequest request)
        {
            EmployeeTeamResponse response = new EmployeeTeamResponse();

            var dbResponse = _dapperService.GetTeamFilterDb(request.EmployeeId, request.CycleId);
            if (dbResponse != null)
            {
                var teamRecord = dbResponse;

                var data = ApplyFilterOnTeam(teamRecord, request.finder);

                //data sorting
                if (!string.IsNullOrEmpty(request.SortingText))
                    data = request.Order.Trim().ToLower() == "desc" ?
                        SortingHelper.OrderByDescending(data.AsQueryable(), request.SortingText).ToList()
                        : SortingHelper.OrderBy(data.AsQueryable(), request.SortingText).ToList();

                request.PageIndex = request.PageIndex <= 0 ? 1 : request.PageIndex;
                int skipAmount = request.PageSize * (request.PageIndex - 1);
                int totalRecords = data.Count;
                int totalPages = totalRecords / request.PageSize;

                if (totalRecords % request.PageSize > 0)
                    totalPages++;
                response.PageIndex = request.PageIndex;
                response.PageSize = request.PageSize;
                response.TotalRecords = totalRecords;
                response.TotalPages = totalPages;
                response.TeamDetails = data.Skip(skipAmount).Take(request.PageSize).ToList();
            }
            return response;

        }

        public static List<TeamAndDrEmployee> ApplyFilterOnEmployee(List<TeamAndDrEmployee> employeeList, List<string> searchTexts)
        {
            List<TeamAndDrEmployee> finalUsers = new();
            if (searchTexts.Count > 0)
            {
                searchTexts = searchTexts.ConvertAll(d => d.Trim().ToLower());
                foreach (List<TeamAndDrEmployee> queryData in searchTexts.Select(searchText => employeeList.Where(x => ((x.Name).ToLower().StartsWith(searchText))
                             || Convert.ToString(x.FirstName + " " + x.LastName).ToLower().Contains(searchText)
                         ).ToList()).Where(queryData => queryData.Count > 0))
                {
                    finalUsers.AddRange(queryData);
                    employeeList = employeeList.Except(finalUsers).ToList();
                }
            }
            else
            {
                finalUsers = employeeList;
            }
            return finalUsers;
        }

        public static List<TeamFilterDb> ApplyFilterOnTeam(List<TeamFilterDb> teams, List<string> searchTexts)
        {
            List<TeamFilterDb> finalUsers = new();
            if (searchTexts.Count > 0)
            {
                searchTexts = searchTexts.ConvertAll(d => d.Trim().ToLower());
                foreach (var searchText in searchTexts)
                {
                    var queryData = teams
                        .Where(x => (x.ParentTeamName != null && x.ParentTeamName.ToLower().StartsWith(searchText)) ||
                                    (x.TeamName != null && x.TeamName.ToLower().StartsWith(searchText)))
                        .ToList();

                    if (queryData.Count > 0)
                    {
                        finalUsers.AddRange(queryData);
                        teams = teams.Except(queryData).ToList();
                    }
                }
            }
            else
            {
                finalUsers = new List<TeamFilterDb>(teams);
            }
            return finalUsers;
        }

    }
}
