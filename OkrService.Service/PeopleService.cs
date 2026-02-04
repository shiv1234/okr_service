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

namespace OKRService.Service
{

    public class PeopleService : BaseService, IPeopleService
    {
        private readonly IRepositoryAsync<GoalObjective> goalObjectiveRepo;
        private readonly IRepositoryAsync<GoalKey> goalKeyRepo;
        private readonly IRepositoryAsync<TaskDetail> taskDetailRepo;
        private readonly IRepositoryAsync<Note> noteRepo;
        private readonly IRepositoryAsync<EmployeeTeamMappings> _employeeTeamMappingsRepo;
        private readonly IRepositoryAsync<Teams> _teamRepo;
        private readonly IRepositoryAsync<RecognitionAudit> _recognitionAudit;
        private readonly IRepositoryAsync<TeamCycles> _teamCyclesRepo;
        private readonly ICommonService commonService;
        private readonly IDapper _dapperService;
        private readonly INotificationService _notificationService;
        private readonly IRepositoryAsync<UnLockLog> _unlockLogRepo;

        public ILogger<PeopleService> logger { get; set; }
        public PeopleService(IServicesAggregator servicesAggregateService,
            ILogger<PeopleService> _logger, ICommonService commonServices, IDapper dapperSerive, INotificationService notificationService) : base(servicesAggregateService, _logger)
        {
            goalObjectiveRepo = UnitOfWorkAsync.RepositoryAsync<GoalObjective>();
            goalKeyRepo = UnitOfWorkAsync.RepositoryAsync<GoalKey>();
            commonService = commonServices;
            logger = _logger;
            taskDetailRepo = UnitOfWorkAsync.RepositoryAsync<TaskDetail>();
            noteRepo = UnitOfWorkAsync.RepositoryAsync<Note>();
            _employeeTeamMappingsRepo = UnitOfWorkAsync.RepositoryAsync<EmployeeTeamMappings>();
            _teamRepo = UnitOfWorkAsync.RepositoryAsync<Teams>();
            _dapperService = dapperSerive;
            _recognitionAudit = UnitOfWorkAsync.RepositoryAsync<RecognitionAudit>();
            _notificationService = notificationService;
            _teamCyclesRepo = UnitOfWorkAsync.RepositoryAsync<TeamCycles>();
            _unlockLogRepo = UnitOfWorkAsync.RepositoryAsync<UnLockLog>();
        }





        public async Task<PeopleResponse> EmployeeView(long empId, int cycle, int year, string token, UserIdentity identity)
        {
            PeopleResponse peopleResponse = new PeopleResponse();
            List<TeamDashboardResponse> allTeams = new List<TeamDashboardResponse>();
            bool isLocked = true;
            if (cycle == 0) return peopleResponse;
            {
                List<GoalObjective> objectives = await GetGoalObjectives(empId, cycle, year);
                List<GoalObjective> userObjectives = objectives.Where(x => x.EmployeeId == empId).ToList();
                List<GoalKey> allKeyResults = (from b in objectives from a in b.GoalKey select a).Distinct().ToList();
                List<long> allKrIds = (from a in allKeyResults select a.GoalKeyId).Distinct().ToList();
                List<long> allUserIds = (from a in allKeyResults select a.EmployeeId ?? 0).Distinct().ToList();
                List<long> myObjIds = (from b in userObjectives select b.GoalObjectiveId).Distinct().ToList();
                List<long?> allTeamIds = allKeyResults.Select(x => x.TeamId)?.Distinct()?.ToList();
                allUserIds.Add(empId);
                allTeamIds.Add(identity.OrganisationId);

                EmployeeViewDatabaseResponse employeeViewDatabaseData = _dapperService.GetAllDataFromDBForEmployeeView(cycle, empId, identity.LastLoginDateTime, string.Join(",", allKrIds), string.Join(",", allTeamIds), string.Join(",", allUserIds), string.Join(",", myObjIds));

                CycleDashboardResponse quarterDetails = employeeViewDatabaseData.CycleDashboardResponse;
                List<UserDashboardResponse> allEmployee = employeeViewDatabaseData.UserDashboardResponses;
                List<TaskDashboardResponse> taskDetail = employeeViewDatabaseData.TaskDashboardResponses;
                List<NoteDashboardResponse> note = employeeViewDatabaseData.NoteDashboardResponses;
                allTeams = employeeViewDatabaseData.TeamDashboardResponses;
                List<GoalKeyAuditDashboardResponse> allKrAudits = employeeViewDatabaseData.goalKeyAuditDashboardResponses;
                List<GoalKeyHistoryDashboardResponse> allKrHistory = employeeViewDatabaseData.goalKeyHistoryDashboardResponses;
                List<KrStatusMessageResponse> allKrStatusMessages = employeeViewDatabaseData.KrStatusMessageResponse;
                CycleLockDate lockDate = await commonService.IsOkrOpen(empId, cycle, new List<UnLockLogResponse>(), quarterDetails);

                var planningPeriod = _teamCyclesRepo.GetQueryable().FirstOrDefault().PlanningPeriod;
                DateTime cycleLockDate = quarterDetails.CycleStartDate.Date.AddDays(planningPeriod);
                var submitLog = await _unlockLogRepo.GetQueryable().FirstOrDefaultAsync(x => x.EmployeeId == identity.EmployeeId && x.Cycle == cycle
                                    && x.Year == year
                                    && x.IsActive == true
                                    && (x.LockedTill.HasValue && x.LockedTill.Value.Date >= DateTime.Now.Date));

                if (submitLog != null)
                    isLocked = false;
                peopleResponse.IsLocked = (cycleLockDate.Date >= DateTime.Now.Date) ? false : (isLocked == false) ? false : true;
                //peopleResponse.IsLocked = quarterDetails.CycleEndDate.Date < DateTime.Now.Date;
                peopleResponse.IsScoreLocked = lockDate.IsScoreLocked;
                peopleResponse.Department = employeeViewDatabaseData.EmployeeViewTeamDetail == null ? "" : employeeViewDatabaseData.EmployeeViewTeamDetail.TeamName;
                peopleResponse.BackGroundColorCode = employeeViewDatabaseData.EmployeeViewTeamDetail == null ? "" : employeeViewDatabaseData.EmployeeViewTeamDetail.BackGroundColorCode;
                peopleResponse.ColorCode = employeeViewDatabaseData.EmployeeViewTeamDetail == null ? "" : employeeViewDatabaseData.EmployeeViewTeamDetail.Colorcode;
                peopleResponse.Designation = allEmployee.FirstOrDefault(x => x.EmployeeId == empId).Designation;
                peopleResponse.IsReportingTo = identity.EmployeeId == allEmployee.FirstOrDefault(x => x.EmployeeId == empId).ReportingTo;
                List<PeopleOkrResponse> peopleOkrResponses = new List<PeopleOkrResponse>();
                if (objectives.Count != 0)
                {
                    foreach (GoalObjective obj in userObjectives)
                    {
                        List<GoalKey> keyDetail = allKeyResults.Where(x => x.GoalObjectiveId == obj.GoalObjectiveId).ToList();
                        List<PeopleKeyResponse> peopleKeyResponses = await SeparationKeyDetails_EmployeeView(keyDetail, allEmployee, quarterDetails, token, identity, taskDetail, note, allTeams, allKeyResults, objectives, employeeViewDatabaseData.GoalKeys, allKrStatusMessages, allKrAudits, allKrHistory);
                        UserDashboardResponse objUser = allEmployee.FirstOrDefault(x => x.EmployeeId == obj.EmployeeId);
                        if ((peopleKeyResponses.Count > 0 && peopleKeyResponses.Any(x => x.KrStatusId != (int)KrStatus.Declined && x.GoalStatusId == (int)GoalStatus.Public)) || (obj.GoalStatusId == (int)GoalStatus.Draft && obj.ImportedId == 0))
                        {
                            TeamDashboardResponse teamDetails = new TeamDashboardResponse();
                            if (obj.TeamId > 0)
                            {
                                teamDetails = allTeams.FirstOrDefault(x => x.TeamId == obj.TeamId);
                            }
                            int objProgressId = commonService.GetProgressIdWithFormula(obj.EndDate, Convert.ToDateTime(quarterDetails.CycleStartDate), Convert.ToDateTime(quarterDetails.CycleEndDate), obj.Score, quarterDetails.CycleId);

                            peopleOkrResponses.Add(new PeopleOkrResponse
                            {
                                MyGoalsDetails = peopleKeyResponses.OrderByDescending(x => x.WeightId).ToList(),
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
                                DueCycle = quarterDetails.SymbolName + "-" + year,
                                Score = commonService.KeyScore(obj.Score),
                                DueDate = obj.EndDate,
                                Progress = objProgressId,
                                Source = obj.Source,
                                Contributors = commonService.GetDistinctObjContributorEmployeeView(peopleKeyResponses),
                                GoalStatusId = obj.GoalStatusId,
                                GoalTypeId = obj.GoalTypeId,
                                AssignmentTypeId = (int)AssignmentType.WithParentObjective,
                                KrStatusId = (int)KrStatus.Accepted,
                                GoalProgressTime = peopleKeyResponses.Count <= 0 ? obj.CreatedOn : peopleKeyResponses.OrderByDescending(x => x.KeyProgressTime).FirstOrDefault().KeyProgressTime,
                                TeamId = obj.TeamId,
                                TeamName = teamDetails == null ? "" : teamDetails.TeamName,
                                ColorCode = teamDetails == null ? "" : teamDetails.Colorcode,
                                BackGroundColorCode = teamDetails == null ? "" : teamDetails.BackGroundColorCode,
                                ParentTeamDetail = obj.ImportedId > 0 ? commonService.ParentTeamDetailsDashboard((int)GoalType.GoalObjective, obj.ImportedId, allTeams, obj.TeamId, allKeyResults, objectives) : null,
                                GoalNatureId = obj.GoalNatureId,
                                ImportedId = obj.ImportedId,
                                Sequence = employeeViewDatabaseData.GoalSequenceResponses.Where(x => x.GoalType == (int)GoalType.GoalObjective && x.GoalId == obj.GoalObjectiveId).OrderByDescending(x => x.SequenceId).Select(x => x.Sequence).FirstOrDefault(),
                                IsDefaultGoalObjective = obj.IsDefaultGoalObjective,
                                DefaultGoalObjectiveId = obj.DefaultGoalObjectiveId
                            });
                        }
                    }
                    peopleResponse.MyGoalOkrResponses = peopleOkrResponses;
                    List<PeopleOkrResponse> publicOkr = peopleOkrResponses.Where(x => x.MyGoalsDetails.Any(y => y.GoalStatusId == (int)GoalStatus.Public && y.KrStatusId == (int)KrStatus.Accepted)).ToList();
                    peopleResponse.OkrCount = publicOkr.Count;
                    peopleResponse.AvgScore = publicOkr.Count > 0 ? commonService.KeyScore(publicOkr.Select(x => x.Score).Average()) : 0;
                    peopleResponse.KeyCount = publicOkr.SelectMany(x => x.MyGoalsDetails).Count();
                    peopleResponse.NotStarted = publicOkr.Count(x => x.Progress == (int)ProgressMaster.NotStarted);
                    peopleResponse.AtRisk = publicOkr.Count(x => x.Progress == (int)ProgressMaster.AtRisk);
                    peopleResponse.Lagging = publicOkr.Count(x => x.Progress == (int)ProgressMaster.Lagging);
                    peopleResponse.OnTrack = publicOkr.Count(x => x.Progress == (int)ProgressMaster.OnTrack);
                    int lastSequence = 0;
                    List<PeopleOkrResponse> okrSequence = peopleResponse.MyGoalOkrResponses?.Where(x => x.GoalStatusId != (int)GoalStatus.Archived).ToList();
                    if (okrSequence != null)
                        lastSequence = okrSequence.Count > 0 ? okrSequence.Count(x => x.Sequence != 0) : 0;

                    if (lastSequence > 0)
                        peopleResponse.MyGoalOkrResponses = peopleResponse.MyGoalOkrResponses?.OrderBy(x => x.Sequence).ThenByDescending(x => x.GoalObjectiveId).ToList();
                    else
                    {
                        List<PeopleOkrResponse> pendingStandaloneKr = peopleResponse.MyGoalOkrResponses?.Where(x => x.KrStatusId == (int)KrStatus.Pending && x.GoalStatusId == (int)GoalStatus.Public && x.GoalObjectiveId == 0 && x.AssignmentTypeId == (int)AssignmentType.StandAlone && x.ImportedId > 0).ToList();
                        List<PeopleOkrResponse> pendingWithParentKr = peopleResponse.MyGoalOkrResponses?.Where(x => x.GoalObjectiveId > 0 && x.MyGoalsDetails.Any(y => y.KrStatusId == (int)KrStatus.Pending && y.GoalStatusId == (int)GoalStatus.Public && (y.AssignmentTypeId == (int)AssignmentType.WithParentObjective || y.ImportedId > 0)) && x.GoalStatusId == (int)GoalStatus.Public).ToList();
                        List<PeopleOkrResponse> draftKr = peopleResponse.MyGoalOkrResponses?.Where(x => x.GoalStatusId == (int)GoalStatus.Draft).ToList();
                        List<PeopleOkrResponse> newlyCreated = peopleResponse.MyGoalOkrResponses?.Where(x => x.GoalStatusId == (int)GoalStatus.Public && x.ImportedId == 0 && x.MyGoalsDetails.All(y => y.ImportedId == 0)).OrderByDescending(x => x.GoalObjectiveId).ToList();
                        List<PeopleOkrResponse> acceptedStandaloneKr = peopleResponse.MyGoalOkrResponses?.Where(x => x.KrStatusId == (int)KrStatus.Accepted && x.AssignmentTypeId == (int)AssignmentType.StandAlone && x.GoalStatusId == (int)GoalStatus.Public && x.ImportedId > 0).ToList();
                        List<PeopleOkrResponse> acceptedWithParentKr = peopleResponse.MyGoalOkrResponses?.Where(x => x.GoalObjectiveId > 0 && x.MyGoalsDetails.Any(y => y.KrStatusId == (int)KrStatus.Accepted && y.GoalStatusId == (int)GoalStatus.Public && (y.AssignmentTypeId == (int)AssignmentType.WithParentObjective || y.ImportedId > 0)) && x.GoalStatusId == (int)GoalStatus.Public).ToList();
                        List<PeopleOkrResponse> archiveKr = peopleResponse.MyGoalOkrResponses?.Where(x => x.GoalStatusId == (int)GoalStatus.Archived).ToList();
                        List<PeopleOkrResponse> excludeDuplicateKr = acceptedWithParentKr?.Except(newlyCreated).Except(pendingWithParentKr).ToList();

                        peopleResponse.MyGoalOkrResponses = pendingStandaloneKr;
                        peopleResponse.MyGoalOkrResponses?.AddRange(pendingWithParentKr);
                        peopleResponse.MyGoalOkrResponses?.AddRange(draftKr);
                        peopleResponse.MyGoalOkrResponses?.AddRange(newlyCreated);
                        peopleResponse.MyGoalOkrResponses?.AddRange(acceptedStandaloneKr);
                        peopleResponse.MyGoalOkrResponses?.AddRange(excludeDuplicateKr);
                        peopleResponse.MyGoalOkrResponses?.AddRange(archiveKr);
                    }

                }

            }

            return peopleResponse;
        }


        public async Task<List<GoalObjective>> GetEmployeeOkrByCycleId(long empId, int cycleId, int year)
        {
            return await goalObjectiveRepo.GetQueryable().Where(x => x.ObjectiveCycleId == cycleId && x.EmployeeId == empId && x.IsActive && x.Year == year && !x.IsPrivate && x.GoalStatusId == (int)GoalStatus.Public).OrderByDescending(x => x.GoalObjectiveId).ToListAsync();
        }

        public async Task<List<GoalKey>> GetGoalKey(long goalObjectiveId)
        {
            return await goalKeyRepo.GetQueryable().Where(x => x.GoalObjectiveId == goalObjectiveId && (x.IsActive ?? true) && x.GoalStatusId == (int)GoalStatus.Public && x.KrStatusId == (int)KrStatus.Accepted).ToListAsync();
        }

        public async Task<int> EmployeeOkrCount(long empId, int cycleId)
        {
            return await goalObjectiveRepo.GetQueryable().CountAsync(x => x.ObjectiveCycleId == cycleId && x.EmployeeId == empId && x.IsActive);
        }

        public async Task<List<GoalKey>> GetOrphanKey(long employeeId, int cycleId)
        {
            return await goalKeyRepo.GetQueryable().Where(x => x.GoalObjectiveId == 0 && x.CycleId == cycleId && (x.IsActive ?? true) && x.KrStatusId == (int)KrStatus.Accepted && x.EmployeeId == employeeId).ToListAsync();
        }

        public async Task<GoalKey> GetGoalKeyById(long goalKeyId)
        {
            return await goalKeyRepo.GetQueryable().FirstOrDefaultAsync(x => x.GoalKeyId == goalKeyId && (x.IsActive ?? true));
        }

        public async Task<List<PeopleViewResponse>> AllPeopleViewResponse(PeopleViewRequest peopleViewRequest,
            List<string> searchTexts, int cycleId, long orgId)
        {
            long loginUserId = peopleViewRequest.EmployeeId;
            string loginUserUniqueId = Guid.NewGuid().ToString();
            List<PeopleViewResponse> finalResponse = new List<PeopleViewResponse>();
            PeopleViewData peopleViewData = _dapperService.GetPeopleViewData(loginUserId, cycleId, orgId);

            if (peopleViewData.Cycle != null)
            {
                peopleViewRequest.EmployeeParentId = loginUserUniqueId;
                await PeopleViewSource(peopleViewRequest, peopleViewData, new List<long>());
                peopleViewRequest.EmployeeId = loginUserId;
                peopleViewRequest.EmployeeUniqueId = loginUserUniqueId;
                peopleViewRequest.IsNested = false;
                peopleViewRequest.ActionLevel = 0;
                peopleViewRequest.ParentObjList = new List<ParentObjectiveResponse>();
                peopleViewRequest.PeopleViewObjectives = null;
                peopleViewRequest.NameList = new List<string>();
                PeopleViewLoginUser(peopleViewRequest, peopleViewData);
                peopleViewRequest.EmployeeParentId = loginUserUniqueId;
                await PeopleViewContributor(peopleViewRequest, peopleViewData);

                if (searchTexts.Count > 0 && searchTexts != null)
                {
                    foreach (string search in searchTexts)
                    {
                        if (search.ToLower() == Constants.AtRisk)
                        {
                            finalResponse.AddRange(
                                peopleViewRequest.PeopleViewResponse.Where(x =>
                                    x.Progress == (int)ProgressMaster.AtRisk));
                        }
                        else if (search.ToLower() == Constants.Lagging)
                        {
                            finalResponse.AddRange(
                                peopleViewRequest.PeopleViewResponse.Where(x =>
                                    x.Progress == (int)ProgressMaster.Lagging));
                        }
                        else if (search.ToLower() == Constants.OnTrack)
                        {
                            finalResponse.AddRange(
                                peopleViewRequest.PeopleViewResponse.Where(x =>
                                    x.Progress == (int)ProgressMaster.OnTrack));
                        }
                        else if (search.ToLower() == Constants.NotStarted)
                        {
                            finalResponse.AddRange(peopleViewRequest.PeopleViewResponse.Where(x =>
                                x.Progress == (int)ProgressMaster.NotStarted));
                        }
                    }

                    finalResponse.AddRange(
                        peopleViewRequest.PeopleViewResponse.Where(x => x.EmployeeId == peopleViewRequest.EmployeeId));
                }
                else
                {
                    finalResponse = peopleViewRequest.PeopleViewResponse;
                }

            }

            await commonService.AuditEngagementReport(new CreateEngagementReportRequest { EmployeeId = loginUserId, EngagementTypeId = Constants.Engagement_ViewAlignmentMapPeople }).ConfigureAwait(false);
            return finalResponse;
        }

        public async Task<List<PeopleViewResponse>> PeopleViewSource(PeopleViewRequest peopleViewRequest,
            PeopleViewData peopleViewData, List<long> sourceParentObjList)
        {
            try
            {
                if (!peopleViewRequest.IsNested)
                {
                    peopleViewRequest.ActionLevel--;
                }
                List<long> sourceKeyResultIds = peopleViewRequest.IsNested ? sourceParentObjList : peopleViewData.KeyResults
                    .Where(x => x.EmployeeId == peopleViewRequest.EmployeeId
                    && x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public
                    && x.ImportedId > 0).Select(x => x.ImportedId).ToList();

                List<PeopleViewKeyResultData> sourceKeyResults = peopleViewData.KeyResults.Where(x => sourceKeyResultIds.Contains(x.GoalKeyId)).ToList();
                List<long> distinctSource = sourceKeyResults.Select(x => x.EmployeeId).Distinct().ToList();

                foreach (long itemEmpId in distinctSource.ToList())
                {
                    if (peopleViewRequest.PeopleViewResponse.Any(x => x.EmployeeId == itemEmpId && x.ActionLevel == peopleViewRequest.ActionLevel)) continue;
                    UserPeopleView employeeDetail = peopleViewData.Users.FirstOrDefault(x => x.EmployeeId == itemEmpId);
                    if (employeeDetail == null) continue;

                    List<long> sourceParentKeyResultIds = sourceKeyResults.Where(x => x.EmployeeId == employeeDetail.EmployeeId && x.ImportedId > 0).Select(x => x.ImportedId).ToList();
                    List<PeopleViewKeyResultData> sourceParentKeyResults = peopleViewData.KeyResults.Where(x => sourceParentKeyResultIds.Contains(x.GoalKeyId)).ToList();
                    List<long> distinctParentSource = sourceParentKeyResults.Select(x => x.EmployeeId).Distinct().ToList();

                    List<long> teams = peopleViewData.KeyResults.Where(x => x.EmployeeId == itemEmpId && sourceParentKeyResultIds.Contains(x.ImportedId)).Select(x => x.TeamId).ToList();
                    long teamId = teams.FirstOrDefault(x => x > 0);

                    int objCount = sourceKeyResults.Where(x => x.EmployeeId == itemEmpId).Select(x => x.GoalObjectiveId).Distinct().ToList().Count;
                    int krCount = sourceKeyResults.FindAll(x => x.EmployeeId == itemEmpId).Count;
                    decimal avgScore = sourceKeyResults.Where(x => x.EmployeeId == itemEmpId).Average(x => x.Score);

                    List<PeopleViewObjectives> peopleViewObjectives = await GetPeopleViewObjectives(sourceKeyResults.FindAll(x => x.EmployeeId == itemEmpId), peopleViewRequest, peopleViewData);
                    PeopleViewTeamData teamDetails = peopleViewData.Teams.FirstOrDefault(x => x.TeamId == teamId);

                    PeopleViewResponse peopleViewDto = new()
                    {
                        EmployeeId = employeeDetail.EmployeeId,
                        FirstName = employeeDetail.FirstName,
                        LastName = employeeDetail.LastName,
                        Designation = employeeDetail.Designation,
                        TeamId = employeeDetail.TeamId,
                        Image = employeeDetail.ImagePath.Trim(),
                        Progress = commonService.GetProgressIdWithFormula(Convert.ToDateTime(peopleViewData.Cycle.CycleEndDate), Convert.ToDateTime(peopleViewData.Cycle?.CycleStartDate), Convert.ToDateTime(peopleViewData.Cycle?.CycleEndDate), avgScore, peopleViewData.Cycle.CycleId),
                        IsContributorExist = false,
                        IsSourceExist = distinctParentSource.Count > 0,
                        KeyResultCount = krCount,
                        ObjectiveCount = objCount,
                        Score = Math.Round(avgScore),
                        IsParent = true,
                        CycleEndDate = peopleViewData.Cycle.CycleEndDate,
                    };

                    if (teamDetails != null)
                    {
                        peopleViewDto.TeamName = teamDetails.TeamName ?? string.Empty;
                        peopleViewDto.ColorCode = teamDetails.ColorCode ?? string.Empty;
                        peopleViewDto.BackGroundColorCode = teamDetails.BackgroundColorcode ?? string.Empty;
                    }
                    peopleViewDto.PeopleViewContributors = new List<PeopleViewContributors>();
                    peopleViewDto.Parent.Add(peopleViewRequest.EmployeeParentId);

                    peopleViewRequest.PeopleViewObjectives = peopleViewObjectives;
                    peopleViewRequest.EmployeeUniqueId = Guid.NewGuid().ToString();
                    peopleViewRequest.NameList.Insert(0, employeeDetail.FirstName);

                    PeopleViewCommonResponse(peopleViewDto, peopleViewRequest, peopleViewData);
                    peopleViewRequest.PeopleViewResponse.Add(peopleViewDto);
                    if (peopleViewRequest.NameList.Count > 0)
                        peopleViewRequest.NameList.RemoveAt(0);
                }
                peopleViewRequest.NameList.Clear();
                List<PeopleViewResponse> nextLevelSourceList = peopleViewRequest.PeopleViewResponse
                    .Where(x => x.ActionLevel == peopleViewRequest.ActionLevel).ToList();

                foreach (PeopleViewResponse nextLevelSource in nextLevelSourceList)
                {
                    if (nextLevelSource.IsSourceExist)
                    {
                        peopleViewRequest.ActionLevel = nextLevelSource.ActionLevel - 1;
                        peopleViewRequest.IsNested = true;
                        peopleViewRequest.EmployeeId = nextLevelSource.EmployeeId;
                        peopleViewRequest.EmployeeParentId = nextLevelSource.EmployeeUniqueId;
                        peopleViewRequest.NameList.AddRange(nextLevelSource.NameList);
                        await PeopleViewSource(peopleViewRequest, peopleViewData, sourceKeyResults.Where(x => x.ImportedId > 0 && x.EmployeeId == nextLevelSource.EmployeeId).Select(y => y.ImportedId).ToList());
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return peopleViewRequest.PeopleViewResponse;
        }
        public List<PeopleViewResponse> PeopleViewLoginUser(PeopleViewRequest peopleViewRequest,
            PeopleViewData peopleViewData)
        {
            try
            {
                List<long> selfKeyResultIds = peopleViewData.KeyResults.Where(x => x.EmployeeId == peopleViewRequest.EmployeeId && x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public).Select(x => x.GoalKeyId).ToList();
                List<PeopleViewKeyResultData> contributorsKeyResults = peopleViewData.KeyResults.Where(x => x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public && selfKeyResultIds.Contains(x.ImportedId)).ToList();
                List<long> distinctContributor = contributorsKeyResults.Select(x => x.EmployeeId).Distinct().ToList();

                UserPeopleView employeeDetail = peopleViewData.Users.FirstOrDefault(x => x.EmployeeId == peopleViewRequest.EmployeeId);

                if (employeeDetail != null)
                {

                    PeopleViewResponse peopleViewDto = new()
                    {
                        EmployeeId = employeeDetail.EmployeeId,
                        FirstName = employeeDetail.FirstName,
                        LastName = employeeDetail.LastName,
                        Designation = employeeDetail.Designation,
                        TeamId = employeeDetail.TeamId,
                        Image = employeeDetail.ImagePath.Trim(),
                        IsContributorExist = distinctContributor.Count > 0,
                        IsSourceExist = peopleViewRequest.PeopleViewResponse.Count > 0,
                        KeyResultCount = 0,
                        ObjectiveCount = 0,
                        Score = 0,
                        IsParent = true,
                        CycleEndDate = peopleViewData.Cycle.CycleEndDate,
                        TeamName = string.Empty,
                        ColorCode = string.Empty,
                        BackGroundColorCode = string.Empty,
                        PeopleViewContributors = new List<PeopleViewContributors>(),
                    };

                    peopleViewRequest.PeopleViewObjectives = new List<PeopleViewObjectives>();
                    PeopleViewCommonResponse(peopleViewDto, peopleViewRequest, peopleViewData);
                    peopleViewRequest.PeopleViewResponse.Add(peopleViewDto);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return peopleViewRequest.PeopleViewResponse;
        }
        public async Task<List<PeopleViewResponse>> PeopleViewContributor(PeopleViewRequest peopleViewRequest,
            PeopleViewData peopleViewData)
        {
            try
            {
                List<PeopleViewKeyResultData> contributorsKeyResults = new List<PeopleViewKeyResultData>();
                List<long> selfKeyResultIds = new List<long>();
                if (!peopleViewRequest.IsNested)
                {
                    peopleViewRequest.ActionLevel++;
                }

                if (peopleViewRequest.ParentObjList.Count == 0)
                {
                    selfKeyResultIds = peopleViewData.KeyResults.Where(x => x.EmployeeId == peopleViewRequest.EmployeeId && x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public).Select(x => x.GoalKeyId).ToList();
                    contributorsKeyResults = peopleViewData.KeyResults.Where(x => x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public && selfKeyResultIds.Contains(x.ImportedId)).ToList();

                }
                else if (peopleViewRequest.IsNested)
                {
                    foreach (ParentObjectiveResponse item in peopleViewRequest.ParentObjList)
                    {
                        if (item.ObjectiveType == (int)GoalType.GoalObjective)
                        {
                            List<long> selfkeys = peopleViewData.KeyResults.Where(x => x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public && item.ObjectiveId == x.GoalObjectiveId).Select(x => x.GoalKeyId).ToList();
                            selfKeyResultIds.AddRange(selfkeys);
                        }
                        else
                        {
                            List<long> selfKeys = peopleViewData.KeyResults.Where(x => x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public && item.ObjectiveId == x.GoalKeyId).Select(x => x.GoalKeyId).ToList();
                            selfKeyResultIds.AddRange(selfKeys);
                        }
                    }
                    contributorsKeyResults = peopleViewData.KeyResults.Where(x => x.KrStatusId == (int)KrStatus.Accepted
                    && x.GoalStatusId == (int)GoalStatus.Public && selfKeyResultIds.Contains(x.ImportedId)).ToList();
                }

                List<long> distinctContributor = contributorsKeyResults.Select(x => x.EmployeeId).Distinct().ToList();

                foreach (long itemEmpId in distinctContributor.ToList())
                {

                    PeopleViewResponse actionLevelUser = peopleViewRequest.PeopleViewResponse.FirstOrDefault(x => x.EmployeeId == itemEmpId && x.ActionLevel == peopleViewRequest.ActionLevel);
                    if (actionLevelUser != null)
                    {
                        peopleViewRequest.PeopleViewResponse.FirstOrDefault(x => x.EmployeeUniqueId == peopleViewRequest.EmployeeParentId)?.Parent.Add(actionLevelUser.EmployeeUniqueId);
                    }
                    else
                    {
                        List<PeopleViewContributors> peopleViewContributors = new List<PeopleViewContributors>();
                        UserPeopleView employeeDetail = peopleViewData.Users.FirstOrDefault(x => x.EmployeeId == itemEmpId);
                        if (employeeDetail != null)
                        {
                            int objCount = contributorsKeyResults.Where(x => x.EmployeeId == itemEmpId).Select(x => x.GoalObjectiveId).Distinct().ToList().Count;
                            int krCount = contributorsKeyResults.FindAll(x => x.EmployeeId == itemEmpId).Count;
                            decimal avgScore = contributorsKeyResults.Where(x => x.EmployeeId == itemEmpId).Average(x => x.Score);

                            List<PeopleViewObjectives> peopleViewObjectives = await GetPeopleViewObjectives(contributorsKeyResults.FindAll(x => x.EmployeeId == itemEmpId), peopleViewRequest, peopleViewData);

                            List<long> empKeyResultIds = peopleViewData.KeyResults.Where(x => x.EmployeeId == employeeDetail.EmployeeId && x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public && selfKeyResultIds.Contains(x.ImportedId)).Select(x => x.GoalKeyId).ToList();
                            List<long> teams = peopleViewData.KeyResults.Where(x => x.EmployeeId == employeeDetail.EmployeeId && x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public && selfKeyResultIds.Contains(x.ImportedId)).Select(x => x.TeamId).ToList();
                            long teamId = teams.FirstOrDefault(x => x > 0);
                            List<PeopleViewKeyResultData> innerContributorsKeyResults = peopleViewData.KeyResults.Where(x => x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public && empKeyResultIds.Contains(x.ImportedId)).ToList();
                            List<long> distinctUserContributor = innerContributorsKeyResults.Select(x => x.EmployeeId).Distinct().ToList();

                            PeopleViewResponse peopleViewDto = new()
                            {
                                EmployeeId = employeeDetail.EmployeeId,
                                FirstName = employeeDetail.FirstName,
                                LastName = employeeDetail.LastName,
                                Designation = employeeDetail.Designation,
                                TeamId = employeeDetail.TeamId,
                                Image = employeeDetail.ImagePath.Trim(),
                            };
                            foreach (long itemContributorId in distinctUserContributor.ToList())
                            {
                                UserPeopleView empContributor = peopleViewData.Users.FirstOrDefault(x => x.EmployeeId == itemContributorId);
                                PeopleViewContributors peopleViewContributorsDto = new()
                                {
                                    EmployeeId = employeeDetail.EmployeeId,
                                    FirstName = employeeDetail.FirstName,
                                    LastName = employeeDetail.LastName,
                                    Designation = employeeDetail.Designation,
                                    Image = employeeDetail.ImagePath.Trim(),
                                };
                                peopleViewContributors.Add(peopleViewContributorsDto);
                            }
                            PeopleViewTeamData teamDetails = peopleViewData.Teams.FirstOrDefault(x => x.TeamId == teamId);
                            peopleViewDto.Progress = commonService.GetProgressIdWithFormula(Convert.ToDateTime(peopleViewData.Cycle.CycleEndDate), Convert.ToDateTime(peopleViewData.Cycle?.CycleStartDate), Convert.ToDateTime(peopleViewData.Cycle?.CycleEndDate), avgScore, peopleViewData.Cycle.CycleId);
                            peopleViewDto.IsContributorExist = peopleViewContributors.Count > 0; ;
                            peopleViewDto.IsSourceExist = false;
                            peopleViewDto.KeyResultCount = krCount;
                            peopleViewDto.ObjectiveCount = objCount;
                            peopleViewDto.Score = Math.Round(avgScore);
                            peopleViewDto.IsParent = false;
                            peopleViewDto.CycleEndDate = peopleViewData.Cycle.CycleEndDate;
                            if (teamDetails != null)
                            {
                                peopleViewDto.TeamName = teamDetails.TeamName ?? string.Empty;
                                peopleViewDto.ColorCode = teamDetails.ColorCode ?? string.Empty;
                                peopleViewDto.BackGroundColorCode = teamDetails.BackgroundColorcode ?? string.Empty;
                            }
                            peopleViewDto.PeopleViewContributors = peopleViewContributors;

                            peopleViewRequest.EmployeeUniqueId = Guid.NewGuid().ToString();
                            peopleViewRequest.PeopleViewObjectives = peopleViewObjectives;
                            peopleViewRequest.NameList.Add(employeeDetail.FirstName);
                            PeopleViewCommonResponse(peopleViewDto, peopleViewRequest, peopleViewData);
                            peopleViewRequest.PeopleViewResponse.Add(peopleViewDto);
                            peopleViewRequest.PeopleViewResponse.FirstOrDefault(x => x.EmployeeUniqueId == peopleViewRequest.EmployeeParentId)?.Parent.Add(peopleViewRequest.EmployeeUniqueId);
                            if (peopleViewRequest.NameList.Count > 0)
                                peopleViewRequest.NameList.RemoveAt(peopleViewRequest.NameList.Count - 1);
                        }
                    }
                }
                peopleViewRequest.NameList.Clear();
                List<PeopleViewResponse> nextLevelContributorList = peopleViewRequest.PeopleViewResponse.Where(x => x.ActionLevel == peopleViewRequest.ActionLevel).ToList();

                foreach (PeopleViewResponse nextLevelContributor in nextLevelContributorList)
                {
                    if (nextLevelContributor.IsContributorExist)
                    {
                        peopleViewRequest.ActionLevel = nextLevelContributor.ActionLevel + 1;
                        peopleViewRequest.IsNested = true;
                        peopleViewRequest.EmployeeId = nextLevelContributor.EmployeeId;
                        peopleViewRequest.EmployeeParentId = nextLevelContributor.EmployeeUniqueId;
                        peopleViewRequest.NameList.AddRange(nextLevelContributor.NameList);
                        peopleViewRequest.ParentObjList = (from p in nextLevelContributor.PeopleViewObjectives
                                                           select new ParentObjectiveResponse()
                                                           {
                                                               ObjectiveId = p.ObjectiveId,
                                                               ObjectiveType = p.ObjectiveType
                                                           }).ToList();
                        await PeopleViewContributor(peopleViewRequest, peopleViewData);
                    }
                }

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return peopleViewRequest.PeopleViewResponse;
        }

        public async Task<List<PeopleKeyResponse>> SeparationKeyDetails_EmployeeView(List<GoalKey> keyDetail,
            List<UserDashboardResponse> allEmployee, CycleDashboardResponse quarterDetails, string token,
            UserIdentity identity, List<TaskDashboardResponse> taskDetail, List<NoteDashboardResponse> note,
            List<TeamDashboardResponse> teamDashboardResponses, List<GoalKey> goalKeys, List<GoalObjective> objectives,
            List<GoalKeyResponse> keySource, List<KrStatusMessageResponse> krStatusMessages,
            List<GoalKeyAuditDashboardResponse> goalKeyAudits, List<GoalKeyHistoryDashboardResponse> goalKeyHistories)
        {
            List<PeopleKeyResponse> peopleKeyResponses = new();
            List<long> krIds = keyDetail.Select(x => x.GoalKeyId).ToList();
            List<long> sourceIds = keyDetail.Select(x => x.Source).ToList();
            List<RecognitionAudit> recognitionAudit = _recognitionAudit.GetQueryable().Where(x => krIds.Contains(x.GoalKeyId) || sourceIds.Contains(x.SourceId) || krIds.Contains(x.SourceId) || krIds.Contains(x.OriginalGoalKeyId) && x.IsActive && x.CreatedBy == identity.EmployeeId).ToList();
            foreach (GoalKey key in keyDetail)
            {
                if ((key.GoalStatusId == (int)GoalStatus.Draft && key.ImportedId == 0) || (key.GoalStatusId == (int)GoalStatus.Public && key.ImportedId >= 0))
                {
                    int keyProgressId = commonService.GetProgressIdWithFormula(key.DueDate, Convert.ToDateTime(quarterDetails.CycleStartDate), Convert.ToDateTime(quarterDetails.CycleEndDate), key.Score, quarterDetails.CycleId);
                    GoalKeyAuditDashboardResponse keyScoreUpdateDetail = goalKeyAudits.FirstOrDefault(x => x.UpdatedGoalKeyId == key.GoalKeyId);
                    TeamDashboardResponse teamDetails = new();
                    if (key.TeamId > 0)
                    {
                        teamDetails = teamDashboardResponses.FirstOrDefault(x => x.TeamId == key.TeamId);
                    }
                    List<ContributorsResponse> contributorDetails = await commonService.GetAllContributorAsyncDashboard(goalKeys, objectives, keySource, key, (int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity, token, krStatusMessages, goalKeyAudits, goalKeyHistories, teamDashboardResponses, new List<EmployeeTeamMappings>(), recognitionAudit);
                    peopleKeyResponses.Add(new()
                    {
                        GoalKeyId = key.GoalKeyId,
                        DueDate = key.DueDate,
                        Score = commonService.KeyScore(key.Score),
                        Source = key.Source,
                        ImportedType = key.ImportedType ?? 0,
                        ImportedId = key.ImportedId ?? 0,
                        KeyDescription = key.KeyDescription,
                        Progress = keyProgressId,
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
                        KeyProgressTime = keyScoreUpdateDetail == null ? key.CreatedOn : keyScoreUpdateDetail.UpdatedOn,
                        TeamId = key.TeamId ?? 0,
                        TeamName = teamDetails == null ? "" : teamDetails.TeamName,
                        ColorCode = teamDetails == null ? "" : teamDetails.Colorcode,
                        BackGroundColorCode = teamDetails == null ? "" : teamDetails.BackGroundColorCode,
                        IsContributor = identity.IsSystemUser ? true : (commonService.GetEmployeeViewGoalKeySource(identity.EmployeeId, key.Source == 0 ? key.GoalKeyId : key.Source, keySource).Result.IsAligned),
                        ParentTeamDetail = key.ImportedId > 0 ? commonService.ParentTeamDetailsDashboard((int)GoalType.GoalKey, key.ImportedId ?? 0, teamDashboardResponses, key.TeamId ?? 0, goalKeys, objectives) : null,
                        ConfidenceId = key.ConfidenceId,
                        WeightId = key.WeightId,
                        IsGroupTarget = key.IsGroupTarget,
                        ActualValue = commonService.GetActualScore(key.CurrentValue ?? 0, key.ContributorValue ?? 0, key.Score, key.MetricId ?? 0),
                        IsGroupTargetOn = contributorDetails.Count(x => !x.IsSource && !x.IsKrOwner) == 0 ? key.IsGroupTarget : contributorDetails.Any(x => x.IsGroupTarget && !x.IsSource && !x.IsKrOwner),
                        ProgressColorCode = key.IsGroupTarget ? commonService.GetProgressColorCode((int)key.Progress) : "",
                        OwnStartValue = key.OwnStartValue,
                        OwnTargetValue = key.OwnTargetValue,
                        MyScore = key.MyScore,
                        OverallScore = Convert.ToDecimal(key?.CurrentValue + key?.ContributorValue) - Convert.ToDecimal(key?.StartValue),
                        OverallScorePercentage = key.MetricId == (int)MetricType.Percentage ? key.Score : key.IsGroupTarget ? key.Score : commonService.GetOverallScorePercentage(key),
                        DefaultGoalKeyId = key.GoalKeyId,
                        IsDefaultGoalKey = key.IsDefaultGoalKey
                    });
                }

            }

            return peopleKeyResponses;
        }
        public async Task<List<PeopleViewObjectives>> GetPeopleViewObjectives(List<PeopleViewKeyResultData> keyResults,
            PeopleViewRequest peopleViewRequest, PeopleViewData peopleViewData)
        {
            List<PeopleViewObjectives> objectiveList = new();
            try
            {
                List<PeopleViewObjectiveData> objectives = peopleViewData.Objectives.Where(x => keyResults.Select(y => y.GoalObjectiveId).Contains(x.GoalObjectiveId)).ToList();

                if (objectives.Count != 0)
                {
                    foreach (PeopleViewObjectiveData obj in objectives)
                    {
                        List<PeopleViewKeyResults> peopleViewKeyResults = new();
                        List<PeopleViewKeyResultData> keyDetails = peopleViewData.KeyResults.Where(x => x.GoalObjectiveId == obj.GoalObjectiveId && x.KrStatusId != (int)KrStatus.Declined && keyResults.Select(x => x.GoalKeyId).Contains(x.GoalKeyId)).ToList();
                        foreach (PeopleViewKeyResultData key in keyDetails)
                        {
                            if ((key.GoalStatusId == (int)GoalStatus.Draft && key.ImportedId == 0) || (key.GoalStatusId != (int)GoalStatus.Draft && key.ImportedId >= 0))
                            {
                                PeopleViewTeamData teamDetails = peopleViewData.Teams.FirstOrDefault(x => x.TeamId == key.TeamId);
                                string teamName = teamDetails == null ? "" : teamDetails.TeamName;
                                key.Progress = commonService.GetProgressIdWithFormula(key.DueDate, Convert.ToDateTime(peopleViewData.Cycle.CycleStartDate), Convert.ToDateTime(peopleViewData.Cycle.CycleEndDate), key.Score, peopleViewData.Cycle.CycleId);
                                PeopleViewKeyResults peopleViewKeyResultDto = new()
                                {
                                    KrId = key.GoalKeyId,
                                    KrName = key.KeyDescription,
                                    DueDate = key.DueDate,
                                    KrScore = key.Score,
                                    TeamId = key.TeamId,
                                    CreatedOn = key.CreatedOn,
                                    TeamName = teamName,
                                    Cycle = peopleViewData.Cycle.SymbolName + ", " + peopleViewData.Cycle.Cycleyear
                                };

                                GoalKeyAuditMapResponse krAudit = peopleViewData.Audits.FirstOrDefault(x => x.UpdatedGoalKeyId == peopleViewKeyResultDto.KrId);
                                DateTime lastUpdateTime = krAudit == null ? peopleViewKeyResultDto.CreatedOn : krAudit.UpdatedOn;
                                peopleViewKeyResultDto.KrLastUpdatedTime = lastUpdateTime;
                                peopleViewKeyResults.Add(peopleViewKeyResultDto);

                            }
                        }

                        if ((keyDetails.Count > 0 && keyDetails.Any(x => x.KrStatusId != (int)KrStatus.Declined && x.GoalStatusId != (int)GoalStatus.Draft)) || (obj.GoalStatusId == (int)GoalStatus.Draft && obj.ImportedId == 0))
                        {
                            obj.Progress = commonService.GetProgressIdWithFormula(obj.EndDate, Convert.ToDateTime(peopleViewData.Cycle?.CycleStartDate), Convert.ToDateTime(peopleViewData.Cycle?.CycleEndDate), obj.Score, peopleViewData.Cycle.CycleId);
                            PeopleViewTeamData teamDetails = peopleViewData.Teams.FirstOrDefault(x => x.TeamId == obj.TeamId);
                            string teamName = teamDetails == null ? "" : teamDetails.TeamName;
                            PeopleViewObjectives peopleViewResponseDto = new()
                            {
                                ObjectiveId = obj.GoalObjectiveId,
                                Name = obj.ObjectiveName,
                                DueDate = obj.EndDate,
                                Score = obj.Score,
                                ObjectiveStatusId = obj.GoalStatusId,
                                ObjectiveTypeId = obj.GoalTypeId,
                                TeamId = obj.TeamId,
                                CreatedOn = obj.CreatedOn,
                                PeopleViewKeyResults = peopleViewKeyResults,
                                ObjectiveType = (int)GoalType.GoalObjective,
                                TeamName = teamName,
                                Cycle = peopleViewData.Cycle.SymbolName + ", " + peopleViewData.Cycle.Cycleyear,
                                ObjectiveLastUpdatedTime = peopleViewKeyResults.Count <= 0 ? obj.CreatedOn : peopleViewKeyResults.ToList().OrderByDescending(x => x.KrLastUpdatedTime).FirstOrDefault()?.KrLastUpdatedTime,
                            };
                            objectiveList.Add(peopleViewResponseDto);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return objectiveList.OrderBy(x => x.ObjectiveType).ToList();
        }
        public void PeopleViewCommonResponse(PeopleViewResponse peopleViewResponse,
            PeopleViewRequest peopleViewRequest, PeopleViewData peopleViewData)
        {
            peopleViewResponse.PeopleViewObjectives = peopleViewRequest.PeopleViewObjectives;
            peopleViewResponse.EmployeeUniqueId = peopleViewRequest.EmployeeUniqueId;
            peopleViewResponse.ActionLevel = peopleViewRequest.ActionLevel;
            peopleViewResponse.NameList.AddRange(peopleViewRequest.NameList);
        }

        public Task<List<GoalObjective>> GetGoalObjectives(long empId, int cycleId, int year)
        {
            List<GoalObjective> objectives;
            objectives = (from goalObj in goalObjectiveRepo.GetQueryable()
                          where (goalObj.ObjectiveCycleId == cycleId && goalObj.EmployeeId == empId && goalObj.IsActive && goalObj.Year == year && goalObj.GoalStatusId != (int)GoalStatus.Archived && goalObj.Year == year)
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
                              DefaultGoalObjectiveId = goalObj.DefaultGoalObjectiveId,
                              IsDefaultGoalObjective = goalObj.IsDefaultGoalObjective,
                              GoalKey = goalObj.GoalKey.Where(x => (x.IsActive ?? true)
                              && x.GoalStatusId != (int)GoalStatus.Archived).ToList()
                          }).AsEnumerable().DistinctBy(x => x.GoalObjectiveId).OrderByDescending(x => x.GoalObjectiveId).ToList();
            return Task.FromResult(objectives);
        }

        public async Task<long> Recognition(long goalKeyId, long employeeId, UserIdentity identity, string jwtToken, long sourceId)
        {
            long id = 0;
            long keySourceId = sourceId != 0 ? sourceId : goalKeyId;
            GoalKey originalGoalKey = goalKeyRepo.GetQueryable().FirstOrDefault(x => x.IsActive == true && x.EmployeeId == employeeId && (x.GoalKeyId == keySourceId || x.Source == keySourceId));
            RecognitionAudit employeeRecognition = _recognitionAudit.GetQueryable().FirstOrDefaultAsync(x => x.GoalKeyId == goalKeyId && x.EmployeeId == employeeId && x.OriginalGoalKeyId == originalGoalKey.GoalKeyId).Result;

            if (employeeRecognition != null)
            {
                employeeRecognition.IsActive = true;
                employeeRecognition.UpdatedBy = identity.EmployeeId;
                employeeRecognition.UpdatedOn = DateTime.UtcNow;
                _recognitionAudit.Update(employeeRecognition);
                await UnitOfWorkAsync.SaveChangesAsync();
                id = employeeRecognition.RecognitionAuditId;
            }
            else
            {
                RecognitionAudit data = new RecognitionAudit
                {
                    GoalKeyId = goalKeyId,
                    EmployeeId = employeeId,
                    OriginalGoalKeyId = originalGoalKey.GoalKeyId,
                    CreatedBy = identity.EmployeeId,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true,
                    UpdatedBy = identity.EmployeeId,
                    UpdatedOn = DateTime.UtcNow,
                    SourceId = keySourceId
                };
                await _recognitionAudit.AddAsync(data);
                await UnitOfWorkAsync.SaveChangesAsync();

                id = data.RecognitionAuditId;
            }
            await _notificationService.RecognitionNotification(employeeId, goalKeyId, identity, jwtToken, sourceId).ConfigureAwait(false);
            return id;
        }
    }
}
