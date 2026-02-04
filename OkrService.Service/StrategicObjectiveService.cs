using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MoreLinq;
using OKRService.Common;
using OKRService.EF;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace OKRService.Service
{
    public class StrategicObjectiveService : BaseService, IStrategicObjectiveService
    {
        protected ILogger<DapperService> Logger { get; private set; }
        public ISystemService _systemService { get; set; }
        public IServicesAggregator _servicesAggregateService { get; set; }
        private readonly IRepositoryAsync<SoDetails> _soDetails;
        private readonly IRepositoryAsync<SoPerspectiveMapping> _soPerspectiveMapping;
        private readonly IRepositoryAsync<SoGoalMapping> _soGoalMapping;
        private readonly IRepositoryAsync<SoTimeframe> _soTimeframe;
        private readonly ICommonService _commonService;
        private readonly IDapper _dapperService;
        private readonly IRepositoryAsync<GoalObjective> _goalObjectiveRepo;
        private readonly IRepositoryAsync<GoalKey> _goalKeyRepo;
        private readonly IRepositoryAsync<Teams> _teamRepo;
        private readonly IRepositoryAsync<SoSettings> _soSettingsRepo;
        private readonly IRepositoryAsync<PerspectiveTag> _perspectiveTagRepo;
        private readonly IRepositoryAsync<TeamCycleDetails> _teamCycleDetailsRepo;
        private readonly IRepositoryAsync<CycleSymbols> _cycleSymbolsRepo;
        private readonly INotificationService _notificationService;
        private readonly IRepositoryAsync<NotificationsDetails> _notificationsDetailsRepo;
        private readonly IRepositoryAsync<SoUserSettings> _soUserSettingsRepo;
        private readonly IRepositoryAsync<OkrstatusMaster> _OkrStatusMasterRepo;
        private readonly IRepositoryAsync<Employees> _employeeRepo;
        public StrategicObjectiveService(IServicesAggregator servicesAggregateService, ILogger<DapperService> _logger
            , ISystemService systemService,
            ICommonService commonService, IDapper dapperService, INotificationService notificationService
            ) : base(servicesAggregateService, _logger)
        {
            Logger = _logger;
            _systemService = systemService;
            _servicesAggregateService = servicesAggregateService;
            _soDetails = UnitOfWorkAsync.RepositoryAsync<SoDetails>();
            _soPerspectiveMapping = UnitOfWorkAsync.RepositoryAsync<SoPerspectiveMapping>();
            _soGoalMapping = UnitOfWorkAsync.RepositoryAsync<SoGoalMapping>();
            _commonService = commonService;
            _dapperService = dapperService;
            _soTimeframe = UnitOfWorkAsync.RepositoryAsync<SoTimeframe>();
            _goalObjectiveRepo = UnitOfWorkAsync.RepositoryAsync<GoalObjective>();
            _goalKeyRepo = UnitOfWorkAsync.RepositoryAsync<GoalKey>();
            _teamRepo = UnitOfWorkAsync.RepositoryAsync<Teams>();
            _soSettingsRepo = UnitOfWorkAsync.RepositoryAsync<SoSettings>();
            _perspectiveTagRepo = UnitOfWorkAsync.RepositoryAsync<PerspectiveTag>();
            _teamCycleDetailsRepo = UnitOfWorkAsync.RepositoryAsync<TeamCycleDetails>();
            _cycleSymbolsRepo = UnitOfWorkAsync.RepositoryAsync<CycleSymbols>();
            _notificationService = notificationService;
            _notificationsDetailsRepo = UnitOfWorkAsync.RepositoryAsync<NotificationsDetails>();
            _soUserSettingsRepo = UnitOfWorkAsync.RepositoryAsync<SoUserSettings>();
            _OkrStatusMasterRepo = UnitOfWorkAsync.RepositoryAsync<OkrstatusMaster>();
            _employeeRepo = UnitOfWorkAsync.RepositoryAsync<Employees>();

        }
        public async Task<PayloadCustom<bool>> CreationSoDetail(SoCreationPageRequest request, long loggedInUserId, string userToken)
        {
            PayloadCustom<bool> response = new PayloadCustom<bool>() { Entity = false };
            SoSettings soSettings = await _soSettingsRepo.FirstOrDefaultAsync(x => x.IsActive);
            if (soSettings.SoCreatorEmployeeId != loggedInUserId)
            {
                response.Status = (int)HttpStatusCode.Forbidden;
                return response;
            }
            SoTimeframe timeFrame = await CreateOrUpdateTimeframe(request.TimeFrameStartDate, request.TimeFrameEndDate, loggedInUserId);
            request.SoTimeframeId = timeFrame.SoTimeframeId;
            SoDetails soDetails = await AddSoDetails(request, loggedInUserId, soSettings);
            await AddSoPerspectiveMapping(request.SoPerspectiveMappingRequests, loggedInUserId, soDetails.SoDetailsId).ConfigureAwait(false);
            if (request.SoGoalMappingRequests.Count > 0)
                await AddSoGoalMapping(request.SoGoalMappingRequests, loggedInUserId, soDetails.SoDetailsId).ConfigureAwait(false);
            if (soDetails.SoDetailsId > 0)
            {
                soDetails.Score = request.Status == (int)SoStatus.Draft ? 0 : soSettings.CalculationTechnique == (int)CalculationRollUp.AutoRollUp ? await GetSoScore(request.SoGoalMappingRequests) : 0;
                _soDetails.Update(soDetails);
                await UnitOfWorkAsync.SaveChangesAsync();
            }
            if (request.Status == (int)SoStatus.Submit && soSettings.SoVisibilityTypeId != (int)EnumSoVisibilityType.None)
                await _notificationService.SoNotificationsToOwner(soDetails.SoDetailsId, request.SoName, request.SoTimeframeId, loggedInUserId, userToken, soSettings, request.SoGoalMappingRequests).ConfigureAwait(false);

            response.MessageList.Add("SoDetailsId", Constants.SoDetails);
            response.Entity = true;
            response.IsSuccess = true;
            response.Status = (int)HttpStatusCode.OK;
            return response;
        }
        public async Task<PayloadCustom<bool>> EditSoDetail(SoUpdateRequest request, long loggedInUserId, string userToken)
        {
            PayloadCustom<bool> response = new PayloadCustom<bool>() { Entity = false };
            SoSettings soSettings = await _soSettingsRepo.FirstOrDefaultAsync(x => x.IsActive);
            SoDetails soDetails = await _soDetails.FirstOrDefaultAsync(x => x.SoDetailsId == request.SoDetailsId);
            if (soDetails != null)
            {
                if (request.SoTimeframeId == 0 || request.SoTimeframeId != soDetails.SoTimeframeId)
                {
                    SoTimeframe timeFrame = await CreateOrUpdateTimeframe(request.TimeFrameStartDate, request.TimeFrameEndDate, loggedInUserId);
                    request.SoTimeframeId = timeFrame.SoTimeframeId;
                    await EditCreateNewTimeFrame(request, loggedInUserId).ConfigureAwait(false);
                }
                else
                {
                    await UpdateSoGoalMapping(request.SoGoalMappingRequests, loggedInUserId, request.SoDetailsId).ConfigureAwait(false);
                }
                if (request.SoGoalMappingRequests.Count == 0)
                {
                    request.Status = (int)SoStatus.Draft;
                    request.Score = 0;
                }
                else
                {
                    soDetails.Status = request.Status;
                    soDetails.Score = request.Status == (int)SoStatus.Draft ? 0 : soSettings.CalculationTechnique == (int)CalculationRollUp.AutoRollUp ? await GetSoScore(request.SoGoalMappingRequests) : request.Score;
                }
                soDetails.SoTimeframeId = request.SoTimeframeId;
                soDetails.SoName = request.SoName;
                soDetails.UpdatedOn = DateTime.UtcNow;
                soDetails.UpdatedBy = loggedInUserId;
                await UpdateSoPerspectiveMapping(request.SoPerspectiveMappingRequests, loggedInUserId, request.SoDetailsId).ConfigureAwait(false);
                _soDetails.Update(soDetails);
                await UnitOfWorkAsync.SaveChangesAsync();
                if (request.Status == (int)SoStatus.Submit && soSettings.SoVisibilityTypeId != (int)EnumSoVisibilityType.None)
                    await _notificationService.SoNotificationsToOwner(request.SoDetailsId, request.SoName, request.SoTimeframeId, loggedInUserId, userToken, soSettings, request.SoGoalMappingRequests).ConfigureAwait(false);
                response.MessageList.Add("SoDetailsId", Constants.SoDetailsUpdated);
                response.Entity = true;
                response.IsSuccess = true;
                response.Status = (int)HttpStatusCode.OK;
            }
            return response;
        }

        public async Task EditCreateNewTimeFrame(SoUpdateRequest request, long loginUserId)
        {
            List<long> empIds = new List<long>();
            List<long> objEmpIds = new List<long>();
            List<SoGoalMapping> details = await _soGoalMapping.GetQueryable().Where(x => x.SoDetailsId == request.SoDetailsId).ToListAsync();
            List<long> soObjecId = details.Where(x => x.GoalTypeId == (int)GoalType.GoalObjective).Select(x => x.GoalId).ToList();
            List<long> soKeyIds = details.Where(x => x.GoalTypeId == (int)GoalType.GoalKey).Select(x => x.GoalId).ToList();
            List<GoalObjective> objectives = await _goalObjectiveRepo.GetQueryable().Where(x => soObjecId.Contains(x.GoalObjectiveId)).ToListAsync();
            if (objectives.Count > 0)
            {
                objectives = objectives.Where(x => (x.StartDate.Date >= request.TimeFrameStartDate.Date && x.StartDate.Date <= request.TimeFrameEndDate.Date) || (x.EndDate.Date >= request.TimeFrameStartDate.Date && x.EndDate.Date <= request.TimeFrameEndDate.Date)
                || (x.StartDate.Date <= request.TimeFrameStartDate.Date && x.EndDate.Date >= request.TimeFrameStartDate.Date)
                || (x.StartDate.Date <= request.TimeFrameEndDate.Date && x.EndDate.Date >= request.TimeFrameEndDate.Date)).ToList();
            }
            List<GoalKey> keyResult = await _goalKeyRepo.GetQueryable().Where(x => soKeyIds.Contains(x.GoalKeyId)).ToListAsync();
            if (keyResult.Count > 0)
            {
                keyResult = keyResult.Where(x => (x.StartDate.GetValueOrDefault().Date >= request.TimeFrameStartDate.Date && x.StartDate.GetValueOrDefault().Date <= request.TimeFrameEndDate.Date) || (x.DueDate.Date >= request.TimeFrameStartDate.Date && x.DueDate.Date <= request.TimeFrameEndDate.Date)
                || (x.StartDate.GetValueOrDefault().Date <= request.TimeFrameStartDate.Date && x.DueDate.Date >= request.TimeFrameStartDate.Date)
                || (x.StartDate.GetValueOrDefault().Date <= request.TimeFrameEndDate.Date && x.DueDate.Date >= request.TimeFrameEndDate.Date)).ToList();
            }
            empIds.AddRange(details.Select(x => x.EmployeeId).ToList());
            objEmpIds.AddRange(objectives.Select(x => x.EmployeeId).ToList());
            objEmpIds.AddRange(keyResult.Select(x => (long)x.EmployeeId).ToList());
            List<long> finalEmpIds = empIds.Where(x => !objEmpIds.Contains(x)).ToList();
            await DeleteNotificationsUnlink(request.SoDetailsId, finalEmpIds).ConfigureAwait(false);
            await InsertSoGoalMapping(objectives, keyResult, details, loginUserId, request.SoDetailsId).ConfigureAwait(false);
        }

        public async Task<PayloadCustomList<GetSoPermission>> GetSoResponse(int timeFrameId, int pageIndex, int pageSize, long loginUserId, long soDetailsId)
        {
            List<GetSoResponse> soList = new List<GetSoResponse>();
            PayloadCustomList<GetSoPermission> result = await GetSoPermission(loginUserId);
            List<SoDetails> soDetails = new List<SoDetails>();
            if (result.Status == (int)HttpStatusCode.Forbidden)
            {
                result.Status = (int)HttpStatusCode.Forbidden;
                return result;
            }
            if (soDetailsId > 0)
            {
                soDetails = await _soDetails.GetQueryable().Where(x => x.IsActive && x.SoDetailsId == soDetailsId).ToListAsync();
                timeFrameId = soDetails.FirstOrDefault().SoTimeframeId;
            }
            else
                soDetails = await _soDetails.GetQueryable().Where(x => x.IsActive && x.SoTimeframeId == timeFrameId).OrderByDescending(x => x.SoDetailsId).ToListAsync();
            IEnumerable<long> soDetailsIds = soDetails.Select(x => x.SoDetailsId);
            List<SoPerspectiveMapping> perspectiveTagMapping = await _soPerspectiveMapping.GetQueryable().Where(x => x.IsActive && soDetailsIds.Contains(x.SoDetailsId)).ToListAsync();
            List<PerspectiveTag> perspectiveTags = await _perspectiveTagRepo.GetQueryable().ToListAsync();

            SoTimeframe timeFrameDetails = await _soTimeframe.FirstOrDefaultAsync(x => x.IsActive && x.SoTimeframeId == timeFrameId);
            List<OkrstatusMaster> statusCodeDetails = await _OkrStatusMasterRepo.GetQueryable().ToListAsync();
            if (soDetails.Count > 0)
            {
                foreach (SoDetails so in soDetails)
                {
                    int progressId = _commonService.GetProgressIdWithFormula(timeFrameDetails.EndDate, timeFrameDetails.StartDate, timeFrameDetails.EndDate, so.Score, Constants.Zero);
                    List<SoPerspectiveMapping> perspectiveDetails = perspectiveTagMapping.Where(x => x.SoDetailsId == so.SoDetailsId).ToList();
                    soList.Add(new GetSoResponse
                    {
                        SoDetailsId = so.SoDetailsId,
                        SoTimeframeId = so.SoTimeframeId,
                        SoName = so.SoName,
                        Score = so.Score,
                        Status = so.Status,
                        Progress = progressId,
                        ProgressCode = statusCodeDetails.Count == 0 ? "" : statusCodeDetails.FirstOrDefault(x => x.Id == progressId).Color,
                        PerspectiveTags = PerspectiveTags(perspectiveDetails, perspectiveTags)
                    });
                }
                int totalRecords = soList.Count;
                int totalPages = (int)Math.Floor((float)totalRecords / pageSize);
                totalPages = totalPages + (totalRecords % pageSize == 0 ? 0 : 1);
                pageSize = pageSize < 0 ? 5 : pageSize;
                pageIndex = pageIndex < 0 ? 1 : pageIndex;
                pageIndex = pageIndex > totalPages ? totalPages : pageIndex;

                result.PaggingInfo = new PageResults<GetSoPermission>
                {
                    PageIndex = pageIndex,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    TotalPages = totalPages
                };
                List<GetSoResponse> SoGetList = soList.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
                result.Entity.SoResponses = SoGetList;
            }
            return result;
        }

        public async Task<PayloadCustom<bool>> DeleteSoDetail(long soDetailsId, long loggedInUserId)
        {
            PayloadCustom<bool> payload = new PayloadCustom<bool>() { Entity = false };
            SoDetails soDetail = await _soDetails.FirstOrDefaultAsync(x => x.IsActive && x.SoDetailsId == soDetailsId);
            if (soDetail != null)
            {
                soDetail.IsActive = false;
                soDetail.UpdatedBy = loggedInUserId;
                soDetail.UpdatedOn = DateTime.UtcNow;
                _soDetails.Update(soDetail);
                await UnitOfWorkAsync.SaveChangesAsync();
                await DeleteSoPerspective(soDetailsId, loggedInUserId).ConfigureAwait(false);
                await DeleteSoGoal(soDetailsId, loggedInUserId).ConfigureAwait(false);
                await DeleteNotifications(soDetailsId).ConfigureAwait(false);
                payload.Entity = true;
                payload.IsSuccess = true;
                payload.MessageList.Add("soDetailsId", Constants.SoDetailsDeleted);
                payload.Status = (int)HttpStatusCode.OK;

            }
            return payload;
        }

        public async Task<PayloadCustom<bool>> DeleteTimeFrame(long soTimeframeId, long loggedInUserId)
        {
            PayloadCustom<bool> payload = new PayloadCustom<bool>() { Entity = false };
            SoTimeframe soTimeframe = await _soTimeframe.FirstOrDefaultAsync(x => x.IsActive && x.SoTimeframeId == soTimeframeId);
            if (soTimeframe != null)
            {
                soTimeframe.IsActive = false;
                soTimeframe.UpdatedBy = loggedInUserId;
                soTimeframe.UpdatedOn = DateTime.UtcNow;
                _soTimeframe.Update(soTimeframe);
                await UnitOfWorkAsync.SaveChangesAsync();

                List<SoDetails> soDetailsIds = await _soDetails.GetQueryable().Where(x => x.SoTimeframeId == soTimeframeId).ToListAsync();
                foreach (SoDetails soDetail in soDetailsIds)
                {
                    soDetail.IsActive = false;
                    soDetail.UpdatedBy = loggedInUserId;
                    soDetail.UpdatedOn = DateTime.UtcNow;
                    _soDetails.Update(soDetail);
                    await UnitOfWorkAsync.SaveChangesAsync();
                    await DeleteSoPerspective(soDetail.SoDetailsId, loggedInUserId).ConfigureAwait(false);
                    await DeleteSoGoal(soDetail.SoDetailsId, loggedInUserId).ConfigureAwait(false);
                    await DeleteNotifications(soDetail.SoDetailsId).ConfigureAwait(false);
                }
                payload.Entity = true;
                payload.IsSuccess = true;
                payload.MessageList.Add("soDetailsId", Constants.SoTimeFrameDeleted);
                payload.Status = (int)HttpStatusCode.OK;

            }
            return payload;
        }



        public async Task<List<SOLinkedOkrResponse>> SearchLinkedOkrs(SoLinkedRequest request)
        {
            List<SOLinkedOkrResponse> SolinkedOkr = new List<SOLinkedOkrResponse>();
            List<GoalObjective> objectiveDetails = await _goalObjectiveRepo.GetQueryable().Where(x => x.EmployeeId == request.EmployeeId && x.ObjectiveCycleId == request.CycleId
            && x.GoalStatusId != (int)GoalStatus.Archived && x.IsActive && !x.IsDefaultGoalObjective).ToListAsync();
            List<GoalObjective> filterObjectives = objectiveDetails.Where(x => x.GoalStatusId == (int)GoalStatus.Public).ToList();
            filterObjectives.AddRange(objectiveDetails.Where(x => x.GoalStatusId == (int)GoalStatus.Draft && x.ImportedId == 0 && x.ImportedType == 0).ToList());
            objectiveDetails = filterObjectives.OrderByDescending(x => x.GoalObjectiveId).ToList();
            List<long> parentObjIds = objectiveDetails.Select(x => x.ImportedId).ToList();
            List<GoalObjective> parentObjectives = await _goalObjectiveRepo.GetQueryable().Where(x => parentObjIds.Contains(x.GoalObjectiveId)).ToListAsync();
            List<GoalObjective> objectives = objectiveDetails.Where(x => (x.StartDate.Date >= request.SoStartDate.Date && x.StartDate.Date <= request.SoEndDate.Date) || (x.EndDate.Date >= request.SoStartDate.Date && x.EndDate.Date <= request.SoEndDate.Date)
                  || (x.StartDate.Date <= request.SoStartDate.Date && x.EndDate.Date >= request.SoStartDate.Date)
                   || (x.StartDate.Date <= request.SoEndDate.Date && x.EndDate.Date >= request.SoEndDate.Date)).ToList();
            IEnumerable<long> empIds = objectives.Select(x => x.EmployeeId);
            List<long> goalObjectiveIds = objectives.Select(x => x.GoalObjectiveId).ToList();
            List<GoalKey> allKeyResults = await _goalKeyRepo.GetQueryable().Where(x => goalObjectiveIds.Contains(x.GoalObjectiveId) && x.IsActive == true).ToListAsync();
            List<long?> parentKeyIds = allKeyResults.Select(x => x.ImportedId).ToList();
            List<GoalKey> parent = await _goalKeyRepo.GetQueryable().Where(x => parentKeyIds.Contains(x.GoalKeyId)).ToListAsync();
            List<Teams> teams = await _teamRepo.GetQueryable().Where(x => x.IsActive).ToListAsync();
            List<SoGoalMapping> soGoalDetails = await _soGoalMapping.GetQueryable().Where(x => x.IsActive).ToListAsync();
            List<TeamCycleDetails> cycleDetails = await _teamCycleDetailsRepo.GetQueryable().Where(x => x.IsActive).ToListAsync();
            TeamCycleDetails teamCycleDetails = cycleDetails.FirstOrDefault(x => x.TeamCycleDetailId == request.CycleId);
            List<Employees> empResponse = await _employeeRepo.GetQueryable().Where(x => empIds.Contains(x.EmployeeId)).ToListAsync();
            List<CycleSymbols> cycleSymbols = await _cycleSymbolsRepo.GetQueryable().ToListAsync();
            if (objectives.Count > 0)
            {
                foreach (GoalObjective obj in objectives)
                {
                    Employees empDetails = empResponse.FirstOrDefault(x => x.EmployeeId == obj.EmployeeId);
                    List<SOLinkedKrResponse> SoKrLinked = new List<SOLinkedKrResponse>();
                    List<GoalKey> keyResults = allKeyResults.Where(x => x.GoalObjectiveId == obj.GoalObjectiveId).ToList();
                    Teams teamDetails = teams.FirstOrDefault(x => x.TeamId == obj.TeamId);
                    foreach (GoalKey key in keyResults)
                    {
                        SoKrLinked.Add(new SOLinkedKrResponse
                        {
                            GoalkeyId = key.GoalKeyId,
                            KeyDescription = key.KeyDescription,
                            MetricId = key.MetricId ?? 0,
                            CurrencyCode = key.CurrencyCode,
                            CurrencyId = key.CurrencyId ?? 0,
                            ObjectiveCycleId = key.CycleId ?? 0,
                            EmployeeId = key.EmployeeId ?? 0,
                            Score = _commonService.KeySourceRoundOff(key.Score),
                            TeamId = key.TeamId ?? 0,
                            TeamName = teamDetails == null ? "" : teamDetails.TeamName,
                            TeamLogo = teamDetails == null ? "" : teamDetails.LogoImagePath,
                            ColorCode = teamDetails == null ? "" : teamDetails.Colorcode,
                            BackGroundColorCode = teamDetails == null ? "" : teamDetails.BackGroundColorCode,
                            KrWeight = key.WeightId,
                            DueDate = key.DueDate,
                            StartValue = key.StartValue ?? 0,
                            CurrentValue = key.CurrentValue ?? 0,
                            TargetValue = key.TargetValue ?? 0,
                            ParentTeamDetail = key.ImportedId > 0 ? _commonService.ParentTeamDetailsImportOkr((int)GoalType.GoalKey, key.ImportedId ?? 0, teams, key.TeamId ?? 0, parent, parentObjectives) : null,
                            Progress = _commonService.GetProgressIdWithFormula(key.DueDate, teamCycleDetails.CycleStartDate, teamCycleDetails.CycleEndDate, key.Score, Constants.Zero),
                            IsKrLinked = soGoalDetails.Any(x => x.GoalId == key.GoalKeyId && x.GoalId == (int)GoalType.GoalKey),
                            FirstName = empDetails == null ? "" : empDetails.FirstName,
                            LastName = empDetails == null ? "" : empDetails.LastName,
                            ImagePath = empDetails == null ? "" : empDetails.ImagePath,
                            EmailId = empDetails == null ? "" : empDetails.EmailId,
                            Name = empDetails == null ? "" : empDetails.FirstName + " " + empDetails.LastName,
                            DueCycle = GetDueCycle(cycleDetails, cycleSymbols, obj),
                            GoalStatusId = (int)key.GoalStatusId,
                        });
                    }

                    SolinkedOkr.Add(new SOLinkedOkrResponse
                    {
                        GoalObjectiveId = obj.GoalObjectiveId,
                        ObjectiveCycleId = obj.ObjectiveCycleId,
                        ObjectiveName = obj.ObjectiveName,
                        EmployeeId = obj.EmployeeId,
                        Score = _commonService.KeySourceRoundOff(obj.Score),
                        TeamId = obj.TeamId,
                        TeamName = teamDetails == null ? "" : teamDetails.TeamName,
                        TeamLogo = teamDetails == null ? "" : teamDetails.LogoImagePath,
                        ColorCode = teamDetails == null ? "" : teamDetails.Colorcode,
                        BackGroundColorCode = teamDetails == null ? "" : teamDetails.BackGroundColorCode,
                        LinkedKrResponses = SoKrLinked,
                        Year = obj.Year,
                        GoalNatureId = obj.GoalNatureId,
                        DueDate = obj.EndDate,
                        ParentTeamDetail = obj.ImportedId > 0 ? _commonService.ParentTeamDetailsImportOkr((int)GoalType.GoalObjective, obj.ImportedId, teams, obj.TeamId, parent, parentObjectives) : null,
                        Progress = _commonService.GetProgressIdWithFormula(obj.EndDate, teamCycleDetails.CycleStartDate, teamCycleDetails.CycleEndDate, obj.Score, Constants.Zero),
                        IsOkrLinked = soGoalDetails.Any(x => x.GoalId == obj.GoalObjectiveId && x.GoalId == (int)GoalType.GoalObjective),
                        FirstName = empDetails == null ? "" : empDetails.FirstName,
                        LastName = empDetails == null ? "" : empDetails.LastName,
                        ImagePath = empDetails == null ? "" : empDetails.ImagePath,
                        EmailId = empDetails == null ? "" : empDetails.EmailId,
                        Name = empDetails == null ? "" : empDetails.FirstName + " " + empDetails.LastName,
                        DueCycle = GetDueCycle(cycleDetails, cycleSymbols, obj),
                        GoalStatusId = obj.GoalStatusId
                    });

                }
            }
            return SolinkedOkr;
        }


        public async Task<GetSoLinked> GetLinkedOKrs(long soDetailsId)
        {
            List<GetSoOkrLinked> SolinkedOkr = new List<GetSoOkrLinked>();
            List<GetSoOkrLinked> SoLinkedGoalKr = new List<GetSoOkrLinked>();
            List<SoGoalMapping> soDetails = await _soGoalMapping.GetQueryable().Where(x => x.IsActive && x.SoDetailsId == soDetailsId).ToListAsync();
            List<long> objectiveIds = soDetails.Where(x => x.GoalTypeId == (int)GoalType.GoalObjective).Select(x => x.GoalId).ToList();
            List<long> krIds = soDetails.Where(x => x.GoalTypeId == (int)GoalType.GoalKey).Select(x => x.GoalId).ToList();
            List<GoalObjective> objectives = await _goalObjectiveRepo.GetQueryable().Where(x => objectiveIds.Contains(x.GoalObjectiveId) && x.IsActive).ToListAsync();
            List<long> empIds = objectives.Select(x => x.EmployeeId).ToList();
            List<GoalKey> goalDetails = await _goalKeyRepo.GetQueryable().Where(x => krIds.Contains(x.GoalKeyId) && x.IsActive == true).ToListAsync();
            List<GoalObjective> parentGoalObjectives = await _goalObjectiveRepo.GetQueryable().Where(x => goalDetails.Select(x => x.GoalObjectiveId).Contains(x.GoalObjectiveId) && x.IsActive).ToListAsync();
            empIds.AddRange(parentGoalObjectives.Select(x => x.EmployeeId).ToList());
            List<GoalKey> parentKeyDetails = await _goalKeyRepo.GetQueryable().Where(x => parentGoalObjectives.Select(x => x.GoalObjectiveId).Contains(x.GoalObjectiveId) && x.IsActive == true).ToListAsync();
            List<long> parentObjIds = objectives.Select(x => x.ImportedId).ToList();
            parentObjIds.AddRange(parentGoalObjectives.Select(x => x.ImportedId).ToList());
            List<GoalObjective> parentObjectives = await _goalObjectiveRepo.GetQueryable().Where(x => parentObjIds.Contains(x.GoalObjectiveId)).ToListAsync();
            List<long> objectKr = objectives.Select(x => x.GoalObjectiveId).ToList();
            List<GoalKey> krDetails = await _goalKeyRepo.GetQueryable().Where(x => objectKr.Contains(x.GoalObjectiveId) && x.IsActive == true).ToListAsync();
            List<long?> parentKeyIds = krDetails.Select(x => x.ImportedId).ToList();
            parentKeyIds.AddRange(parentKeyDetails.Select(x => x.ImportedId).ToList());
            List<GoalKey> parent = await _goalKeyRepo.GetQueryable().Where(x => parentKeyIds.Contains(x.GoalKeyId)).ToListAsync();
            List<Teams> teams = await _teamRepo.GetQueryable().Where(x => x.IsActive).ToListAsync();
            List<TeamCycleDetails> teamCycleDetails = await _teamCycleDetailsRepo.GetQueryable().Where(x => x.IsActive).ToListAsync();
            List<CycleSymbols> cycleSymbols = await _cycleSymbolsRepo.GetQueryable().ToListAsync();
            List<Employees> empResponse = await _employeeRepo.GetQueryable().Where(x => empIds.Contains(x.EmployeeId)).ToListAsync();
            if (objectives.Count > 0)
            {
                foreach (GoalObjective obj in objectives)
                {
                    Employees empDetails = empResponse.FirstOrDefault(x => x.EmployeeId == obj.EmployeeId);
                    List<GetSoKrLinked> SoKrLinked = new List<GetSoKrLinked>();
                    TeamCycleDetails cycleDetails = teamCycleDetails.FirstOrDefault(x => x.TeamCycleDetailId == obj.ObjectiveCycleId);
                    List<GoalKey> keyResults = krDetails.Where(x => x.GoalObjectiveId == obj.GoalObjectiveId).ToList();
                    Teams teamDetails = teams.FirstOrDefault(x => x.TeamId == obj.TeamId);
                    foreach (GoalKey key in keyResults)
                    {
                        SoKrLinked.Add(new GetSoKrLinked
                        {
                            GoalkeyId = key.GoalKeyId,
                            KeyDescription = key.KeyDescription,
                            MetricId = key.MetricId ?? 0,
                            CurrencyCode = key.CurrencyCode,
                            CurrencyId = key.CurrencyId ?? 0,
                            ObjectiveCycleId = key.CycleId ?? 0,
                            EmployeeId = key.EmployeeId ?? 0,
                            Score = _commonService.KeySourceRoundOff(key.Score),
                            TeamId = key.TeamId ?? 0,
                            TeamName = teamDetails == null ? "" : teamDetails.TeamName,
                            TeamLogo = teamDetails == null ? "" : teamDetails.LogoImagePath,
                            ColorCode = teamDetails == null ? "" : teamDetails.Colorcode,
                            BackGroundColorCode = teamDetails == null ? "" : teamDetails.BackGroundColorCode,
                            KrWeight = key.WeightId,
                            DueDate = key.DueDate,
                            StartValue = key.StartValue ?? 0,
                            CurrentValue = key.CurrentValue ?? 0,
                            TargetValue = key.TargetValue ?? 0,
                            ParentTeamDetail = key.ImportedId > 0 ? _commonService.ParentTeamDetailsImportOkr((int)GoalType.GoalKey, key.ImportedId ?? 0, teams, key.TeamId ?? 0, parent, parentObjectives) : null,
                            Progress = _commonService.GetProgressIdWithFormula(key.DueDate, cycleDetails.CycleStartDate, cycleDetails.CycleEndDate, key.Score, Constants.Zero),
                            DueCycle = GetDueCycle(teamCycleDetails, cycleSymbols, obj),
                            IsSelected = true,
                            FirstName = empDetails == null ? "" : empDetails.FirstName,
                            LastName = empDetails == null ? "" : empDetails.LastName,
                            ImagePath = empDetails == null ? "" : empDetails.ImagePath,
                            EmailId = empDetails == null ? "" : empDetails.EmailId,
                            Name = empDetails == null ? "" : empDetails.FirstName + " " + empDetails.LastName,
                            GoalStatusId = (int)key.GoalStatusId

                        });
                    }

                    SolinkedOkr.Add(new GetSoOkrLinked
                    {
                        GoalObjectiveId = obj.GoalObjectiveId,
                        ObjectiveCycleId = obj.ObjectiveCycleId,
                        ObjectiveName = obj.ObjectiveName,
                        EmployeeId = obj.EmployeeId,
                        Score = _commonService.KeySourceRoundOff(obj.Score),
                        TeamId = obj.TeamId,
                        TeamName = teamDetails == null ? "" : teamDetails.TeamName,
                        TeamLogo = teamDetails == null ? "" : teamDetails.LogoImagePath,
                        ColorCode = teamDetails == null ? "" : teamDetails.Colorcode,
                        BackGroundColorCode = teamDetails == null ? "" : teamDetails.BackGroundColorCode,
                        LinkedKrResponses = SoKrLinked,
                        Year = obj.Year,
                        GoalNatureId = obj.GoalNatureId,
                        DueDate = obj.EndDate,
                        ParentTeamDetail = obj.ImportedId > 0 ? _commonService.ParentTeamDetailsImportOkr((int)GoalType.GoalObjective, obj.ImportedId, teams, obj.TeamId, parent, parentObjectives) : null,
                        Progress = _commonService.GetProgressIdWithFormula(obj.EndDate, cycleDetails.CycleStartDate, cycleDetails.CycleEndDate, obj.Score, Constants.Zero),
                        DueCycle = GetDueCycle(teamCycleDetails, cycleSymbols, obj),
                        FirstName = empDetails == null ? "" : empDetails.FirstName,
                        LastName = empDetails == null ? "" : empDetails.LastName,
                        ImagePath = empDetails == null ? "" : empDetails.ImagePath,
                        EmailId = empDetails == null ? "" : empDetails.EmailId,
                        Name = empDetails == null ? "" : empDetails.FirstName + " " + empDetails.LastName,
                        GoalStatusId = obj.GoalStatusId
                    });
                }
            }

            if (parentGoalObjectives.Count > 0)
            {
                foreach (GoalObjective obj in parentGoalObjectives)
                {
                    Employees empDetails = empResponse.FirstOrDefault(x => x.EmployeeId == obj.EmployeeId);
                    TeamCycleDetails cycleDetails = teamCycleDetails.FirstOrDefault(x => x.TeamCycleDetailId == obj.ObjectiveCycleId);
                    List<GetSoKrLinked> getSoKrs = new List<GetSoKrLinked>();
                    List<GoalKey> goals = parentKeyDetails.Where(x => x.GoalObjectiveId == obj.GoalObjectiveId).ToList();
                    Teams teamDetails = teams.FirstOrDefault(x => x.TeamId == obj.TeamId);
                    foreach (GoalKey key in goals)
                    {

                        getSoKrs.Add(new GetSoKrLinked
                        {
                            GoalkeyId = key.GoalKeyId,
                            KeyDescription = key.KeyDescription,
                            MetricId = key.MetricId ?? 0,
                            CurrencyCode = key.CurrencyCode,
                            CurrencyId = key.CurrencyId ?? 0,
                            ObjectiveCycleId = key.CycleId ?? 0,
                            EmployeeId = key.EmployeeId ?? 0,
                            Score = _commonService.KeySourceRoundOff(key.Score),
                            TeamId = key.TeamId ?? 0,
                            TeamName = teamDetails == null ? "" : teamDetails.TeamName,
                            TeamLogo = teamDetails == null ? "" : teamDetails.LogoImagePath,
                            ColorCode = teamDetails == null ? "" : teamDetails.Colorcode,
                            BackGroundColorCode = teamDetails == null ? "" : teamDetails.BackGroundColorCode,
                            KrWeight = key.WeightId,
                            DueDate = key.DueDate,
                            StartValue = key.StartValue ?? 0,
                            CurrentValue = key.CurrentValue ?? 0,
                            TargetValue = key.TargetValue ?? 0,
                            ParentTeamDetail = key.ImportedId > 0 ? _commonService.ParentTeamDetailsImportOkr((int)GoalType.GoalKey, key.ImportedId ?? 0, teams, key.TeamId ?? 0, parent, new List<GoalObjective>()) : null,
                            Progress = _commonService.GetProgressIdWithFormula(key.DueDate, cycleDetails.CycleStartDate, cycleDetails.CycleEndDate, key.Score, Constants.Zero),
                            DueCycle = GetKrDueCycle(teamCycleDetails, cycleSymbols, key),
                            IsSelected = krIds.Contains(key.GoalKeyId),
                            FirstName = empDetails == null ? "" : empDetails.FirstName,
                            LastName = empDetails == null ? "" : empDetails.LastName,
                            ImagePath = empDetails == null ? "" : empDetails.ImagePath,
                            EmailId = empDetails == null ? "" : empDetails.EmailId,
                            Name = empDetails == null ? "" : empDetails.FirstName + " " + empDetails.LastName,
                            GoalStatusId = (int)key.GoalStatusId
                        });
                    }

                    SoLinkedGoalKr.Add(new GetSoOkrLinked
                    {
                        GoalObjectiveId = obj.GoalObjectiveId,
                        ObjectiveCycleId = obj.ObjectiveCycleId,
                        ObjectiveName = obj.ObjectiveName,
                        EmployeeId = obj.EmployeeId,
                        Score = _commonService.KeySourceRoundOff(obj.Score),
                        TeamId = obj.TeamId,
                        TeamName = teamDetails == null ? "" : teamDetails.TeamName,
                        TeamLogo = teamDetails == null ? "" : teamDetails.LogoImagePath,
                        ColorCode = teamDetails == null ? "" : teamDetails.Colorcode,
                        BackGroundColorCode = teamDetails == null ? "" : teamDetails.BackGroundColorCode,
                        LinkedKrResponses = getSoKrs,
                        Year = obj.Year,
                        GoalNatureId = obj.GoalNatureId,
                        DueDate = obj.EndDate,
                        ParentTeamDetail = obj.ImportedId > 0 ? _commonService.ParentTeamDetailsImportOkr((int)GoalType.GoalObjective, obj.ImportedId, teams, obj.TeamId, parent, parentObjectives) : null,
                        Progress = _commonService.GetProgressIdWithFormula(obj.EndDate, cycleDetails.CycleStartDate, cycleDetails.CycleEndDate, obj.Score, Constants.Zero),
                        DueCycle = GetDueCycle(teamCycleDetails, cycleSymbols, obj),
                        FirstName = empDetails == null ? "" : empDetails.FirstName,
                        LastName = empDetails == null ? "" : empDetails.LastName,
                        ImagePath = empDetails == null ? "" : empDetails.ImagePath,
                        EmailId = empDetails == null ? "" : empDetails.EmailId,
                        Name = empDetails == null ? "" : empDetails.FirstName + " " + empDetails.LastName,
                        GoalStatusId = obj.GoalStatusId
                    });
                }
            }

            GetSoLinked getSoLinked = new GetSoLinked
            {
                GetSoOkr = SolinkedOkr,
                LinkedIndividualKrResponses = SoLinkedGoalKr

            };
            return getSoLinked;
        }

        public async Task<bool> UpdateScoreManual(long soDetailsId, decimal score, long loginUserId)
        {
            bool result = false;
            SoDetails soDetails = await _soDetails.FirstOrDefaultAsync(x => x.IsActive && x.SoDetailsId == soDetailsId);
            if (soDetails != null)
            {
                soDetails.Score = score;
                soDetails.UpdatedOn = DateTime.UtcNow;
                soDetails.UpdatedBy = loginUserId;
                _soDetails.Update(soDetails);
                await UnitOfWorkAsync.SaveChangesAsync();
                result = true;
            }
            return result;
        }

        public async Task UpdateSoScoreAfterUpdatingKr(long sodetailsId)
        {
            List<decimal> scores = new List<decimal>();
            List<SoGoalMapping> details = await _soGoalMapping.GetQueryable().Where(x => x.IsActive && x.SoDetailsId == sodetailsId).ToListAsync();
            SoDetails updateSoScore = await _soDetails.FirstOrDefaultAsync(x => x.SoDetailsId == sodetailsId);
            SoSettings soSettings = await _soSettingsRepo.FirstOrDefaultAsync(x => x.IsActive);
            if (soSettings.CalculationTechnique == (int)CalculationRollUp.AutoRollUp)
            {
                if (details.Count > 0 && updateSoScore.Status != (int)SoStatus.Draft)
                {
                    List<long> objectiveIds = details.Where(x => x.GoalTypeId == (int)GoalType.GoalObjective).Select(x => x.GoalId).ToList();
                    List<long> goalKeyIds = details.Where(x => x.GoalTypeId == (int)GoalType.GoalKey).Select(x => x.GoalId).ToList();
                    List<decimal> objectives = await _goalObjectiveRepo.GetQueryable().Where(x => objectiveIds.Contains(x.GoalObjectiveId) && x.IsActive && x.GoalStatusId == (int)GoalStatus.Public).Select(x => x.Score).ToListAsync();
                    List<decimal> goalkeys = await _goalKeyRepo.GetQueryable().Where(x => goalKeyIds.Contains(x.GoalKeyId) && x.IsActive == true && x.GoalStatusId == (int)GoalStatus.Public).Select(x => x.Score).ToListAsync();
                    scores.AddRange(objectives);
                    scores.AddRange(goalkeys);
                    decimal averageScore = scores.Count == 0 ? 0 : scores.Average();
                    decimal roundOffScore = _commonService.KeySourceRoundOff(averageScore);
                    updateSoScore.Score = roundOffScore;
                    _soDetails.Update(updateSoScore);
                    await UnitOfWorkAsync.SaveChangesAsync();
                }
                else
                {
                    updateSoScore.Score = 0;
                    updateSoScore.Status = (int)SoStatus.Draft;
                    _soDetails.Update(updateSoScore);
                    await UnitOfWorkAsync.SaveChangesAsync();
                }
            }
            else if (soSettings.CalculationTechnique == (int)CalculationRollUp.Manual && details.Count == 0)
            {
                updateSoScore.Score = 0;
                updateSoScore.Status = (int)SoStatus.Draft;
                _soDetails.Update(updateSoScore);
                await UnitOfWorkAsync.SaveChangesAsync();
            }

        }

        public async Task<PayloadCustom<bool>> EditTimeFrame(EditTimeFrameRequest request, UserIdentity userIdentity)
        {
            PayloadCustom<bool> payload = new PayloadCustom<bool> { Entity = false };
            SoSettings soSettings = await _soSettingsRepo.FirstOrDefaultAsync(x => x.IsActive);
            SoTimeframe soTimeframe = await _soTimeframe.GetQueryable().FirstOrDefaultAsync(x => x.StartDate.Date == request.TimeFrameStartDate.Date && x.EndDate.Date == request.TimeFrameEndDate.Date && x.IsActive);
            if (soTimeframe != null)
            {
                payload.IsSuccess = false;
                payload.Status = (int)HttpStatusCode.OK;
                payload.Entity = false;
                return payload;
            }
            SoTimeframe timeFrame = await TimeFrameUpdate(request.TimeFrameStartDate, request.TimeFrameEndDate, request.SoTimeframeId, userIdentity.EmployeeId);
            int newTimeFrameId = timeFrame.SoTimeframeId;
            List<SoDetails> soDetails = await _soDetails.GetQueryable().Where(x => x.IsActive && x.SoTimeframeId == request.SoTimeframeId).ToListAsync();
            List<SoGoalMapping> soGoalMapping = await _soGoalMapping.GetQueryable().Where(x => soDetails.Select(x => x.SoDetailsId).Contains(x.SoDetailsId) && x.IsActive).ToListAsync();
            List<long> objectivesIds = soGoalMapping.Where(x => x.GoalTypeId == (int)GoalType.GoalObjective).Select(x => x.GoalId).ToList();
            List<long> keyIds = soGoalMapping.Where(x => x.GoalTypeId == (int)GoalType.GoalKey).Select(x => x.GoalId).ToList();
            List<GoalObjective> objectiveDetails = await _goalObjectiveRepo.GetQueryable().Where(x => objectivesIds.Contains(x.GoalObjectiveId)).ToListAsync();
            List<GoalKey> keyDetails = await _goalKeyRepo.GetQueryable().Where(x => keyIds.Contains(x.GoalKeyId)).ToListAsync();
            foreach (SoDetails item in soDetails)
            {
                List<long> empIds = new List<long>();
                List<long> objEmpIds = new List<long>();
                List<SoGoalMapping> details = soGoalMapping.Where(x => x.SoDetailsId == item.SoDetailsId).ToList();
                List<long> soObjecId = details.Where(x => x.GoalTypeId == (int)GoalType.GoalObjective).Select(x => x.GoalId).ToList();
                List<long> soKeyIds = details.Where(x => x.GoalTypeId == (int)GoalType.GoalKey).Select(x => x.GoalId).ToList();
                List<GoalObjective> objectives = objectiveDetails.Where(x => (soObjecId.Contains(x.GoalObjectiveId))).ToList();
                if (objectives.Count > 0)
                    objectives = objectives.Where(x => (x.StartDate.Date >= request.TimeFrameStartDate.Date && x.StartDate.Date <= request.TimeFrameEndDate.Date) || (x.EndDate.Date >= request.TimeFrameStartDate.Date && x.EndDate.Date <= request.TimeFrameEndDate.Date)
                  || (x.StartDate.Date <= request.TimeFrameStartDate.Date && x.EndDate.Date >= request.TimeFrameStartDate.Date)
                   || (x.StartDate.Date <= request.TimeFrameEndDate.Date && x.EndDate.Date >= request.TimeFrameEndDate.Date)).ToList();
                List<GoalKey> keyResult = keyDetails.Where(x => soKeyIds.Contains(x.GoalKeyId)).ToList();
                if (keyResult.Count > 0)
                    keyResult = keyResult.Where(x => (x.StartDate.GetValueOrDefault().Date >= request.TimeFrameStartDate.Date && x.StartDate.GetValueOrDefault().Date <= request.TimeFrameEndDate.Date) || (x.DueDate.Date >= request.TimeFrameStartDate.Date && x.DueDate.Date <= request.TimeFrameEndDate.Date)
                  || (x.StartDate.GetValueOrDefault().Date <= request.TimeFrameStartDate.Date && x.DueDate.Date >= request.TimeFrameStartDate.Date)
                   || (x.StartDate.GetValueOrDefault().Date <= request.TimeFrameEndDate.Date && x.DueDate.Date >= request.TimeFrameEndDate.Date)).ToList();
                empIds.AddRange(details.Select(x => x.EmployeeId).ToList());
                objEmpIds.AddRange(objectives.Select(x => x.EmployeeId).ToList());
                objEmpIds.AddRange(keyResult.Select(x => (long)x.EmployeeId).ToList());
                List<long> finalEmpIds = empIds.Where(x => !objEmpIds.Contains(x)).ToList();
                await DeleteNotificationsUnlink(item.SoDetailsId, finalEmpIds).ConfigureAwait(false);
                await InsertSoGoalMapping(objectives, keyResult, details, userIdentity.EmployeeId, item.SoDetailsId).ConfigureAwait(false);
                if (objectives.Count == 0 && keyResult.Count == 0)
                {
                    item.Status = (int)SoStatus.Draft;
                    item.Score = 0;
                }
                if ((objectives.Count > 0 || keyResult.Count > 0) && soSettings.CalculationTechnique == (int)CalculationRollUp.AutoRollUp)
                {
                    item.Score = UpdateScoreEditTimeFrame(objectives, keyResult);
                }
                item.SoTimeframeId = newTimeFrameId;
                item.UpdatedOn = DateTime.UtcNow;
                item.UpdatedBy = userIdentity.EmployeeId;
                _soDetails.Update(item);
                payload.Entity = true;
            }
            await UnitOfWorkAsync.SaveChangesAsync();
            return payload;
        }

        public async Task<bool> IsSoVisible(long loginUserId)
        {
            bool isSoVisible = false;
            SoSettings soSettings = await _soSettingsRepo.FirstOrDefaultAsync(x => x.IsActive);
            List<SoUserSettings> soUserSettings = await _soUserSettingsRepo.GetQueryable().Where(x => x.IsActive).ToListAsync();
            List<long> soUserSoVisibility = soUserSettings.Where(x => x.SettingType == (int)SoUserSettingType.SoVisibilityType).Select(x => x.EmployeeId).ToList();
            soUserSoVisibility.Add(soSettings.SoCreatorEmployeeId);
            if (soSettings.IsSoFeatureAvailable)
            {
                if (loginUserId == soSettings.SoCreatorEmployeeId || soSettings.SoVisibilityTypeId == (int)EnumSoVisibilityType.AllUsers)
                {
                    isSoVisible = true;
                }
                else if (soSettings.SoVisibilityTypeId == (int)EnumSoVisibilityType.None)
                {
                    if (loginUserId != soSettings.SoCreatorEmployeeId)
                    {
                        isSoVisible = false;
                    }
                    else
                    {
                        isSoVisible = true;
                    }

                }
                else if (soSettings.SoVisibilityTypeId == (int)EnumSoVisibilityType.SpecificUsers)
                {
                    if (!soUserSoVisibility.Contains(loginUserId))
                    {
                        isSoVisible = false;
                    }
                    else
                    {
                        isSoVisible = true;
                    }
                }
            }
            return isSoVisible;
        }

        #region Private

        private string GetDueCycle(List<TeamCycleDetails> cycleDetails, List<CycleSymbols> cycleSymbols, GoalObjective obj)
        {
            TeamCycleDetails details = cycleDetails.FirstOrDefault(x => x.TeamCycleDetailId == obj.ObjectiveCycleId);
            string symbols = cycleSymbols.FirstOrDefault(x => x.CycleSymbolId == details.CycleSymbolId).SymbolName;
            return symbols + ", " + obj.Year;

        }

        private string GetKrDueCycle(List<TeamCycleDetails> cycleDetails, List<CycleSymbols> cycleSymbols, GoalKey key)
        {
            TeamCycleDetails details = cycleDetails.FirstOrDefault(x => x.TeamCycleDetailId == key.CycleId);
            string symbols = cycleSymbols.FirstOrDefault(x => x.CycleSymbolId == details.CycleSymbolId).SymbolName;
            return symbols + ", " + details.CycleYear;

        }

        private async Task<SoDetails> AddSoDetails(SoCreationPageRequest request, long loggedInUserId, SoSettings soSettings)
        {
            SoDetails dbSoDetails = new SoDetails
            {
                IsActive = true,
                CreatedOn = DateTime.UtcNow,
                SoTimeframeId = request.SoTimeframeId,
                SoName = request.SoName,
                Status = request.Status,
                CreatedBy = loggedInUserId,
                Score = 0
            };
            await _soDetails.AddAsync(dbSoDetails);
            await UnitOfWorkAsync.SaveChangesAsync();
            return dbSoDetails;
        }

        private async Task AddSoPerspectiveMapping(List<SoPerspectiveMappingRequest> soPerspectives, long loggedInUserId, long soDetailsId)
        {
            foreach (SoPerspectiveMappingRequest soPerspective in soPerspectives)
            {
                SoPerspectiveMapping soPerspectiveMapping = new SoPerspectiveMapping
                {
                    CreatedBy = loggedInUserId,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true,
                    PerspectiveTagId = soPerspective.PerspectiveTagId,
                    SoDetailsId = soDetailsId,
                };
                await _soPerspectiveMapping.AddAsync(soPerspectiveMapping);
            }
            await UnitOfWorkAsync.SaveChangesAsync();

        }

        private async Task AddSoGoalMapping(List<SoGoalMappingRequest> soGoalMappings, long loggedInUserId, long soDetailsId)
        {
            foreach (SoGoalMappingRequest soGoal in soGoalMappings)
            {
                SoGoalMapping soGoalMapping = new SoGoalMapping
                {
                    CreatedBy = loggedInUserId,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true,
                    GoalId = soGoal.GoalId,
                    GoalTypeId = soGoal.GoalTypeId,
                    SoDetailsId = soDetailsId,
                    EmployeeId = soGoal.EmployeeId,

                };
                await _soGoalMapping.AddAsync(soGoalMapping);
            }
            await UnitOfWorkAsync.SaveChangesAsync();
        }

        private async Task UpdateSoPerspectiveMapping(List<SoPerspectiveMappingRequest> soPerspectives, long loggedInUserId, long soDetailsId)
        {
            List<SoPerspectiveMapping> perspectiveMapping = await _soPerspectiveMapping.GetQueryable().Where(x => x.SoDetailsId == soDetailsId).ToListAsync();
            if (perspectiveMapping.Count > 0)
            {
                foreach (SoPerspectiveMapping item in perspectiveMapping)
                {
                    item.IsActive = false;
                    item.UpdatedBy = loggedInUserId;
                    item.UpdatedOn = DateTime.UtcNow;
                }

            }
            _soPerspectiveMapping.UpdateRange(perspectiveMapping);
            await AddSoPerspectiveMapping(soPerspectives, loggedInUserId, soDetailsId);

        }

        private async Task UpdateSoGoalMapping(List<SoGoalMappingRequest> soGoalMappings, long loggedInUserId, long soDetailsId)
        {
            List<SoGoalMapping> soGoalMapping = await _soGoalMapping.GetQueryable().Where(x => x.SoDetailsId == soDetailsId).ToListAsync();
            if (soGoalMapping.Count > 0)
            {
                foreach (SoGoalMapping item in soGoalMapping)
                {
                    item.IsActive = false;
                    item.UpdatedBy = loggedInUserId;
                    item.UpdatedOn = DateTime.UtcNow;
                }
            }
            _soGoalMapping.UpdateRange(soGoalMapping);

            List<long> soRequestEmployeeId = soGoalMappings.Where(x => x.EmployeeId != loggedInUserId).Select(x => x.EmployeeId).ToList();
            List<long> soDataBaseEmployeeId = soGoalMapping.Where(x => x.EmployeeId != loggedInUserId).Select(x => x.EmployeeId).ToList();
            List<long> differentEmployeeId = soDataBaseEmployeeId.Where(x => !soRequestEmployeeId.Contains(x)).ToList();
            if (differentEmployeeId.Count > 0)
                await DeleteNotificationsUnlink(soDetailsId, differentEmployeeId).ConfigureAwait(false);

            await AddSoGoalMapping(soGoalMappings, loggedInUserId, soDetailsId);

        }
        private async Task<SoTimeframe> CreateOrUpdateTimeframe(DateTime startDate, DateTime endDate, long loggedInUserId)
        {
            SoTimeframe soTimeframe = await _soTimeframe.GetQueryable().FirstOrDefaultAsync(x => x.StartDate.Date == startDate.Date && x.EndDate.Date == endDate.Date);
            if (soTimeframe == null)
            {
                soTimeframe = new SoTimeframe
                {
                    StartDate = startDate,
                    EndDate = endDate,
                    IsActive = true,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = loggedInUserId
                };
                await _soTimeframe.AddAsync(soTimeframe);

            }
            else
            {
                soTimeframe.StartDate = startDate;
                soTimeframe.EndDate = endDate;
                soTimeframe.IsActive = true;
                soTimeframe.UpdatedOn = DateTime.UtcNow;
                soTimeframe.UpdatedBy = loggedInUserId;
                _soTimeframe.Update(soTimeframe);

            }
            await UnitOfWorkAsync.SaveChangesAsync();
            return soTimeframe;
        }

        private async Task<SoTimeframe> TimeFrameUpdate(DateTime startDate, DateTime endDate, int timeFrameId, long loggedInUserId)
        {
            SoTimeframe soTimeframe = await _soTimeframe.GetQueryable().FirstOrDefaultAsync(x => x.SoTimeframeId == timeFrameId);
            if (soTimeframe != null)
            {
                soTimeframe.StartDate = startDate;
                soTimeframe.EndDate = endDate;
                soTimeframe.IsActive = true;
                soTimeframe.UpdatedOn = DateTime.UtcNow;
                soTimeframe.UpdatedBy = loggedInUserId;
                _soTimeframe.Update(soTimeframe);

            }
            await UnitOfWorkAsync.SaveChangesAsync();
            return soTimeframe;
        }

        private async Task<decimal> GetSoScore(List<SoGoalMappingRequest> soGoalMappingRequests)
        {
            List<decimal> scores = new List<decimal>();
            List<long> objectiveIds = soGoalMappingRequests.Where(x => x.GoalTypeId == (int)GoalType.GoalObjective).Select(x => x.GoalId).ToList();
            List<long> goalKeyIds = soGoalMappingRequests.Where(x => x.GoalTypeId == (int)GoalType.GoalKey).Select(x => x.GoalId).ToList();
            List<decimal> objectives = await _goalObjectiveRepo.GetQueryable().Where(x => objectiveIds.Contains(x.GoalObjectiveId) && x.IsActive && x.GoalStatusId == (int)GoalStatus.Public).Select(x => x.Score).ToListAsync();
            List<decimal> goalkeys = await _goalKeyRepo.GetQueryable().Where(x => goalKeyIds.Contains(x.GoalKeyId) && x.IsActive == true && x.GoalStatusId == (int)GoalStatus.Public).Select(x => x.Score).ToListAsync();
            scores.AddRange(objectives);
            scores.AddRange(goalkeys);
            decimal averageScore = scores.Count == 0 ? 0 : scores.Average();
            decimal roundOffScore = _commonService.KeySourceRoundOff(averageScore);
            return roundOffScore;
        }

        private List<PerspectiveTagsResponse> PerspectiveTags(List<SoPerspectiveMapping> perspectiveMappings, List<PerspectiveTag> perspectiveTags)
        {
            List<PerspectiveTagsResponse> perspectiveList = new List<PerspectiveTagsResponse>();
            foreach (SoPerspectiveMapping item in perspectiveMappings)
            {
                perspectiveList.Add(new PerspectiveTagsResponse
                {
                    PerspectiveTagId = item.PerspectiveTagId,
                    SoDetailsId = item.SoDetailsId,
                    SoPerspectiveMappingId = item.SoPerspectiveMappingId,
                    PerspectiveNameTag = perspectiveTags.FirstOrDefault(x => x.PerspectiveTagId == item.PerspectiveTagId).PerspectiveNameTag,
                    IsDeleted = perspectiveTags.FirstOrDefault(x => x.PerspectiveTagId == item.PerspectiveTagId).IsDeleted
                });
            }
            return perspectiveList;
        }

        private async Task DeleteSoPerspective(long soDetailsId, long loginUserId)
        {
            List<SoPerspectiveMapping> soPerspectiveMapping = await _soPerspectiveMapping.GetQueryable().Where(x => x.SoDetailsId == soDetailsId).ToListAsync();
            if (soPerspectiveMapping.Count > 0)
            {
                soPerspectiveMapping.ForEach(a =>
                {
                    a.IsActive = false;
                    a.UpdatedBy = loginUserId;
                    a.UpdatedOn = DateTime.UtcNow;
                });
                _soPerspectiveMapping.UpdateRange(soPerspectiveMapping);
                await UnitOfWorkAsync.SaveChangesAsync();
            }
        }

        private async Task DeleteSoGoal(long soDetailsId, long loginUserId)
        {
            List<SoGoalMapping> soGoalMapping = await _soGoalMapping.GetQueryable().Where(x => x.SoDetailsId == soDetailsId).ToListAsync();
            if (soGoalMapping.Count > 0)
            {
                soGoalMapping.ForEach(a =>
                {
                    a.IsActive = false;
                    a.UpdatedBy = loginUserId;
                    a.UpdatedOn = DateTime.UtcNow;
                });
                _soGoalMapping.UpdateRange(soGoalMapping);
                await UnitOfWorkAsync.SaveChangesAsync();
            }
        }

        private async Task DeleteNotifications(long soDetailsId)
        {
            List<NotificationsDetails> notifications = await _notificationsDetailsRepo.GetQueryable().Where(x => x.NotificationOnTypeId == 1 && x.NotificationOnId == soDetailsId && x.NotificationTypeId == 42).ToListAsync();
            foreach (NotificationsDetails item in notifications)
            {
                item.IsDeleted = true;
                item.UpdatedOn = DateTime.UtcNow;
                _notificationsDetailsRepo.Update(item);
            }
            await UnitOfWorkAsync.SaveChangesAsync();
        }

        private async Task DeleteNotificationsUnlink(long soDetailsId, List<long> empIds)
        {
            List<NotificationsDetails> notifications = await _notificationsDetailsRepo.GetQueryable().Where(x => x.NotificationOnTypeId == 1 && x.NotificationOnId == soDetailsId && x.NotificationTypeId == 42 && empIds.Contains((long)x.NotificationsTo)).ToListAsync();
            foreach (NotificationsDetails item in notifications)
            {
                item.IsDeleted = true;
                item.UpdatedOn = DateTime.UtcNow;
                _notificationsDetailsRepo.Update(item);
            }
            await UnitOfWorkAsync.SaveChangesAsync();
        }

        private async Task<PayloadCustomList<GetSoPermission>> GetSoPermission(long loginUserId)
        {
            PayloadCustomList<GetSoPermission> result = new PayloadCustomList<GetSoPermission>();
            GetSoPermission permission = new GetSoPermission();
            SoSettings soSettings = await _soSettingsRepo.FirstOrDefaultAsync(x => x.IsActive);
            List<SoUserSettings> soUserSettings = await _soUserSettingsRepo.GetQueryable().Where(x => x.IsActive).ToListAsync();
            List<long> soUserSoVisibility = soUserSettings.Where(x => x.SettingType == (int)SoUserSettingType.SoVisibilityType).Select(x => x.EmployeeId).ToList();
            soUserSoVisibility.Add(soSettings.SoCreatorEmployeeId);
            List<long> soUserSoProgressVisiblity = soUserSettings.Where(x => x.SettingType == (int)SoUserSettingType.ProgressVisibilityType).Select(x => x.EmployeeId).ToList();
            soUserSoProgressVisiblity.Add(soSettings.SoCreatorEmployeeId);
            if (loginUserId == soSettings.SoCreatorEmployeeId || soSettings.SoVisibilityTypeId == (int)EnumSoVisibilityType.AllUsers)
            {
                permission.IsSoVisibilityRights = true;
            }
            else if (soSettings.SoVisibilityTypeId == (int)EnumSoVisibilityType.None)
            {
                if (loginUserId != soSettings.SoCreatorEmployeeId)
                {
                    result.Status = (int)HttpStatusCode.Forbidden;
                    result.IsSuccess = false;
                    return result;
                }
                else
                {
                    permission.IsSoVisibilityRights = true;
                }

            }
            else if (soSettings.SoVisibilityTypeId == (int)EnumSoVisibilityType.SpecificUsers)
            {
                if (!soUserSoVisibility.Contains(loginUserId))
                {
                    result.Status = (int)HttpStatusCode.Forbidden;
                    result.IsSuccess = false;
                    return result;
                }
                else
                {
                    permission.IsSoVisibilityRights = true;
                }
            }

            if (loginUserId == soSettings.SoCreatorEmployeeId || soSettings.ProgressVisibilityTypeId == (int)EnumSoVisibilityType.AllUsers)
            {
                permission.IsSoProgressVisibilityRights = true;
            }

            else if (soSettings.ProgressVisibilityTypeId == (int)EnumSoProgressVisibility.None)
            {
                permission.IsSoProgressVisibilityRights = loginUserId == soSettings.SoCreatorEmployeeId;
            }
            else if (soSettings.ProgressVisibilityTypeId == (int)EnumSoProgressVisibility.SpecificUsers)
            {
                permission.IsSoProgressVisibilityRights = soUserSoProgressVisiblity.Contains(loginUserId);
            }

            permission.IsCreatorRights = loginUserId == soSettings.SoCreatorEmployeeId;
            permission.CalculationTechnique = soSettings.CalculationTechnique;
            result.Entity = permission;
            result.Status = (int)HttpStatusCode.OK;
            return result;
        }

        private decimal UpdateScoreEditTimeFrame(List<GoalObjective> objectives, List<GoalKey> keyDetails)
        {
            List<decimal> scores = new List<decimal>();
            scores.AddRange(objectives.Where(x => x.GoalStatusId == (int)GoalStatus.Public).Select(x => x.Score).ToList());
            scores.AddRange(keyDetails.Where(x => x.GoalStatusId == (int)GoalStatus.Public).Select(x => x.Score).ToList());
            decimal averageScore = scores.Count == 0 ? 0 : scores.Average();
            decimal roundOffScore = _commonService.KeySourceRoundOff(averageScore);
            return roundOffScore;
        }

        private async Task InsertSoGoalMapping(List<GoalObjective> objectives, List<GoalKey> keyDetails, List<SoGoalMapping> details, long loggedInUserId, long soDetailsId)
        {

            if (details.Count > 0)
            {
                foreach (SoGoalMapping item in details)
                {
                    item.IsActive = false;
                    item.UpdatedBy = loggedInUserId;
                    item.UpdatedOn = DateTime.UtcNow;
                }
            }
            _soGoalMapping.UpdateRange(details);

            if (objectives.Count > 0)
            {
                foreach (GoalObjective item in objectives)
                {
                    SoGoalMapping soGoalMapping = new SoGoalMapping
                    {
                        CreatedBy = loggedInUserId,
                        CreatedOn = DateTime.UtcNow,
                        IsActive = true,
                        GoalId = item.GoalObjectiveId,
                        GoalTypeId = (int)GoalType.GoalObjective,
                        SoDetailsId = soDetailsId,
                        EmployeeId = item.EmployeeId,

                    };
                    await _soGoalMapping.AddAsync(soGoalMapping);
                }

            }

            if (keyDetails.Count > 0)
            {
                foreach (GoalKey item in keyDetails)
                {
                    SoGoalMapping soGoalMapping = new SoGoalMapping
                    {
                        CreatedBy = loggedInUserId,
                        CreatedOn = DateTime.UtcNow,
                        IsActive = true,
                        GoalId = item.GoalKeyId,
                        GoalTypeId = (int)GoalType.GoalKey,
                        SoDetailsId = soDetailsId,
                        EmployeeId = (long)item.EmployeeId,

                    };
                    await _soGoalMapping.AddAsync(soGoalMapping);
                }

            }

            await UnitOfWorkAsync.SaveChangesAsync();
        }

        #endregion
    }
}
