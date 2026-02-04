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
    public class AlignmentService : BaseService, IAlignmentService
    {
        private readonly ICommonService commonService;
        private readonly IRepositoryAsync<GoalObjective> goalObjectiveRepo;
        private readonly IRepositoryAsync<GoalKey> goalKeyRepo;
        private readonly IRepositoryAsync<Teams> teamRepo;
        public ILogger<AlignmentService> _logger { get; set; }
        private readonly IDapper _dapperService;
        private readonly IRepositoryAsync<Employees> employeeRepo;
        private readonly IRepositoryAsync<RecentSearchDetails> recentSearchDetailsRepo;

        public AlignmentService(IServicesAggregator servicesAggregateService,
            ILogger<AlignmentService> logger, ICommonService commonServices,
            IDapper dapperSerive) : base(servicesAggregateService, logger)
        {
            commonService = commonServices;
            goalObjectiveRepo = UnitOfWorkAsync.RepositoryAsync<GoalObjective>();
            _logger = logger;
            _dapperService = dapperSerive;
            goalKeyRepo = UnitOfWorkAsync.RepositoryAsync<GoalKey>();
            teamRepo = UnitOfWorkAsync.RepositoryAsync<Teams>();
            employeeRepo = UnitOfWorkAsync.RepositoryAsync<Employees>();
            recentSearchDetailsRepo = UnitOfWorkAsync.RepositoryAsync<RecentSearchDetails>();
        }


        public async Task<AlignmentMapViewResponse> OkrViewAllLevelResponseAsync(long employeeId,
            List<string> searchTexts, int cycleId, int year, bool isTeams, long teamId, UserIdentity userIdentity)
        {
            Logger.LogInformation("Alignment Service Log- OkrViewAllLevelResponseAsync Start Log");
            AlignmentMapViewResponse alignmentMapViewResponse = new AlignmentMapViewResponse();
            List<OkrViewResponse> finalResponse = new();
            List<OkrViewResponse> finalResult = new();
            List<OkrViewResponse> okrViewResponse = new();
            long ownerId = 0;

            List<GoalObjective> objectives = await GetGoalObjectives(employeeId, isTeams, teamId, cycleId, year);

            List<GoalObjective> myOkrs = objectives.Where(x => x.EmployeeId == employeeId).ToList();
            if (isTeams && teamId > 0)
            {
                ownerId = objectives.Count > 0 ? objectives.OrderByDescending(x => x.UpdatedOn).FirstOrDefault(x => x.TeamId == teamId).Owner : 0;
                myOkrs = objectives.Where(x => x.EmployeeId == ownerId).ToList();
                List<GoalObjective> collaboratorOkr = await commonService.GetCollaboratorOkr(cycleId, teamId, year);
                List<long> collaboratorOkrKeys = collaboratorOkr.Select(x => x.GoalObjectiveId).ToList();
                List<long> collaboratorResponse = goalObjectiveRepo.GetQueryable().Where(x => x.IsActive && collaboratorOkrKeys.Contains(x.ImportedId) && x.EmployeeId == employeeId).Select(x => x.ImportedId).ToList();
                collaboratorOkr.RemoveAll(x => x.IsActive && collaboratorResponse.Contains(x.GoalObjectiveId));
                objectives.AddRange(
                from okr in collaboratorOkr
                where !(objectives.Any(x => x.GoalObjectiveId == okr.GoalObjectiveId && okr.Owner == ownerId))
                select okr);
                myOkrs.AddRange(
                from okr in collaboratorOkr
                where !(myOkrs.Any(x => x.GoalObjectiveId == okr.GoalObjectiveId && okr.Owner == ownerId))
                select okr);
                myOkrs = myOkrs.AsEnumerable().DistinctBy(x => x.GoalObjectiveId).OrderByDescending(x => x.GoalObjectiveId).ThenBy(x => x.Sequence).ToList();
            }
            List<long> allObjIds = (from b in objectives select b.GoalObjectiveId).Distinct().ToList();
            List<GoalKey> allKeyResults = (from b in objectives from a in b.GoalKey select a).OrderByDescending(x => x.WeightId).Distinct().ToList();
            List<long> allUserIds = allKeyResults.Select(x => x.EmployeeId ?? 0)?.Distinct()?.ToList();
            List<long?> allTeamIds = allKeyResults.Select(x => x.TeamId)?.Distinct()?.ToList();

            allUserIds.Add(employeeId);
            allTeamIds.Add(teamId);
            allTeamIds.Add(userIdentity.OrganisationId);

            List<long> myKrIds = (from b in myOkrs from a in b.GoalKey select a.GoalKeyId).Distinct().ToList();
            List<long> allKrIds = (from a in allKeyResults select a.GoalKeyId).Distinct().ToList();

            List<long> myOkrKrIds = new List<long>();
            myOkrKrIds.AddRange(allObjIds);
            myOkrKrIds.AddRange(myKrIds);

            AlignmentMapsData alignmentMapsData = _dapperService.GetAllAlignmentMapsData(cycleId, employeeId, userIdentity.LastLoginDateTime, string.Join(",", allKrIds), string.Join(",", allTeamIds), string.Join(",", allUserIds), string.Join(",", myOkrKrIds));

            CycleLockDate lockDate = await commonService.IsOkrOpen(employeeId, cycleId, new List<UnLockLogResponse>(), alignmentMapsData.CycleMapResponse);
            alignmentMapViewResponse.IsLocked = alignmentMapsData.CycleMapResponse.CycleEndDate.Date < DateTime.Now.Date;
            alignmentMapViewResponse.IsScoreLocked = lockDate.IsScoreLocked;

            if (objectives.Count != 0)
            {
                foreach (GoalObjective obj in myOkrs)
                {
                    List<OkrViewKeyResults> okrViewKeyResults = new();
                    List<GoalKey> keyResults = new();
                    List<GoalKey> allSourceList = new();
                    List<string> parentIds = new();
                    List<GoalKey> keyDetails = obj.GoalKey?.OrderByDescending(x => x.WeightId).ToList();
                    List<KrUniqueIdDetails> krUniqueIdDetails = new();
                    List<int> krStatusId = new();

                    foreach (GoalKey key in keyDetails)
                    {
                        KrUniqueIdDetails krUniqueIdDetail = new KrUniqueIdDetails();
                        List<GoalKey> contributors = allKeyResults.Where(x => x.ImportedId == key.GoalKeyId).ToList();
                        GoalKey parentKr = allKeyResults.FirstOrDefault(x => x.GoalKeyId == key.ImportedId);
                        keyResults.AddRange(contributors);
                        key.Progress = commonService.GetProgressIdWithFormula(key.DueDate, Convert.ToDateTime(alignmentMapsData.CycleMapResponse.CycleStartDate), Convert.ToDateTime(alignmentMapsData.CycleMapResponse.CycleEndDate), key.Score, alignmentMapsData.CycleMapResponse.CycleId);
                        krStatusId.Add(key.KrStatusId ?? 0);

                        if (key.ImportedId != 0)
                        {
                            if (parentKr != null && parentKr.GoalObjectiveId != 0)
                                parentIds.Add(parentKr.GoalObjectiveId.ToString());
                            else
                                parentIds.Add(key.ImportedId.ToString());
                        }
                        if (parentKr != null)
                            allSourceList.Add(parentKr);

                        OkrViewKeyResults okrViewKeyResultDto = new()
                        {
                            KrId = key.GoalKeyId,
                            KrName = key.KeyDescription,
                            KrCurrentValue = key.CurrentValue.GetValueOrDefault(),
                            KrContributorValue = key.ContributorValue.GetValueOrDefault(),
                            KrProgress = key.Progress.GetValueOrDefault(),
                            KrScore = Math.Round(key.Score),
                            KrStartValue = key.StartValue.GetValueOrDefault(),
                            KrTargetValue = key.TargetValue.GetValueOrDefault(),
                            TeamId = key.TeamId.GetValueOrDefault(),
                            KrDueDate = key.DueDate,
                            KrStatusId = key.KrStatusId.GetValueOrDefault(),
                            CurrencyId = key.CurrencyId.GetValueOrDefault(),
                            MetricId = key.MetricId.GetValueOrDefault(),
                            AssignmentTypeId = key.AssignmentTypeId.GetValueOrDefault(),
                            EmployeeId = key.EmployeeId.GetValueOrDefault(),
                            KeyNotes = key.KeyNotes,
                            KrUniqueId = Guid.NewGuid().ToString(),
                            IsCollaborator = (key.IsActive ?? true) && key.ImportedId == 0 && key.TeamId == teamId && employeeId != key.Owner
                        };
                        krUniqueIdDetail.KrId = key.GoalKeyId;
                        krUniqueIdDetail.KrUniqueId = okrViewKeyResultDto.KrUniqueId;
                        krUniqueIdDetails.Add(krUniqueIdDetail);
                        okrViewKeyResultDto.OkrViewKeyContributors = await commonService.GetAllContributorMapAsync(contributors, key, parentKr, userIdentity, alignmentMapsData);
                        await OkrViewKeyCommonResponse(okrViewKeyResultDto, parentKr != null, contributors, parentKr, key, allKeyResults, userIdentity.EmployeeId, employeeId, alignmentMapsData);
                        okrViewKeyResults.Add(okrViewKeyResultDto);
                    }

                    if (krStatusId.All(x => x == (int)KrStatus.Pending))
                        parentIds = new List<string>();

                    List<long?> contributorList = keyResults.Where(x => x.KrStatusId == (int)KrStatus.Accepted)?.Select(x => x.EmployeeId).Distinct().ToList();
                    List<OkrViewContributors> contributorResponse = ContributorsCommonResponse(contributorList, alignmentMapsData.UserResponse, allSourceList, isTeams ? ownerId : employeeId, true);
                    if ((keyDetails.Count > 0 && keyDetails.Any(x => x.KrStatusId != (int)KrStatus.Declined && x.GoalStatusId != (int)GoalStatus.Draft)))
                    {
                        obj.Progress = commonService.GetProgressIdWithFormula(obj.EndDate, Convert.ToDateTime(alignmentMapsData.CycleMapResponse.CycleStartDate), Convert.ToDateTime(alignmentMapsData.CycleMapResponse?.CycleEndDate), obj.Score, alignmentMapsData.CycleMapResponse.CycleId);
                        OkrViewResponse objOkrViewResponseDto = new()
                        {
                            ObjectiveId = obj.GoalObjectiveId,
                            Name = obj.ObjectiveName,
                            DueDate = obj.EndDate,
                            EmployeeId = obj.EmployeeId,
                            IsPrivate = obj.IsPrivate,
                            IsSourceExist = obj.ImportedId != 0,
                            Progress = obj.Progress,
                            Score = obj.Score,
                            ObjectiveStatusId = obj.GoalStatusId,
                            ObjectiveTypeId = obj.GoalTypeId,
                            TeamId = obj.TeamId,
                            StartDate = obj.StartDate,
                            Owner = obj.Owner,
                            ObjectiveDescription = obj.ObjectiveDescription,
                            LinkedObjectiveId = obj.LinkedObjectiveId,
                            GoalNatureId = obj.GoalNatureId,
                            ParentId = obj.ImportedId,
                        };

                        objOkrViewResponseDto.Score = commonService.KeyScore(obj.Score);
                        objOkrViewResponseDto.IsMyOkr = true;
                        objOkrViewResponseDto.IsVirtualLink = objectives.Any(x => x.LinkedObjectiveId == objOkrViewResponseDto.ObjectiveId);

                        if (obj.TeamId > 0 && obj.Owner != 0)
                        {
                            GetTeamDetails(1, obj, objOkrViewResponseDto, new GoalKey(), new OkrViewKeyResults(), alignmentMapsData);
                        }
                        objOkrViewResponseDto.ObjectiveUniqueId = Guid.NewGuid().ToString();
                        bool isAligned = obj.CreatedBy == employeeId && obj.ImportedId != 0;
                        int contributorsCount = keyResults.Select(x => x.EmployeeId).Distinct().Count();
                        if (obj.ImportedId > 0)
                        {
                            GoalObjective parentObj = objectives.FirstOrDefault(x => x.GoalObjectiveId == obj.ImportedId);
                            objOkrViewResponseDto.ParentDueDate = parentObj?.EndDate;
                            objOkrViewResponseDto.ParentStartDate = parentObj?.StartDate;
                        }

                        GoalObjective parentLink = objectives.FirstOrDefault(x => x.GoalObjectiveId == objOkrViewResponseDto.LinkedObjectiveId);
                        objOkrViewResponseDto.IsParentVirtualIcon = parentLink != null;
                        if (objOkrViewResponseDto.IsParentVirtualIcon)
                        {
                            string uniqueId = await ParentVirtualLink(parentLink, userIdentity, employeeId, year, okrViewResponse, allKeyResults, objectives, alignmentMapsData);
                            parentIds.Add(uniqueId);
                        }
                        bool isContributorExists = keyResults.Any(x => x.KrStatusId == (int)KrStatus.Accepted) && okrViewKeyResults.Any(x => !x.IsCollaborator);
                        bool isSourceExists = allSourceList.Any() && okrViewKeyResults.Any(x => !x.IsCollaborator);
                        OkrViewCommonResponse(objOkrViewResponseDto, okrViewKeyResults,
                            contributorResponse, parentIds, isAligned, isContributorExists, isSourceExists,
                            obj.TeamId, alignmentMapsData.CycleMapResponse?.SymbolName + "," + " " + year,
                            (int)GoalType.GoalObjective, Constants.Falsemsg, contributorsCount, krStatusId,
                            objectives, alignmentMapsData.TeamMapResponse);

                        okrViewResponse.Add(objOkrViewResponseDto);
                        if (objOkrViewResponseDto.IsVirtualLink)
                        {
                            List<GoalObjective> contributorLinks = objectives.Where(x => x.LinkedObjectiveId == objOkrViewResponseDto.ObjectiveId).ToList();
                            await ContributorVirtualLink(contributorLinks, userIdentity, employeeId, year, okrViewResponse, objOkrViewResponseDto.ObjectiveUniqueId, allKeyResults, objectives, alignmentMapsData);
                        }
                        if (okrViewResponse != null && searchTexts.Count > 0 && searchTexts.Any())
                        {
                            searchTexts = searchTexts.ConvertAll(d => d.ToLower());
                            foreach (string searchText in searchTexts)
                            {
                                List<OkrViewResponse> queryData = new List<OkrViewResponse>();
                                if (okrViewResponse.Count > 0)
                                {
                                    switch (searchText)
                                    {
                                        case Constants.AtRisk:
                                            queryData.AddRange(okrViewResponse.Where(p =>
                                                    p.Progress == (int)ProgressMaster.AtRisk).ToList());
                                            break;

                                        case Constants.Lagging:
                                            queryData.AddRange(okrViewResponse.Where(p =>
                                                    p.Progress == (int)ProgressMaster.Lagging).ToList());
                                            break;

                                        case Constants.NotStarted:
                                            queryData.AddRange(okrViewResponse.Where(p =>
                                                    p.Progress == (int)ProgressMaster.NotStarted).ToList());
                                            break;

                                        case Constants.OnTrack:
                                            queryData.AddRange(okrViewResponse.Where(p =>
                                                    p.Progress == (int)ProgressMaster.OnTrack).ToList());
                                            break;

                                        case Constants.Assigned:
                                            queryData.AddRange(okrViewResponse.Where(p => p.ParentId > 0).ToList());
                                            break;

                                        case Constants.Individual:
                                            queryData.AddRange(okrViewResponse.Where(p => p.TeamId == Constants.Zero).ToList());
                                            break;

                                        case Constants.Aligned:
                                            queryData.AddRange(okrViewResponse.Where(p => p.IsAligned).ToList());
                                            break;
                                        case Constants.Aspirational:
                                            queryData.AddRange(okrViewResponse.Where(p => p.GoalNatureId == 1).ToList());
                                            break;
                                        case Constants.Committed:
                                            queryData.AddRange(okrViewResponse.Where(p => p.GoalNatureId == 2).ToList());
                                            break;
                                    }
                                    if (queryData.Count > 0)
                                    {
                                        finalResponse.AddRange(queryData);
                                        okrViewResponse = okrViewResponse.Except(finalResponse).ToList();
                                        if (keyResults.Count != Constants.Zero && krStatusId.Any(x => x == (int)KrStatus.Accepted) && objOkrViewResponseDto.OkrViewKeyResults.Any(x => !x.IsCollaborator))
                                        {
                                            await OkrViewContributorsResponse(keyResults.Distinct().ToList(), finalResponse, krUniqueIdDetails, year, userIdentity, 1, employeeId, objOkrViewResponseDto.ObjectiveUniqueId, objectives, allKeyResults, alignmentMapsData);
                                        }

                                        if (allSourceList.Count != Constants.Zero && krStatusId.Any(x => x == (int)KrStatus.Accepted) && objOkrViewResponseDto.OkrViewKeyResults.Any(x => !x.IsCollaborator))
                                        {
                                            await OkrViewSourceResponse(allSourceList.OrderByDescending(x => x.WeightId).ToList(), finalResponse, krUniqueIdDetails, year, userIdentity, -1, employeeId, objectives, allKeyResults, alignmentMapsData);
                                        }
                                    }
                                }
                            }
                        }
                        else if (okrViewResponse != null)
                        {
                            finalResponse = okrViewResponse;
                            if (keyResults.Count != Constants.Zero && krStatusId.Any(x => x == (int)KrStatus.Accepted) && objOkrViewResponseDto.OkrViewKeyResults.Any(x => x.IsCollaborator != true))
                            {
                                await OkrViewContributorsResponse(keyResults, finalResponse, krUniqueIdDetails, year, userIdentity, 1, employeeId, objOkrViewResponseDto.ObjectiveUniqueId, objectives, allKeyResults, alignmentMapsData);
                            }

                            if (allSourceList.Count != Constants.Zero && krStatusId.Any(x => x == (int)KrStatus.Accepted) && objOkrViewResponseDto.OkrViewKeyResults.Any(x => x.IsCollaborator != true))
                            {
                                await OkrViewSourceResponse(allSourceList, finalResponse, krUniqueIdDetails, year, userIdentity, -1, employeeId, objectives, allKeyResults, alignmentMapsData);
                            }
                        }
                    }
                }
            }

            if (isTeams)
            {
                finalResult.AddRange(finalResponse);
            }
            else
            {
                List<OkrViewResponse> userOkrs = finalResponse.Where(x => x.IsMyOkr).ToList();
                List<OkrViewResponse> pendingOrphanKrs = userOkrs.Where(x => x.KrStatusId == (int)KrStatus.Pending).ToList();
                List<OkrViewResponse> pendingOkrs = userOkrs.Where(x => x.OkrViewKeyResults.Any(y => y.KrStatusId == (int)KrStatus.Pending)).ToList();
                List<OkrViewResponse> remainingKrs = finalResponse.Except(pendingOrphanKrs).Except(pendingOkrs).ToList();
                finalResult.AddRange(pendingOrphanKrs);
                finalResult.AddRange(pendingOkrs);
                finalResult.AddRange(remainingKrs);
            }

            //At the time of search we dont need to see Pending OKRS of other users
            List<OkrViewResponse> finalResultForThirdUser = finalResult.Where(x => (x.KrStatusId != (int)KrStatus.Pending && x.ObjectiveType == (int)GoalType.GoalKey) || x.OkrViewKeyResults.Any(y => y.KrStatusId != (int)KrStatus.Pending)).ToList();

            List<OkrViewResponse> okrViewResult = new List<OkrViewResponse>();

            List<OkrViewResponse> groupedList = new List<OkrViewResponse>();
            List<string> distinctParentIds = new List<string>();

            if (employeeId != userIdentity.EmployeeId)
                okrViewResult = finalResultForThirdUser;
            else
                okrViewResult = finalResult;

            List<OkrViewResponse> finalList = new List<OkrViewResponse>();

            IEnumerable<List<OkrViewResponse>> newList = from myOkr in okrViewResult.ToList().GroupBy(x => x.Parent.FirstOrDefault()) select myOkr.ToList();
            finalList = newList.SelectMany(x => x).ToList();

            IEnumerable<List<string>> parents = finalList.Where(x => x.Parent.Count > 1 && x.IsMyOkr).Select(y => y.Parent);
            foreach (string item in parents.SelectMany(array => array.Where(item => !distinctParentIds.Contains(item))))
            {
                distinctParentIds.Add(item);
                List<OkrViewResponse> similarParentIdParent =
                finalList.Where(x => x.Parent.Any(y => y == item) && x.IsMyOkr).ToList();
                foreach (OkrViewResponse myOkr in similarParentIdParent)
                {
                    if (groupedList.Any(x => x.ObjectiveId == myOkr.ObjectiveId))
                    {
                        groupedList.RemoveAll(x => x.ObjectiveId == myOkr.ObjectiveId);
                        groupedList.Add(myOkr);
                    }
                    else
                    {
                        groupedList.Add(myOkr);
                    }

                }
            }

            // Impersonate Audit Log            
            if (userIdentity.IsImpersonatedUser)
            {
                AuditLogRequest auditLogRequest = new AuditLogRequest
                {
                    ActivityName = Constants.ViewAlignmentMapsAndPerformActions,
                    ActivityDescription = "Viewed Allignment Map",
                    TransactionId = 0
                };
                await commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
            }
            IEnumerable<long> newGroupedList = groupedList.Select(x => x.ObjectiveId);
            finalList.RemoveAll(x => newGroupedList.Contains(x.ObjectiveId));
            finalList.AddRange(groupedList);

            alignmentMapViewResponse.OkrViewResponses = finalList;

            return alignmentMapViewResponse;
        }


        public async Task<List<AlignmentMapOkrViewResponse>> AlignmentMapOkrs(long empId, int cycleId, long teamId, UserIdentity userIdentity)
        {
            List<AlignmentMapOkrViewResponse> alignmentMapOkr = new List<AlignmentMapOkrViewResponse>();
            List<long> empIds = new List<long>();
            List<GoalObjective> objectives = await goalObjectiveRepo.GetQueryable().Where(x => x.IsActive && x.EmployeeId == empId && x.ObjectiveCycleId == cycleId && x.GoalStatusId == (int)GoalStatus.Public).OrderByDescending(x => x.GoalObjectiveId).ToListAsync();
            List<long> parentObjIds = objectives.Select(x => x.ImportedId).ToList();
            List<GoalObjective> parentObjectives = await goalObjectiveRepo.GetQueryable().Where(x => parentObjIds.Contains(x.GoalObjectiveId) && x.IsActive == true).ToListAsync();
            List<Teams> teamDetails = await teamRepo.GetQueryable().ToListAsync();
            if (teamId > 0)
            {
                long? teamHead = teamDetails.FirstOrDefault(x => x.TeamId == teamId && x.IsActive).TeamHead;
                objectives = await goalObjectiveRepo.GetQueryable().Where(x => x.IsActive && x.EmployeeId == teamHead && x.GoalStatusId == (int)GoalStatus.Public && x.TeamId == teamId && x.ObjectiveCycleId == cycleId).OrderByDescending(x => x.GoalObjectiveId).ToListAsync();
            }
            List<long> objectiveIds = objectives.Select(x => x.GoalObjectiveId).ToList();
            List<GoalObjective> linkedObjectives = await goalObjectiveRepo.GetQueryable().Where(x => x.IsActive && objectiveIds.Contains(x.LinkedObjectiveId)).ToListAsync();
            List<long> linkedEmployeeIds = linkedObjectives.Select(x => x.EmployeeId).ToList();
            empIds.AddRange(linkedEmployeeIds);
            List<GoalKey> keyResults = await goalKeyRepo.GetQueryable().Where(x => objectiveIds.Contains(x.GoalObjectiveId) && x.IsActive == true).ToListAsync();
            IEnumerable<long?> parentKeyIds = keyResults.Select(x => x.ImportedId);
            List<GoalKey> parentKeyResults = await goalKeyRepo.GetQueryable().Where(x => parentKeyIds.Contains(x.GoalKeyId) && x.IsActive == true).ToListAsync();
            empIds.AddRange(keyResults.Select(x => (long)x.EmployeeId).Distinct().ToList());
            List<long?> importedId = keyResults.Select(x => x.ImportedId).ToList();
            List<long> goalkeyIds = keyResults.Select(x => x.GoalKeyId).ToList();
            List<GoalKey> contributor = await goalKeyRepo.GetQueryable().Where(x => goalkeyIds.Contains((long)x.ImportedId) && x.IsActive == true && x.CycleId == cycleId).ToListAsync();
            List<long?> childTeamsId = contributor.Select(x => x.ImportedId).ToList();
            List<GoalKey> childKeyResults = await goalKeyRepo.GetQueryable().Where(x => childTeamsId.Contains(x.GoalKeyId) && x.IsActive == true).ToListAsync();
            empIds.AddRange(contributor.Select(x => (long)x.EmployeeId));
            List<GoalKey> parents = await goalKeyRepo.GetQueryable().Where(x => importedId.Contains(x.GoalKeyId) && x.IsActive == true && x.CycleId == cycleId).ToListAsync();
            empIds.AddRange(parents.Select(x => (long)x.EmployeeId));
            empIds.Add(empId);
            List<Employees> empDetails = await employeeRepo.GetQueryable().Where(x => empIds.Contains(x.EmployeeId)).ToListAsync();
            foreach (GoalObjective obj in objectives)
            {
                List<VirtualOKRs> virtualOkrs = GetVirtualOkr(linkedObjectives, teamDetails, empDetails, obj);
                List<AlignmentMapKRViewResponse> alignmentMapKRViewResponse = new List<AlignmentMapKRViewResponse>();
                List<GoalKey> keyDetails = keyResults.Where(x => x.GoalObjectiveId == obj.GoalObjectiveId).ToList();
                Teams objTeam = teamDetails.FirstOrDefault(x => x.TeamId == obj.TeamId);
                foreach (GoalKey item in keyDetails)
                {
                    List<AlignmentMapKRViewResponse> alignmentMapChildViewResponse = new List<AlignmentMapKRViewResponse>();
                    List<AlignmentMapKRViewResponse> alignmentMapParentViewResponse = new List<AlignmentMapKRViewResponse>();
                    List<GoalKey> childs = contributor.Where(x => x.ImportedId == item.GoalKeyId).ToList();
                    List<GoalKey> parent = parents.Where(x => x.GoalKeyId == item.ImportedId).ToList();
                    Teams keyTeam = teamDetails.FirstOrDefault(x => x.TeamId == item.TeamId);
                    foreach (GoalKey child in childs)
                    {
                        Teams eachTeam = teamDetails.FirstOrDefault(x => x.TeamId == child.TeamId);
                        alignmentMapChildViewResponse.Add(new AlignmentMapKRViewResponse
                        {
                            EmployeeId = (long)child.EmployeeId,
                            KeyDescription = child.KeyDescription,
                            GoalKeyId = child.GoalKeyId,
                            KrProgress = (int)child.Progress,
                            KrScore = commonService.KeySourceRoundOff(child.Score),
                            RealScore = child.GoalStatusId == (int)GoalStatus.Public && !child.IsGroupTarget ? commonService.GetRealScore(item, child) : child.IsGroupTarget ? child.Score : 0,
                            ImportedId = (long)child.ImportedId,
                            ConfidenceId = child.ConfidenceId,
                            TeamName = child.TeamId == 0 ? "" : eachTeam == null ? "" : eachTeam.TeamName,
                            BackGroundColorCode = child.TeamId == 0 ? "" : eachTeam == null ? "" : eachTeam.BackGroundColorCode,
                            ColorCode = child.TeamId == 0 ? "" : eachTeam == null ? "" : eachTeam.Colorcode,
                            TeamLogoImagePath = "",
                            CreatedBy = child.CreatedBy,
                            TeamId = (long)child.TeamId,
                            OwnerName = empDetails == null ? "" : empDetails.FirstOrDefault(x => x.EmployeeId == child.EmployeeId).FirstName + " " + empDetails.FirstOrDefault(x => x.EmployeeId == child.EmployeeId).LastName,
                            FullName = empDetails == null ? "" : empDetails.FirstOrDefault(x => x.EmployeeId == child.EmployeeId).FirstName + " " + empDetails.FirstOrDefault(x => x.EmployeeId == child.EmployeeId).LastName,
                            OwnerImagePath = empDetails == null ? "" : empDetails.FirstOrDefault(x => x.EmployeeId == child.EmployeeId).ImagePath,
                            ImagePath = empDetails == null ? "" : empDetails.FirstOrDefault(x => x.EmployeeId == child.EmployeeId).ImagePath,
                            ParentTeamDetails = child.ImportedId > 0 ? commonService.ParentTeamDetailsImportOkr((int)GoalType.GoalKey, (long)child.ImportedId, teamDetails, (long)child.TeamId, childKeyResults, parentObjectives) : null,
                            DueDate = child.DueDate,
                            IsAligned = child.ImportedId > 0 && child.CreatedBy == child.EmployeeId,
                            IsDefaultGoalKey = child.IsDefaultGoalKey,
                            DefaultGoalKeyId = child.DefaultGoalKeyId
                        });
                    }
                    foreach (GoalKey par in parent)
                    {
                        Teams eachTeam = teamDetails.FirstOrDefault(x => x.TeamId == par.TeamId);
                        alignmentMapParentViewResponse.Add(new AlignmentMapKRViewResponse
                        {
                            EmployeeId = (long)par.EmployeeId,
                            KeyDescription = par.KeyDescription,
                            GoalKeyId = par.GoalKeyId,
                            KrProgress = (int)par.Progress,
                            KrScore = commonService.KeySourceRoundOff(par.Score),
                            RealScore = par.GoalStatusId == (int)GoalStatus.Public && !par.IsGroupTarget ? commonService.GetRealScore(item, par) : par.IsGroupTarget ? par.Score : 0,
                            ImportedId = (long)par.ImportedId,
                            ConfidenceId = par.ConfidenceId,
                            TeamName = par.TeamId == 0 ? "" : eachTeam == null ? "" : eachTeam.TeamName,
                            BackGroundColorCode = par.TeamId == 0 ? "" : eachTeam == null ? "" : eachTeam.BackGroundColorCode,
                            ColorCode = par.TeamId == 0 ? "" : eachTeam == null ? "" : eachTeam.Colorcode,
                            TeamLogoImagePath = "",
                            CreatedBy = par.CreatedBy,
                            TeamId = (long)par.TeamId,
                            OwnerName = empDetails == null ? "" : empDetails.FirstOrDefault(x => x.EmployeeId == par.EmployeeId).FirstName + " " + empDetails.FirstOrDefault(x => x.EmployeeId == par.EmployeeId).LastName,
                            FullName = empDetails == null ? "" : empDetails.FirstOrDefault(x => x.EmployeeId == par.EmployeeId).FirstName + " " + empDetails.FirstOrDefault(x => x.EmployeeId == par.EmployeeId).LastName,
                            OwnerImagePath = empDetails == null ? "" : empDetails.FirstOrDefault(x => x.EmployeeId == par.EmployeeId).ImagePath,
                            ImagePath = empDetails == null ? "" : empDetails.FirstOrDefault(x => x.EmployeeId == par.EmployeeId).ImagePath,
                            ParentTeamDetails = par.ImportedId > 0 ? commonService.ParentTeamDetailsImportOkr((int)GoalType.GoalKey, (long)par.ImportedId, teamDetails, (long)par.TeamId, parentKeyResults, parentObjectives) : null,
                            DueDate = par.DueDate,
                            IsDefaultGoalKey = par.IsDefaultGoalKey,
                            DefaultGoalKeyId = par.DefaultGoalKeyId
                        });
                    }
                    alignmentMapKRViewResponse.Add(new AlignmentMapKRViewResponse
                    {
                        EmployeeId = (long)item.EmployeeId,
                        KeyDescription = item.KeyDescription,
                        GoalKeyId = item.GoalKeyId,
                        KrProgress = (int)item.Progress,
                        KrScore = commonService.KeySourceRoundOff(item.Score),
                        RealScore = item.GoalStatusId == (int)GoalStatus.Public && !item.IsGroupTarget ? commonService.GetRealScore(item, item) : item.IsGroupTarget ? item.Score : 0,
                        ImportedId = (long)item.ImportedId,
                        ConfidenceId = item.ConfidenceId,
                        Child = new ParentAndChildContributors
                        {
                            AssignedCount = alignmentMapChildViewResponse.Count(x => !x.IsAligned),
                            AlignedCount = alignmentMapChildViewResponse.Count(x => x.IsAligned),
                            ParentChildContributors = alignmentMapChildViewResponse
                        },
                        Parent = new ParentAndChildContributors
                        {
                            AlignedCount = 0,
                            AssignedCount = 0,
                            ParentChildContributors = alignmentMapParentViewResponse
                        },
                        TeamName = item.TeamId == 0 ? "" : keyTeam == null ? "" : keyTeam.TeamName,
                        BackGroundColorCode = item.TeamId == 0 ? "" : keyTeam == null ? "" : keyTeam.BackGroundColorCode,
                        ColorCode = item.TeamId == 0 ? "" : keyTeam == null ? "" : keyTeam.Colorcode,
                        TeamLogoImagePath = "",
                        TeamId = (long)item.TeamId,
                        CreatedBy = item.CreatedBy,
                        OwnerName = empDetails == null ? "" : empDetails.FirstOrDefault(x => x.EmployeeId == item.EmployeeId).FirstName + " " + empDetails.FirstOrDefault(x => x.EmployeeId == item.EmployeeId).LastName,
                        FullName = empDetails == null ? "" : empDetails.FirstOrDefault(x => x.EmployeeId == item.EmployeeId).FirstName + " " + empDetails.FirstOrDefault(x => x.EmployeeId == item.EmployeeId).LastName,
                        OwnerImagePath = empDetails == null ? "" : empDetails.FirstOrDefault(x => x.EmployeeId == item.EmployeeId).ImagePath,
                        ImagePath = empDetails == null ? "" : empDetails.FirstOrDefault(x => x.EmployeeId == item.EmployeeId).ImagePath,
                        ParentTeamDetails = item.ImportedId > 0 ? commonService.ParentTeamDetailsImportOkr((int)GoalType.GoalKey, (long)item.ImportedId, teamDetails, (long)item.TeamId, parentKeyResults, parentObjectives) : null,
                        IsAligned = item.ImportedId > 0 && item.CreatedBy == item.EmployeeId,
                        DueDate = item.DueDate,
                        IsDefaultGoalKey = item.IsDefaultGoalKey,
                        DefaultGoalKeyId = item.DefaultGoalKeyId
                    });
                }
                alignmentMapOkr.Add(new AlignmentMapOkrViewResponse
                {
                    GoalObjectiveId = obj.GoalObjectiveId,
                    ObjectiveName = obj.ObjectiveName,
                    TeamId = obj.TeamId,
                    TeamName = obj.TeamId == 0 ? "" : objTeam == null ? "" : objTeam.TeamName,
                    BackGroundColorCode = obj.TeamId == 0 ? "" : objTeam == null ? "" : objTeam.BackGroundColorCode,
                    ColorCode = obj.TeamId == 0 ? "" : objTeam == null ? "" : objTeam.Colorcode,
                    TeamLogoImagePath = "",
                    Score = commonService.KeySourceRoundOff(obj.Score),
                    Progress = obj.Progress,
                    EmployeeId = obj.EmployeeId,
                    LinkedObjectiveId = obj.LinkedObjectiveId,
                    OkrViewKeyResults = alignmentMapKRViewResponse,
                    VirtualOKRs = virtualOkrs,
                    IsVirtualLink = virtualOkrs.Count > 0,
                    ParentTeamDetails = obj.ImportedId > 0 ? commonService.ParentTeamDetailsImportOkr((int)GoalType.GoalObjective, (long)obj.ImportedId, teamDetails, (long)obj.TeamId, parentKeyResults, parentObjectives) : null,
                    DueDate = obj.EndDate,
                    IsDefaultGoalObjective = obj.IsDefaultGoalObjective,
                    DefaultGoalObjectiveId = obj.DefaultGoalObjectiveId
                });
            }

            if (empId != userIdentity.EmployeeId)
            {
                CreateRecentSearchRequest recentSearch = new CreateRecentSearchRequest
                {
                    SearchId = empId,
                    SearchType = (int)RecentSearchType.Users,
                    SearchText = empDetails.FirstOrDefault(x => x.EmployeeId == empId).FirstName + " " + empDetails.FirstOrDefault(x => x.EmployeeId == empId).LastName,
                    ModuleId = (int)RecentSearchModule.Alignment

                };
                await commonService.CreateRecentSearches(recentSearch, userIdentity).ConfigureAwait(false);
            }

            return alignmentMapOkr;
        }

        public async Task<List<ContributorsAndParentKR>> AllKrs(long employeeId,
             int cycleId, int year, bool isTeams, long teamId, UserIdentity userIdentity)
        {
            List<ContributorsAndParentKR> allKrList = new List<ContributorsAndParentKR>();
            List<GoalObjective> objectives = await GetGoalObjectives(employeeId, isTeams, teamId, cycleId, year);
            List<Teams> teamDetails = teamRepo.GetQueryable().ToList();
            List<GoalKey> allKeyResults = objectives.SelectMany(x => x.GoalKey).ToList();
            IEnumerable<long?> empIds = allKeyResults.Select(x => x.EmployeeId);
            List<Employees> empDetails = employeeRepo.GetQueryable().Where(x => empIds.Contains(x.EmployeeId)).ToList();
            foreach (GoalKey key in allKeyResults)
            {
                List<GoalKey> contributorList = allKeyResults.Where(x => x.ImportedId == key.GoalKeyId).ToList();
                Teams keyTeam = teamDetails.FirstOrDefault(x => x.TeamId == key.TeamId);
                allKrList.Add(new ContributorsAndParentKR
                {
                    EmployeeId = (long)key.EmployeeId,
                    GoalKeyId = key.GoalKeyId,
                    KrProgress = (int)key.Progress,
                    KrScore = commonService.KeySourceRoundOff(key.Score),
                    RealScore = key.GoalStatusId == (int)GoalStatus.Public && !key.IsGroupTarget ? commonService.GetRealScore(key, key) : key.IsGroupTarget ? key.Score : 0,
                    ImportedId = (long)key.ImportedId,
                    ConfidenceId = key.ConfidenceId,
                    TeamName = key.TeamId == 0 ? "" : keyTeam == null ? "" : keyTeam.TeamName,
                    BackGroundColorCode = key.TeamId == 0 ? "" : keyTeam == null ? "" : keyTeam.BackGroundColorCode,
                    ColorCode = key.TeamId == 0 ? "" : keyTeam == null ? "" : keyTeam.Colorcode,
                    TeamLogoImagePath = "",
                    TeamId = (long)key.TeamId,
                    Name = empDetails == null ? "" : empDetails.FirstOrDefault(x => x.EmployeeId == key.EmployeeId).FirstName + " " + empDetails.FirstOrDefault(x => x.EmployeeId == key.EmployeeId).LastName,
                    FirstName = empDetails == null ? "" : empDetails.FirstOrDefault(x => x.EmployeeId == key.EmployeeId).FirstName,
                    LastName = empDetails == null ? "" : empDetails.FirstOrDefault(x => x.EmployeeId == key.EmployeeId).LastName,
                    ImagePath = empDetails == null ? "" : empDetails.FirstOrDefault(x => x.EmployeeId == key.EmployeeId).ImagePath,
                    ParentTeamDetails = key.ImportedId > 0 ? commonService.ParentTeamDetailsImportOkr((int)GoalType.GoalKey, (long)key.ImportedId, teamDetails, (long)key.TeamId, allKeyResults, objectives) : null,
                    ChildContributorsId = contributorList.Count > 0 ? contributorList.Select(x => x.GoalKeyId).ToList() : new List<long>(),
                    Child = await GetContributors(contributorList.Select(x => x.GoalKeyId).ToList(), teamDetails, empDetails, userIdentity, allKeyResults, new List<GoalObjective>()),
                    ParentSourceId = (long)key.ImportedId,
                    Parent = await GetParent((long)key.ImportedId, teamDetails, empDetails, userIdentity, allKeyResults, new List<GoalObjective>()),
                    DueDate = key.DueDate,
                    IsDefaultGoalKey = key.IsDefaultGoalKey,
                    DefaultGoalKeyId = key.DefaultGoalKeyId

                });
            }
            return allKrList;
        }

        public async Task<ParentAndChildContributors> GetContributors(List<long> goalKeyId, List<Teams> teamDetails, List<Employees> empDetails, UserIdentity userIdentity, List<GoalKey> keyResults, List<GoalObjective> objectives)
        {
            List<GoalKey> goalKeyDetails = await goalKeyRepo.GetQueryable().Where(x => goalKeyId.Contains(x.GoalKeyId)).ToListAsync();
            List<AlignmentMapKRViewResponse> list = new List<AlignmentMapKRViewResponse>();
            foreach (GoalKey item in goalKeyDetails)
            {
                Teams keyTeam = teamDetails.FirstOrDefault(x => x.TeamId == item.TeamId);
                list.Add(new AlignmentMapKRViewResponse
                {
                    EmployeeId = (long)item.EmployeeId,
                    KeyDescription = item.KeyDescription,
                    GoalKeyId = item.GoalKeyId,
                    KrProgress = (int)item.Progress,
                    KrScore = commonService.KeySourceRoundOff(item.Score),
                    RealScore = item.GoalStatusId == (int)GoalStatus.Public && !item.IsGroupTarget ? commonService.GetRealScore(item, item) : item.IsGroupTarget ? item.Score : 0,
                    ImportedId = (long)item.ImportedId,
                    ConfidenceId = item.ConfidenceId,
                    TeamName = item.TeamId == 0 ? "" : keyTeam == null ? "" : keyTeam.TeamName,
                    BackGroundColorCode = item.TeamId == 0 ? "" : keyTeam == null ? "" : keyTeam.BackGroundColorCode,
                    ColorCode = item.TeamId == 0 ? "" : keyTeam == null ? "" : keyTeam.Colorcode,
                    TeamLogoImagePath = "",
                    TeamId = (long)item.TeamId,
                    CreatedBy = item.CreatedBy,
                    OwnerName = empDetails == null ? "" : empDetails.FirstOrDefault(x => x.EmployeeId == item.EmployeeId).FirstName + " " + empDetails.FirstOrDefault(x => x.EmployeeId == item.EmployeeId).LastName,
                    FullName = empDetails == null ? "" : empDetails.FirstOrDefault(x => x.EmployeeId == item.EmployeeId).FirstName + " " + empDetails.FirstOrDefault(x => x.EmployeeId == item.EmployeeId).LastName,
                    OwnerImagePath = empDetails == null ? "" : empDetails.FirstOrDefault(x => x.EmployeeId == item.EmployeeId).ImagePath,
                    ImagePath = empDetails == null ? "" : empDetails.FirstOrDefault(x => x.EmployeeId == item.EmployeeId).ImagePath,
                    ParentTeamDetails = item.ImportedId > 0 ? commonService.ParentTeamDetailsImportOkr((int)GoalType.GoalKey, (long)item.ImportedId, teamDetails, (long)item.TeamId, keyResults, objectives) : null,
                    IsAligned = item.ImportedId > 0 && item.CreatedBy == item.EmployeeId,
                    DueDate = item.DueDate,
                    DefaultGoalKeyId = item.DefaultGoalKeyId,
                    IsDefaultGoalKey = item.IsDefaultGoalKey
                });
            }

            ParentAndChildContributors childContributors = new ParentAndChildContributors
            {
                AssignedCount = list.Count(x => !x.IsAligned),
                AlignedCount = list.Count(x => x.IsAligned),
                ParentChildContributors = list
            };

            return childContributors;
        }

        public async Task<ParentAndChildContributors> GetParent(long goalKeyId, List<Teams> teamDetails, List<Employees> empDetails, UserIdentity userIdentity, List<GoalKey> keyResults, List<GoalObjective> objectives)
        {
            List<GoalKey> goalKeyDetails = await goalKeyRepo.GetQueryable().Where(x => x.GoalKeyId == goalKeyId && x.IsActive == true).ToListAsync();
            List<AlignmentMapKRViewResponse> list = new List<AlignmentMapKRViewResponse>();

            foreach (GoalKey item in goalKeyDetails)
            {
                Teams keyTeam = teamDetails.FirstOrDefault(x => x.TeamId == item.TeamId);
                list.Add(new AlignmentMapKRViewResponse
                {
                    EmployeeId = (long)item.EmployeeId,
                    KeyDescription = item.KeyDescription,
                    GoalKeyId = item.GoalKeyId,
                    KrProgress = (int)item.Progress,
                    KrScore = commonService.KeySourceRoundOff(item.Score),
                    ImportedId = (long)item.ImportedId,
                    ConfidenceId = item.ConfidenceId,
                    TeamName = item.TeamId == 0 ? "" : keyTeam == null ? "" : keyTeam.TeamName,
                    BackGroundColorCode = item.TeamId == 0 ? "" : keyTeam == null ? "" : keyTeam.BackGroundColorCode,
                    ColorCode = item.TeamId == 0 ? "" : keyTeam == null ? "" : keyTeam.Colorcode,
                    TeamLogoImagePath = "",
                    TeamId = (long)item.TeamId,
                    CreatedBy = item.CreatedBy,
                    OwnerName = empDetails == null ? "" : empDetails.FirstOrDefault(x => x.EmployeeId == item.EmployeeId).FirstName + " " + empDetails.FirstOrDefault(x => x.EmployeeId == item.EmployeeId).LastName,
                    FullName = empDetails == null ? "" : empDetails.FirstOrDefault(x => x.EmployeeId == item.EmployeeId).FirstName + " " + empDetails.FirstOrDefault(x => x.EmployeeId == item.EmployeeId).LastName,
                    OwnerImagePath = empDetails == null ? "" : empDetails.FirstOrDefault(x => x.EmployeeId == item.EmployeeId).ImagePath,
                    ImagePath = empDetails == null ? "" : empDetails.FirstOrDefault(x => x.EmployeeId == item.EmployeeId).ImagePath,
                    ParentTeamDetails = item.ImportedId > 0 ? commonService.ParentTeamDetailsImportOkr((int)GoalType.GoalKey, (long)item.ImportedId, teamDetails, (long)item.TeamId, keyResults, objectives) : null,
                    IsAligned = item.ImportedId > 0 && item.CreatedBy == item.EmployeeId,
                    DueDate = item.DueDate,
                    DefaultGoalKeyId = item.DefaultGoalKeyId,
                    IsDefaultGoalKey = item.IsDefaultGoalKey
                });
            }

            ParentAndChildContributors childContributors = new ParentAndChildContributors
            {
                AssignedCount = 0,
                AlignedCount = 0,
                ParentChildContributors = list
            };

            return childContributors;
        }

        public async Task<AlignmentMapDirectReporteesResponse> DirectReporteesResponse(long empId)
        {
            List<long> empIds = new List<long>();
            List<DirectReportResponse> directReportees = new List<DirectReportResponse>();
            List<DirectReportResponse> recentSearch = new List<DirectReportResponse>();
            List<RecentSearchDetails> recentDetails = await recentSearchDetailsRepo.GetQueryable().Where(x => x.CreatedBy == empId && x.IsActive && x.ModuleId == (int)RecentSearchModule.Alignment).OrderByDescending(x => x.RecentSearchDetailsId).ToListAsync();
            List<Employees> reportingDetails = await employeeRepo.GetQueryable().Where(x => x.ReportingTo == empId && x.IsActive).ToListAsync();
            empIds.AddRange(recentDetails.Select(x => x.SearchId).ToList());
            empIds.AddRange(reportingDetails.Select(x => x.EmployeeId).ToList());
            List<Employees> userDetails = await employeeRepo.GetQueryable().Where(x => empIds.Contains(x.EmployeeId)).ToListAsync();
            foreach (RecentSearchDetails recent in recentDetails)
            {
                recentSearch.Add(new DirectReportResponse
                {
                    EmployeeId = recent.SearchId,
                    IsRecentSearch = true,
                    FirstName = userDetails.FirstOrDefault(x => x.EmployeeId == recent.SearchId).FirstName,
                    LastName = userDetails.FirstOrDefault(x => x.EmployeeId == recent.SearchId).LastName,
                    Name = userDetails.FirstOrDefault(x => x.EmployeeId == recent.SearchId).FirstName + " " + userDetails.FirstOrDefault(x => x.EmployeeId == recent.SearchId).LastName,
                    ImagePath = userDetails.FirstOrDefault(x => x.EmployeeId == recent.SearchId).ImagePath,
                    EmailId = userDetails.FirstOrDefault(x => x.EmployeeId == recent.SearchId).EmailId,
                    Designation = userDetails.FirstOrDefault(x => x.EmployeeId == recent.SearchId).Designation,

                });
            }
            foreach (Employees reporting in reportingDetails)
            {
                directReportees.Add(new DirectReportResponse
                {
                    EmployeeId = reporting.EmployeeId,
                    IsRecentSearch = false,
                    FirstName = userDetails.FirstOrDefault(x => x.EmployeeId == reporting.EmployeeId).FirstName,
                    LastName = userDetails.FirstOrDefault(x => x.EmployeeId == reporting.EmployeeId).LastName,
                    Name = userDetails.FirstOrDefault(x => x.EmployeeId == reporting.EmployeeId).FirstName + " " + userDetails.FirstOrDefault(x => x.EmployeeId == reporting.EmployeeId).LastName,
                    ImagePath = userDetails.FirstOrDefault(x => x.EmployeeId == reporting.EmployeeId).ImagePath,
                    EmailId = userDetails.FirstOrDefault(x => x.EmployeeId == reporting.EmployeeId).EmailId,
                    Designation = userDetails.FirstOrDefault(x => x.EmployeeId == reporting.EmployeeId).Designation,

                });
            }

            AlignmentMapDirectReporteesResponse alignment = new AlignmentMapDirectReporteesResponse
            {
                RecentSearch = recentSearch.GroupBy(x => x.EmployeeId).Select(x => x.FirstOrDefault()).Take(5).ToList(),
                ALignmentDirectResponse = directReportees
            };

            return alignment;
        }

        public async Task ContributorVirtualLink(List<GoalObjective> virtualLink, UserIdentity userIdentity, long employeeId, int year, List<OkrViewResponse> okrViewResponses, string uniqueId, List<GoalKey> allGoalKeyResults, List<GoalObjective> allGoalObjectives, AlignmentMapsData alignmentMapsData)
        {
            foreach (GoalObjective item in virtualLink)
            {
                List<OkrViewKeyResults> okrViewKeyResults = new List<OkrViewKeyResults>();
                List<GoalKey> keyResults = new List<GoalKey>();
                List<string> parentIds = new List<string>();
                List<GoalKey> keyDetails = item.GoalKey.ToList();

                foreach (GoalKey result in keyDetails)
                {
                    if ((result.GoalStatusId != (int)GoalStatus.Draft && result.ImportedId >= 0))
                    {
                        List<GoalKey> contributors = allGoalKeyResults.Where(x => x.ImportedId == result.GoalKeyId).ToList();
                        keyResults.AddRange(contributors);
                        result.Progress = commonService.GetProgressIdWithFormula(result.DueDate, Convert.ToDateTime(alignmentMapsData.CycleMapResponse.CycleStartDate), Convert.ToDateTime(alignmentMapsData.CycleMapResponse.CycleEndDate), result.Score, alignmentMapsData.CycleMapResponse.CycleId);
                        OkrViewKeyResults okrViewKeyResultDto = new()
                        {
                            KrId = result.GoalKeyId,
                            KrName = result.KeyDescription,
                            KrCurrentValue = result.CurrentValue.GetValueOrDefault(),
                            KrContributorValue = result.ContributorValue.GetValueOrDefault(),
                            KrProgress = result.Progress.GetValueOrDefault(),
                            KrScore = Math.Round(result.Score),
                            KrStartValue = result.StartValue.GetValueOrDefault(),
                            KrTargetValue = result.TargetValue.GetValueOrDefault(),
                            TeamId = result.TeamId.GetValueOrDefault(),
                            KrDueDate = result.DueDate,
                            KrStatusId = result.KrStatusId.GetValueOrDefault(),
                            CurrencyId = result.CurrencyId.GetValueOrDefault(),
                            MetricId = result.MetricId.GetValueOrDefault(),
                            AssignmentTypeId = result.AssignmentTypeId.GetValueOrDefault(),
                            EmployeeId = result.EmployeeId.GetValueOrDefault(),
                            KeyNotes = result.KeyNotes,
                            KrUniqueId = Guid.NewGuid().ToString(),
                            IsVirtualLink = true
                        };
                        await OkrViewKeyCommonResponse(okrViewKeyResultDto, false, contributors, new GoalKey(), result, allGoalKeyResults, userIdentity.EmployeeId, employeeId, alignmentMapsData);
                        okrViewKeyResults.Add(okrViewKeyResultDto);
                    }
                }

                List<long?> contributorList = keyResults.Where(x => x.KrStatusId == (int)KrStatus.Accepted)?.Select(x => x.EmployeeId).Distinct().ToList();
                List<OkrViewContributors> contributorResponse = ContributorsCommonResponse(contributorList, alignmentMapsData.UserResponse, new List<GoalKey>(), item.EmployeeId);
                List<OkrViewContributors> response = contributorResponse.Where(x => x.EmployeeId == item.EmployeeId).ToList();
                if ((keyDetails.Count > 0 && keyDetails.Any(x => x.KrStatusId != (int)KrStatus.Declined && x.GoalStatusId != (int)GoalStatus.Draft)))
                {
                    item.Progress = commonService.GetProgressIdWithFormula(item.EndDate, Convert.ToDateTime(alignmentMapsData.CycleMapResponse?.CycleStartDate), Convert.ToDateTime(alignmentMapsData.CycleMapResponse?.CycleEndDate), item.Score, alignmentMapsData.CycleMapResponse.CycleId);
                    OkrViewResponse objOkrViewResponseDto = new()
                    {
                        ObjectiveId = item.GoalObjectiveId,
                        Name = item.ObjectiveName,
                        DueDate = item.EndDate,
                        EmployeeId = item.EmployeeId,
                        IsPrivate = item.IsPrivate,
                        IsSourceExist = item.ImportedId != 0,
                        Progress = item.Progress,
                        Score = item.Score,
                        ObjectiveStatusId = item.GoalStatusId,
                        ObjectiveTypeId = item.GoalTypeId,
                        TeamId = item.TeamId,
                        StartDate = item.StartDate,
                        Owner = item.Owner,
                        ObjectiveDescription = item.ObjectiveDescription,
                        LinkedObjectiveId = item.LinkedObjectiveId,
                        GoalNatureId = item.GoalNatureId,
                        ParentId = item.ImportedId,
                    };

                    objOkrViewResponseDto.Score = commonService.KeyScore(item.Score);
                    objOkrViewResponseDto.IsMyOkr = false;
                    objOkrViewResponseDto.ObjectiveUniqueId = Guid.NewGuid().ToString();
                    parentIds.Add(uniqueId);
                    objOkrViewResponseDto.IsVirtualLink = true;
                    OkrViewCommonResponse(objOkrViewResponseDto, okrViewKeyResults, response, parentIds, false, keyResults.Any(x => x.KrStatusId == (int)KrStatus.Accepted), false, item.TeamId, alignmentMapsData.CycleMapResponse?.SymbolName + "," + " " + year, (int)GoalType.GoalObjective, Constants.Falsemsg, 0, new List<int>(), allGoalObjectives, alignmentMapsData.TeamMapResponse);
                    okrViewResponses.Add(objOkrViewResponseDto);
                }
            }
        }
        public async Task<string> ParentVirtualLink(GoalObjective parentVirtualLink, UserIdentity userIdentity, long employeeId, int year, List<OkrViewResponse> okrViewResponses, List<GoalKey> allGoalKeyResults, List<GoalObjective> allGoalObjectives, AlignmentMapsData alignmentMapsData)
        {
            List<OkrViewKeyResults> okrViewKeyResults = new();
            List<GoalKey> keyResults = new();
            List<string> parentIds = new();
            string uniqueId = Guid.NewGuid().ToString();
            List<GoalKey> keyDetails = parentVirtualLink.GoalKey.ToList();

            foreach (GoalKey result in keyDetails)
            {
                if ((result.GoalStatusId != (int)GoalStatus.Draft && result.ImportedId >= 0))
                {
                    List<GoalKey> contributors = allGoalKeyResults.Where(x => x.ImportedId == result.GoalKeyId).ToList();
                    keyResults.AddRange(contributors);
                    result.Progress = commonService.GetProgressIdWithFormula(result.DueDate, Convert.ToDateTime(alignmentMapsData.CycleMapResponse.CycleStartDate), Convert.ToDateTime(alignmentMapsData.CycleMapResponse.CycleEndDate), result.Score, alignmentMapsData.CycleMapResponse.CycleId);
                    OkrViewKeyResults okrViewKeyResultDto = new()
                    {
                        KrId = result.GoalKeyId,
                        KrName = result.KeyDescription,
                        KrCurrentValue = result.CurrentValue.GetValueOrDefault(),
                        KrContributorValue = result.ContributorValue.GetValueOrDefault(),
                        KrProgress = result.Progress.GetValueOrDefault(),
                        KrScore = Math.Round(result.Score),
                        KrStartValue = result.StartValue.GetValueOrDefault(),
                        KrTargetValue = result.TargetValue.GetValueOrDefault(),
                        TeamId = result.TeamId.GetValueOrDefault(),
                        KrDueDate = result.DueDate,
                        KrStatusId = result.KrStatusId.GetValueOrDefault(),
                        CurrencyId = result.CurrencyId.GetValueOrDefault(),
                        MetricId = result.MetricId.GetValueOrDefault(),
                        AssignmentTypeId = result.AssignmentTypeId.GetValueOrDefault(),
                        EmployeeId = result.EmployeeId.GetValueOrDefault(),
                        KeyNotes = result.KeyNotes,
                    };
                    okrViewKeyResultDto.KrUniqueId = Guid.NewGuid().ToString();
                    okrViewKeyResultDto.IsParentVirtualLink = true;
                    await OkrViewKeyCommonResponse(okrViewKeyResultDto, false, contributors, new GoalKey(), result, allGoalKeyResults, userIdentity.EmployeeId, employeeId, alignmentMapsData);
                    okrViewKeyResults.Add(okrViewKeyResultDto);
                }
            }
            List<long?> contributorList = keyResults.Where(x => x.KrStatusId == (int)KrStatus.Accepted)?.Select(x => x.EmployeeId).Distinct().ToList();
            List<OkrViewContributors> contributorResponse = ContributorsCommonResponse(contributorList, alignmentMapsData.UserResponse, new List<GoalKey>(), parentVirtualLink.EmployeeId);
            List<OkrViewContributors> response = contributorResponse.Where(x => x.EmployeeId == parentVirtualLink.EmployeeId).ToList();
            if ((keyDetails.Count > 0 && keyDetails.Any(x => x.KrStatusId != (int)KrStatus.Declined && x.GoalStatusId != (int)GoalStatus.Draft)))
            {
                parentVirtualLink.Progress = commonService.GetProgressIdWithFormula(parentVirtualLink.EndDate, Convert.ToDateTime(alignmentMapsData.CycleMapResponse?.CycleStartDate), Convert.ToDateTime(alignmentMapsData.CycleMapResponse?.CycleEndDate), parentVirtualLink.Score, alignmentMapsData.CycleMapResponse.CycleId);
                OkrViewResponse objOkrViewResponseDto = new()
                {
                    ObjectiveId = parentVirtualLink.GoalObjectiveId,
                    Name = parentVirtualLink.ObjectiveName,
                    DueDate = parentVirtualLink.EndDate,
                    EmployeeId = parentVirtualLink.EmployeeId,
                    IsPrivate = parentVirtualLink.IsPrivate,
                    IsSourceExist = parentVirtualLink.ImportedId != 0,
                    Progress = parentVirtualLink.Progress,
                    Score = parentVirtualLink.Score,
                    ObjectiveStatusId = parentVirtualLink.GoalStatusId,
                    ObjectiveTypeId = parentVirtualLink.GoalTypeId,
                    TeamId = parentVirtualLink.TeamId,
                    StartDate = parentVirtualLink.StartDate,
                    Owner = parentVirtualLink.Owner,
                    ObjectiveDescription = parentVirtualLink.ObjectiveDescription,
                    LinkedObjectiveId = parentVirtualLink.LinkedObjectiveId,
                    GoalNatureId = parentVirtualLink.GoalNatureId,
                    ParentId = parentVirtualLink.ImportedId,
                };
                objOkrViewResponseDto.Score = commonService.KeyScore(parentVirtualLink.Score);
                objOkrViewResponseDto.IsMyOkr = false;
                objOkrViewResponseDto.ObjectiveUniqueId = uniqueId;
                objOkrViewResponseDto.IsVirtualLink = false;
                objOkrViewResponseDto.IsParentVirtualLink = true;
                OkrViewCommonResponse(objOkrViewResponseDto, okrViewKeyResults, response, parentIds, false, keyResults.Any(x => x.KrStatusId == (int)KrStatus.Accepted), false, parentVirtualLink.TeamId, alignmentMapsData.CycleMapResponse?.SymbolName + "," + " " + year, (int)GoalType.GoalObjective, Constants.Falsemsg, 0, new List<int>(), allGoalObjectives, alignmentMapsData.TeamMapResponse);
                okrViewResponses.Add(objOkrViewResponseDto);
            }
            return uniqueId;
        }

        public Task<OkrViewKeyResults> OkrViewKeyCommonResponse(OkrViewKeyResults okrViewKeyResults,
            bool isSourceExist, List<GoalKey> contributors, GoalKey sourceKey, GoalKey key,
            List<GoalKey> allGoalKeyResults, long loggedInUserId, long empId, AlignmentMapsData alignmentMapsData)
        {
            if (sourceKey != null && key.Owner != 0)
            {
                string ownerFirstName = alignmentMapsData.UserResponse.FirstOrDefault(x => x.EmployeeId == sourceKey.EmployeeId)?.FirstName;
                string ownerLastName = alignmentMapsData.UserResponse.FirstOrDefault(x => x.EmployeeId == sourceKey.EmployeeId)?.LastName;
                okrViewKeyResults.OkrOwner = ownerFirstName + " " + ownerLastName;
            }

            if (key.MetricId == (int)Metrics.Boolean)
            {
                if (contributors.Count > 0)
                    okrViewKeyResults.InValue = contributors.Any(x => x.CurrentValue == 100 && x.EmployeeId != empId) ? 100 : Constants.Zero;
                okrViewKeyResults.OutValue = key.MetricId == (int)Metrics.Boolean ? (key.CurrentValue ?? 0) : Math.Abs(((key.CurrentValue ?? 0) - (key.StartValue ?? 0)) + (key.ContributorValue ?? 0));

            }

            else if (key.MetricId == (int)Metrics.NoUnits)
            {
                decimal score = new decimal();
                score = contributors.Where(x => x.EmployeeId != empId).Select(x => x.CurrentValue ?? 0).Sum();
                okrViewKeyResults.InValue = Math.Round(Math.Abs(score));
                okrViewKeyResults.OutValue = Math.Abs((key.CurrentValue ?? 0) - (key.StartValue ?? 0));
            }
            else if (key.MetricId == (int)Metrics.Currency && key.CurrencyId == (int)CurrencyValues.Dollar)
            {
                okrViewKeyResults.CurrencyInValue = Constants.DollarSymbol + Math.Round(Math.Abs(key.ContributorValue ?? 0));
                okrViewKeyResults.CurrencyOutValue = Constants.DollarSymbol + Math.Round(Math.Abs(okrViewKeyResults.KrCurrentValue));
            }
            else if (key.MetricId == (int)Metrics.Currency && key.CurrencyId == (int)CurrencyValues.Euro)
            {
                okrViewKeyResults.CurrencyInValue = Constants.EuroSymbol + Math.Round(Math.Abs(key.ContributorValue ?? 0));
                okrViewKeyResults.CurrencyOutValue = Constants.EuroSymbol + Math.Round(Math.Abs(okrViewKeyResults.KrCurrentValue));
            }
            else if (key.MetricId == (int)Metrics.Currency && key.CurrencyId == (int)CurrencyValues.Pound)
            {
                okrViewKeyResults.CurrencyInValue = Constants.PoundSymbol + Math.Round(Math.Abs(key.ContributorValue ?? 0));
                okrViewKeyResults.CurrencyOutValue = Constants.PoundSymbol + Math.Round(Math.Abs(okrViewKeyResults.KrCurrentValue));
            }
            else if (key.MetricId == (int)Metrics.Currency && key.CurrencyId == (int)CurrencyValues.Rupee)
            {
                okrViewKeyResults.CurrencyInValue = Constants.RupeeSymbol + Math.Round(Math.Abs(key.ContributorValue ?? 0));
                okrViewKeyResults.CurrencyOutValue = Constants.RupeeSymbol + Math.Round(Math.Abs(okrViewKeyResults.KrCurrentValue));
            }
            else if (key.MetricId == (int)Metrics.Currency && key.CurrencyId == (int)CurrencyValues.Yen)
            {
                okrViewKeyResults.CurrencyInValue = Constants.YenSymbol + Math.Round(Math.Abs((key.ContributorValue ?? 0)));
                okrViewKeyResults.CurrencyOutValue = Constants.YenSymbol + Math.Round(Math.Abs(okrViewKeyResults.KrCurrentValue));
            }
            else
            {
                okrViewKeyResults.InValue = Math.Round(Math.Abs(key.ContributorValue ?? 0));
                okrViewKeyResults.OutValue = Math.Round(Math.Abs(okrViewKeyResults.KrCurrentValue));

            }

            okrViewKeyResults.IsSourceLinked = isSourceExist;
            if (key.TeamId > 0 && key.Owner != 0)
            {
                GetTeamDetails(2, new GoalObjective(), new OkrViewResponse(), key, okrViewKeyResults, alignmentMapsData);
            }
            long sourceId = key.Source == 0 ? key.GoalKeyId : key.Source;
            okrViewKeyResults.IsContributor = allGoalKeyResults.Any(x => (x.Source == sourceId || x.GoalKeyId == sourceId) && x.EmployeeId == loggedInUserId);
            okrViewKeyResults.ContributorCount = contributors.Count;
            return Task.FromResult(okrViewKeyResults);
        }

        public List<OkrViewContributors> ContributorsCommonResponse(IList<long?> contributorsList, List<UserMapResponse> allEmployee, IReadOnlyCollection<GoalKey> sourceIds, long employeeId, bool isMyOkr = false)
        {
            List<OkrViewContributors> okrViewContributors = new List<OkrViewContributors>();

            int index = Constants.Zero;
            long? sourceEmpId = null;
            if (sourceIds.Select(x => x.GoalKeyId).FirstOrDefault() > Constants.Zero)
            {
                sourceEmpId = sourceIds.Select(x => x.EmployeeId).FirstOrDefault();
                contributorsList?.Insert(index, sourceEmpId);
                index++;
            }

            contributorsList?.Insert(index, employeeId);
            if (contributorsList == null) return okrViewContributors;
            int count = 0;
            foreach (long? empId in contributorsList)
            {
                UserMapResponse userResponse = allEmployee.FirstOrDefault(x => x.EmployeeId == empId);
                if (userResponse != null || empId == 0)

                {
                    OkrViewContributors okrViewContributorsDto = new OkrViewContributors();
                    if (empId == 0)
                    {
                        okrViewContributorsDto.EmployeeId = Constants.Zero;
                        okrViewContributorsDto.FirstName = Constants.DummyUserFirstName;
                        okrViewContributorsDto.LastName = Constants.DummyUserLastName;
                        okrViewContributorsDto.Designation = Constants.DummyUserDesignation;
                        okrViewContributorsDto.IsActive = false;
                        okrViewContributorsDto.Image = null;
                        okrViewContributorsDto.IsActive = false;
                    }
                    else
                    {
                        okrViewContributorsDto = new()
                        {
                            EmployeeId = userResponse.EmployeeId,
                            FirstName = userResponse.FirstName,
                            LastName = userResponse.LastName,
                            Designation = userResponse.Designation,
                            IsActive = userResponse.IsActive.GetValueOrDefault(),
                            Image = userResponse.ImagePath.Trim(),
                        };
                    }

                    if (empId == sourceEmpId && count == 0)
                    {
                        okrViewContributorsDto.UserType = empId == sourceEmpId ? UserType.Parent.ToString() : " ";
                        count++;
                    }
                    if (empId == employeeId && isMyOkr)
                    {
                        okrViewContributorsDto.UserType = "Owner";
                    }

                    okrViewContributors.Add(okrViewContributorsDto);
                }

            }
            return okrViewContributors?.OrderByDescending(x => x?.UserType)?.DistinctBy(x => x?.EmployeeId).ToList();

        }
        public async Task OkrViewContributorsResponse(IReadOnlyCollection<GoalKey> goalKeys, List<OkrViewResponse> okrViewResponse, List<KrUniqueIdDetails> krUniqueIdDetails, int year,
            UserIdentity userIdentity, int actionLevel, long loggedInUserId, string objectiveUniqueId,
            IReadOnlyCollection<GoalObjective> allGoalObjectives, IReadOnlyCollection<GoalKey> allGoalKeyResults,
            AlignmentMapsData alignmentMapsData)
        {
            List<GoalKey> contributorsKeys = new List<GoalKey>();
            foreach (GoalKey gk in goalKeys.Where(gk => gk.GoalObjectiveId > 0 && gk.KrStatusId == (int)KrStatus.Accepted)
                .Where(gk => !(contributorsKeys.Any(x => x.GoalObjectiveId == gk.GoalObjectiveId))))
            {
                contributorsKeys.Add(gk);
            }

            if (contributorsKeys.Count != 0)
            {
                foreach (GoalKey cont in contributorsKeys)
                {
                    List<OkrViewKeyResults> okrViewKeyResultResponse = new();
                    List<string> parent = new();
                    List<GoalKey> sourceIds = new();
                    List<GoalKey> allKeyContributors = new();
                    List<int> krObjectiveStatusId = new();

                    GoalObjective objective = allGoalObjectives.FirstOrDefault(x => x.GoalObjectiveId == cont.GoalObjectiveId);
                    if (objective != null)
                    {
                        List<GoalKey> keys = objective.GoalKey.OrderByDescending(x => x.WeightId).ToList();

                        foreach (GoalKey key in keys)
                        {
                            OkrViewKeyResults okrViewKeyResultDto = new()
                            {
                                KrId = key.GoalKeyId,
                                KrName = key.KeyDescription,
                                KrCurrentValue = key.CurrentValue.GetValueOrDefault(),
                                KrContributorValue = key.ContributorValue.GetValueOrDefault(),
                                KrProgress = key.Progress.GetValueOrDefault(),
                                KrScore = Math.Round(key.Score),
                                KrStartValue = key.StartValue.GetValueOrDefault(),
                                KrTargetValue = key.TargetValue.GetValueOrDefault(),
                                TeamId = key.TeamId.GetValueOrDefault(),
                                KrDueDate = key.DueDate,
                                KrStatusId = key.KrStatusId.GetValueOrDefault(),
                                CurrencyId = key.CurrencyId.GetValueOrDefault(),
                                MetricId = key.MetricId.GetValueOrDefault(),
                                AssignmentTypeId = key.AssignmentTypeId.GetValueOrDefault(),
                                EmployeeId = key.EmployeeId.GetValueOrDefault(),
                                KeyNotes = key.KeyNotes,
                            };
                            if (key.ImportedId != 0)
                                parent.Add(objectiveUniqueId);

                            GoalKey sourceKeyDetails = allGoalKeyResults.FirstOrDefault(x => x.GoalKeyId == key.ImportedId);
                            if (sourceKeyDetails != null)
                            {
                                sourceIds.Add(sourceKeyDetails);
                                if (key.Owner != 0)
                                {
                                    UserMapResponse ownerRecords = alignmentMapsData.UserResponse?.FirstOrDefault(x => x.EmployeeId == sourceKeyDetails.EmployeeId);
                                    okrViewKeyResultDto.OkrOwner = ownerRecords?.FirstName + " " + ownerRecords?.LastName;
                                }
                            }

                            long sourceId = key.Source == 0 ? key.GoalKeyId : key.Source;
                            okrViewKeyResultDto.IsContributor = allGoalKeyResults.Any(x => (x.Source == sourceId || x.GoalKeyId == sourceId) && x.EmployeeId == loggedInUserId);
                            List<GoalKey> contributors = allGoalKeyResults.Where(x => x.ImportedId == key.GoalKeyId).ToList();
                            allKeyContributors.AddRange(contributors);

                            okrViewKeyResultDto.KrUniqueId = Guid.NewGuid().ToString();
                            okrViewKeyResultDto.ActionLevel = actionLevel;

                            okrViewKeyResultDto.OkrViewKeyContributors = await commonService.GetAllContributorMapAsync(contributors, key, sourceKeyDetails, userIdentity, alignmentMapsData);
                            krObjectiveStatusId.Add(key.KrStatusId ?? 0);
                            if (key.TeamId > 0 && key.Owner != 0)
                            {
                                GetTeamDetails(2, new GoalObjective(), new OkrViewResponse(), key, okrViewKeyResultDto, alignmentMapsData);
                            }
                            KrUniqueIdDetails krUniqueIdDetail = new KrUniqueIdDetails
                            {
                                KrId = key.GoalKeyId,
                                KrUniqueId = okrViewKeyResultDto.KrUniqueId
                            };
                            krUniqueIdDetails.Add(krUniqueIdDetail);
                            string krParent = krUniqueIdDetails.FirstOrDefault(x => x.KrId == key.ImportedId && key.KrStatusId != (int)KrStatus.Pending)?.KrUniqueId;
                            okrViewKeyResultDto.ParentId = krParent;
                            okrViewKeyResultDto.KrScore = commonService.KeyScore(key.Score);
                            cont.Progress = commonService.GetProgressIdWithFormula(cont.DueDate, Convert.ToDateTime(alignmentMapsData.CycleMapResponse?.CycleStartDate), Convert.ToDateTime(alignmentMapsData.CycleMapResponse?.CycleEndDate), cont.Score, alignmentMapsData.CycleMapResponse.CycleId);
                            okrViewKeyResultResponse.Add(okrViewKeyResultDto);
                            ContributorMetricCalculation(key, contributors, okrViewKeyResultDto);
                        }
                        List<long?> keyContributors = allKeyContributors.Where(x => x.KrStatusId == (int)KrStatus.Accepted)?.Select(x => x.EmployeeId).ToList();
                        List<OkrViewContributors> contributorDetails = ContributorsCommonResponse(keyContributors, alignmentMapsData.UserResponse, sourceIds, (long)cont.EmployeeId);
                        int contributorsCount = allKeyContributors.Distinct().Count();
                        objective.Progress = commonService.GetProgressIdWithFormula(objective.EndDate, Convert.ToDateTime(alignmentMapsData.CycleMapResponse?.CycleStartDate), Convert.ToDateTime(alignmentMapsData.CycleMapResponse?.CycleEndDate), objective.Score, alignmentMapsData.CycleMapResponse.CycleId);
                        OkrViewResponse objOkrViewResponseDto = new()
                        {
                            ObjectiveId = objective.GoalObjectiveId,
                            Name = objective.ObjectiveName,
                            DueDate = objective.EndDate,
                            EmployeeId = objective.EmployeeId,
                            IsPrivate = objective.IsPrivate,
                            IsSourceExist = objective.ImportedId != 0,
                            Progress = objective.Progress,
                            Score = objective.Score,
                            ObjectiveStatusId = objective.GoalStatusId,
                            ObjectiveTypeId = objective.GoalTypeId,
                            TeamId = objective.TeamId,
                            StartDate = objective.StartDate,
                            Owner = objective.Owner,
                            ObjectiveDescription = objective.ObjectiveDescription,
                            LinkedObjectiveId = objective.LinkedObjectiveId,
                            GoalNatureId = objective.GoalNatureId,
                            ParentId = objective.ImportedId,
                        };

                        objOkrViewResponseDto.Score = commonService.KeyScore(objective.Score);
                        objOkrViewResponseDto.ActionLevel = actionLevel;
                        objOkrViewResponseDto.ObjectiveUniqueId = Guid.NewGuid().ToString();

                        if (objective.Owner != 0)
                        {
                            UserMapResponse ownerRecords = alignmentMapsData.UserResponse.FirstOrDefault(x => x.EmployeeId == objective.Owner);
                            objOkrViewResponseDto.OkrOwner = ownerRecords?.FirstName + " " + ownerRecords?.LastName;
                        }

                        if (objective.TeamId > 0 && objective.Owner != 0)
                        {
                            GetTeamDetails(1, objective, objOkrViewResponseDto, new GoalKey(), new OkrViewKeyResults(), alignmentMapsData);
                        }
                        if (keyContributors.Count > 0)
                        {
                            await OkrViewContributorsResponse(allKeyContributors.OrderByDescending(x => x.WeightId).ToList(), okrViewResponse, krUniqueIdDetails, year, userIdentity, actionLevel + 1, loggedInUserId, objOkrViewResponseDto.ObjectiveUniqueId, allGoalObjectives, allGoalKeyResults, alignmentMapsData);
                        }
                        OkrViewCommonResponse(objOkrViewResponseDto, okrViewKeyResultResponse, contributorDetails, parent, false, allKeyContributors.Any(x => x.KrStatusId == (int)KrStatus.Accepted), true, cont.TeamId ?? 0, alignmentMapsData.CycleMapResponse.SymbolName + "," + " " + year, (int)GoalType.GoalObjective, Constants.Falsemsg, contributorsCount, krObjectiveStatusId, allGoalObjectives.ToList(), alignmentMapsData.TeamMapResponse);
                        if (okrViewResponse.All(x => x.ObjectiveId != objOkrViewResponseDto.ObjectiveId))
                        {
                            okrViewResponse.Add(objOkrViewResponseDto);
                        }
                        else
                        {
                            ///when contributors are same but having different parents
                            List<List<string>> duplicateObjectiveIds = okrViewResponse
                                .Where(x => x.ObjectiveId == objOkrViewResponseDto.ObjectiveId)
                                .Select(x => x.Parent).ToList();
                            if (duplicateObjectiveIds.Contains(objOkrViewResponseDto.Parent))
                            {
                                okrViewResponse.RemoveAll(x => x.ObjectiveId == objOkrViewResponseDto.ObjectiveId && x.SourceResponse == false);
                                okrViewResponse.Add(objOkrViewResponseDto);
                            }
                            else
                                okrViewResponse.Add(objOkrViewResponseDto);
                        }
                    }
                }
            }

        }

        public async Task OkrViewSourceResponse(List<GoalKey> goalKeys, List<OkrViewResponse> okrViewResponse,
            List<KrUniqueIdDetails> krUniqueIdDetails, int year, UserIdentity userIdentity, int actionLevel,
            long loggedInUserId, IReadOnlyCollection<GoalObjective> allGoalObjectives,
            IReadOnlyCollection<GoalKey> allGoalKeyResults, AlignmentMapsData alignmentMapsData)
        {
            if (goalKeys.Count != 0)
            {
                foreach (GoalKey cont in goalKeys)
                {
                    if (cont.GoalObjectiveId <= 0) continue;
                    List<string> parent = new();
                    List<GoalKey> source = new();
                    List<GoalKey> allKeyContributors = new();
                    List<GoalKey> sourceDetails = new();
                    List<OkrViewKeyResults> okrViewKeyResultResponse = new();

                    GoalObjective objective = allGoalObjectives.FirstOrDefault(x => x.GoalObjectiveId == cont.GoalObjectiveId);

                    if (objective == null) continue;
                    {
                        List<GoalKey> keys = objective.GoalKey.OrderByDescending(x => x.WeightId).ToList();
                        List<int> krObjectiveStatusId = new();

                        foreach (GoalKey key in keys)
                        {
                            KrUniqueIdDetails krUniqueIdDetail = new();
                            OkrViewKeyResults okrViewKeyResultDto = new()
                            {
                                KrId = key.GoalKeyId,
                                KrName = key.KeyDescription,
                                KrCurrentValue = key.CurrentValue.GetValueOrDefault(),
                                KrContributorValue = key.ContributorValue.GetValueOrDefault(),
                                KrProgress = key.Progress.GetValueOrDefault(),
                                KrScore = Math.Round(key.Score),
                                KrStartValue = key.StartValue.GetValueOrDefault(),
                                KrTargetValue = key.TargetValue.GetValueOrDefault(),
                                TeamId = key.TeamId.GetValueOrDefault(),
                                KrDueDate = key.DueDate,
                                KrStatusId = key.KrStatusId.GetValueOrDefault(),
                                CurrencyId = key.CurrencyId.GetValueOrDefault(),
                                MetricId = key.MetricId.GetValueOrDefault(),
                                AssignmentTypeId = key.AssignmentTypeId.GetValueOrDefault(),
                                EmployeeId = key.EmployeeId.GetValueOrDefault(),
                                KeyNotes = key.KeyNotes,
                                ActionLevel = actionLevel
                            };
                            okrViewKeyResultDto.KrScore = commonService.KeyScore(key.Score);
                            krObjectiveStatusId.Add(key.KrStatusId ?? 0);
                            List<GoalKey> contributors = allGoalKeyResults.Where(x => x.ImportedId == key.GoalKeyId).ToList();
                            GoalKey sourceKeyDetails = allGoalKeyResults.FirstOrDefault(x => x.GoalKeyId == key.ImportedId);
                            okrViewKeyResultDto.OkrViewKeyContributors = await commonService.GetAllContributorMapAsync(contributors, key, sourceKeyDetails, userIdentity, alignmentMapsData);
                            if (sourceKeyDetails != null)
                            {
                                source.Add(sourceKeyDetails);
                                sourceDetails.Add(sourceKeyDetails);
                                if (key.Owner != 0)
                                {
                                    UserMapResponse ownerRecords = alignmentMapsData.UserResponse.FirstOrDefault(x => x.EmployeeId == key.Owner);
                                    okrViewKeyResultDto.OkrOwner = ownerRecords?.FirstName + " " + ownerRecords?.LastName;
                                }

                            }
                            if (key.TeamId > 0 && key.Owner != 0)
                            {
                                GetTeamDetails(2, new GoalObjective(), new OkrViewResponse(), key, okrViewKeyResultDto, alignmentMapsData);
                            }

                            long sourceId = key.Source == 0 ? key.GoalKeyId : key.Source;
                            okrViewKeyResultDto.IsContributor = allGoalKeyResults.Any(x => (x.Source == sourceId || x.GoalKeyId == sourceId) && x.EmployeeId == loggedInUserId);
                            allKeyContributors.AddRange(contributors);

                            string uniqueIdForNextSource = Guid.NewGuid().ToString();

                            if (actionLevel == -1)
                            {
                                //logged in user parent for bonny
                                okrViewKeyResultDto.KrUniqueId = Guid.NewGuid().ToString();

                                if (okrViewResponse.Any(x => x.OkrViewKeyResults.Any(x => x.ImportedId == key.GoalKeyId && x.KrStatusId != (int)KrStatus.Pending)))
                                {
                                    OkrViewResponse krParent = okrViewResponse.FirstOrDefault(x => x.OkrViewKeyResults.Any(x => x.ImportedId == key.GoalKeyId));
                                    OkrViewKeyResults krDetails = krParent.OkrViewKeyResults.FirstOrDefault(x => x.ImportedId == key.GoalKeyId);
                                    krDetails.ParentId = okrViewKeyResultDto.KrUniqueId;
                                }
                                else if ((okrViewResponse.Any(x => x.ImportedId == key.GoalKeyId)))
                                {
                                    OkrViewResponse krParent = okrViewResponse.FirstOrDefault(x => x.ImportedId == key.GoalKeyId);
                                    krParent.KrParentId = okrViewKeyResultDto.KrUniqueId;
                                }

                                if (key.MetricId == (int)Metrics.Boolean || key.MetricId == (int)Metrics.NoUnits)
                                {
                                    await SourceMetricCalculation(key, contributors, okrViewKeyResultDto, loggedInUserId);
                                }

                            }

                            if (actionLevel < -1)
                            {
                                string uniqueId = krUniqueIdDetails.FirstOrDefault(x => x.KrId == key.GoalKeyId)?.KrUniqueId;
                                okrViewKeyResultDto.KrUniqueId = uniqueId ?? Guid.NewGuid().ToString();

                                if (key.MetricId == (int)Metrics.Boolean || key.MetricId == (int)Metrics.NoUnits)
                                {
                                    await SourceMetricCalculation(key, contributors, okrViewKeyResultDto, loggedInUserId);
                                }

                            }

                            cont.Progress = commonService.GetProgressIdWithFormula(cont.DueDate, Convert.ToDateTime(alignmentMapsData.CycleMapResponse?.CycleStartDate), Convert.ToDateTime(alignmentMapsData.CycleMapResponse?.CycleEndDate), cont.Score, alignmentMapsData.CycleMapResponse.CycleId);
                            okrViewKeyResultResponse.Add(okrViewKeyResultDto);

                            if (key.ImportedId != 0)
                            {
                                GoalKey parentDetails = allGoalKeyResults.FirstOrDefault(x => x.GoalKeyId == key.ImportedId);
                                if (parentDetails != null && parentDetails.GoalObjectiveId != 0)
                                {
                                    parent.Add(parentDetails.GoalObjectiveId.ToString());

                                    ///when two cards have same parent so instead of removing existing card and adding new card point to existing card
                                    OkrViewResponse existingObjectiveDetails = okrViewResponse.Find(x => x.ObjectiveId == parentDetails.GoalObjectiveId);
                                    if (existingObjectiveDetails != null)
                                    {
                                        OkrViewKeyResults krDetails = existingObjectiveDetails.OkrViewKeyResults.FirstOrDefault(x => x.KrId == key.ImportedId);
                                        if (krDetails != null)
                                        {
                                            okrViewKeyResultDto.ParentId = krDetails.KrUniqueId;
                                        }
                                    }
                                    else
                                    {
                                        okrViewKeyResultDto.ParentId = uniqueIdForNextSource;
                                        krUniqueIdDetail.KrUniqueId = uniqueIdForNextSource;
                                        krUniqueIdDetail.KrId = key.ImportedId ?? 0;
                                        krUniqueIdDetails.Add(krUniqueIdDetail);
                                    }
                                }
                                else
                                {
                                    parent.Add(cont.ImportedId.ToString());
                                }

                            }

                            if (key.MetricId == (int)Metrics.Currency)
                            {
                                await SourceMetricCalculation(key, contributors, okrViewKeyResultDto, loggedInUserId);
                            }

                            if (key.MetricId == (int)Metrics.Percentage || key.MetricId == (int)Metrics.Numbers)
                            {
                                await SourceMetricCalculation(key, contributors, okrViewKeyResultDto, loggedInUserId);
                            }
                        }
                        List<long?> keyContributors = allGoalKeyResults.Where(x => x.ImportedId == cont.GoalKeyId && x.KrStatusId == (int)KrStatus.Accepted).Select(y => y.EmployeeId).ToList();
                        List<OkrViewContributors> contributorDetails = ContributorsCommonResponse(keyContributors, alignmentMapsData.UserResponse, source, (long)cont.EmployeeId);
                        int contributorsCount = allKeyContributors.Select(x => x.EmployeeId).Distinct().Count();
                        objective.Progress = commonService.GetProgressIdWithFormula(objective.EndDate, Convert.ToDateTime(alignmentMapsData.CycleMapResponse?.CycleStartDate), Convert.ToDateTime(alignmentMapsData.CycleMapResponse?.CycleEndDate), objective.Score, alignmentMapsData.CycleMapResponse.CycleId);
                        OkrViewResponse objOkrViewResponseDto = new()
                        {
                            ObjectiveId = objective.GoalObjectiveId,
                            Name = objective.ObjectiveName,
                            DueDate = objective.EndDate,
                            EmployeeId = objective.EmployeeId,
                            IsPrivate = objective.IsPrivate,
                            IsSourceExist = objective.ImportedId != 0,
                            Progress = objective.Progress,
                            Score = objective.Score,
                            ObjectiveStatusId = objective.GoalStatusId,
                            ObjectiveTypeId = objective.GoalTypeId,
                            TeamId = objective.TeamId,
                            StartDate = objective.StartDate,
                            Owner = objective.Owner,
                            ObjectiveDescription = objective.ObjectiveDescription,
                            LinkedObjectiveId = objective.LinkedObjectiveId,
                            GoalNatureId = objective.GoalNatureId,
                            ParentId = objective.ImportedId,
                        };

                        objOkrViewResponseDto.Score = commonService.KeyScore(objective.Score);
                        objOkrViewResponseDto.SourceResponse = true;
                        objOkrViewResponseDto.ObjectiveUniqueId = objective.GoalObjectiveId.ToString();
                        if (objective.Owner != 0)
                        {
                            UserMapResponse ownerRecords = alignmentMapsData.UserResponse.FirstOrDefault(x => x.EmployeeId == objective.Owner);
                            objOkrViewResponseDto.OkrOwner = ownerRecords?.FirstName + " " + ownerRecords?.LastName;
                        }
                        if (objective.TeamId > 0 && objective.Owner != 0)
                        {
                            GetTeamDetails(1, objective, objOkrViewResponseDto, new GoalKey(), new OkrViewKeyResults(), alignmentMapsData);
                        }
                        if (sourceDetails.Count > 0)
                        {
                            await OkrViewSourceResponse(sourceDetails, okrViewResponse, krUniqueIdDetails, year, userIdentity, actionLevel - 1, objective.EmployeeId, allGoalObjectives, allGoalKeyResults, alignmentMapsData);
                        }
                        OkrViewCommonResponse(objOkrViewResponseDto, okrViewKeyResultResponse, contributorDetails, parent, false, keyContributors.Any(), sourceDetails.Count > 0, objective.TeamId, alignmentMapsData.CycleMapResponse.SymbolName + "," + " " + year, (int)GoalType.GoalObjective, Constants.Falsemsg, contributorsCount, krObjectiveStatusId, allGoalObjectives.ToList(), alignmentMapsData.TeamMapResponse);
                        if (okrViewResponse.All(x => x.ObjectiveId != objOkrViewResponseDto.ObjectiveId))
                        {
                            okrViewResponse.Add(objOkrViewResponseDto);
                        }
                        else if (actionLevel == -1)
                        {
                            okrViewResponse.RemoveAll(x => x.ObjectiveId == objOkrViewResponseDto.ObjectiveId && x.SourceResponse);
                            okrViewResponse.Add(objOkrViewResponseDto);
                        }
                    }
                }
            }
        }
        public OkrViewResponse OkrViewCommonResponse(OkrViewResponse okrViewResponse, List<OkrViewKeyResults> okrViewKeyResults, List<OkrViewContributors> contributorResponse, List<string> parentIds, bool isAligned, bool isContributorExist, bool isSourceExist, long teamId, string cycle, int objType, bool isSourceLink, int contributorsCount, List<int> krStatusId, List<GoalObjective> allGoalObjectives, List<TeamMapResponse> teamMapResponses)
        {
            if (teamId > 0)
            {
                ParentTeamDetails parentTeam = commonService.ParentTeamDetailsMap(okrViewResponse.ImportedId, teamMapResponses, okrViewResponse.TeamId, allGoalObjectives);
                TeamMapResponse teamDetailsById = teamMapResponses?.FirstOrDefault(x => x.TeamId == teamId);
                okrViewResponse.TeamName = !string.IsNullOrEmpty(teamDetailsById?.TeamName) ? teamDetailsById?.TeamName : "";
                okrViewResponse.ParentTeamDetails = parentTeam;
                if (teamDetailsById != null)
                {
                    okrViewResponse.ColorCode = teamDetailsById?.Colorcode;
                    okrViewResponse.BackGroundColorCode = teamDetailsById?.BackGroundColorCode;
                }
            }
            okrViewResponse.OkrViewKeyResults = okrViewKeyResults;
            okrViewResponse.ObjectiveType = objType;
            okrViewResponse.Cycle = cycle;
            if (krStatusId.Any(x => x == (int)KrStatus.Accepted))
            {
                okrViewResponse.IsContributorExist = isContributorExist;
                okrViewResponse.IsSourceExist = isSourceExist;
            }
            okrViewResponse.OkrViewContributors = contributorResponse;
            okrViewResponse.ContributorCount = contributorsCount;
            okrViewResponse.IsSourceLinked = isSourceLink;
            okrViewResponse.Index = Constants.Zero;
            okrViewResponse.Parent = parentIds.Distinct().ToList();
            okrViewResponse.IsAligned = isAligned;
            return okrViewResponse;
        }
        public void GetTeamDetails(int goalType, GoalObjective goalObjective, OkrViewResponse okrViewResponse, GoalKey key, OkrViewKeyResults okrViewKeyResults, AlignmentMapsData alignmentMapsData)
        {
            List<TeamMapResponse> allTeamEmployees = alignmentMapsData.TeamMapResponse;
            List<UserMapResponse> allEmployee = alignmentMapsData.UserResponse;
            if (allTeamEmployees != null && allEmployee != null)
            {

                if (goalType == 1)
                {
                    TeamMapResponse teamDetails = allTeamEmployees?.FirstOrDefault(x => x.TeamId == goalObjective.TeamId);
                    UserMapResponse allEmployeeDetails = allEmployee?.FirstOrDefault(x => x.EmployeeId == teamDetails?.TeamHead);
                    okrViewResponse.OwnerImagePath = allEmployeeDetails?.ImagePath;
                    okrViewResponse.OwnerLastName = allEmployeeDetails?.LastName;
                    okrViewResponse.OwnerFirstName = allEmployeeDetails?.FirstName;
                    okrViewResponse.TeamName = !string.IsNullOrEmpty(teamDetails?.TeamName) ? teamDetails?.TeamName : "";
                }
                else if (goalType == 2)
                {
                    TeamMapResponse teamDetails = allTeamEmployees?.FirstOrDefault(x => x.TeamId == key.TeamId);
                    UserMapResponse allEmployeeDetails = allEmployee?.FirstOrDefault(x => x.EmployeeId == teamDetails?.TeamHead);
                    okrViewKeyResults.OwnerImagePath = allEmployeeDetails?.ImagePath;
                    okrViewKeyResults.OwnerLastName = allEmployeeDetails?.LastName;
                    okrViewKeyResults.OwnerFirstName = allEmployeeDetails?.FirstName;
                    okrViewKeyResults.TeamName = !string.IsNullOrEmpty(teamDetails?.TeamName) ? teamDetails?.TeamName : "";
                }
            }

        }
        public async Task<List<GoalObjective>> GetGoalObjectives(long empId, bool isTeams, long teamId, int cycleId, int year)
        {
            List<GoalObjective> objectives;
            if (isTeams && teamId > 0)
                objectives = _dapperService.GetAllTeamsObjectives(cycleId, teamId);
            else
                objectives = _dapperService.GetAllObjectives(cycleId, empId);
            return objectives;
        }

        [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public static void ContributorMetricCalculation(GoalKey key, IReadOnlyCollection<GoalKey> contributors, OkrViewKeyResults okrViewKeyResultDto)
        {

            if (key.MetricId == (int)Metrics.Boolean)
            {
                if (contributors.Count > 0)
                    okrViewKeyResultDto.InValue = contributors.Any(x => x.CurrentValue == 100) ? 100 : Constants.Zero;
                okrViewKeyResultDto.OutValue = key.MetricId == (int)Metrics.Boolean ? key.CurrentValue ?? 0 : Math.Abs(((key.CurrentValue ?? 0) - (key.StartValue ?? 0)) + (key.ContributorValue ?? 0));
            }
            else if (key.MetricId == (int)Metrics.NoUnits)
            {
                decimal? score = contributors.Select(x => x.CurrentValue).Sum();
                okrViewKeyResultDto.InValue = Math.Round(Math.Abs((score ?? 0)));
                okrViewKeyResultDto.OutValue = Math.Round(Math.Abs(key.CurrentValue ?? 0));

            }
            else if (key.MetricId == (int)Metrics.Currency && key.CurrencyId == (int)CurrencyValues.Dollar)
            {
                okrViewKeyResultDto.CurrencyInValue = Constants.DollarSymbol + Math.Round(Math.Abs((key.ContributorValue ?? 0)));
                okrViewKeyResultDto.CurrencyOutValue = Constants.DollarSymbol + Math.Round(Math.Abs(key.CurrentValue - key.StartValue + key.ContributorValue ?? 0));
            }
            else if (key.MetricId == (int)Metrics.Currency && key.CurrencyId == (int)CurrencyValues.Euro)
            {
                okrViewKeyResultDto.CurrencyInValue = Constants.EuroSymbol + Math.Round(Math.Abs(key.ContributorValue ?? 0));
                okrViewKeyResultDto.CurrencyOutValue = Constants.EuroSymbol + Math.Round(Math.Abs(key.CurrentValue - key.StartValue + key.ContributorValue ?? 0));
            }
            else if (key.MetricId == (int)Metrics.Currency && key.CurrencyId == (int)CurrencyValues.Pound)
            {
                okrViewKeyResultDto.CurrencyInValue = Constants.PoundSymbol + Math.Round(Math.Abs(key.ContributorValue ?? 0));
                okrViewKeyResultDto.CurrencyOutValue = Constants.PoundSymbol + Math.Round(Math.Abs(key.CurrentValue - key.StartValue + key.ContributorValue ?? 0));
            }
            else if (key.MetricId == (int)Metrics.Currency && key.CurrencyId == (int)CurrencyValues.Rupee)
            {
                okrViewKeyResultDto.CurrencyInValue = Constants.RupeeSymbol + Math.Round(Math.Abs(key.ContributorValue ?? 0));
                okrViewKeyResultDto.CurrencyOutValue = Constants.RupeeSymbol + Math.Round(Math.Abs(key.CurrentValue - key.StartValue + key.ContributorValue ?? 0));
            }
            else if (key.MetricId == (int)Metrics.Currency && key.CurrencyId == (int)CurrencyValues.Yen)
            {
                okrViewKeyResultDto.CurrencyInValue = Constants.YenSymbol + Math.Round(Math.Abs(key.ContributorValue ?? 0));
                okrViewKeyResultDto.CurrencyOutValue = Constants.YenSymbol + Math.Round(Math.Abs(key.CurrentValue - key.StartValue + key.ContributorValue ?? 0));
            }
            else
            {
                okrViewKeyResultDto.InValue = Math.Round(Math.Abs(key.ContributorValue ?? 0));
                okrViewKeyResultDto.OutValue = key.MetricId == (int)Metrics.Boolean ? key.CurrentValue ?? 0 : Math.Round(Math.Abs((key.CurrentValue - key.StartValue) + key.ContributorValue ?? 0));

            }
        }
        [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public static Task SourceMetricCalculation(GoalKey key, IReadOnlyCollection<GoalKey> contributors, OkrViewKeyResults okrViewKeyResultDto, long loginEmpId)
        {
            if (key.MetricId == (int)Metrics.Boolean)
            {
                if (contributors.Count > 0)
                {
                    GoalKey myOkrCurrentValue = contributors.FirstOrDefault(x => x.EmployeeId == loginEmpId);
                    if (myOkrCurrentValue != null)
                    {
                        okrViewKeyResultDto.InValue = myOkrCurrentValue.CurrentValue ?? 0;
                    }

                }

                okrViewKeyResultDto.OutValue = key.CurrentValue ?? 0;
            }

            if (key.MetricId == (int)Metrics.Currency)
            {
                List<GoalKey> myOkrCurrentValue = contributors.Where(x => x.EmployeeId == loginEmpId).ToList();
                decimal? score = myOkrCurrentValue.Select(x => x.CurrentValue).Sum();

                if (key.CurrencyId == (int)CurrencyValues.Dollar)
                {
                    okrViewKeyResultDto.CurrencyInValue = Constants.DollarSymbol + Math.Round(Math.Abs((score ?? 0)));

                    okrViewKeyResultDto.CurrencyOutValue = Constants.DollarSymbol + Math.Round(Math.Abs(key.CurrentValue ?? 0));
                }
                else if (key.CurrencyId == (int)CurrencyValues.Euro)
                {
                    okrViewKeyResultDto.CurrencyInValue = Constants.EuroSymbol + Math.Round(Math.Abs((score ?? 0)));

                    okrViewKeyResultDto.CurrencyOutValue = Constants.EuroSymbol + Math.Round(Math.Abs(key.CurrentValue ?? 0));
                }

                else if (key.CurrencyId == (int)CurrencyValues.Pound)
                {

                    okrViewKeyResultDto.CurrencyInValue = Constants.PoundSymbol + Math.Round(Math.Abs((score ?? 0)));

                    okrViewKeyResultDto.CurrencyOutValue = Constants.PoundSymbol + Math.Round(Math.Abs(key.CurrentValue ?? 0));
                }

                else if (key.CurrencyId == (int)CurrencyValues.Rupee)
                {

                    okrViewKeyResultDto.CurrencyInValue = Constants.RupeeSymbol + Math.Round(Math.Abs((score ?? 0)));

                    okrViewKeyResultDto.CurrencyOutValue = Constants.RupeeSymbol + Math.Round(Math.Abs(key.CurrentValue ?? 0));
                }
                else if (key.CurrencyId == (int)CurrencyValues.Yen)
                {
                    okrViewKeyResultDto.CurrencyInValue = Constants.YenSymbol + Math.Round(Math.Abs((score ?? 0)));

                    okrViewKeyResultDto.CurrencyOutValue = Constants.YenSymbol + Math.Round(Math.Abs(key.CurrentValue ?? 0));
                }

            }

            else if (key.MetricId == (int)Metrics.Percentage || key.MetricId == (int)Metrics.Numbers || key.MetricId == (int)Metrics.NoUnits)
            {
                //A parent can have n number of contributors but on right hand side we only show one parent
                List<GoalKey> myOkrCurrentValue = contributors.Where(x => x.EmployeeId == loginEmpId).ToList();
                decimal? score = myOkrCurrentValue.Select(x => x.CurrentValue).Sum();
                okrViewKeyResultDto.InValue = Math.Round(Math.Abs(score ?? 0));
                okrViewKeyResultDto.OutValue = Math.Round(Math.Abs(key.CurrentValue ?? 0));
            }

            return Task.CompletedTask;
        }

        private List<VirtualOKRs> GetVirtualOkr(List<GoalObjective> linkedGoalObjective, List<Teams> teamDetails, List<Employees> empDetails, GoalObjective goalObjective)
        {
            List<VirtualOKRs> virtualOkr = new List<VirtualOKRs>();
            List<GoalObjective> linkedDetails = linkedGoalObjective.Where(x => x.LinkedObjectiveId == goalObjective.GoalObjectiveId).ToList();
            foreach (GoalObjective item in linkedDetails)
            {
                Teams virtualTeam = teamDetails.FirstOrDefault(x => x.TeamId == item.TeamId);
                virtualOkr.Add(new VirtualOKRs
                {
                    LinkedObjectiveId = item.LinkedObjectiveId,
                    EmployeeId = item.EmployeeId,
                    LinkedObjectiveName = item.ObjectiveName,
                    TeamId = item.TeamId,
                    TeamName = item.TeamId == 0 ? "" : virtualTeam == null ? "" : virtualTeam.TeamName,
                    BackGroundColorCode = item.TeamId == 0 ? "" : virtualTeam == null ? "" : virtualTeam.BackGroundColorCode,
                    ColorCode = item.TeamId == 0 ? "" : virtualTeam == null ? "" : virtualTeam.Colorcode,
                    TeamLogoImagePath = "",
                    Progress = item.Progress,
                    Score = commonService.KeySourceRoundOff(item.Score),
                    VirtualOwnerName = empDetails == null ? "" : empDetails.FirstOrDefault(x => x.EmployeeId == item.EmployeeId).FirstName + " " + empDetails.FirstOrDefault(x => x.EmployeeId == item.EmployeeId).LastName,
                    VirtualOwnerImagePath = empDetails == null ? "" : empDetails.FirstOrDefault(x => x.EmployeeId == item.EmployeeId).ImagePath
                });
            }
            return virtualOkr;
        }
    }
}
