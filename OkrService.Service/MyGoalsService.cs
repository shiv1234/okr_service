using Microsoft.EntityFrameworkCore;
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
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace OKRService.Service
{

    public class MyGoalsService : BaseService, IMyGoalsService
    {
        private readonly IRepositoryAsync<GoalObjective> goalObjectiveRepo;
        private readonly IRepositoryAsync<GoalKey> goalKeyRepo;
        private readonly IRepositoryAsync<UnLockLog> unlockLogRepo;
        private readonly IRepositoryAsync<TypeOfGoalCreation> typeOfGoalCreationRepo;
        private readonly INotificationService notificationService;
        private readonly ICommonService commonService;
        private readonly IRepositoryAsync<GoalSequence> goalSequenceRepo;
        private readonly IProgressBarCalculationService progressBarCalculationService;
        private readonly IRepositoryAsync<GoalKeyHistory> goalKeyHistoryRepo;
        private readonly IRepositoryAsync<Teams> _teamsRepo;
        private readonly IRepositoryAsync<TeamCycleDetails> _teamCycleDetailsRepo;
        private readonly IRepositoryAsync<CycleSymbols> _cycleSymbolsRepo;
        private readonly IRepositoryAsync<Employees> _employeeRepo;
        private readonly IRepositoryAsync<EmployeeTeamMappings> _employeeTeamMappingsRepo;
        private readonly IConfidenceService _confidenceService;
        private readonly IRepositoryAsync<NotificationsDetails> _notificationsDetailsRepo;
        private readonly IRepositoryAsync<TaskDetail> _taskRepo;
        private readonly IRepositoryAsync<SoGoalMapping> _soGoalMappingRepo;
        private readonly IDapper dapper;
        private readonly IStrategicObjectiveService strategicObjective;
        private readonly IRepositoryAsync<SoSettings> _soSettingsRepo;
        private readonly IRepositoryAsync<GptSearchAudit> _gptSearchAuditRepo;
        private readonly IRepositoryAsync<SoDetails> _soDetailsRepo;
        private readonly IRepositoryAsync<GptSearchKRAudit> _gptSearchKRAuditRepo;
        public ISystemService _systemService { get; set; }

        public MyGoalsService(IServicesAggregator servicesAggregateService, ILogger<BaseService> _logger,
            INotificationService notificationServices, ICommonService commonServices,
            IProgressBarCalculationService progressBarCalculationServices,
            IConfidenceService confidenceService, IDapper _dapper, IStrategicObjectiveService _strategicObjective, ISystemService systemService) : base(servicesAggregateService, _logger)

        {
            goalObjectiveRepo = UnitOfWorkAsync.RepositoryAsync<GoalObjective>();
            goalKeyRepo = UnitOfWorkAsync.RepositoryAsync<GoalKey>();
            unlockLogRepo = UnitOfWorkAsync.RepositoryAsync<UnLockLog>();
            typeOfGoalCreationRepo = UnitOfWorkAsync.RepositoryAsync<TypeOfGoalCreation>();
            notificationService = notificationServices;
            commonService = commonServices;
            goalSequenceRepo = UnitOfWorkAsync.RepositoryAsync<GoalSequence>();
            progressBarCalculationService = progressBarCalculationServices;
            goalKeyHistoryRepo = UnitOfWorkAsync.RepositoryAsync<GoalKeyHistory>();
            _teamsRepo = UnitOfWorkAsync.RepositoryAsync<Teams>();
            _teamCycleDetailsRepo = UnitOfWorkAsync.RepositoryAsync<TeamCycleDetails>();
            _cycleSymbolsRepo = UnitOfWorkAsync.RepositoryAsync<CycleSymbols>();
            _employeeRepo = UnitOfWorkAsync.RepositoryAsync<Employees>();
            _employeeTeamMappingsRepo = UnitOfWorkAsync.RepositoryAsync<EmployeeTeamMappings>();
            _notificationsDetailsRepo = UnitOfWorkAsync.RepositoryAsync<NotificationsDetails>();
            _confidenceService = confidenceService;
            _taskRepo = UnitOfWorkAsync.RepositoryAsync<TaskDetail>();
            _soGoalMappingRepo = UnitOfWorkAsync.RepositoryAsync<SoGoalMapping>();
            dapper = _dapper;
            strategicObjective = _strategicObjective;
            _soSettingsRepo = UnitOfWorkAsync.RepositoryAsync<SoSettings>();
            _gptSearchAuditRepo = UnitOfWorkAsync.RepositoryAsync<GptSearchAudit>();
            _gptSearchKRAuditRepo = UnitOfWorkAsync.RepositoryAsync<GptSearchKRAudit>();
            _soDetailsRepo = UnitOfWorkAsync.RepositoryAsync<SoDetails>();
            _systemService = systemService;
        }

        public List<TypeOfGoalCreation> GetTypeOfGoalCreations()
        {
            return typeOfGoalCreationRepo.GetQueryable().Where(x => (x.IsActive ?? true)).ToList();
        }

        public async Task<MyGoalsRequest> UpdateObjective(MyGoalsRequest myGoalsRequests, UserIdentity loginUser, string jwtToken)
        {
            GoalObjective goalObjective = GetGoalObjective(myGoalsRequests.GoalObjectiveId);
            string goalObjectiveJson = JsonConvert.SerializeObject(goalObjective);
            List<GoalKey> goalKeyList = new List<GoalKey>();
            if (myGoalsRequests.GoalObjectiveId > 0 && goalObjective != null)
            {
                if (myGoalsRequests.GoalTypeId == 1)
                {
                    await UpdateTeamOkr(myGoalsRequests, loginUser, jwtToken);
                    return myGoalsRequests;
                }
                ///GoalStatusId will be 2 for public
                ///GoalTypeId will be 2 for individual
                goalObjective.ObjectiveDescription = myGoalsRequests.ObjectiveDescription;
                goalObjective.ObjectiveName = myGoalsRequests.ObjectiveName;
                goalObjective.StartDate = myGoalsRequests.StartDate;
                goalObjective.EmployeeId = (myGoalsRequests.GoalStatusId == (int)GoalStatus.Public && myGoalsRequests.ImportedId == 0)
                        ? myGoalsRequests.Owner == 0 ? myGoalsRequests.EmployeeId : myGoalsRequests.Owner
                        : myGoalsRequests.EmployeeId;
                goalObjective.EndDate = myGoalsRequests.EndDate;
                goalObjective.GoalStatusId = myGoalsRequests.GoalStatusId;
                goalObjective.GoalTypeId = myGoalsRequests.GoalTypeId;
                goalObjective.UpdatedOn = DateTime.UtcNow;
                goalObjective.UpdatedBy = loginUser.EmployeeId;
                goalObjective.Owner = myGoalsRequests.Owner;
                goalObjective.LinkedObjectiveId = myGoalsRequests.LinkedObjectiveId;
                goalObjective.TeamId = 0;
                goalObjective.GoalNatureId = myGoalsRequests.GoalNatureId;

                //update score to 0 when cycle change
                if (goalObjective.ObjectiveCycleId != myGoalsRequests.ObjectiveCycleId)
                    goalObjective.Score = 0;

                goalObjective.ObjectiveCycleId = myGoalsRequests.ObjectiveCycleId;
                await UpdateObjectiveAsync(goalObjective);

            }

            if (myGoalsRequests.MyGoalsDetails.Any(x => x.GoalKeyId >= 0))
            {
                // var ObjectiveImported = goalObjectiveRepo.GetQueryable().Where(x => x.ImportedType == 1 && x.ImportedId == myGoalsRequests.GoalObjectiveId && x.IsActive).ToList();
                foreach (MyGoalsDetails data in myGoalsRequests.MyGoalsDetails)
                {
                    GoalKey goalKeyToUpdate = new GoalKey();
                    GoalKey goalKey = GetGoalKeyDetails(data.GoalKeyId);
                    if (goalKey != null)
                    {
                        goalKeyList.Add(goalKey);
                        goalKey.DueDate = data.DueDate > myGoalsRequests.EndDate ? myGoalsRequests.EndDate : data.DueDate;
                        goalKey.KeyDescription = data.KeyDescription;
                        goalKey.UpdatedBy = loginUser.EmployeeId;
                        goalKey.UpdatedOn = DateTime.UtcNow;
                        goalKey.StartDate = data.StartDate;
                        goalKey.CurrentValue = data.CurrentValue == 0 ? data.StartValue : data.CurrentValue;
                        goalKey.CurrencyId = data.CurrencyId;
                        goalKey.CurrencyCode = data.CurrencyCode;
                        goalKey.TargetValue = data.MetricId == (int)Metrics.Boolean || data.MetricId == (int)Metrics.NoUnits ? Constants.DefaultTargetValue : data.TargetValue;
                        goalKey.KrStatusId = data.KrStatusId;
                        goalKey.GoalStatusId = data.GoalStatusId;
                        goalKey.KeyNotes = data.KeyNotes;
                        goalKey.MetricId = data.MetricId;
                        goalKey.AssignmentTypeId = data.AssignmentTypeId;
                        goalKey.StartValue = data.StartValue;
                        goalKey.Owner = data.Owner;
                        goalKey.EmployeeId = (data.GoalStatusId == (int)GoalStatus.Public && data.ImportedId == 0) ? data.Owner == 0 ? goalKey.EmployeeId : data.Owner : goalKey.EmployeeId;   //goalKey.ImportedId > 0 ? goalKey.EmployeeId : data.Owner;
                        goalKey.TeamId = 0;
                        goalKey.ConfidenceId = data.ConfidenceId;
                        goalKey.WeightId = data.WeightId;

                        //update score to 0 when cycle change
                        if (goalKey.CycleId != myGoalsRequests.ObjectiveCycleId)
                        {
                            goalKey.Score = 0;
                            goalKey.CurrentValue = 0;
                            goalKey.ContributorValue = 0;
                            goalKey.ConfidenceId = data.ConfidenceId = Constants.DefaultConfidenceId;
                            goalKey.WeightId = Constants.DefaultWeightId;
                        }

                        goalKey.CycleId = myGoalsRequests.ObjectiveCycleId;
                        goalKeyToUpdate = await UpdateKeyResults(goalKey);

                    }
                    else
                    {
                        GoalKey goals = new GoalKey
                        {
                            DueDate = data.DueDate > myGoalsRequests.EndDate ? myGoalsRequests.EndDate : data.DueDate,
                            GoalObjectiveId = myGoalsRequests.GoalObjectiveId,
                            KeyDescription = data.KeyDescription,
                            CreatedBy = loginUser.EmployeeId,
                            Score = data.Score,
                            ImportedType = data.ImportedType,
                            ImportedId = data.ImportedId,
                            Source = 0,//data.Source,
                            Progress = (int)ProgressMaster.NotStarted,
                            StartDate = data.StartDate,
                            MetricId = data.MetricId,
                            AssignmentTypeId = data.AssignmentTypeId,
                            CurrencyId = data.CurrencyId,
                            CurrentValue = data.StartValue,
                            TargetValue = data.MetricId == (int)Metrics.Boolean || data.MetricId == (int)Metrics.NoUnits ? Constants.DefaultTargetValue : data.TargetValue,
                            CycleId = myGoalsRequests.ObjectiveCycleId,
                            CurrencyCode = data.CurrencyCode,
                            GoalStatusId = data.GoalStatusId,
                            ContributorValue = data.ContributorValue,
                            KrStatusId = (int)KrStatus.Accepted,
                            StartValue = data.StartValue,
                            KeyNotes = data.KeyNotes,
                            Owner = data.Owner,
                            EmployeeId = data.Owner,
                            TeamId = 0,
                            WeightId = data.WeightId,
                            ConfidenceId = data.ConfidenceId,
                            OwnStartValue = data.StartValue,
                            OwnTargetValue = data.TargetValue,
                            IsGroupTarget = data.IsGroupTarget

                        };
                        goalKeyToUpdate = await InsertKeyResults(goals);
                        data.GoalKeyId = goalKeyToUpdate.GoalKeyId;
                        KrValueUpdate updateKrValue = new KrValueUpdate
                        {
                            GoalKeyId = goalKeyToUpdate.GoalKeyId,
                            CurrentValue = goalKeyToUpdate.CurrentValue ?? 0,
                            Year = goalObjective.Year,
                            ConfidenceId = goalKeyToUpdate.IsGroupTarget ? goalKeyToUpdate.ConfidenceId : 0
                        };

                        if (data.MetricId != 0)
                            await progressBarCalculationService.UpdateKrValue(updateKrValue, loginUser, jwtToken, goals).ConfigureAwait(false);
                    }

                    //insert record in Confidence Audit
                    ConfidenceAuditRequest confidenceAuditRequest = new ConfidenceAuditRequest()
                    {
                        GoalKeyId = data.GoalKeyId,
                        ImportedId = data.ImportedId,
                        EmployeeId = myGoalsRequests.EmployeeId,
                        ConfidenceId = data.ConfidenceId,
                        CycleId = myGoalsRequests.ObjectiveCycleId
                    };
                    await _confidenceService.Audit(confidenceAuditRequest, loginUser).ConfigureAwait(false);

                    ////If new contributors is added
                    if (data.Contributors.Any())
                    {
                        List<ContributorGoalKeyMapping> lstContributorGoalKeyMapping = new List<ContributorGoalKeyMapping>();
                        List<GoalKey> lstGoalKeys = new List<GoalKey>();
                        foreach (ContributorDetails item in data.Contributors)
                        {
                            if (goalKeyToUpdate.EmployeeId == item.EmployeeId)
                            {
                                goalKeyToUpdate.ConfidenceId = goalKeyToUpdate.IsGroupTarget ? data.ConfidenceId : goalKeyToUpdate.ConfidenceId;
                                goalKeyToUpdate.OwnStartValue = item.StartValue;
                                goalKeyToUpdate.OwnTargetValue = item.TargetValue;
                                await UpdateKeyResults(goalKeyToUpdate);
                                await UnitOfWorkAsync.SaveChangesAsync();
                                KrValueUpdate updateKrValue = new KrValueUpdate
                                {
                                    GoalKeyId = goalKeyToUpdate.GoalKeyId,
                                    CurrentValue = goalKeyToUpdate.CurrentValue ?? 0,
                                    Year = goalObjective.Year,
                                    ConfidenceId = goalKeyToUpdate.IsGroupTarget ? goalKeyToUpdate.ConfidenceId : 0
                                };
                                await progressBarCalculationService.UpdateKrValue(updateKrValue, loginUser, jwtToken, goalKeyToUpdate);
                            }
                            else
                            {

                                ///if contributor exists or not
                                GoalKey contributors = GetKeyContributor((int)GoalType.GoalKey, data.GoalKeyId, item.EmployeeId);
                                ///If null add the contributor otherwise update the existing contributor
                                if (contributors == null)
                                {
                                    GoalObjective goalObjectives = new GoalObjective();
                                    bool isObjectiveImported = goalObjectiveRepo.GetQueryable().Any(x => x.ImportedId == goalObjective.GoalObjectiveId && x.EmployeeId == item.EmployeeId && x.IsActive);
                                    if (!isObjectiveImported)
                                    {
                                        if (item.AssignmentTypeId == (int)AssignmentType.WithParentObjective)
                                        {
                                            goalObjectives.Year = item.Year;
                                            goalObjectives.ObjectiveCycleId = item.CycleId;
                                            goalObjectives.ObjectiveDescription = goalObjective.ObjectiveDescription;
                                            goalObjectives.ObjectiveName = item.ObjectiveName;
                                            goalObjectives.StartDate = goalObjective.StartDate;
                                            goalObjectives.EndDate = goalObjective.EndDate;
                                            goalObjectives.ImportedId = goalObjective.GoalObjectiveId;
                                            goalObjectives.ImportedType = (int)GoalRequest.ImportedType;
                                            goalObjectives.Source = goalObjective.Source == 0 ? goalObjective.GoalObjectiveId : goalObjective.Source;
                                            goalObjectives.CreatedBy = loginUser.EmployeeId;
                                            goalObjectives.Score = 0;////item.Score;
                                            goalObjectives.Progress = (int)ProgressMaster.NotStarted;
                                            goalObjectives.EmployeeId = item.EmployeeId;
                                            goalObjectives.Sequence = (int)GoalRequest.Sequence;
                                            goalObjectives.GoalStatusId = (int)GoalRequest.GoalStatusId;
                                            goalObjectives.GoalTypeId = (int)GoalRequest.GoalTypeId;
                                            goalObjectives.Owner = goalObjective.Owner;
                                            goalObjectives.GoalNatureId = goalObjective.GoalNatureId;
                                            await InsertObjective(goalObjectives);
                                        }
                                    }
                                    else
                                        goalObjectives = goalObjectiveRepo.GetQueryable().AsNoTracking().FirstOrDefault(x => x.ImportedId == goalObjective.GoalObjectiveId && x.EmployeeId == item.EmployeeId && x.IsActive);

                                    GoalKey goalKeys = new GoalKey
                                    {
                                        StartDate = item.StartDate < data.StartDate ? DateTime.Now : item.StartDate,
                                        DueDate = item.DueDate > data.DueDate ? data.DueDate : item.DueDate,
                                        GoalObjectiveId = item.AssignmentTypeId == (int)AssignmentType.WithParentObjective ? goalObjectives.GoalObjectiveId : 0,
                                        KeyDescription = item.KeyResult,
                                        CreatedBy = loginUser.EmployeeId,
                                        Score = 0,
                                        ImportedType = (int)GoalRequest.KeyImportedType,
                                        EmployeeId = item.EmployeeId,
                                        ImportedId = data.GoalKeyId,
                                        Source = data.ImportedId == 0 ? data.GoalKeyId : data.Source,
                                        Progress = (int)ProgressMaster.NotStarted,
                                        MetricId = data.MetricId,
                                        CurrencyId = data.CurrencyId,
                                        CurrentValue = item.StartValue,
                                        TargetValue = data.MetricId == (int)Metrics.Boolean || data.MetricId == (int)Metrics.NoUnits ? Constants.DefaultTargetValue : item.TargetValue,
                                        CycleId = item.CycleId,
                                        KrStatusId = (int)KrStatus.Accepted,
                                        GoalStatusId = item.GoalStatusId,
                                        AssignmentTypeId = item.AssignmentTypeId,
                                        StartValue = item.StartValue,
                                        Owner = data.Owner,
                                        KeyNotes = data.KeyNotes,
                                        WeightId = data.WeightId,
                                        OwnStartValue = item.StartValue,
                                        OwnTargetValue = item.TargetValue,
                                        IsGroupTarget = item.IsGroupTarget,
                                        TeamId = goalObjectives.TeamId > 0 ? goalObjectives.TeamId : 0,
                                        ConfidenceId = item.IsGroupTarget ? data.ConfidenceId : (int)ConfidenceName.NotSet
                                    };
                                    await InsertKeyResults(goalKeys);
                                    if (goalKeys.GoalStatusId != (int)GoalStatus.Draft)
                                    {
                                        ContributorGoalKeyMapping ContribuGoalKey = new ContributorGoalKeyMapping { GoalKeyId = data.GoalKeyId, ContributorEmployeeId = item.EmployeeId, ContributorGoalKeyId = goalKeys.GoalKeyId };
                                        lstContributorGoalKeyMapping.Add(ContribuGoalKey);
                                        lstGoalKeys.Add(goalKeys);
                                    }

                                    // Call signalR to broadcast the Contributor details
                                    long contributorEmpId = item.EmployeeId;
                                    if (contributorEmpId > 0 && item.GoalStatusId == (int)GoalStatus.Public)
                                    {
                                        SignalrRequestModel signalrRequestModel = new SignalrRequestModel()
                                        {
                                            EmployeeId = contributorEmpId,
                                            BroadcastTopic = Constants.TopicAddContributor
                                        };
                                        await commonService.CallSignalRFunctionForContributors(signalrRequestModel);
                                    }
                                }
                                ////Updating the existing contributor
                                else
                                {
                                    if (item.AssignmentTypeId == contributors.AssignmentTypeId)
                                    {
                                        int? contributorsOldGoalStatusId = contributors.GoalStatusId;
                                        contributors.StartDate = item.StartDate < data.StartDate ? DateTime.Now : item.StartDate;
                                        contributors.DueDate = item.DueDate > data.DueDate ? data.DueDate : item.DueDate;

                                        //update score to 0 when cycle change
                                        if (contributors.CycleId != myGoalsRequests.ObjectiveCycleId)
                                        {
                                            contributors.Score = 0;
                                            contributors.CurrentValue = 0;
                                            contributors.ContributorValue = 0;
                                            contributors.ConfidenceId = Constants.DefaultConfidenceId;
                                            contributors.WeightId = Constants.DefaultWeightId;
                                        }
                                        contributors.CycleId = myGoalsRequests.ObjectiveCycleId;
                                        if (item.AssignmentTypeId == 2 && contributors.GoalObjectiveId > 0)
                                        {
                                            GoalObjective goalDetails = GetGoalObjective(contributors.GoalObjectiveId);
                                            if (goalDetails != null)
                                            {
                                                goalDetails.ObjectiveName = item.ObjectiveName;
                                                goalDetails.ObjectiveDescription = goalObjective.ObjectiveDescription;
                                                goalDetails.GoalStatusId = item.GoalStatusId;
                                                goalDetails.GoalNatureId = goalObjective.GoalNatureId;

                                                //update score to 0 when cycle change
                                                if (goalDetails.ObjectiveCycleId != myGoalsRequests.ObjectiveCycleId)
                                                    goalDetails.Score = 0;

                                                goalDetails.ObjectiveCycleId = myGoalsRequests.ObjectiveCycleId;

                                                await UpdateObjectiveAsync(goalDetails);
                                            }
                                        }
                                        contributors.KeyDescription = item.KeyResult;
                                        contributors.KeyNotes = data.KeyNotes;
                                        contributors.CurrentValue = item.CurrentValue;
                                        contributors.TargetValue = item.TargetValue;
                                        contributors.GoalStatusId = item.GoalStatusId;
                                        contributors.UpdatedOn = DateTime.UtcNow;
                                        contributors.UpdatedBy = loginUser.EmployeeId;
                                        contributors.OwnStartValue = item.StartValue;
                                        contributors.OwnTargetValue = item.TargetValue;
                                        contributors.ConfidenceId = item.IsGroupTarget ? data.ConfidenceId : contributors.ConfidenceId;
                                        await UpdateKeyResults(contributors);
                                        // Call signalR to broadcast the Contributor details
                                        long? contributorEmpId = contributors.EmployeeId;
                                        if (contributorEmpId > 0 && item.GoalStatusId == (int)GoalStatus.Public)
                                        {
                                            SignalrRequestModel signalrRequestModel = new SignalrRequestModel()
                                            {
                                                EmployeeId = contributorEmpId,
                                                BroadcastTopic = Constants.TopicAddContributor
                                            };
                                            await commonService.CallSignalRFunctionForContributors(signalrRequestModel);
                                        }
                                        if (contributorsOldGoalStatusId == (int)GoalStatus.Draft && contributors.GoalStatusId != (int)GoalStatus.Draft)
                                        {
                                            ContributorGoalKeyMapping ContribuGoalKey = new ContributorGoalKeyMapping { GoalKeyId = data.GoalKeyId, ContributorEmployeeId = item.EmployeeId, ContributorGoalKeyId = contributors.GoalKeyId, GoalStatusId = contributors.GoalStatusId ?? 0 };
                                            if (ContribuGoalKey.GoalStatusId == (int)GoalStatus.Public)
                                                lstContributorGoalKeyMapping.Add(ContribuGoalKey);
                                            lstGoalKeys.Add(contributors);
                                        }
                                    }
                                }
                            }

                            await UnitOfWorkAsync.SaveChangesAsync();
                            if (lstContributorGoalKeyMapping.Count > 0)
                            {
                                List<long> dataKeys = lstContributorGoalKeyMapping.Select(x => x.GoalKeyId).ToList();
                                List<GoalKey> keyAlldetails = goalKeyRepo.GetQueryable().Where(x => dataKeys.Contains(x.GoalKeyId) && (x.IsActive ?? true)).ToList();
                                bool isGroupTarget = keyAlldetails.Any(x => x.IsGroupTarget);
                                List<long> goalObjectiveId = keyAlldetails.Select(x => x.GoalObjectiveId).ToList();
                                List<GoalObjective> objectiveDetails = goalObjectiveRepo.GetQueryable().Where(x => goalObjectiveId.Contains(x.GoalObjectiveId) && x.IsActive).ToList();
                                if (!isGroupTarget)
                                    await notificationService.KeyContributorsNotifications2(jwtToken, loginUser.EmployeeId, lstContributorGoalKeyMapping, lstGoalKeys, keyAlldetails, objectiveDetails).ConfigureAwait(false);
                                else if (isGroupTarget)
                                    await notificationService.GroupTargetNotifications(jwtToken, loginUser.EmployeeId, lstContributorGoalKeyMapping, lstGoalKeys, keyAlldetails, objectiveDetails).ConfigureAwait(false);
                            }
                        }
                    }

                }
            }
            // Impersonate Audit Log
            if (loginUser.IsImpersonatedUser)
            {
                string goalKeyListJson = JsonConvert.SerializeObject(goalKeyList);
                string objectiveUpdatedJson = JsonConvert.SerializeObject(myGoalsRequests);
                AuditLogRequest auditLogRequest = new AuditLogRequest
                {
                    ActivityName = Constants.EditOKR,
                    ActivityDescription = "Objective Updated With Details: - " + objectiveUpdatedJson,
                    TransactionId = myGoalsRequests.GoalObjectiveId,
                    ActivityPreviousData = "GoalObjective : " + goalObjectiveJson + " GoalKeys: " + goalKeyListJson
                };
                await commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
            }
            //call AuditEngagementReport
            await commonService.AuditEngagementReport(new CreateEngagementReportRequest { EmployeeId = loginUser.EmployeeId, EngagementTypeId = Constants.Engagement_SubmitOKR })
                .ConfigureAwait(false);
            return myGoalsRequests;
        }

        public GoalObjective UpdateObjective(GoalObjective goalObjective)
        {
            goalObjectiveRepo.Update(goalObjective);
            UnitOfWorkAsync.SaveChanges();
            return goalObjective;
        }

        public async Task<long> UpdateGoalAttributes(MyGoalsDetails data, UserIdentity loginUser, string jwtToken)
        {
            if (data.GoalKeyId > 0)
            {
                bool isOwnerMetricValueChanged = false;
                bool isWeightChanged = false;
                bool isDateChange = false;
                bool isNegativeFlow = data.StartValue > data.TargetValue;
                decimal previousAchievment = 0.0M;
                decimal currentAcheivment = 0.0M;
                bool isScoreRoleOverRequired = false;
                decimal remainingParentKrScore = 0.0M;
                bool isGroupTargetChanged = false;
                bool isNewContributorAdded = false;

                GoalKey goalKeyOld = await goalKeyRepo.GetQueryable().AsTracking().FirstOrDefaultAsync(x => x.GoalKeyId == data.GoalKeyId && (x.IsActive ?? true));
                if (goalKeyOld.IsGroupTarget != data.IsGroupTarget)
                    isGroupTargetChanged = true;

                if (data.IsMetricChanged || isGroupTargetChanged)
                    await DeleteAllDownwardContributor(data.GoalKeyId, loginUser, jwtToken, data.IsMetricChanged, isGroupTargetChanged, data);


                GoalKey goalKey = await goalKeyRepo.GetQueryable().AsTracking().FirstOrDefaultAsync(x => x.GoalKeyId == data.GoalKeyId && (x.IsActive ?? true));


                GoalObjective krObjective = await goalObjectiveRepo.GetQueryable().AsTracking().FirstOrDefaultAsync(x => x.GoalObjectiveId == goalKey.GoalObjectiveId);
                string goalKeyJson = JsonConvert.SerializeObject(goalKey);
                if (goalKey != null)
                {
                    if (goalKey.WeightId != data.WeightId)
                        isWeightChanged = true;

                    if (goalKey.StartValue != data.StartValue || goalKey.TargetValue != data.TargetValue)
                    {
                        isOwnerMetricValueChanged = true;
                    }

                    if (goalKey.StartDate != data.StartDate || goalKey.DueDate != data.DueDate)
                        isDateChange = true;

                    if (goalKey.ConfidenceId != data.ConfidenceId)
                    {
                        // Call AuditEngagement Report entry for Confidence
                        await commonService.AuditEngagementReport(new CreateEngagementReportRequest { EmployeeId = loginUser.EmployeeId, EngagementTypeId = Constants.Engagement_ConfidenceUpdate })
                            .ConfigureAwait(false);
                    }

                    if (isOwnerMetricValueChanged && isNegativeFlow)
                    {
                        previousAchievment = Convert.ToDecimal(goalKey.StartValue - goalKey.TargetValue);
                        currentAcheivment = Convert.ToDecimal(data.StartValue - data.TargetValue);
                        isScoreRoleOverRequired = previousAchievment > currentAcheivment;
                    }
                    else if (isOwnerMetricValueChanged && !isNegativeFlow)
                    {
                        previousAchievment = Convert.ToDecimal(goalKey.TargetValue - goalKey.StartValue);
                        currentAcheivment = Convert.ToDecimal(data.TargetValue - data.StartValue);
                        isScoreRoleOverRequired = previousAchievment > currentAcheivment;
                    }

                    goalKey.MetricId = data.MetricId;
                    goalKey.WeightId = data.WeightId;

                    if (goalKey.GoalStatusId == (int)GoalStatus.Draft || data.IsMetricChanged)
                    {
                        goalKey.StartValue = data.StartValue;
                        goalKey.CurrentValue = data.StartValue;
                        goalKey.ContributorValue = Constants.Zero;
                        goalKey.Score = Constants.Zero;
                        goalKey.TargetValue = data.TargetValue;
                        if (goalKey.MetricId == (int)Metrics.Currency)
                            goalKey.CurrencyId = data.CurrencyId;
                    }
                    else if (isOwnerMetricValueChanged)
                    {
                        // goalKey.CurrentValue = data.StartValue;
                        goalKey.StartValue = data.StartValue;
                        goalKey.TargetValue = data.TargetValue;
                    }
                    else if (isGroupTargetChanged)
                    {
                        goalKey.CurrentValue = data.StartValue;
                        goalKey.ContributorValue = Constants.Zero;
                        goalKey.MyScore = Constants.Zero;
                        goalKey.IsScored = false;
                    }

                    goalKey.DueDate = data.DueDate;
                    goalKey.KeyDescription = data.KeyDescription;
                    goalKey.UpdatedBy = loginUser.EmployeeId;
                    goalKey.UpdatedOn = DateTime.UtcNow;
                    goalKey.StartDate = data.StartDate;
                    goalKey.KeyNotes = data.KeyNotes;
                    goalKey.ConfidenceId = data.ConfidenceId;
                    goalKey.IsGroupTarget = data.IsGroupTarget;
                    UpdateKeyResultNonAsync(goalKey);

                    ///Task due date change if KR date change
                    if (isDateChange)
                    {
                        await UpdateTaskDate((int)GoalType.GoalKey, goalKey.GoalKeyId, goalKey.DueDate).ConfigureAwait(false);
                    }
                    if (isOwnerMetricValueChanged && data.MetricId != 0)
                    {
                        //update score
                        if (isScoreRoleOverRequired && goalKey.ImportedId > 0)
                            remainingParentKrScore = await ScoreRoleOverKrValue(goalKey, loginUser, isNegativeFlow, krObjective, jwtToken, false).ConfigureAwait(false);
                        if (!data.IsGroupTarget)
                        {
                            KrValueUpdate krValueUpdate = new KrValueUpdate()
                            {
                                GoalKeyId = goalKey.GoalKeyId,
                                CurrentValue = goalKey.CurrentValue ?? 0,
                                Year = krObjective.Year,
                                ConfidenceId = goalKey.ConfidenceId
                            };
                            await progressBarCalculationService.UpdateKrValue(krValueUpdate, loginUser, jwtToken, goalKey, false, false, isScoreRoleOverRequired, remainingParentKrScore);
                        }
                    }

                    List<GoalKey> KeyContributors = goalKeyRepo.GetQueryable().AsTracking().Where(x => x.ImportedId == data.GoalKeyId && x.ImportedType == (int)GoalType.GoalKey && (x.IsActive ?? true)).ToList();
                    List<GoalObjective> ObjectiveImported = goalObjectiveRepo.GetQueryable().AsTracking().Where(x => x.ImportedType == (int)GoalType.GoalObjective && x.ImportedId == krObjective.GoalObjectiveId && x.IsActive).AsTracking().ToList();
                    List<long> contributorId = new List<long>();
                    List<GoalKey> existingKeyContributors = new List<GoalKey>();
                    if (data.Contributors.Any())
                    {
                        List<ContributorGoalKeyMapping> lstTeamContributorGoalKeyMapping = new List<ContributorGoalKeyMapping>();
                        List<GoalKey> lstTeamGoalKeys = new List<GoalKey>();
                        List<ContributorGoalKeyMapping> lstContributorGoalKeyMapping = new List<ContributorGoalKeyMapping>();
                        List<GoalKey> lstGoalKeys = new List<GoalKey>();
                        List<GoalKey> lstUpdateGoalKeys = new List<GoalKey>();
                        foreach (ContributorDetails item in data.Contributors)
                        {

                            bool IsContriMetricValueChanged = false;
                            if (goalKey.EmployeeId == item.EmployeeId)
                            {
                                goalKey.OwnStartValue = item.StartValue;
                                goalKey.OwnTargetValue = item.TargetValue;
                                goalKey.ConfidenceId = goalKey.IsGroupTarget ? data.ConfidenceId : goalKey.ConfidenceId;
                                await UpdateKeyResults(goalKey);
                                await UnitOfWorkAsync.SaveChangesAsync();
                                //if (goalKey.MetricId != (int)Metrics.Percentage)
                                //{
                                if (!data.IsGroupTarget)
                                {
                                    KrValueUpdate updateKrValue = new KrValueUpdate
                                    {
                                        GoalKeyId = goalKey.GoalKeyId,
                                        CurrentValue = goalKey.CurrentValue ?? 0,
                                        Year = krObjective.Year,
                                        ConfidenceId = goalKey.ConfidenceId
                                    };
                                    await progressBarCalculationService.UpdateKrValue(updateKrValue, loginUser, jwtToken, goalKey);
                                }
                                //}
                            }
                            else
                            {

                                ////if contributor exists or not
                                GoalKey contributors = KeyContributors.FirstOrDefault(x => x.EmployeeId == item.EmployeeId);
                                GoalObjective goalObjectives = new GoalObjective();

                                ////If null add the contributor otherwise update the existing contributor
                                if (contributors == null)
                                {
                                    isNewContributorAdded = true;
                                    AlignStatusResponse alignStatus = AlignStatus(item.EmployeeId, (int)GoalType.GoalKey, data.Source, false);
                                    if (!alignStatus.IsAligned)
                                    {
                                        if (krObjective != null)
                                        {
                                            bool isObjectiveImported;
                                            if (krObjective.TeamId > 0)
                                                isObjectiveImported = ObjectiveImported.Count(x => x.EmployeeId == item.EmployeeId) != 0;
                                            else
                                                isObjectiveImported = ObjectiveImported.Count(x => x.EmployeeId == item.EmployeeId) != 0;
                                            if (!isObjectiveImported)
                                            {
                                                if (item.AssignmentTypeId == (int)AssignmentType.WithParentObjective && krObjective != null)
                                                {
                                                    goalObjectives.Year = item.Year;
                                                    goalObjectives.ObjectiveCycleId = krObjective.ObjectiveCycleId;
                                                    goalObjectives.ObjectiveDescription = krObjective.ObjectiveDescription;
                                                    goalObjectives.ObjectiveName = item.ObjectiveName ?? krObjective.ObjectiveName;
                                                    goalObjectives.StartDate = item.StartDate;
                                                    goalObjectives.EndDate = item.DueDate;
                                                    goalObjectives.ImportedId = krObjective.GoalObjectiveId;
                                                    goalObjectives.ImportedType = (int)GoalRequest.ImportedType;
                                                    goalObjectives.Source = krObjective.Source == 0 ? krObjective.GoalObjectiveId : krObjective.Source;
                                                    goalObjectives.CreatedBy = loginUser.EmployeeId;
                                                    goalObjectives.Score = 0.00M;
                                                    goalObjectives.Progress = (int)ProgressMaster.NotStarted;
                                                    goalObjectives.EmployeeId = item.EmployeeId;
                                                    goalObjectives.Sequence = (int)GoalRequest.Sequence;
                                                    goalObjectives.GoalStatusId = item.GoalStatusId;
                                                    goalObjectives.GoalTypeId = (int)GoalTypeId.Individual;
                                                    goalObjectives.TeamId = 0; //goalKey.TeamId ?? 0;
                                                    goalObjectives.Owner = krObjective.Owner;
                                                    goalObjectives.GoalTypeId = krObjective.GoalTypeId;
                                                    goalObjectives.GoalNatureId = krObjective.GoalNatureId;
                                                    goalObjectives.Year = krObjective.Year;
                                                    await InsertObjective(goalObjectives);
                                                }
                                            }
                                            else
                                            {
                                                if (krObjective.TeamId > 0)
                                                    goalObjectives = ObjectiveImported.FirstOrDefault(x => x.EmployeeId == item.EmployeeId);
                                                else
                                                    goalObjectives = ObjectiveImported.FirstOrDefault(x => x.EmployeeId == item.EmployeeId);
                                                goalObjectives.ObjectiveName = item.ObjectiveName ?? krObjective.ObjectiveName;
                                                UpdateObjective(goalObjectives);
                                            }
                                        }

                                        GoalKey goalKeys = new GoalKey
                                        {
                                            StartDate = item.StartDate < goalKey.StartDate ? DateTime.Now : item.StartDate,
                                            DueDate = item.DueDate > goalKey.DueDate ? goalKey.DueDate : item.DueDate,
                                            GoalObjectiveId = item.AssignmentTypeId == (int)AssignmentType.WithParentObjective ? goalObjectives.GoalObjectiveId : 0,
                                            KeyDescription = item.KeyResult,
                                            CreatedBy = loginUser.EmployeeId,
                                            Score = goalKey.IsGroupTarget ? goalKey.Score : 0.00M,
                                            ImportedType = (int)GoalRequest.KeyImportedType,
                                            EmployeeId = item.EmployeeId,
                                            ImportedId = goalKey.GoalKeyId,
                                            Source = goalKey.ImportedId == 0 ? goalKey.GoalKeyId : goalKey.Source,
                                            Progress = (int)ProgressMaster.NotStarted,
                                            MetricId = goalKey.MetricId,
                                            CurrencyId = goalKey.CurrencyId,
                                            CurrentValue = goalKey.IsGroupTarget ? goalKey.CurrentValue : item.StartValue,
                                            TargetValue = goalKey.IsGroupTarget ? goalKey.TargetValue : item.TargetValue,
                                            CycleId = krObjective.ObjectiveCycleId,
                                            StartValue = item.StartValue,
                                            KrStatusId = (int)KrStatus.Accepted,
                                            AssignmentTypeId = item.AssignmentTypeId,
                                            TeamId = 0, //goalKey.TeamId,
                                            GoalStatusId = item.GoalStatusId,
                                            Owner = goalKey.Owner,
                                            KeyNotes = goalKey.KeyNotes,
                                            WeightId = goalKey.WeightId,
                                            OwnStartValue = goalKey.IsGroupTarget ? goalKey.OwnStartValue : item.StartValue,
                                            OwnTargetValue = goalKey.IsGroupTarget ? goalKey.OwnTargetValue : item.TargetValue,
                                            MyScore = goalKey.IsGroupTarget ? goalKey.MyScore : 0.00M,
                                            IsScored = goalKey.IsGroupTarget && goalKey.IsScored,
                                            IsGroupTarget = item.IsGroupTarget,
                                            ConfidenceId = item.IsGroupTarget ? goalKey.ConfidenceId : (int)ConfidenceName.NotSet
                                        };
                                        await InsertKeyResults(goalKeys);
                                        contributorId.Add(Convert.ToInt64(goalKeys.EmployeeId));
                                        if (goalKeys.GoalStatusId != (int)GoalStatus.Draft && goalKeys.TeamId > 0)
                                        {
                                            ContributorGoalKeyMapping ContribuGoalKey = new ContributorGoalKeyMapping { GoalKeyId = data.GoalKeyId, ContributorEmployeeId = item.EmployeeId, ContributorGoalKeyId = goalKeys.GoalKeyId };
                                            lstTeamContributorGoalKeyMapping.Add(ContribuGoalKey);
                                            lstTeamGoalKeys.Add(goalKeys);
                                        }
                                        else if (goalKeys.GoalStatusId != (int)GoalStatus.Draft)
                                        {
                                            ContributorGoalKeyMapping ContribuGoalKey = new ContributorGoalKeyMapping { GoalKeyId = data.GoalKeyId, ContributorEmployeeId = item.EmployeeId, ContributorGoalKeyId = goalKeys.GoalKeyId };
                                            lstContributorGoalKeyMapping.Add(ContribuGoalKey);
                                            lstGoalKeys.Add(goalKeys);
                                        }
                                    }
                                }

                                ////Updating the existing contributor
                                else
                                {
                                    existingKeyContributors.Add(contributors);
                                    if (contributors.StartValue != item.StartValue || contributors.TargetValue != item.TargetValue)
                                    {
                                        //if (contributors.StartValue == item.CurrentValue)
                                        //    contributors.CurrentValue = item.StartValue;

                                        IsContriMetricValueChanged = true;
                                        if (contributors.StartValue != contributors.CurrentValue && contributors.StartValue != item.StartValue)
                                        {
                                            contributors.CurrentValue = (item.StartValue - contributors.StartValue) + contributors.CurrentValue;
                                        }

                                    }
                                    ////If Assignment type is not update then ok
                                    if (item.AssignmentTypeId == contributors.AssignmentTypeId)
                                    {
                                        if (item.AssignmentTypeId == 2 && contributors.GoalObjectiveId > 0)
                                        {
                                            GoalObjective goalDetails = GetGoalObjective(contributors.GoalObjectiveId);
                                            if (goalDetails != null)
                                            {
                                                goalDetails.ObjectiveName = item.ObjectiveName ?? krObjective.ObjectiveName;
                                                goalDetails.GoalNatureId = krObjective.GoalNatureId;
                                                UpdateObjective(goalDetails);
                                            }
                                        }
                                        DateTime StartDate = contributors.StartDate ?? DateTime.UtcNow;
                                        DateTime DueDate = contributors.DueDate;
                                        string KeyDescription = contributors.KeyDescription;
                                        string KeyNotes = contributors.KeyNotes;
                                        contributors.StartDate = item.StartDate < goalKey.StartDate ? goalKey.StartDate ?? DateTime.UtcNow : item.StartDate;
                                        contributors.DueDate = item.DueDate > goalKey.DueDate ? goalKey.DueDate : item.DueDate;
                                        contributors.KeyDescription = item.KeyResult;
                                        contributors.KeyNotes = goalKey.KeyNotes;
                                        contributors.StartValue = item.StartValue;
                                        contributors.TargetValue = item.TargetValue;
                                        contributors.GoalStatusId = item.GoalStatusId;
                                        contributors.UpdatedOn = DateTime.UtcNow;
                                        contributors.UpdatedBy = loginUser.EmployeeId;
                                        contributors.WeightId = goalKey.WeightId;
                                        contributors.MetricId = goalKey.MetricId;
                                        contributors.CurrencyCode = goalKey.CurrencyCode;
                                        contributors.CurrencyId = goalKey.CurrencyId;
                                        contributors.IsGroupTarget = goalKey.IsGroupTarget;
                                        contributors.OwnStartValue = goalKey.IsGroupTarget ? goalKey.OwnStartValue : item.StartValue;
                                        contributors.OwnTargetValue = goalKey.IsGroupTarget ? goalKey.OwnTargetValue : item.TargetValue;
                                        contributors.ConfidenceId = goalKey.IsGroupTarget ? goalKey.ConfidenceId : contributors.ConfidenceId;
                                        UpdateKeyResultNonAsync(contributors);
                                        if (IsContriMetricValueChanged)
                                        {
                                            if (!data.IsGroupTarget && contributors.MetricId != 1)
                                            {
                                                KrValueUpdate krValueUpdate = new KrValueUpdate()
                                                {
                                                    GoalKeyId = contributors.GoalKeyId,
                                                    CurrentValue = contributors.CurrentValue ?? 0,
                                                    Year = krObjective.Year,
                                                    ConfidenceId = contributors.ConfidenceId
                                                };
                                                await progressBarCalculationService.UpdateKrValue(krValueUpdate, loginUser, jwtToken, contributors, false, false, false, 0, IsContriMetricValueChanged).ConfigureAwait(false);
                                            }
                                            if (contributors.GoalStatusId == (int)GoalStatus.Public)
                                                await notificationService.MetricValueChange(contributors, jwtToken, loginUser.EmployeeId, contributors.KeyDescription, (long)contributors.EmployeeId).ConfigureAwait(false);
                                        }
                                        contributorId.Add(Convert.ToInt64(contributors.EmployeeId));
                                        if (contributors.GoalStatusId != (int)GoalStatus.Draft && (StartDate.Date != contributors.StartDate?.Date || DueDate.Date != contributors.DueDate.Date
                                            || KeyDescription != contributors.KeyDescription || KeyNotes != contributors.KeyNotes))
                                        {
                                            lstUpdateGoalKeys.Add(contributors);
                                        }
                                    }
                                }
                            }

                        }
                        await UnitOfWorkAsync.SaveChangesAsync();

                        if (isDateChange)
                        {
                            UpdateDueDateRequest updateDueDate = new UpdateDueDateRequest()
                            {
                                StartDate = data.StartDate,
                                GoalType = Constants.GoalKeyType,
                                EndDate = data.DueDate,
                                GoalId = data.GoalKeyId,
                                ObjectiveCycleId = goalKey.CycleId ?? 0,
                                Year = krObjective.Year
                            };
                            await UpdateKrDueDate(updateDueDate, loginUser, jwtToken, true, contributorId, false, data.StartDate, data.DueDate);
                        }

                        if (lstTeamContributorGoalKeyMapping.Count > 0)
                        {
                            List<long> dataKeys = lstTeamContributorGoalKeyMapping.Select(x => x.GoalKeyId).ToList();
                            List<GoalKey> keyAlldetails = goalKeyRepo.GetQueryable().Where(x => dataKeys.Contains(x.GoalKeyId) && (x.IsActive ?? true)).ToList();
                            List<long> goalObjectiveId = keyAlldetails.Select(x => x.GoalObjectiveId).ToList();
                            List<GoalObjective> objectiveDetails = goalObjectiveRepo.GetQueryable().Where(x => goalObjectiveId.Contains(x.GoalObjectiveId) && x.IsActive).ToList();

                            await notificationService.TeamKeyContributorsNotifications2(jwtToken, loginUser.EmployeeId, lstTeamContributorGoalKeyMapping, lstTeamGoalKeys, keyAlldetails, objectiveDetails).ConfigureAwait(false);
                        }
                        if (lstContributorGoalKeyMapping.Count > 0)
                        {
                            List<long> dataKeys = lstContributorGoalKeyMapping.Select(x => x.GoalKeyId).ToList();
                            List<GoalKey> keyAlldetails = goalKeyRepo.GetQueryable().Where(x => dataKeys.Contains(x.GoalKeyId) && (x.IsActive ?? true)).ToList();
                            bool isGroupTarget = keyAlldetails.Any(x => x.IsGroupTarget);
                            List<long> goalObjectiveId = keyAlldetails.Select(x => x.GoalObjectiveId).ToList();
                            List<GoalObjective> objectiveDetails = goalObjectiveRepo.GetQueryable().Where(x => goalObjectiveId.Contains(x.GoalObjectiveId) && x.IsActive).ToList();
                            if (!isGroupTarget)
                                await notificationService.KeyContributorsNotifications2(jwtToken, loginUser.EmployeeId, lstContributorGoalKeyMapping, lstGoalKeys, keyAlldetails, objectiveDetails).ConfigureAwait(false);
                            else if (isGroupTarget)
                                await notificationService.GroupTargetNotifications(jwtToken, loginUser.EmployeeId, lstContributorGoalKeyMapping, lstGoalKeys, keyAlldetails, objectiveDetails).ConfigureAwait(false);
                        }
                        if (lstUpdateGoalKeys.Count > 0 && !lstUpdateGoalKeys.Any(x => x.IsGroupTarget))
                        {
                            await notificationService.UpdateContributorsKeyNotifications2(lstUpdateGoalKeys, loginUser, jwtToken).ConfigureAwait(false);
                        }
                        // Call signalR to broadcast the Contributor details
                        if (data.GoalStatusId == (int)GoalStatus.Public)
                        {
                            List<long> contributorEmpId = data.Contributors.Select(p => p.EmployeeId).ToList();
                            if (contributorEmpId.Count > 0)
                            {
                                SignalrRequestModel signalrRequestModel = new SignalrRequestModel()
                                {
                                    BroadcastValue = contributorEmpId,
                                    BroadcastTopic = Constants.TopicAddContributor
                                };
                                await commonService.CallSignalRFunctionForContributors(signalrRequestModel).ConfigureAwait(false);
                            }
                        }

                    }


                    //if (!goalKey.IsGroupTarget && isNewContributorAdded)
                    //{
                    //    KrValueUpdate krValueUpdate = new KrValueUpdate()
                    //    {
                    //        GoalKeyId = goalKey.GoalKeyId,
                    //        CurrentValue = goalKey.CurrentValue ?? 0,
                    //        Year = krObjective.Year,
                    //        ConfidenceId = goalKey.ConfidenceId
                    //    };
                    //    await progressBarCalculationService.UpdateKrValue(krValueUpdate, loginUser, jwtToken, goalKey, false, false, false, 0, false).ConfigureAwait(false);
                    //}



                    if (data.IsGroupTarget)
                    {
                        KrValueUpdate krValueUpdate = new KrValueUpdate()
                        {
                            GoalKeyId = goalKey.GoalKeyId,
                            CurrentValue = goalKey.CurrentValue ?? 0,
                            Year = krObjective.Year,
                            ConfidenceId = goalKey.ConfidenceId
                        };
                        await progressBarCalculationService.UpdateKrValue(krValueUpdate, loginUser, jwtToken, goalKey, false, false, isScoreRoleOverRequired, remainingParentKrScore);
                    }

                    if (isWeightChanged || !data.IsMetricChanged)
                        await UpdateWeightOnAllContributors(goalKey, data.WeightId, loginUser, jwtToken, isWeightChanged);

                    //insert record in Confidence Audit
                    //var confidenceAuditRequest = new ConfidenceAuditRequest()
                    //{
                    //    GoalKeyId = goalKey.GoalKeyId,
                    //    ImportedId = goalKey.ImportedId ?? 0,
                    //    EmployeeId = goalKey.EmployeeId.GetValueOrDefault(),
                    //    ConfidenceId = data.ConfidenceId,
                    //    CycleId = goalKey.CycleId ?? 0
                    //};
                    //await _confidenceService.Audit(confidenceAuditRequest, loginUser).ConfigureAwait(false);

                    // Impersonate Audit Log
                    if (loginUser.IsImpersonatedUser)
                    {
                        string goalKeyUpdateRequestJson = JsonConvert.SerializeObject(data);
                        string keyExistingContributorsJson = JsonConvert.SerializeObject(existingKeyContributors);
                        AuditLogRequest auditLogRequest = new AuditLogRequest
                        {
                            ActivityName = Constants.EditKR,
                            ActivityDescription = "Goal Key Updated Details - " + goalKeyUpdateRequestJson,
                            TransactionId = goalKey.GoalKeyId,
                            ActivityPreviousData = "GoalKey: " + goalKeyJson + " ExistingContributors:" + keyExistingContributorsJson
                        };
                        await commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
                    }
                }
            }
            return 1;
        }

        public async Task<long> BecomeContributor(AddContributorRequest addContributorRequest, UserIdentity loginUser, string jwtToken)
        {
            GoalObjective goalObjective = new GoalObjective();
            List<GoalObjective> ObjectiveImported = new List<GoalObjective>();

            if (addContributorRequest.GoalKeyId > 0)
            {
                GoalKey goalKey = GetGoalKeyDetails(addContributorRequest.GoalKeyId);
                if (addContributorRequest.TeamId > 0)
                    await BecomeContributorWithTeam(addContributorRequest, loginUser, jwtToken, goalKey);
                else
                {
                    bool isObjectiveImported;
                    GoalObjective krObjective = GetGoalObjective(addContributorRequest.GoalObjectiveId);
                    ObjectiveImported = GetAllGoalObjectiveForContributors(addContributorRequest.GoalObjectiveId);
                    if (krObjective.TeamId > 0)
                        isObjectiveImported = ObjectiveImported.Count(x => x.ImportedId == krObjective.GoalObjectiveId && x.EmployeeId == addContributorRequest.EmployeeId && x.TeamId == krObjective.TeamId) != 0;
                    else
                    {
                        isObjectiveImported = IsObjectiveImported(krObjective.GoalObjectiveId, addContributorRequest.EmployeeId);
                        isObjectiveImported = ObjectiveImported.Count(x => x.ImportedId == krObjective.GoalObjectiveId && x.EmployeeId == addContributorRequest.EmployeeId) != 0;
                    }
                    if (!isObjectiveImported)
                    {
                        goalObjective.ObjectiveName = addContributorRequest.ObjectiveName;
                        goalObjective.Year = krObjective.Year;
                        goalObjective.StartDate = addContributorRequest.StartDate;
                        goalObjective.EndDate = addContributorRequest.DueDate;
                        goalObjective.EmployeeId = addContributorRequest.EmployeeId;
                        goalObjective.ImportedId = krObjective.GoalObjectiveId;
                        goalObjective.ImportedType = (int)GoalRequest.ImportedType;
                        goalObjective.GoalStatusId = addContributorRequest.GoalStatusId;
                        goalObjective.Progress = (int)ProgressMaster.NotStarted;
                        goalObjective.Sequence = (int)GoalRequest.Sequence;
                        goalObjective.Source = krObjective.Source == 0 ? krObjective.GoalObjectiveId : krObjective.Source;
                        goalObjective.CreatedBy = loginUser.EmployeeId;
                        goalObjective.GoalTypeId = addContributorRequest.TeamId > 0 ? (int)GoalTypeId.Team : addContributorRequest.GoalTypeId;
                        goalObjective.Score = 0;
                        goalObjective.ObjectiveCycleId = addContributorRequest.ObjectiveCycleId;
                        goalObjective.Owner = krObjective.Owner;
                        goalObjective.TeamId = addContributorRequest.TeamId;
                        goalObjective.GoalNatureId = krObjective.GoalNatureId;
                        await InsertObjective(goalObjective);
                    }
                    else
                    {
                        if (krObjective.TeamId > 0)
                            goalObjective = ObjectiveImported.FirstOrDefault(x => x.ImportedId == krObjective.GoalObjectiveId && x.EmployeeId == addContributorRequest.EmployeeId && x.TeamId == krObjective.TeamId);
                        else
                            goalObjective = ObjectiveImported.FirstOrDefault(x => x.ImportedId == krObjective.GoalObjectiveId && x.EmployeeId == addContributorRequest.EmployeeId);
                        goalObjective.ObjectiveName = addContributorRequest.ObjectiveName;
                        await UpdateObjectiveAsync(goalObjective);
                    }

                    long key = 0;
                    if (addContributorRequest.AssignmentTypeId == (int)AssignmentType.WithParentObjective && goalObjective != null)
                        key = goalObjective.GoalObjectiveId;
                    else
                        key = addContributorRequest.GoalObjectiveId;
                    GoalKey goalKeys = new GoalKey
                    {
                        StartDate = addContributorRequest.StartDate < goalKey.StartDate ? DateTime.Now : addContributorRequest.StartDate,
                        DueDate = addContributorRequest.DueDate > goalKey.DueDate ? goalKey.DueDate : addContributorRequest.DueDate,
                        GoalObjectiveId = key > 0 ? key : 0,
                        KeyDescription = addContributorRequest.KeyDescription,
                        CreatedBy = loginUser.EmployeeId,
                        Score = goalKey.IsGroupTarget ? goalKey.Score : 0,
                        ImportedType = (int)GoalRequest.KeyImportedType,
                        EmployeeId = addContributorRequest.EmployeeId,
                        ImportedId = goalKey.GoalKeyId,
                        Source = goalKey.ImportedId == 0 ? goalKey.GoalKeyId : goalKey.Source,
                        Progress = (int)ProgressMaster.NotStarted,
                        MetricId = addContributorRequest.MetricId,
                        CurrencyId = addContributorRequest.CurrencyId,
                        CurrentValue = goalKey.IsGroupTarget ? goalKey.CurrentValue : addContributorRequest.StartValue,
                        TargetValue = goalKey.IsGroupTarget ? goalKey.TargetValue : addContributorRequest.TargetValue,
                        CycleId = addContributorRequest.ObjectiveCycleId,
                        StartValue = goalKey.IsGroupTarget ? goalKey.StartValue : addContributorRequest.StartValue,
                        KrStatusId = (int)KrStatus.Accepted,
                        AssignmentTypeId = addContributorRequest.AssignmentTypeId,
                        GoalStatusId = addContributorRequest.GoalStatusId,
                        Owner = goalKey.Owner,
                        TeamId = addContributorRequest.TeamId,
                        ConfidenceId = addContributorRequest.ConfidenceId,
                        WeightId = goalKey.WeightId,
                        OwnStartValue = goalKey.IsGroupTarget ? goalKey.OwnStartValue : addContributorRequest.StartValue,
                        OwnTargetValue = goalKey.IsGroupTarget ? goalKey.OwnTargetValue : addContributorRequest.TargetValue,
                        MyScore = goalKey.IsGroupTarget ? goalKey.MyScore : 0,
                        IsScored = goalKey.IsGroupTarget && goalKey.IsScored,
                        IsGroupTarget = addContributorRequest.IsGroupTarget
                    };
                    await InsertKeyResults(goalKeys);

                    if (!goalKey.IsGroupTarget && goalKey.MetricId == (int)Metrics.Percentage)
                    {
                        KrValueUpdate krValueUpdate = new KrValueUpdate()
                        {
                            GoalKeyId = goalKeys.GoalKeyId,
                            CurrentValue = goalKeys.CurrentValue ?? 0,
                            Year = krObjective.Year,
                            ConfidenceId = goalKeys.ConfidenceId
                        };
                        await progressBarCalculationService.UpdateKrValue(krValueUpdate, loginUser, jwtToken, goalKeys, false, false, false, 0, false).ConfigureAwait(true);
                    }

                    //insert record in Confidence Audit
                    ConfidenceAuditRequest confidenceAuditRequest = new ConfidenceAuditRequest()
                    {
                        GoalKeyId = goalKey.GoalKeyId,
                        ImportedId = goalKey.ImportedId ?? 0,
                        EmployeeId = goalKey.EmployeeId.GetValueOrDefault(),
                        ConfidenceId = goalKey.CycleId != addContributorRequest.ObjectiveCycleId ? Constants.DefaultConfidenceId : addContributorRequest.ConfidenceId,
                        CycleId = goalKey.CycleId ?? 0
                    };
                    await _confidenceService.Audit(confidenceAuditRequest, loginUser).ConfigureAwait(false);
                    if (!addContributorRequest.IsGroupTarget)
                        await notificationService.AligningParentObjective(jwtToken, loginUser.EmployeeId, addContributorRequest, goalKeys).ConfigureAwait(false);
                    else if (addContributorRequest.IsGroupTarget)
                        await notificationService.AligningGroupTargetParentObjective(jwtToken, loginUser.EmployeeId, addContributorRequest, goalKeys).ConfigureAwait(false);
                    if (addContributorRequest.Contributors.Any())
                    {
                        List<ContributorGoalKeyMapping> lstContributorGoalKeyMapping = new List<ContributorGoalKeyMapping>();
                        List<GoalKey> lstGoalKeys = new List<GoalKey>();
                        List<GoalKey> KeyContributors = goalKeyRepo.GetQueryable().Where(x => x.ImportedId == goalKeys.GoalKeyId && x.ImportedType == (int)GoalType.GoalKey && (x.IsActive ?? true)).ToList();
                        foreach (ContributorDetails item in addContributorRequest.Contributors)
                        {
                            if (goalKeys.EmployeeId == item.EmployeeId)
                            {
                                goalKeys.OwnStartValue = item.StartValue;
                                goalKeys.OwnTargetValue = item.TargetValue;
                                goalKeys.ConfidenceId = goalKey.IsGroupTarget ? addContributorRequest.ConfidenceId : goalKeys.ConfidenceId;
                                await UpdateKeyResults(goalKeys);
                                await UnitOfWorkAsync.SaveChangesAsync();
                                KrValueUpdate updateKrValue = new KrValueUpdate
                                {
                                    GoalKeyId = goalKeys.GoalKeyId,
                                    CurrentValue = goalKeys.CurrentValue ?? 0,
                                    Year = goalObjective.Year,
                                    ConfidenceId = goalKeys.ConfidenceId
                                };
                                if (goalKeys.MetricId != (int)Metrics.Percentage)
                                    await progressBarCalculationService.UpdateKrValue(updateKrValue, loginUser, jwtToken, goalKeys);
                            }
                            else
                            {
                                ////if contributor exists or not
                                GoalKey contributors = KeyContributors.FirstOrDefault(x => x.EmployeeId == item.EmployeeId);
                                ////If null add the contributor otherwise update the existing contributor
                                if (contributors == null)
                                {
                                    GoalObjective goalObjectives = new GoalObjective();
                                    bool isObjImported = ObjectiveImported.Count(x => x.ImportedId == goalObjective.GoalObjectiveId && x.EmployeeId == item.EmployeeId && x.TeamId == goalObjective.TeamId) != 0;
                                    if (!isObjImported)
                                    {
                                        if (item.AssignmentTypeId == (int)AssignmentType.WithParentObjective)
                                        {
                                            goalObjectives.Year = item.Year;
                                            goalObjectives.ObjectiveCycleId = item.CycleId;
                                            goalObjectives.ObjectiveDescription = goalObjective.ObjectiveDescription;
                                            goalObjectives.ObjectiveName = item.ObjectiveName;
                                            goalObjectives.StartDate = goalObjective.StartDate;
                                            goalObjectives.EndDate = goalObjective.EndDate;
                                            goalObjectives.ImportedId = goalObjective.GoalObjectiveId;
                                            goalObjectives.ImportedType = (int)GoalRequest.ImportedType;
                                            goalObjectives.Source = goalObjective.Source == 0 ? goalObjective.GoalObjectiveId : goalObjective.Source;
                                            goalObjectives.CreatedBy = loginUser.EmployeeId;
                                            goalObjectives.Score = 0;
                                            goalObjectives.Progress = (int)ProgressMaster.NotStarted;
                                            goalObjectives.EmployeeId = item.EmployeeId;
                                            goalObjectives.Sequence = (int)GoalRequest.Sequence;
                                            goalObjectives.GoalStatusId = item.GoalStatusId;
                                            goalObjectives.GoalTypeId = goalObjective.GoalTypeId;
                                            goalObjectives.TeamId = goalObjective.TeamId;
                                            goalObjectives.Owner = goalObjective.Owner;
                                            goalObjectives.GoalNatureId = goalObjective.GoalNatureId;
                                            InsertObjectiveNonAsync(goalObjectives);
                                        }
                                    }
                                    else
                                    {
                                        goalObjective = ObjectiveImported.FirstOrDefault(x => x.ImportedId == goalObjective.GoalObjectiveId && x.EmployeeId == item.EmployeeId && x.TeamId == goalObjective.TeamId);
                                        goalObjectives.ObjectiveName = item.ObjectiveName;
                                        await UpdateObjectiveAsync(goalObjectives);
                                    }

                                    GoalKey goals = new GoalKey
                                    {
                                        StartDate = item.StartDate < goalKeys.StartDate ? DateTime.Now : item.StartDate,
                                        DueDate = item.DueDate > goalKeys.DueDate ? goalKeys.DueDate : item.DueDate,
                                        GoalObjectiveId = item.AssignmentTypeId == (int)AssignmentType.WithParentObjective ? goalObjectives.GoalObjectiveId : 0,
                                        KeyDescription = item.KeyResult,
                                        CreatedBy = loginUser.EmployeeId,
                                        Score = goalKeys.IsGroupTarget ? goalKeys.Score : 0,
                                        ImportedType = (int)GoalRequest.KeyImportedType,
                                        EmployeeId = item.EmployeeId,
                                        ImportedId = goalKeys.GoalKeyId,
                                        Source = goalKeys.ImportedId == 0 ? goalKeys.GoalKeyId : goalKeys.Source,
                                        Progress = (int)ProgressMaster.NotStarted,
                                        MetricId = goalKeys.MetricId,
                                        CurrencyId = goalKeys.CurrencyId,
                                        CurrentValue = goalKeys.IsGroupTarget ? goalKeys.CurrentValue : item.StartValue,
                                        TargetValue = goalKeys.IsGroupTarget ? goalKeys.TargetValue : item.TargetValue,
                                        CycleId = item.CycleId,
                                        KrStatusId = (int)KrStatus.Accepted,
                                        GoalStatusId = item.GoalStatusId,
                                        AssignmentTypeId = item.AssignmentTypeId,
                                        StartValue = goalKeys.IsGroupTarget ? goalKeys.StartValue : item.StartValue,
                                        TeamId = goalObjective.TeamId,
                                        Owner = goalKeys.Owner,
                                        KeyNotes = goalKeys.KeyNotes,
                                        WeightId = goalKeys.WeightId,
                                        OwnStartValue = goalKeys.IsGroupTarget ? goalKeys.OwnStartValue : item.StartValue,
                                        OwnTargetValue = goalKeys.IsGroupTarget ? goalKeys.OwnTargetValue : item.TargetValue,
                                        IsGroupTarget = item.IsGroupTarget,
                                        MyScore = goalKey.IsGroupTarget ? goalKey.MyScore : 0,
                                        IsScored = goalKey.IsGroupTarget && goalKey.IsScored,
                                        ConfidenceId = goalKey.IsGroupTarget ? addContributorRequest.ConfidenceId : (int)ConfidenceName.NotSet
                                    };
                                    InsertKeyResultNonAsync(goals);
                                    if (goals.GoalStatusId != (int)GoalStatus.Draft)
                                    {
                                        ContributorGoalKeyMapping ContribuGoalKey = new ContributorGoalKeyMapping { GoalKeyId = addContributorRequest.GoalKeyId, ContributorEmployeeId = item.EmployeeId, ContributorGoalKeyId = goalKeys.GoalKeyId };
                                        lstContributorGoalKeyMapping.Add(ContribuGoalKey);
                                        lstGoalKeys.Add(goalKeys);
                                    }
                                }

                            }

                        }
                        //signal R for group target
                        List<long> contributorEmpId = addContributorRequest.Contributors.Select(p => p.EmployeeId).ToList();
                        //if (goalKeys.IsGroupTarget)
                        //{
                        //    //long sourceId = (goalKeys.Source == 0 ? goalKeys.GoalKeyId : goalKeys.Source);
                        //    //var getAllGoalKey = goalKeyRepo.GetQueryable().AsNoTracking().Where(x => (x.IsActive ?? true) && x.GoalKeyId < goalKeys.GoalKeyId && (x.Source == sourceId || x.GoalKeyId == sourceId)).ToList();
                        //    //getAllGoalKey.ForEach(x =>
                        //    //{
                        //    //    x.ConfidenceId = addContributorRequest.ConfidenceId;
                        //    //    x.UpdatedBy = loginUser.EmployeeId;
                        //    //    x.UpdatedOn = DateTime.UtcNow;
                        //    //});

                        //    //goalKeyRepo.UpdateRange(getAllGoalKey);
                        //    //await UnitOfWorkAsync.SaveChangesAsync();
                        //    //contributorEmpId.AddRange(getAllGoalKey.Select(x => x.EmployeeId.GetValueOrDefault()));
                        //}                       

                        if (contributorEmpId.Count > 0)
                        {
                            SignalrRequestModel signalrRequestModel = new SignalrRequestModel()
                            {
                                BroadcastValue = contributorEmpId,
                                BroadcastTopic = Constants.TopicAddContributor
                            };
                            await commonService.CallSignalRFunctionForContributors(signalrRequestModel);
                        }

                        await UnitOfWorkAsync.SaveChangesAsync();
                        if (lstContributorGoalKeyMapping.Count > 0)
                        {
                            List<long> dataKeys = lstContributorGoalKeyMapping.Select(x => x.GoalKeyId).ToList();
                            List<GoalKey> keyAlldetails = goalKeyRepo.GetQueryable().Where(x => dataKeys.Contains(x.GoalKeyId) && (x.IsActive ?? true)).ToList();
                            List<long> goalObjectiveId = keyAlldetails.Select(x => x.GoalObjectiveId).ToList();
                            List<GoalObjective> objectiveDetails = goalObjectiveRepo.GetQueryable().Where(x => goalObjectiveId.Contains(x.GoalObjectiveId) && x.IsActive).ToList();
                            await notificationService.TeamKeyContributorsNotifications2(jwtToken, loginUser.EmployeeId, lstContributorGoalKeyMapping, lstGoalKeys, keyAlldetails, objectiveDetails).ConfigureAwait(false);
                        }
                    }
                }
            }

            //call AuditEngagementReport
            await commonService.AuditEngagementReport(new CreateEngagementReportRequest { EmployeeId = loginUser.EmployeeId, EngagementTypeId = Constants.Engagement_Alignment }).ConfigureAwait(false);

            // Impersonate Audit Log
            if (loginUser.IsImpersonatedUser)
            {
                AuditLogRequest auditLogRequest = new AuditLogRequest
                {
                    ActivityName = Constants.AlignOKR,
                    ActivityDescription = "KR Alligned with KR - " + addContributorRequest.KeyDescription,
                    TransactionId = addContributorRequest.GoalKeyId
                };
                await commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
            }

            return 1;
        }

        public GoalKey GetKeyContributor(int goalType, long goalKeyId, long employeeId)
        {
            return goalKeyRepo.GetQueryable().AsTracking().FirstOrDefault(x => x.ImportedType == goalType && x.ImportedId == goalKeyId && x.EmployeeId == employeeId && (x.IsActive ?? true));
        }

        public async Task<GoalObjective> UpdateObjectiveAsync(GoalObjective goalObjective)
        {
            goalObjectiveRepo.Update(goalObjective);
            await UnitOfWorkAsync.SaveChangesAsync();
            return goalObjective;
        }

        public async Task<MyGoalResponse> MyGoal(long empId, int cycle, int year, string token, UserIdentity identity)
        {
            MyGoalResponse myGoalResponse = new MyGoalResponse();
            CycleDetails cycleDetail = commonService.GetOrganisationCycleDetail(identity.OrganisationId, token).FirstOrDefault(x => Convert.ToInt32(x.Year) == year);
            QuarterDetails quarterDetails = cycleDetail?.QuarterDetails.FirstOrDefault(x => x.OrganisationCycleId == cycle);
            if (quarterDetails != null)
            {
                CycleLockDate lockDate = await commonService.IsOkrLocked(Convert.ToDateTime(quarterDetails.StartDate), Convert.ToDateTime(quarterDetails.EndDate), empId, cycle, year, token);
                myGoalResponse.IsLocked = lockDate.IsGaolLocked;
                myGoalResponse.IsScoreLocked = lockDate.IsScoreLocked;

                int keyCount = 0;
                List<MyGoalOkrResponse> myGoalOkrResponses = new List<MyGoalOkrResponse>();
                EmployeeResult allEmployee = commonService.GetAllUserFromUsers(token);
                List<FeedbackResponse> allFeedback = await commonService.GetAllFeedback(token, empId);
                List<GoalObjective> objectives = GetEmployeeOkrByCycleId(empId, cycle, year).OrderByDescending(x => x.GoalObjectiveId).ThenBy(x => x.Sequence).ToList();
                if (objectives.Count != 0)
                {
                    myGoalResponse.OkrCount = objectives.Count;
                    foreach (GoalObjective obj in objectives)
                    {
                        List<MyGoalKeyResponse> myGoalKeyResponses = new List<MyGoalKeyResponse>();
                        List<GoalKey> keyDetail = GetGoalKey(obj.GoalObjectiveId);
                        foreach (GoalKey key in keyDetail)
                        {
                            keyCount += 1;
                            int keyTime = (int)DateTime.UtcNow.Subtract(key.CreatedOn).TotalMinutes;
                            GoalKeyAudit keyScoreUpdateDetail = commonService.LatestUpdateGoalKey(key.GoalKeyId);

                            myGoalKeyResponses.Add(new MyGoalKeyResponse
                            {
                                GoalKeyId = key.GoalKeyId,
                                IsNewItem = keyTime <= Constants.NewItemTime,
                                DueDate = key.DueDate,
                                Score = key.Score,
                                Source = key.Source,
                                ImportedType = key.ImportedType ?? 0,
                                ImportedId = key.ImportedId ?? 0,
                                KeyDescription = key.KeyDescription,
                                KeyProgressTime = keyScoreUpdateDetail == null ? key.CreatedOn : keyScoreUpdateDetail.UpdatedOn ?? DateTime.UtcNow,
                                IsAnyFeedback = (allFeedback != null) && allFeedback.Any(x => x.FeedbackOnTypeId == Constants.KeyFeedbackOnTypeId && x.FeedbackOnId == key.GoalKeyId),
                                Contributors = commonService.GetContributor((int)GoalType.GoalKey, key.GoalKeyId, allEmployee.Results, identity)
                            });
                        }

                        int createdTime = (int)DateTime.UtcNow.Subtract(obj.CreatedOn).TotalMinutes;
                        UserResponse objUser = allEmployee.Results.FirstOrDefault(x => x.EmployeeId == obj.EmployeeId);
                        myGoalOkrResponses.Add(new MyGoalOkrResponse
                        {
                            MyGoalsDetails = myGoalKeyResponses,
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
                            DueCycle = quarterDetails.Symbol + "-" + year,
                            Score = obj.Score,
                            GoalProgressTime = myGoalKeyResponses.Count <= 0 ? obj.CreatedOn : myGoalKeyResponses.OrderByDescending(x => x.KeyProgressTime).FirstOrDefault().KeyProgressTime,
                            Source = obj.Source,
                            DueDate = obj.EndDate,
                            IsNewItem = createdTime <= Constants.NewItemTime,
                            IsAnyFeedback = (allFeedback != null) && allFeedback.Any(x => x.FeedbackOnTypeId == Constants.ObjFeedbackOnTypeId && x.FeedbackOnId == obj.GoalObjectiveId),
                            Contributors = commonService.GetContributor((int)GoalType.GoalObjective, obj.GoalObjectiveId, allEmployee.Results, identity)
                        });
                    }
                    myGoalResponse.KeyCount = keyCount;
                    myGoalResponse.MyGoalOkrResponses = myGoalOkrResponses;
                }
            }
            return myGoalResponse;
        }

        public async Task<AlignResponse> AlignObjective(long empId, int cycle, int year, string token, UserIdentity loginUser)
        {
            TeamCycleDetails quarterDetails = await _teamCycleDetailsRepo.GetQueryable().FirstOrDefaultAsync(x => x.TeamCycleDetailId == cycle && x.IsActive);
            AlignResponse alignResponse = new AlignResponse();
            List<AlignOkrResponse> alignOkrResponses = new List<AlignOkrResponse>();
            EmployeeResult allEmployee = commonService.GetAllUserFromUsers(token);
            List<GoalObjective> objectives = GetEmployeeOkrByCycleId(empId, cycle, year).Where(x => !x.IsPrivate).OrderByDescending(x => x.GoalObjectiveId).ThenBy(x => x.Sequence).ToList();
            if (objectives.Count != 0)
            {
                string cycleSymbol = _cycleSymbolsRepo.GetQueryable().FirstOrDefault(x => x.CycleId == quarterDetails.CycleId && x.IsActive)?.SymbolName;
                foreach (GoalObjective obj in objectives)
                {
                    List<AlignKeyResponse> alignKeyResponses = await SeparationAlignKeyResponse_AlignObjective(obj.GoalObjectiveId, allEmployee.Results, loginUser);
                    alignOkrResponses.Add(new AlignOkrResponse
                    {
                        MyGoalsDetails = alignKeyResponses,
                        GoalObjectiveId = obj.GoalObjectiveId,
                        Year = obj.Year,
                        ObjectiveDescription = obj.ObjectiveDescription,
                        EmployeeId = obj.EmployeeId,
                        ObjectiveName = obj.ObjectiveName,
                        StartDate = obj.StartDate,
                        EndDate = obj.EndDate,
                        DueCycle = quarterDetails == null ? Constants.DueCycleQ3 : cycleSymbol + "-" + year,
                        Score = obj.Score,
                        Source = obj.Source,
                        DueDate = obj.EndDate,
                        IsObjectiveDisabled = commonService.GetGoalObjectiveSource(loginUser.EmployeeId, obj.Source == 0 ? obj.GoalObjectiveId : obj.Source).Result.IsAligned
                    });
                }
                alignResponse.MyGoalOkrResponses = alignOkrResponses;
            }
            return alignResponse;
        }

        public async Task<string> DeleteContributors(long employeeId, long goalKeyId, int goalType, UserIdentity userIdentity, string jwtToken, bool IsResetCall = false, bool isDeleteFromAI = false)
        {
            string result = "";
            GoalKey keyDetails = goalKeyRepo.GetQueryable().AsNoTracking().FirstOrDefault(x => x.GoalKeyId == goalKeyId && (x.IsActive ?? true));
            if (keyDetails != null)
            {
                GoalObjective goalObjective = await goalObjectiveRepo.FirstOrDefaultAsync(x => x.GoalObjectiveId == keyDetails.GoalObjectiveId);
                if (!IsResetCall)
                    await RoleOverUpdate(keyDetails, userIdentity, jwtToken, goalObjective).ConfigureAwait(false);
                List<KrContributors> getAllLevelContributorsList = commonService.GetAllLevelKrContributors((int)GoalType.GoalKey, goalKeyId, employeeId);//// KR contributors for Notifications   
                await DeleteNotifications(getAllLevelContributorsList, userIdentity, keyDetails, goalObjective, jwtToken).ConfigureAwait(false);
                int? objectiveCycleId = keyDetails.CycleId;
                TeamCycleDetails currentCycle = _teamCycleDetailsRepo.GetQueryable().FirstOrDefault(x => x.TeamCycleDetailId == objectiveCycleId);
                if (currentCycle == null) return result;
                await DeleteScoreAndContributorDownwards(goalKeyId, Convert.ToDateTime(currentCycle.CycleStartDate), Convert.ToDateTime(currentCycle.CycleEndDate), currentCycle.TeamCycleDetailId, userIdentity, IsResetCall);

                if (keyDetails.MetricId == (int)Metrics.Currency || keyDetails.MetricId == (int)Metrics.Numbers)
                {
                    if (keyDetails.ImportedId > 0 && keyDetails.KrStatusId == (int)KrStatus.Accepted && !keyDetails.IsGroupTarget)
                    {
                        long? importedId = keyDetails.ImportedId;
                        do
                        {
                            decimal? actualCurrentValue = keyDetails.StartValue == keyDetails.CurrentValue ? 0 : keyDetails.CurrentValue - keyDetails.StartValue;
                            decimal? variance = actualCurrentValue + keyDetails.ContributorValue;
                            GoalKey goalKeyDetails = goalKeyRepo.GetQueryable().AsTracking().FirstOrDefault(x => x.GoalKeyId == importedId);
                            if (goalKeyDetails == null)
                                break;
                            decimal? contributorValue = goalKeyDetails.ContributorValue - variance;
                            goalKeyDetails.ContributorValue = contributorValue;

                            decimal? sourceScore = (contributorValue + (goalKeyDetails.CurrentValue - goalKeyDetails.StartValue)) / Math.Round((goalKeyDetails.TargetValue ?? 0) - (goalKeyDetails.StartValue ?? 0)) * 100;
                            if (sourceScore < 0)
                                goalKeyDetails.Score = 0;
                            else if (sourceScore > 100)
                                goalKeyDetails.Score = 100;
                            else
                                goalKeyDetails.Score = Math.Round(sourceScore ?? 0);

                            int sourceProgress = commonService.GetProgressIdWithFormula(goalKeyDetails.DueDate, Convert.ToDateTime(currentCycle.CycleStartDate), Convert.ToDateTime(currentCycle.CycleEndDate), goalKeyDetails.Score, currentCycle.TeamCycleDetailId);
                            goalKeyDetails.Progress = sourceProgress;
                            goalKeyDetails.UpdatedBy = userIdentity.EmployeeId;
                            goalKeyDetails.UpdatedOn = Convert.ToDateTime(DateTime.UtcNow.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));

                            progressBarCalculationService.UpdateGoalKeyAndMaintainHistory(goalKeyDetails, userIdentity);
                            //insert record in progress Audit                  
                            KRProgressAuditRequest krProgressAuditRequest = new KRProgressAuditRequest()
                            {
                                GoalKeyId = goalKeyDetails.GoalKeyId,
                                ImportedId = goalKeyDetails.ImportedId ?? 0,
                                EmployeeId = (long)goalKeyDetails.EmployeeId,
                                Score = goalKeyDetails.Score,
                                CurrentValue = goalKeyDetails.CurrentValue ?? 0,
                                MyScore = goalKeyDetails.MyScore,
                                ContributorValue = goalKeyDetails.ContributorValue ?? 0,
                                CycleId = goalKeyDetails.CycleId ?? 0
                            };
                            await commonService.KrProgressAudit(krProgressAuditRequest, userIdentity).ConfigureAwait(false);

                            importedId = goalKeyDetails.ImportedId;
                            if (goalKeyDetails.GoalObjectiveId != 0)
                            {
                                ///Update OKR score
                                progressBarCalculationService.UpdateGoalObjectScore(goalKeyDetails, currentCycle);
                            }
                        }
                        while (importedId != 0);
                    }
                }
                else if (keyDetails.MetricId == (int)Metrics.Percentage)
                {

                    if (keyDetails.ImportedId > 0 && keyDetails.KrStatusId == (int)KrStatus.Accepted && !keyDetails.IsGroupTarget)
                    {
                        long? importedId = keyDetails.ImportedId;
                        do
                        {
                            decimal? actualCurrentValue = keyDetails.StartValue == keyDetails.CurrentValue ? 0 : keyDetails.CurrentValue - keyDetails.StartValue;
                            decimal? variance = actualCurrentValue + keyDetails.ContributorValue;
                            GoalKey goalKeyDetails = goalKeyRepo.GetQueryable().AsTracking().FirstOrDefault(x => x.GoalKeyId == importedId);
                            if (goalKeyDetails == null)
                                break;

                            decimal ownerProgress = Convert.ToDecimal(goalKeyDetails.CurrentValue - goalKeyDetails.StartValue);
                            decimal ownertotalProgressToAchive = Convert.ToDecimal(goalKeyDetails.TargetValue - goalKeyDetails.StartValue);
                            decimal ownerOwnTargetToAchive = Convert.ToDecimal(goalKeyDetails.OwnTargetValue - goalKeyDetails.OwnStartValue);
                            goalKeyDetails.Score = progressBarCalculationService.Score(goalKeyDetails, goalKeyDetails.MyScore, ownertotalProgressToAchive, ownerProgress, ownerOwnTargetToAchive);

                            int sourceProgress = commonService.GetProgressIdWithFormula(goalKeyDetails.DueDate, Convert.ToDateTime(currentCycle.CycleStartDate), Convert.ToDateTime(currentCycle.CycleEndDate), goalKeyDetails.Score, currentCycle.TeamCycleDetailId);
                            goalKeyDetails.Progress = sourceProgress;
                            goalKeyDetails.UpdatedBy = userIdentity.EmployeeId;
                            goalKeyDetails.UpdatedOn = Convert.ToDateTime(DateTime.UtcNow.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));

                            progressBarCalculationService.UpdateGoalKeyAndMaintainHistory(goalKeyDetails, userIdentity);
                            //insert record in progress Audit                  
                            KRProgressAuditRequest krProgressAuditRequest = new KRProgressAuditRequest()
                            {
                                GoalKeyId = goalKeyDetails.GoalKeyId,
                                ImportedId = goalKeyDetails.ImportedId ?? 0,
                                EmployeeId = (long)goalKeyDetails.EmployeeId,
                                Score = goalKeyDetails.Score,
                                CurrentValue = goalKeyDetails.CurrentValue ?? 0,
                                MyScore = goalKeyDetails.MyScore,
                                ContributorValue = goalKeyDetails.ContributorValue ?? 0,
                                CycleId = goalKeyDetails.CycleId ?? 0
                            };
                            await commonService.KrProgressAudit(krProgressAuditRequest, userIdentity).ConfigureAwait(false);

                            importedId = goalKeyDetails.ImportedId;
                            if (goalKeyDetails.GoalObjectiveId != 0)
                            {
                                ///Update OKR score
                                progressBarCalculationService.UpdateGoalObjectScore(goalKeyDetails, currentCycle);
                            }
                        }
                        while (importedId != 0);
                    }
                }
                progressBarCalculationService.UpdateGoalObjectScore(keyDetails, currentCycle);


                // Call SignalR to Broadcast
                SignalrRequestModel signalrRequestModel = new SignalrRequestModel()
                {
                    BroadcastValue = getAllLevelContributorsList.Where(x => x.EmployeeId != userIdentity.EmployeeId)
                    .Select(x => x.EmployeeId).ToList(),
                    BroadcastTopic = Constants.TopicDeleteOKR
                };
                await commonService.CallSignalRFunctionForContributors(signalrRequestModel);

                // Impersonate Audit Log
                if (userIdentity.IsImpersonatedUser)
                {
                    AuditLogRequest auditLogRequest = new AuditLogRequest
                    {
                        ActivityName = Constants.RemoveContributor,
                        ActivityDescription = "Contributor/KR Removed - " + keyDetails.KeyDescription,
                        TransactionId = keyDetails.GoalKeyId
                    };
                    await commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
                }
            }

            // Call signalR to broadcast the Contributor details
            if (employeeId > 0 && isDeleteFromAI)
            {
                SignalrRequestModel signalrRequestModel = new SignalrRequestModel()
                {
                    EmployeeId = employeeId,
                    BroadcastTopic = Constants.TopicAddContributor
                };
                await commonService.CallSignalRFunctionForContributors(signalrRequestModel);
            }
            return result;
        }

        public async Task<bool> IsAnyOkr(long employeeId)
        {
            GoalObjective isAnyOkr = await goalObjectiveRepo.GetQueryable().FirstOrDefaultAsync(x => x.EmployeeId == employeeId && x.IsActive && x.GoalStatusId != (int)GoalStatus.Draft);
            return isAnyOkr != null;
        }

        public async Task<string> DeleteOkr(long goalKeyId, long goalObjectiveId, UserIdentity loginUser)
        {
            string result = "";
            if (goalKeyId == 0)
            {
                GoalObjective objectiveList = GetGoalObjective(goalObjectiveId);
                if (objectiveList != null)
                {
                    objectiveList.IsActive = false;
                    objectiveList.UpdatedOn = DateTime.UtcNow;
                    objectiveList.UpdatedBy = loginUser.EmployeeId;
                    await UpdateObjectiveAsync(objectiveList);
                }
                GoalKey keyList = GetGoalKeyByObjectiveId(goalObjectiveId);
                if (keyList != null)
                {
                    keyList.IsActive = false;
                    keyList.UpdatedOn = DateTime.UtcNow;
                    keyList.UpdatedBy = loginUser.EmployeeId;
                    await UpdateKeyResults(keyList);
                }
            }
            else
            {
                GoalKey keyResult = GetKeyFromKeyId(goalKeyId);
                if (keyResult != null)
                {
                    keyResult.IsActive = false;
                    keyResult.UpdatedOn = DateTime.UtcNow;
                    keyResult.UpdatedBy = loginUser.EmployeeId;
                    await UpdateKeyResults(keyResult);
                }
            }
            return result;
        }

        public async Task<long> DeleteOkr(long employeeId, long goalObjectiveId, int goalType,
            UserIdentity userIdentity, string jwtToken, bool IsResetCall = false)
        {
            GoalObjective goalObjective = await goalObjectiveRepo.GetQueryable().AsTracking().FirstOrDefaultAsync(x => x.GoalObjectiveId == goalObjectiveId);
            List<GoalKey> getAllKeyOfObjective = goalKeyRepo.GetQueryable().Where(x => x.GoalObjectiveId == goalObjectiveId && (x.IsActive ?? true)).ToList();
            foreach (GoalKey key in getAllKeyOfObjective)
            {
                await DeleteContributors(employeeId, key.GoalKeyId, goalType, userIdentity, jwtToken, IsResetCall);
            }

            goalObjective.UpdatedBy = userIdentity.EmployeeId;
            goalObjective.UpdatedOn = DateTime.UtcNow;
            goalObjective.IsActive = false;
            await UpdateObjectiveAsync(goalObjective);
            return getAllKeyOfObjective.Count;
        }
        public async Task<bool> DeleteOkrKr(long employeeId, long goalObjectiveId, int goalType, UserIdentity userIdentity, string jwtToken, bool isDeleteFromAI)
        {

            if (goalType == 1)
                commonService.GetAllLevelContributors((int)GoalType.GoalObjective, goalObjectiveId, employeeId);//// OKR Contributors for Notifications

            await DeleteOkr(employeeId, goalObjectiveId, goalType, userIdentity, jwtToken, false);

            // Call signalR to broadcast the Contributor details
            if (employeeId > 0 && isDeleteFromAI)
            {
                SignalrRequestModel signalrRequestModel = new SignalrRequestModel()
                {
                    EmployeeId = employeeId,
                    BroadcastTopic = Constants.TopicAddContributor
                };
                await commonService.CallSignalRFunctionForContributors(signalrRequestModel);
            }
            // Impersonate Audit Log
            if (userIdentity.IsImpersonatedUser)
            {
                AuditLogRequest auditLogRequest = new AuditLogRequest
                {
                    ActivityName = Constants.DeleteOKR,
                    ActivityDescription = "Objective Deleted.",
                    TransactionId = goalObjectiveId
                };
                await commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
            }

            return true;
        }

        public async Task<List<DeleteKrResponse>> DeleteOkrKr(long employeeId, long goalObjectiveId, DateTime cycleStartDate, DateTime cycleEndDate)
        {
            List<DeleteKrResponse> deleteKrResponses = new List<DeleteKrResponse>();
            await using System.Data.Common.DbCommand command = DBContext.Database.GetDbConnection().CreateCommand();
            command.CommandText = Constants.SpDeleteObjective + employeeId + Constants.Comma + goalObjectiveId + Constants.Comma + Constants.Quotation + cycleStartDate.ToString(Constants.DateFormat, CultureInfo.InvariantCulture) + Constants.Quotation + Constants.Comma + Constants.Quotation + cycleEndDate.ToString(Constants.DateFormat, CultureInfo.InvariantCulture) + Constants.Quotation;
            command.CommandType = CommandType.Text;
            await DBContext.Database.OpenConnectionAsync();
            System.Data.Common.DbDataReader dataReader = await command.ExecuteReaderAsync();
            while (await dataReader.ReadAsync())
            {
                DeleteKrResponse deleteKrResponse = new DeleteKrResponse
                {
                    GoalType = Convert.ToInt32(dataReader["GoalType"].ToString()),
                    GoalId = Convert.ToInt64(dataReader["GoalId"].ToString())
                };
                deleteKrResponses.Add(deleteKrResponse);
            }

            await DBContext.Database.CloseConnectionAsync();
            return deleteKrResponses;
        }

        public List<ContributorsResponse> GetContributorsByGoalTypeAndId(int goalType, long goalId, string token, UserIdentity identity)
        {
            EmployeeResult allEmployee = commonService.GetAllUserFromUsers(token);
            List<ContributorsResponse> contributorsResponse = commonService.GetContributor(goalType, goalId, allEmployee.Results, identity);
            return contributorsResponse;
        }

        public async Task<string> UpdateKeyScore(KeyScoreUpdate keyScoreUpdate, UserIdentity userIdentity, string token)
        {
            string result = KeyScore(keyScoreUpdate, userIdentity.EmployeeId);
            return result;
        }

        public async Task<List<MyGoalsRequest>> InsertGoalObjective(List<MyGoalsRequest> myGoalsRequests, UserIdentity loginUser, string jwtToken)
        {
            List<MyGoalsRequest> myGoals = new List<MyGoalsRequest>();
            List<long> importedId = myGoalsRequests.Select(x => x.ImportedId).ToList();
            List<GoalObjective> ObjectiveImported = goalObjectiveRepo.GetQueryable().Where(x => x.ImportedType == 1 && importedId.Contains(x.ImportedId) && x.IsActive).ToList();
            foreach (MyGoalsRequest item in myGoalsRequests)
            {
                ////Inserting Team OKR
                if (item.GoalTypeId == 1)
                {
                    await InsertTeamOkr(item, loginUser, jwtToken);
                    myGoals.Add(item);
                }
                else
                {
                    GoalObjective goalObjective = new GoalObjective();

                    ////Not imported normal objective with KR

                    ////GoalStatusId will be 2 for public
                    ////GoalTypeId will be 2 for individual                    
                    bool isObjectiveImported = ObjectiveImported.Count(x => x.ImportedId == item.ImportedId && x.EmployeeId == item.EmployeeId) != 0;
                    if (!isObjectiveImported)
                    {
                        goalObjective = new()
                        {
                            GoalObjectiveId = item.GoalObjectiveId,
                            EmployeeId = (item.GoalStatusId == (int)GoalStatus.Public && item.ImportedId == 0)
                            ? item.Owner == 0 ? item.EmployeeId : item.Owner
                            : item.EmployeeId,
                            Year = item.Year,
                            ObjectiveName = item.ObjectiveName,
                            ObjectiveDescription = item.ObjectiveDescription,
                            ObjectiveCycleId = item.ObjectiveCycleId,
                            ImportedType = item.ImportedType,
                            ImportedId = item.ImportedId,
                            StartDate = item.StartDate,
                            EndDate = item.EndDate,
                            Source = item.Source,
                            GoalStatusId = item.GoalStatusId,
                            GoalTypeId = item.GoalTypeId,
                            Score = item.Score,
                            Owner = item.Owner,
                            LinkedObjectiveId = item.LinkedObjectiveId,
                            GoalNatureId = item.GoalNatureId,
                            CreatedBy = loginUser.EmployeeId,
                            Progress = (int)ProgressMaster.NotStarted,
                            Sequence = (int)GoalRequest.Sequence
                        };

                        await InsertObjective(goalObjective);

                        item.GoalObjectiveId = goalObjective.GoalObjectiveId;
                        if (goalObjective.ImportedType == 1 && goalObjective.ImportedId > 0)
                            await notificationService.AlignObjNotifications(jwtToken, loginUser.EmployeeId, goalObjective.ImportedType, goalObjective.ImportedId).ConfigureAwait(false);
                    }
                    else
                        goalObjective = ObjectiveImported.FirstOrDefault(x => x.ImportedId == item.ImportedId && x.EmployeeId == item.EmployeeId);

                    ////Kr creation when no contributors assigned
                    List<long> KeyImported = item.MyGoalsDetails.Select(x => x.ImportedId).ToList();
                    IQueryable<GoalKey> goalKeyDetail = goalKeyRepo.GetQueryable().Where(x => KeyImported.Contains(x.ImportedId ?? 0) && x.ImportedType == 2 && (x.IsActive ?? true));

                    foreach (MyGoalsDetails data in item.MyGoalsDetails)
                    {
                        bool isAlreadyAligned = false;
                        if (data.ImportedId != 0)
                            isAlreadyAligned = goalKeyDetail.Count(x => x.EmployeeId == goalObjective.EmployeeId && x.ImportedId == data.ImportedId) > 0;

                        if (!isAlreadyAligned)
                        {
                            DateTime dueDate = data.DueDate > goalObjective.EndDate ? goalObjective.EndDate : data.DueDate;
                            GoalKey goalKey = await InsertKeyResults(dueDate, goalObjective, loginUser.EmployeeId, data, loginUser, jwtToken);

                            if (data.Contributors.Any())
                            {
                                ////Adding objective for Contributor if someone wants to assign KR with parent objective
                                await SeparationAddObjForContributor_InsertGoalObjective(data.Contributors, goalObjective, loginUser, jwtToken, ObjectiveImported);
                                ////Adding key for login user and his contributor 
                                await SeparationAddKeyForContributor_InsertGoalObjective(data.Contributors, goalObjective, goalKey, loginUser, jwtToken);

                                // Call signalR to broadcast the Contributor details
                                if (goalKey.GoalStatusId == (int)GoalStatus.Public)
                                {
                                    List<long> contributorEmpId = data.Contributors.Select(p => p.EmployeeId).ToList();
                                    if (contributorEmpId.Count > 0)
                                    {
                                        SignalrRequestModel signalrRequestModel = new SignalrRequestModel()
                                        {
                                            BroadcastValue = contributorEmpId,
                                            BroadcastTopic = Constants.TopicAddContributor
                                        };
                                        await commonService.CallSignalRFunctionForContributors(signalrRequestModel);
                                    }
                                }
                            }
                        }
                    }
                    myGoals.Add(item);
                }
            }

            // Impersonate Audit Log
            if (loginUser.IsImpersonatedUser)
            {
                string objectiveStatus = Enum.GetName(typeof(GoalStatus), myGoals[0].GoalStatusId);
                string objectiveType = Enum.GetName(typeof(GoalTypeId), myGoals[0].GoalTypeId);

                AuditLogRequest auditLogRequest = new()
                {
                    ActivityName = Constants.CreateOKR,
                    ActivityDescription = objectiveType + " Objective - " + myGoals[0].ObjectiveName + " Created With Status " + objectiveStatus,
                    TransactionId = myGoals[0].GoalObjectiveId
                };
                await commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
            }
            //call AuditEngagementReport
            await commonService.AuditEngagementReport(new CreateEngagementReportRequest { EmployeeId = loginUser.EmployeeId, EngagementTypeId = Constants.Engagement_SubmitOKR })
                .ConfigureAwait(false);
            return myGoals;
        }

        public bool IsKrAlreadyAligned(long importedId, long empId)
        {
            int goalObjectiveDetail = goalKeyRepo.GetQueryable().Count(x => x.EmployeeId == empId && x.ImportedId == importedId && x.ImportedType == 2 && x.EmployeeId == empId && (x.IsActive ?? true));
            return (goalObjectiveDetail > 0);  ////already there is one objective with same importedId
        }

        public async Task<string> LockGoals(UnLockRequest unLockRequest, string jwtToken)
        {
            UnLockLog unLockLog = new()
            {
                EmployeeId = unLockRequest.EmployeeId,
                Year = unLockRequest.Year,
                Cycle = unLockRequest.Cycle,
                CreatedBy = unLockRequest.EmployeeId,
                Status = 1,
                LockedOn = DateTime.UtcNow,
                LockedTill = DateTime.UtcNow
            };
            await SaveUnlockLog(unLockLog);
            await notificationService.LockGoalsNotifications(unLockRequest.EmployeeId, jwtToken).ConfigureAwait(false);
            return "";
        }

        public async Task<bool> IsAlreadyRequestedAsync(UnLockRequest unLockRequest)
        {
            UnLockLog unlockData = await GetUnLockLogAsync(unLockRequest);
            return (unlockData != null);
        }

        public MyGoalDetailResponse MyGoalDetailResponse(int type, long typeId, string token)
        {
            MyGoalDetailResponse myGoalDetailResponse = new MyGoalDetailResponse();
            if (type == 1)
            {
                GoalObjective goalObjResult = GetGoalObjective(typeId);
                if (goalObjResult != null)
                {
                    string teamName = string.Empty;
                    if (goalObjResult.TeamId > 0)
                    {
                        Teams teamDetails = _teamsRepo.GetQueryable().FirstOrDefault(x => x.TeamId == goalObjResult.TeamId && x.IsActive);
                        teamName = teamDetails == null ? "" : teamDetails.TeamName;
                    }
                    myGoalDetailResponse.GoalObjectiveId = goalObjResult.GoalObjectiveId;
                    myGoalDetailResponse.ObjectiveDescription = goalObjResult.ObjectiveDescription;
                    myGoalDetailResponse.ObjectiveName = goalObjResult.ObjectiveName;
                    myGoalDetailResponse.EmployeeId = goalObjResult.EmployeeId;
                    myGoalDetailResponse.Year = goalObjResult.Year;
                    myGoalDetailResponse.CycleId = goalObjResult.ObjectiveCycleId;
                    myGoalDetailResponse.StartDate = goalObjResult.StartDate;
                    myGoalDetailResponse.EndDate = goalObjResult.EndDate;
                    List<GoalKey> keyResult = GetGoalKey(goalObjResult.GoalObjectiveId);
                    myGoalDetailResponse.KeyDetails = keyResult.Select(obj => new GoalKeyDetails
                    {
                        GoalKeyId = obj.GoalKeyId,
                        KeyDescription = obj.KeyDescription,
                        EmployeeId = obj.EmployeeId.GetValueOrDefault()
                    }).ToList();
                    myGoalDetailResponse.TeamId = goalObjResult.TeamId;
                    myGoalDetailResponse.TeamName = teamName;
                }
            }
            else
            {
                GoalKey requestKey = GetKeyFromKeyId(typeId);
                if (requestKey != null)
                {
                    string teamName = string.Empty;
                    if (requestKey.TeamId > 0)
                    {
                        Teams teamDetails = _teamsRepo.GetQueryable().FirstOrDefault(x => x.TeamId == requestKey.TeamId && x.IsActive);
                        teamName = teamDetails == null ? "" : teamDetails.TeamName;
                    }
                    GoalObjective objResult = GetGoalObjective(requestKey.GoalObjectiveId);
                    if (objResult != null)
                    {
                        myGoalDetailResponse.GoalObjectiveId = objResult.GoalObjectiveId;
                        myGoalDetailResponse.ObjectiveDescription = objResult.ObjectiveDescription;
                        myGoalDetailResponse.ObjectiveName = objResult.ObjectiveName;
                        myGoalDetailResponse.EmployeeId = objResult.EmployeeId;
                        myGoalDetailResponse.Year = objResult.Year;
                        myGoalDetailResponse.CycleId = objResult.ObjectiveCycleId;
                        myGoalDetailResponse.StartDate = objResult.StartDate;
                        myGoalDetailResponse.EndDate = objResult.EndDate;
                    }
                    myGoalDetailResponse.KeyDetails.Add(new GoalKeyDetails()
                    {
                        GoalKeyId = requestKey.GoalKeyId,
                        KeyDescription = requestKey.KeyDescription,
                        EmployeeId = requestKey.EmployeeId.GetValueOrDefault()
                    });
                    myGoalDetailResponse.TeamId = requestKey.TeamId ?? 0;
                    myGoalDetailResponse.TeamName = teamName;
                }
            }
            return myGoalDetailResponse;
        }

        public async Task<UnLockLog> UnLockGoal(UnLockRequest unLockRequest, UserIdentity userIdentity)
        {
            UnLockLog unLockLog = new UnLockLog();
            List<UnLockLog> abc = UnlockLog();
            UnLockLog data = UnlockLog().FirstOrDefault(x => (x.IsActive ?? true)
            && x.LockedTill > DateTime.UtcNow && x.EmployeeId == unLockRequest.EmployeeId
            && x.Cycle == unLockRequest.Cycle && x.Year == unLockRequest.Year && x.Status == 1);

            if (data != null)
            {
                data.LockedOn = DateTime.UtcNow;
                data.LockedTill = DateTime.UtcNow.AddHours(48);
                data.Status = 2;
                unLockLog = await UpdateUnlockLog(data);
            }
            else
            {
                unLockLog.EmployeeId = unLockRequest.EmployeeId;
                unLockLog.Year = unLockRequest.Year;
                unLockLog.Cycle = unLockRequest.Cycle;
                unLockLog.CreatedBy = userIdentity.EmployeeId;
                unLockLog.Status = 2;
                unLockLog.LockedOn = DateTime.UtcNow;
                unLockLog.LockedTill = DateTime.UtcNow.AddHours(48);
                unLockLog = await SaveUnlockLog(unLockLog);
            }
            return unLockLog;
        }

        public List<UnLockLog> UnlockLog()
        {
            return unlockLogRepo.GetQueryable().Where(x => (x.IsActive ?? true)).ToList();
        }

        public async Task<long> BulkUnlockApprove(List<UnLockRequest> unLockRequest, UserIdentity userIdentity, string jwtToken)
        {
            long unlockCounter = 0;
            List<long> empid = unLockRequest.Select(l => l.EmployeeId).ToList();
            List<UnLockLog> previouRecods = await unlockLogRepo.GetQueryable().Where(x => empid.Contains((long)x.EmployeeId) && (x.IsActive ?? true) && x.Status == (int)UnlockLogStatus.Approved).ToListAsync();/// Status 2 is for approve log
            previouRecods.ForEach(x => { x.IsActive = false; });
            unlockLogRepo.UpdateRange(previouRecods);
            await UnitOfWorkAsync.SaveChangesAsync();

            foreach (UnLockRequest item in unLockRequest)
            {
                UnLockLog data = unlockLogRepo.GetQueryable()
                    .FirstOrDefault(x => (x.IsActive ?? true)
                    && x.LockedTill > DateTime.UtcNow
                    && x.EmployeeId == item.EmployeeId && x.Cycle == item.Cycle
                    && x.Year == item.Year && x.Status == (int)UnlockLogStatus.Pending); //this scenario is useless because even if dateTime will be greater but status will never be 1 in that case
                if (data != null)
                {
                    data.LockedOn = DateTime.UtcNow;
                    data.LockedTill = DateTime.UtcNow.AddHours(48);
                    data.Status = (int)UnlockLogStatus.Approved;
                    unlockLogRepo.Update(data);
                    unlockCounter++;
                }
                else
                {
                    UnLockLog unLockLog = new UnLockLog()
                    {
                        EmployeeId = item.EmployeeId,
                        Year = item.Year,
                        Cycle = item.Cycle,
                        CreatedBy = item.EmployeeId,
                        Status = (int)UnlockLogStatus.Approved,
                        LockedOn = DateTime.UtcNow,
                        LockedTill = DateTime.UtcNow.AddHours(48),
                    };
                    unlockLogRepo.Add(unLockLog);
                    unlockCounter++;
                }
            }
            await UnitOfWorkAsync.SaveChangesAsync();
            return unlockCounter;
        }

        public AlignStatusResponse AlignStatus(long employeeId, int sourceType, long sourceId, bool isMetricChange)
        {
            if (sourceType == (int)GoalType.GoalKey)
                return commonService.GetGoalKeySource(employeeId, sourceId, isMetricChange).Result;
            else
                return commonService.GetGoalObjectiveSource(employeeId, sourceId).Result;
        }

        public async Task<MyGoalsPdfResponse> DownloadPDf(long empId, int cycle, int year, string token, UserIdentity loginUser)
        {
            OrganisationCycleDetails cycleDurationDetails = commonService.GetOrganisationCycleDurationId(loginUser.OrganisationId, token);
            CycleDetails cycleDetail = cycleDurationDetails.CycleDetails.FirstOrDefault(x => Convert.ToInt32(x.Year) == year);
            QuarterDetails quarterDetails = cycleDetail?.QuarterDetails.FirstOrDefault(x => x.OrganisationCycleId == cycle);
            MyGoalsPdfResponse myGoalsPdfResponse = new MyGoalsPdfResponse();
            List<UserResponse> allEmployee = commonService.GetAllUserFromUsers(token).Results;
            UserResponse employeeDetails = allEmployee.FirstOrDefault(x => x.EmployeeId == empId);
            List<PdfOkrResponse> pdfOkrResponses = new List<PdfOkrResponse>();
            List<PdfUniqueContributorsResponse> pdfUniqueContributors = new List<PdfUniqueContributorsResponse>();
            int keyCount = 0;
            List<int> progressList = new List<int>();

            List<GoalObjective> objectives = GetEmployeeOkrByCycleIdForDownloadPdf(empId, cycle, year);
            if (employeeDetails != null && objectives.Count > 0 && quarterDetails != null)
            {
                foreach (GoalObjective obj in objectives)
                {
                    List<ContributorsResponse> objectivesContributors = commonService.GetContributor(1, obj.GoalObjectiveId, allEmployee, loginUser).ToList();
                    foreach (ContributorsResponse item in objectivesContributors)
                    {
                        pdfUniqueContributors.Add(new PdfUniqueContributorsResponse
                        {
                            FirstName = item.FirstName,
                            LastName = item.LastName,
                            ImagePath = item.ImagePath,
                            EmployeeId = item.EmployeeId,
                        });
                    }
                    List<PdfGoalKeyResponse> pdfGoalKeyResponses = new List<PdfGoalKeyResponse>();
                    List<GoalKey> keyDetail = GetGoalKey(obj.GoalObjectiveId);

                    foreach (GoalKey key in keyDetail)
                    {
                        keyCount += 1;
                        pdfGoalKeyResponses.Add(new PdfGoalKeyResponse
                        {
                            DueDate = key.DueDate,
                            Score = key.Score,
                            KeyDescription = key.KeyDescription,
                            Contributors = commonService.GetContributorForPdf(2, key.GoalKeyId, allEmployee)
                        });
                    }

                    pdfOkrResponses.Add(new PdfOkrResponse
                    {
                        pdfGoalKeyResponses = pdfGoalKeyResponses,
                        ObjectiveName = obj.ObjectiveName,
                        Score = obj.Score,
                        StartDate = obj.StartDate,
                        EndDate = obj.EndDate
                    });

                    progressList.Add(commonService.GetProgressIdWithFormula(obj.EndDate, Convert.ToDateTime(quarterDetails.StartDate), Convert.ToDateTime(quarterDetails.EndDate), obj.Score, cycleDurationDetails.CycleDurationId));
                }

                myGoalsPdfResponse.KeyCount = keyCount;
                myGoalsPdfResponse.pdfOkrResponses = pdfOkrResponses;
                myGoalsPdfResponse.OkrCount = objectives.Count;
                myGoalsPdfResponse.Name = employeeDetails.FirstName + " " + employeeDetails.LastName ?? "";
                myGoalsPdfResponse.ImagePath = employeeDetails.ImagePath ?? "";
                myGoalsPdfResponse.MyGoalsPeriod = quarterDetails.Symbol + " - " + year;
                myGoalsPdfResponse.AverageScore = Math.Round(objectives.Select(x => x.Score).Average());
                myGoalsPdfResponse.NotStarted = progressList.Count(x => x == 1);
                myGoalsPdfResponse.AtRisk = progressList.Count(x => x == 2);
                myGoalsPdfResponse.Lagging = progressList.Count(x => x == 3);
                myGoalsPdfResponse.OnTrack = progressList.Count(x => x == 4);
                myGoalsPdfResponse.Team = "";
                myGoalsPdfResponse.Department = employeeDetails.OrganisationName ?? "";
                myGoalsPdfResponse.Designation = employeeDetails.Designation ?? "";

                List<PdfUniqueContributorsResponse> distinctObjectivesContributors = pdfUniqueContributors.GroupBy(x => x.EmployeeId).Select(x => x.FirstOrDefault()).ToList();
                myGoalsPdfResponse.pdfUniqueContributorsResponses = distinctObjectivesContributors;
            }
            return await Task.FromResult(myGoalsPdfResponse).ConfigureAwait(false);
        }

        public GoalObjective GetGoalObjective(long goalObjectiveId)
        {
            return goalObjectiveRepo.GetQueryable().AsTracking().FirstOrDefault(x => x.GoalObjectiveId == goalObjectiveId && x.IsActive);
        }

        public List<GoalObjective> GetAllGoalObjectiveForContributors(long goalObjectiveId)
        {
            return goalObjectiveRepo.GetQueryable().AsNoTracking().Where(x => x.ImportedId == goalObjectiveId && x.IsActive).ToList();
        }

        public List<GoalObjective> GetObjectiveContributor(int goalType, long goalId)
        {
            return commonService.GetObjectiveContributor(goalType, goalId);
        }

        public async Task<GoalObjective> InsertObjective(GoalObjective goalObjective)
        {
            goalObjectiveRepo.Add(goalObjective);
            await UnitOfWorkAsync.SaveChangesAsync();
            return goalObjective;
        }

        public GoalObjective InsertObjectiveNonAsync(GoalObjective goalObjective)
        {
            goalObjectiveRepo.Add(goalObjective);
            UnitOfWorkAsync.SaveChanges();
            return goalObjective;
        }

        public async Task<GoalKey> InsertKeyResults(GoalKey goalKey)
        {
            goalKeyRepo.Add(goalKey);
            await UnitOfWorkAsync.SaveChangesAsync();
            return goalKey;
        }

        public GoalKey InsertKeyResultNonAsync(GoalKey goalKey)
        {
            goalKeyRepo.Add(goalKey);
            UnitOfWorkAsync.SaveChanges();
            return goalKey;
        }


        public async Task<GoalKey> UpdateKeyResults(GoalKey goalKey)
        {
            goalKeyRepo.Update(goalKey);
            await UnitOfWorkAsync.SaveChangesAsync();
            return goalKey;
        }

        public GoalKey UpdateKeyResultNonAsync(GoalKey goalKey)
        {
            goalKeyRepo.Update(goalKey);
            UnitOfWorkAsync.SaveChanges();
            return goalKey;
        }

        public GoalKey GetGoalKeyByObjectiveId(long goalObjectiveId)
        {
            return goalKeyRepo.GetQueryable().FirstOrDefault(x => x.GoalObjectiveId == goalObjectiveId && (x.IsActive ?? true));
        }

        public GoalKey GetKeyFromKeyId(long goalKeyId)
        {
            return goalKeyRepo.GetQueryable().FirstOrDefault(x => x.GoalKeyId == goalKeyId && (x.IsActive ?? true));
        }

        public string GetKeyDesc(long goalKeyId)
        {
            return goalKeyRepo.GetQueryable().FirstOrDefault(x => x.GoalKeyId == goalKeyId && (x.IsActive ?? true)).KeyDescription;
        }

        public List<GoalObjective> GetEmployeeOkrByCycleId(long empId, int cycleId, int year)
        {
            return goalObjectiveRepo.GetQueryable().Where(x => x.ObjectiveCycleId == cycleId
            && x.EmployeeId == empId && x.IsActive && x.Year == year).ToList();
        }

        public List<GoalObjective> GetEmployeeOkrByCycleIdForDownloadPdf(long empId, int cycleId, int year)
        {
            return goalObjectiveRepo.GetQueryable().Where(x => x.ObjectiveCycleId == cycleId && x.EmployeeId == empId && x.IsActive && x.Year == year).OrderByDescending(x => x.GoalObjectiveId).OrderBy(x => x.Sequence).ToList();
        }

        public GoalKey GetGoalKeyDetails(long goalKeyId)
        {
            return goalKeyRepo.GetQueryable().AsNoTracking().FirstOrDefault(x => x.GoalKeyId == goalKeyId && (x.IsActive ?? true));
        }

        public List<GoalKey> GetGoalKey(long goalObjectiveId)
        {
            return goalKeyRepo.GetQueryable().Where(x => x.GoalObjectiveId == goalObjectiveId && (x.IsActive ?? true)).ToList();
        }

        public int GetKeyCount(long goalObjectiveId)
        {
            return goalKeyRepo.GetQueryable().Where(x => x.GoalObjectiveId == goalObjectiveId).Count();
        }

        public string KeyScore(KeyScoreUpdate keyScoreUpdate, long loginEmpId)
        {
            using (System.Data.Common.DbCommand command = DBContext.Database.GetDbConnection().CreateCommand())
            {
                command.CommandText = "EXEC sp_KeyScore " + keyScoreUpdate.GoalObjectiveId + "," + keyScoreUpdate.GoalObjectiveScore + "," + keyScoreUpdate.GoalObjectiveProgress + "," + keyScoreUpdate.GoalKeyId + "," + keyScoreUpdate.GoalKeyScore + "," + keyScoreUpdate.GoalKeyProgress + "," + loginEmpId;
                command.CommandType = CommandType.Text;
                DBContext.Database.OpenConnection();
                command.ExecuteReader();
                DBContext.Database.CloseConnection();
            }
            return "";
        }

        public GoalObjective GetChildObjective(long empId, long goalObjectiveId)
        {
            return goalObjectiveRepo.GetQueryable().FirstOrDefault(x => x.EmployeeId == empId && x.ImportedId == goalObjectiveId && x.ImportedType == 1 && x.IsActive);
        }

        public bool IsKeyImported(long goalKeyId, long empId)
        {
            int goalKeyDetail = goalKeyRepo.GetQueryable().Count(x => x.ImportedType == 2 && x.ImportedId == goalKeyId && (x.IsActive ?? true));
            return (goalKeyDetail != 0);
        }

        public bool IsObjectiveImported(long goalObjectiveId, long empId)
        {
            int goalObjectiveDetail = goalObjectiveRepo.GetQueryable().Count(x => x.ImportedType == 1 && x.ImportedId == goalObjectiveId && x.EmployeeId == empId && x.IsActive);
            return (goalObjectiveDetail != 0);
        }

        public bool IsKeyImportedGoal(long goalKeyId, long empId)
        {
            int goalKeyDetail = goalKeyRepo.GetQueryable().Count(x => x.ImportedType == 2 && x.ImportedId == goalKeyId && x.EmployeeId == empId && (x.IsActive ?? true));
            return (goalKeyDetail != 0);
        }

        public GoalObjective DeleteGoalObjective(int importedType, long importedId, long empId)
        {
            return goalObjectiveRepo.GetQueryable().FirstOrDefault(x => x.ImportedId == importedId && x.ImportedType == importedType && x.EmployeeId == empId);
        }

        public List<GoalObjective> GetAssignedObjectiveByGoalObjectiveId(long goalObjId, int cycleId, int year)
        {
            return goalObjectiveRepo.GetQueryable().Where(x => x.ObjectiveCycleId == cycleId && x.ImportedId == goalObjId && x.IsActive && x.Year == year).ToList();
        }

        public List<GoalObjective> GetAssignedObjectiveByImportId(long importId, int cycleId, int year)
        {
            return goalObjectiveRepo.GetQueryable().Where(x => x.ObjectiveCycleId == cycleId && x.GoalObjectiveId == importId && x.IsActive && x.Year == year).ToList();
        }

        public List<GoalObjective> GetAssignedAlignedObjective(long goalId, int cycleId, int year, bool isAlign)
        {
            if (isAlign)
                return GetAssignedObjectiveByImportId(goalId, cycleId, year);
            else
                return GetAssignedObjectiveByGoalObjectiveId(goalId, cycleId, year);
        }

        public async Task<UnLockLog> SaveUnlockLog(UnLockLog unLockLog)
        {
            unlockLogRepo.Add(unLockLog);
            await UnitOfWorkAsync.SaveChangesAsync();
            return unLockLog;
        }

        public async Task<UnLockLog> UpdateUnlockLog(UnLockLog unLockLog)
        {
            unlockLogRepo.Update(unLockLog);
            await UnitOfWorkAsync.SaveChangesAsync();
            return unLockLog;
        }

        public async Task<UnLockLog> GetUnLockLogAsync(UnLockRequest unLockRequest)
        {
            return await unlockLogRepo.GetQueryable().FirstOrDefaultAsync(x => (x.IsActive ?? true) && x.EmployeeId == unLockRequest.EmployeeId && x.Cycle == unLockRequest.Cycle && x.Year == unLockRequest.Year && x.Status == 1);
        }

        public GoalKey GetImportedKey(long importedId)
        {
            return goalKeyRepo.GetQueryable().FirstOrDefault(x => x.GoalKeyId == importedId);
        }

        public UnLockLog GetUnLockLogDetails(long empId, int year, int cycle)
        {
            return unlockLogRepo.GetQueryable().FirstOrDefault(x => x.EmployeeId == empId && x.Year == year && x.Cycle == cycle && x.Status == 2 && x.LockedTill >= DateTime.UtcNow);
        }

        public List<GoalObjective> GetObjectiveSource(long goalObjectiveId)
        {
            return goalObjectiveRepo.GetQueryable().Where(x => x.Source == goalObjectiveId && !x.IsActive).ToList();
        }

        public GoalObjective GetGoalObjectiveByImportedId(long importedId, long empId)
        {
            return goalObjectiveRepo.GetQueryable().FirstOrDefault(x => x.ImportedType == 1 && x.ImportedId == importedId && x.EmployeeId == empId && x.IsActive);
        }

        public int GetCountOfKeyResult(long goalId)
        {
            return goalKeyRepo.GetQueryable().Where(x => x.GoalObjectiveId == goalId && (!x.IsActive ?? false)).Count();
        }

        public int GetCount(long goalId)
        {
            int count = 0;
            long? result = goalKeyRepo.GetQueryable().FirstOrDefault(x => x.GoalKeyId == goalId && (x.IsActive ?? true))?.GoalObjectiveId;
            if (result != null)
                count = goalKeyRepo.GetQueryable().Where(x => x.GoalObjectiveId == result && (x.IsActive ?? true)).Count();
            return count;
        }

        public async Task<bool> UpdateOkrSequence(List<UpdateSequenceRequest> updateSequenceRequests, UserIdentity userIdentity)
        {
            bool result = false;
            List<GoalSequence> goalSequences = new List<GoalSequence>();
            foreach (UpdateSequenceRequest item in updateSequenceRequests)
            {
                GoalSequence obj = GetGoalSequence(item, userIdentity.EmployeeId);
                if (obj != null)
                {
                    goalSequences.Add(obj);
                    obj.Sequence = item.Sequence;
                    obj.UpdatedOn = DateTime.UtcNow;
                    await UpdateGoalSequence(obj);
                    result = true;
                }
                else
                {
                    GoalSequence newGoalSequence = new GoalSequence()
                    {
                        SequenceId = 0,
                        GoalType = item.GoalType,
                        GoalCycleId = item.GoalCycleId,
                        GoalId = item.GoalId,
                        EmployeeId = userIdentity.EmployeeId,
                        Sequence = item.Sequence,
                        UpdatedOn = DateTime.UtcNow,
                        IsActive = true,
                    };
                    await InsertGoalSequence(newGoalSequence);
                    result = true;
                }
            }

            // Impersonate Audit Log            
            if (userIdentity.IsImpersonatedUser)
            {
                string goalSequenceJson = JsonConvert.SerializeObject(goalSequences);
                string sequenceUpdatedJson = JsonConvert.SerializeObject(updateSequenceRequests);
                AuditLogRequest auditLogRequest = new AuditLogRequest
                {
                    ActivityName = Constants.EditOKR,
                    ActivityDescription = "Sequence Updated Details - " + sequenceUpdatedJson,
                    TransactionId = 0,
                    ActivityPreviousData = goalSequenceJson
                };
                await commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
            }

            return result;
        }

        public List<KrStatusContributorResponse> GetKrStatusContributors(int goalType, long goalKeyId, string token)
        {
            EmployeeResult allEmployee = commonService.GetAllUserFromUsers(token);
            List<KrStatusContributorResponse> contributorsResponse = commonService.GetKrStatusContributor(goalType, goalKeyId, allEmployee.Results);
            return contributorsResponse;
        }

        public async Task<GoalObjectiveResponse> GetGoalByGoalObjectiveId(long goalObjectiveId, string token,
            UserIdentity userIdentity)
        {
            GoalObjectiveResponse goalObjectiveResponse = new GoalObjectiveResponse();
            GoalObjective obj = await goalObjectiveRepo.GetQueryable().FirstOrDefaultAsync(x => x.GoalObjectiveId == goalObjectiveId);
            if (obj != null)
            {
                TeamCycleDetails quarterDetails = _teamCycleDetailsRepo.GetQueryable().FirstOrDefaultAsync(x => x.TeamCycleDetailId == obj.ObjectiveCycleId).Result;
                if (quarterDetails == null) return goalObjectiveResponse;
                {
                    CycleSymbols cycleSymbol = _cycleSymbolsRepo.GetQueryable().FirstOrDefaultAsync(x => x.CycleId == quarterDetails.CycleId && x.IsActive).Result;
                    Employees allEmployee = _employeeRepo.GetQueryable().FirstOrDefaultAsync(x => x.EmployeeId == obj.EmployeeId).Result;
                    GoalObjective linkedObjectiveDetails = await goalObjectiveRepo.GetQueryable().FirstOrDefaultAsync(x => x.GoalObjectiveId == obj.LinkedObjectiveId && x.IsActive);
                    List<long> listTeam = new List<long>();
                    listTeam.Add(obj.TeamId);
                    if (linkedObjectiveDetails != null && linkedObjectiveDetails.TeamId > 0)
                        listTeam.Add(linkedObjectiveDetails.TeamId);

                    List<Teams> allTeamDetails = _teamsRepo.GetQueryable().Where(x => listTeam.Contains(obj.TeamId) && x.IsActive).ToListAsync().Result;
                    Teams teamDetails = allTeamDetails.FirstOrDefault(x => x.TeamId == obj.TeamId);
                    List<EmployeeTeamMappings> teamMemberCount = await _employeeTeamMappingsRepo.GetQueryable().Where(x => x.IsActive && x.TeamId == obj.TeamId).ToListAsync();

                    string linkObjTeamName = string.Empty;
                    string linkObjTeamColor = string.Empty;
                    string linkObjLabelColor = string.Empty;
                    if (linkedObjectiveDetails != null && linkedObjectiveDetails.TeamId > 0)
                    {
                        Teams linkObjTeamDetail = allTeamDetails.FirstOrDefault(x => x.TeamId == linkedObjectiveDetails.TeamId);
                        linkObjTeamName = linkObjTeamDetail == null ? "" : linkObjTeamDetail.TeamName;
                        linkObjTeamColor = linkObjTeamDetail == null ? "" : linkObjTeamDetail.Colorcode;
                        linkObjLabelColor = linkObjTeamDetail == null ? "" : linkObjTeamDetail.BackGroundColorCode;
                    }
                    GoalObjectiveResponse objectiveResponse = new GoalObjectiveResponse()
                    {

                        GoalObjectiveId = obj.GoalObjectiveId,
                        ObjectiveDescription = obj.ObjectiveDescription,
                        EmployeeId = obj.EmployeeId,
                        ObjectiveName = obj.ObjectiveName,
                        StartDate = obj.StartDate,
                        EndDate = obj.EndDate,
                        DueDate = obj.EndDate,
                        Source = obj.Source,
                        GoalStatusId = obj.GoalStatusId,
                        GoalTypeId = obj.GoalTypeId,
                        AssignmentTypeId = (int)AssignmentType.WithParentObjective,
                        KrStatusId = (int)KrStatus.Accepted,
                        TeamId = obj.TeamId,
                        TeamName = teamDetails == null ? "" : teamDetails.TeamName,
                        ColorCode = teamDetails == null ? "" : teamDetails.Colorcode,
                        BackGroundColorCode = teamDetails == null ? "" : teamDetails.BackGroundColorCode,
                        Owner = obj.Owner,
                        OwnerDesignation = obj.Owner != 0 ? allEmployee?.Designation : "",
                        OwnerEmailId = obj.Owner != 0 ? allEmployee?.EmailId : "",
                        OwnerEmployeeCode = obj.Owner != 0 ? allEmployee?.EmployeeCode : "",
                        OwnerFirstName = obj.Owner != 0 ? allEmployee?.FirstName : "",
                        OwnerImagePath = obj.Owner != 0 ? allEmployee?.ImagePath : "",
                        OwnerLastName = obj.Owner != 0 ? allEmployee?.LastName : "",
                        LinkedObjective = linkedObjectiveDetails == null ? new LinkedObjectiveResponse() : new LinkedObjectiveResponse() { ObjectiveId = linkedObjectiveDetails.GoalObjectiveId, ObjectiveName = linkedObjectiveDetails.ObjectiveName, DueCycle = cycleSymbol.SymbolName + " - " + obj.Year, TeamId = linkedObjectiveDetails.TeamId, TeamName = linkObjTeamName, ColorCode = linkObjTeamColor, BackGroundColorCode = linkObjLabelColor },
                        CreatedBy = obj.CreatedBy,
                        ImportedId = obj.ImportedId,
                        ImportedType = obj.ImportedType,
                        IsCoach = obj.IsCoachCreation,
                        TeamMembersCount = teamDetails == null ? 0 : teamMemberCount.Count,
                        TeamLogo = teamDetails == null ? "" : teamDetails.LogoImagePath,
                        GoalNatureId = obj.GoalNatureId,
                        IsCoachCreated = obj.IsCoachCreation,
                        Year = obj.Year,
                        Score = obj.Score,
                        ObjectiveCycleId = obj.ObjectiveCycleId
                    };
                    goalObjectiveResponse = objectiveResponse;
                }
            }
            return goalObjectiveResponse;
        }

        public async Task<long> UpdateGoalObjective(UpdateGoalRequest updateGoalRequest, UserIdentity userIdentity, string token)
        {
            if (updateGoalRequest.GoalObjectiveId > 0)
            {
                GoalObjective objectiveDetail = await goalObjectiveRepo.GetQueryable().AsTracking().FirstOrDefaultAsync(x => x.GoalObjectiveId == updateGoalRequest.GoalObjectiveId && x.IsActive);
                string objectiveDetailsJson = JsonConvert.SerializeObject(objectiveDetail);
                bool isDateChange = false;
                bool isOkrTeamChanged = false;
                if (objectiveDetail != null)
                {
                    if (objectiveDetail.StartDate.Date != updateGoalRequest.StartDate.Date || objectiveDetail.EndDate.Date != updateGoalRequest.EndDate.Date)
                        isDateChange = true;

                    if (objectiveDetail.TeamId != updateGoalRequest.TeamId)
                        isOkrTeamChanged = true;

                    objectiveDetail.ObjectiveName = updateGoalRequest.ObjectiveName;
                    objectiveDetail.ObjectiveDescription = updateGoalRequest.ObjectiveDescription;
                    if (objectiveDetail.ObjectiveCycleId != updateGoalRequest.ObjectiveCycleId)
                    {
                        objectiveDetail.Score = 0;
                        objectiveDetail.Progress = 1;
                    }
                    objectiveDetail.EmployeeId = (objectiveDetail.GoalStatusId == (int)GoalStatus.Public && objectiveDetail.ImportedId == 0)
                    ? updateGoalRequest.Owner
                    : objectiveDetail.EmployeeId;

                    objectiveDetail.StartDate = updateGoalRequest.StartDate;
                    objectiveDetail.EndDate = updateGoalRequest.EndDate;
                    objectiveDetail.LinkedObjectiveId = updateGoalRequest.LinkedObjectiveId;
                    objectiveDetail.GoalTypeId = updateGoalRequest.GoalTypeId;
                    objectiveDetail.TeamId = updateGoalRequest.TeamId;
                    objectiveDetail.UpdatedBy = userIdentity.EmployeeId;
                    objectiveDetail.UpdatedOn = DateTime.UtcNow;
                    objectiveDetail.Owner = updateGoalRequest.Owner;
                    objectiveDetail.IsCoachCreation = updateGoalRequest.IsCoach;
                    objectiveDetail.GoalNatureId = updateGoalRequest.GoalNatureId;

                    //update score to 0 when cycle change
                    if (objectiveDetail.ObjectiveCycleId != updateGoalRequest.ObjectiveCycleId)
                        objectiveDetail.Score = 0;

                    objectiveDetail.ObjectiveCycleId = updateGoalRequest.ObjectiveCycleId;
                    objectiveDetail.Year = updateGoalRequest.Year;

                    await UpdateObjectiveAsync(objectiveDetail);
                    await UpdateTaskDate((int)GoalType.GoalObjective, objectiveDetail.GoalObjectiveId, objectiveDetail.EndDate).ConfigureAwait(false);
                    List<GoalKey> goalKeyDetails = await goalKeyRepo.GetQueryable().AsTracking().Where(x => x.GoalObjectiveId == objectiveDetail.GoalObjectiveId && x.IsActive == true).ToListAsync();
                    foreach (GoalKey item in goalKeyDetails)
                    {
                        item.DueDate = isDateChange ? updateGoalRequest.EndDate : item.DueDate;
                        item.StartDate = isDateChange ? updateGoalRequest.StartDate : item.StartDate;
                        item.EmployeeId = objectiveDetail.EmployeeId;
                        item.Owner = objectiveDetail.Owner;
                        item.TeamId = isOkrTeamChanged ? objectiveDetail.TeamId : item.TeamId == 0 ? 0 : objectiveDetail.TeamId;
                        item.UpdatedBy = userIdentity.EmployeeId;
                        item.UpdatedOn = DateTime.UtcNow;
                        //update score to 0 when cycle change
                        if (item.CycleId != updateGoalRequest.ObjectiveCycleId)
                        {
                            item.Score = 0;
                            item.CurrentValue = 0;
                            item.ContributorValue = 0;
                            item.ConfidenceId = Constants.DefaultConfidenceId;
                        }
                        item.CycleId = updateGoalRequest.ObjectiveCycleId;
                        await UpdateKeyResults(item);
                        await UpdateTaskDate((int)GoalType.GoalKey, item.GoalKeyId, item.DueDate).ConfigureAwait(false);
                        //insert record in Confidence Audit
                        ConfidenceAuditRequest confidenceAuditRequest = new ConfidenceAuditRequest()
                        {
                            GoalKeyId = item.GoalKeyId,
                            ImportedId = item.ImportedId ?? 0,
                            EmployeeId = item.EmployeeId.GetValueOrDefault(),
                            ConfidenceId = item.ConfidenceId,
                            CycleId = item.CycleId ?? 0
                        };
                        await _confidenceService.Audit(confidenceAuditRequest, userIdentity).ConfigureAwait(false);
                    }
                    List<long> contributorId = new List<long>();
                    List<GoalObjective> contributors = await goalObjectiveRepo.GetQueryable().AsTracking().Where(x => x.ImportedId == updateGoalRequest.GoalObjectiveId && x.IsActive).ToListAsync();
                    foreach (GoalObjective contributor in contributors)
                    {
                        contributor.ObjectiveName = updateGoalRequest.ObjectiveName;
                        contributor.ObjectiveDescription = updateGoalRequest.ObjectiveDescription;
                        contributor.Score = updateGoalRequest.Score;
                        contributor.Progress = updateGoalRequest.Progress;
                        contributor.StartDate = updateGoalRequest.StartDate;
                        contributor.EndDate = updateGoalRequest.EndDate;
                        contributor.UpdatedBy = userIdentity.EmployeeId;
                        contributor.UpdatedOn = DateTime.UtcNow;
                        contributor.Owner = updateGoalRequest.Owner;
                        contributor.GoalNatureId = updateGoalRequest.GoalNatureId;

                        //update score to 0 when cycle change
                        if (contributor.ObjectiveCycleId != updateGoalRequest.ObjectiveCycleId)
                            contributor.Score = 0;

                        contributor.ObjectiveCycleId = updateGoalRequest.ObjectiveCycleId;
                        contributor.Year = updateGoalRequest.Year;

                        await UpdateObjectiveAsync(contributor);

                        List<GoalKey> contributorKeyDetails = await goalKeyRepo.GetQueryable().AsTracking().Where(x => x.GoalObjectiveId == contributor.GoalObjectiveId).ToListAsync();
                        foreach (GoalKey key in contributorKeyDetails)
                        {
                            key.DueDate = isDateChange ? updateGoalRequest.EndDate : key.DueDate;
                            key.StartDate = isDateChange ? updateGoalRequest.StartDate : key.StartDate;
                            key.UpdatedBy = userIdentity.EmployeeId;
                            key.UpdatedOn = DateTime.UtcNow;
                            key.Owner = contributor.Owner;

                            //update score to 0 when cycle change
                            if (key.CycleId != updateGoalRequest.ObjectiveCycleId)
                            {
                                key.Score = 0;
                                key.CurrentValue = 0;
                                key.ContributorValue = 0;
                                key.ConfidenceId = Constants.DefaultConfidenceId;
                            }
                            key.CycleId = updateGoalRequest.ObjectiveCycleId;
                            await UpdateKeyResults(key);
                        }
                        contributorId.Add(contributor.EmployeeId);
                    }

                    if (isDateChange)
                    {
                        UpdateDueDateRequest updateDueDate = new UpdateDueDateRequest()
                        {
                            StartDate = updateGoalRequest.StartDate,
                            GoalType = Constants.GoalObjectiveType,
                            EndDate = updateGoalRequest.EndDate,
                            GoalId = updateGoalRequest.GoalObjectiveId
                        };
                        await UpdateOkrDueDate(updateDueDate, userIdentity, token, true, objectiveDetail, goalKeyDetails, false, contributorId);
                    }
                }
                // Impersonate Audit Log
                if (userIdentity.IsImpersonatedUser)
                {
                    string updatedObjectiveDetailsJson = JsonConvert.SerializeObject(objectiveDetail);
                    AuditLogRequest auditLogRequest = new AuditLogRequest
                    {
                        ActivityName = Constants.EditOKR,
                        ActivityDescription = "Updated Objective Details: - " + updatedObjectiveDetailsJson,
                        TransactionId = updateGoalRequest.GoalObjectiveId,
                        ActivityPreviousData = "Goal Objective : " + objectiveDetailsJson
                    };
                    await commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
                }
            }
            return 1;
        }

        public async Task<List<DueDateResponse>> UpdateDueDateAlignment(UpdateDueDateRequest updateDueDateRequest, UserIdentity userIdentity, string jwtToken, bool IsNotifications)
        {
            List<long> contributorId = new List<long>();
            if (updateDueDateRequest.GoalType == 1)
            {
                GoalObjective goalObjective = goalObjectiveRepo.GetQueryable().FirstOrDefault(x => x.GoalObjectiveId == updateDueDateRequest.GoalId && x.IsActive);
                List<GoalKey> goalKeys = goalKeyRepo.GetQueryable().Where(x => x.GoalObjectiveId == updateDueDateRequest.GoalId && (x.IsActive ?? true)).ToList();
                return await UpdateOkrDueDate(updateDueDateRequest, userIdentity, jwtToken, IsNotifications, goalObjective, goalKeys, true, contributorId);
            }
            else
                return await UpdateKrDueDate(updateDueDateRequest, userIdentity, jwtToken, IsNotifications, contributorId, true, updateDueDateRequest.StartDate, updateDueDateRequest.EndDate);
        }

        public async Task<KeyDetailsResponse> GetKeyDetails(long goalKeyId, string token, UserIdentity identity)
        {
            GoalKey goalKey = GetGoalKeyDetails(goalKeyId);
            KeyDetailsResponse keyDetails = new KeyDetailsResponse();
            if (goalKey != null)
            {
                List<GoalKey> contributors = await commonService.GetKRContributorAsync((int)GoalType.GoalKey, goalKey.GoalKeyId);
                Teams teamDetails = _teamsRepo.GetQueryable().FirstOrDefaultAsync(x => x.TeamId == goalKey.TeamId && x.IsActive).Result;
                List<EmployeeTeamMappings> teamMemberCount = await _employeeTeamMappingsRepo.GetQueryable().Where(x => x.IsActive && x.TeamId == goalKey.TeamId).ToListAsync();
                KeyDetailsResponse keyDetailsResponse = new KeyDetailsResponse
                {
                    GoalKeyId = goalKey.GoalKeyId,
                    KeyDescription = goalKey.KeyDescription,
                    KeyNotes = goalKey.KeyNotes,
                    StartDate = goalKey.StartDate ?? DateTime.UtcNow,
                    DueDate = goalKey.DueDate,
                    MetricId = goalKey.MetricId ?? 0,
                    CurrencyId = goalKey.CurrencyId ?? 0,
                    CurrencyCode = goalKey.CurrencyCode,
                    StartValue = goalKey.StartValue ?? 0,
                    CurrentValue = goalKey.CurrentValue ?? 0,
                    TargetValue = goalKey.TargetValue ?? 0,
                    Contributors = await commonService.GetAllContributorOfGoalKeyAsync((int)GoalType.GoalKey, goalKey, identity, contributors),
                    Source = goalKey.Source,
                    ImportedType = goalKey.ImportedType ?? 0,
                    ImportedId = goalKey.ImportedId ?? 0,
                    AssignmentTypeId = goalKey.AssignmentTypeId ?? 0,
                    KrStatusId = goalKey.KrStatusId ?? 0,
                    GoalStatusId = goalKey.GoalStatusId ?? 0,
                    IsLastStatusDraft = goalKey.GoalStatusId == (int)GoalStatus.Archived && goalKey.KrStatusId == (int)KrStatus.Accepted,
                    Owner = goalKey.Owner ?? 0,
                    TeamId = goalKey.TeamId ?? 0,
                    TeamName = teamDetails == null ? "" : teamDetails.TeamName,
                    ColorCode = teamDetails == null ? "" : teamDetails.Colorcode,
                    BackGroundColorCode = teamDetails == null ? "" : teamDetails.BackGroundColorCode,
                    TeamMembersCount = teamDetails == null ? 0 : teamMemberCount.Count,
                    TeamLogo = teamDetails == null ? "" : teamDetails.LogoImagePath,
                    WeightId = goalKey.WeightId,
                    ConfidenceId = goalKey.ConfidenceId
                };
                keyDetails = keyDetailsResponse;
            }
            return keyDetails;
        }

        public async Task<ContributorDetailRequest> AddContributor(ContributorDetailRequest contributorDetails,
            UserIdentity loginUser, string jwtToken)
        {
            long goalObjectiveId = GetKeyFromKeyId(contributorDetails.ImportedId).GoalObjectiveId;
            if (goalObjectiveId != 0 && contributorDetails.ImportedId > 0 && contributorDetails.AssignmentTypeId == (int)AssignmentType.WithParentObjective)
            {
                GoalObjective getGoalObjectiveDetails = GetGoalObjective(goalObjectiveId);
                if (getGoalObjectiveDetails != null)
                {
                    GoalObjective goalObjective = new()
                    {
                        EmployeeId = contributorDetails.EmployeeId,
                        ObjectiveName = contributorDetails.ObjectiveName,
                        ObjectiveCycleId = getGoalObjectiveDetails.ObjectiveCycleId,
                        StartDate = getGoalObjectiveDetails.StartDate,
                        EndDate = getGoalObjectiveDetails.EndDate,
                        ImportedType = getGoalObjectiveDetails.ImportedType,
                        ImportedId = getGoalObjectiveDetails.GoalObjectiveId,
                        Score = getGoalObjectiveDetails.Score,
                        CreatedBy = loginUser.EmployeeId,
                        CreatedOn = DateTime.Now,
                        Year = getGoalObjectiveDetails.Year,
                        Progress = (int)ProgressMaster.NotStarted,
                        Source = GetSourceId(getGoalObjectiveDetails.ImportedId, getGoalObjectiveDetails.ImportedType),
                        GoalStatusId = getGoalObjectiveDetails.GoalStatusId,
                        GoalTypeId = getGoalObjectiveDetails.GoalTypeId,
                        GoalNatureId = getGoalObjectiveDetails.GoalNatureId
                    };

                    await InsertObjective(goalObjective);
                    GoalKey goalKeyDetail = new()
                    {
                        EmployeeId = contributorDetails.EmployeeId,
                        AssignmentTypeId = contributorDetails.AssignmentTypeId,
                        KeyDescription = contributorDetails.ObjectiveName,
                        StartDate = contributorDetails.StartDate,
                        DueDate = contributorDetails.DueDate,
                        ImportedType = contributorDetails.ImportedType,
                        ImportedId = contributorDetails.ImportedId,
                        CurrentValue = contributorDetails.CurrentValue,
                        TargetValue = contributorDetails.TargetValue,
                        KrStatusId = contributorDetails.KrStatusId,
                        CycleId = contributorDetails.CycleId,
                        MetricId = contributorDetails.MetricId,
                        GoalStatusId = contributorDetails.GoalStatusId,
                        CurrencyCode = contributorDetails.CurrencyCode,
                        StartValue = contributorDetails.StartValue,
                        Source = GetSourceId(contributorDetails.ImportedId, contributorDetails.ImportedType),
                        CreatedBy = loginUser.EmployeeId,
                        GoalObjectiveId = goalObjective.GoalObjectiveId,
                        CreatedOn = DateTime.Now,
                        Progress = (int)ProgressMaster.NotStarted,
                    };

                    await InsertKeyResults(goalKeyDetail);
                    contributorDetails.Source = goalKeyDetail.Source;

                    KrValueUpdate updateKrValue = new()
                    {
                        GoalKeyId = goalKeyDetail.GoalKeyId,
                        CurrentValue = goalKeyDetail.CurrentValue ?? 0,
                        Year = goalObjective.Year,
                        ConfidenceId = goalKeyDetail.ConfidenceId
                    };

                    await progressBarCalculationService.UpdateKrValue(updateKrValue, loginUser, jwtToken, goalKeyDetail);
                }
            }
            else
            {
                GoalKey goalKey = new()
                {
                    EmployeeId = contributorDetails.EmployeeId,
                    AssignmentTypeId = contributorDetails.AssignmentTypeId,
                    KeyDescription = contributorDetails.ObjectiveName,
                    StartDate = contributorDetails.StartDate,
                    DueDate = contributorDetails.DueDate,
                    ImportedType = contributorDetails.ImportedType,
                    ImportedId = contributorDetails.ImportedId,
                    CurrentValue = contributorDetails.CurrentValue,
                    TargetValue = contributorDetails.TargetValue,
                    KrStatusId = contributorDetails.KrStatusId,
                    CycleId = contributorDetails.CycleId,
                    MetricId = contributorDetails.MetricId,
                    GoalStatusId = contributorDetails.GoalStatusId,
                    CurrencyCode = contributorDetails.CurrencyCode,
                    StartValue = contributorDetails.StartValue,
                    Source = GetSourceId(contributorDetails.ImportedId, contributorDetails.ImportedType),
                    CreatedBy = loginUser.EmployeeId,
                    CreatedOn = DateTime.Now,
                    IsActive = true,
                    Progress = (int)ProgressMaster.NotStarted,
                };
                await InsertKeyResults(goalKey);
                contributorDetails.Source = goalKey.Source;
            }
            return contributorDetails;
        }

        public GoalSequence GetGoalSequence(UpdateSequenceRequest sequenceRequest, long employeeId)
        {
            return goalSequenceRepo.GetQueryable().FirstOrDefault(x => x.GoalType == sequenceRequest.GoalType && x.GoalId == sequenceRequest.GoalId && x.EmployeeId == employeeId && x.GoalCycleId == sequenceRequest.GoalCycleId && x.IsActive);
        }

        public async Task<GoalSequence> UpdateGoalSequence(GoalSequence goalSequence)
        {
            goalSequenceRepo.Update(goalSequence);
            await UnitOfWorkAsync.SaveChangesAsync();
            return goalSequence;
        }

        public async Task<GoalSequence> InsertGoalSequence(GoalSequence goalSequence)
        {
            goalSequenceRepo.Add(goalSequence);
            await UnitOfWorkAsync.SaveChangesAsync();
            return goalSequence;
        }

        public async Task<bool> UpdateGoalDescription(UpdateGoalDescriptionRequest updateGoalDescriptionRequest, UserIdentity userIdentity, string token)
        {
            bool result = false;
            if (updateGoalDescriptionRequest.GoalType == (int)GoalType.GoalObjective)
            {
                GoalObjective goalObjective = await goalObjectiveRepo.GetQueryable().FirstOrDefaultAsync(x => x.GoalObjectiveId == updateGoalDescriptionRequest.GoalId);
                string goalObjectiveJson = JsonConvert.SerializeObject(goalObjective);
                if (goalObjective != null)
                {
                    goalObjective.ObjectiveName = updateGoalDescriptionRequest.Description;
                    goalObjective.EndDate = updateGoalDescriptionRequest.DueDate;
                    goalObjective.UpdatedOn = DateTime.UtcNow;
                    goalObjective.UpdatedBy = userIdentity.EmployeeId;

                    await UpdateObjectiveAsync(goalObjective);
                    result = true;

                    List<GoalObjective> contributors = goalObjectiveRepo.GetQueryable().Where(x => x.ImportedId == updateGoalDescriptionRequest.GoalId && x.IsActive).ToList();
                    string goalContributorsJson = JsonConvert.SerializeObject(contributors);
                    foreach (GoalObjective contributor in contributors)
                    {
                        contributor.ObjectiveName = updateGoalDescriptionRequest.Description;
                        contributor.EndDate = updateGoalDescriptionRequest.DueDate;
                        contributor.UpdatedBy = userIdentity.EmployeeId;
                        contributor.UpdatedOn = DateTime.UtcNow;
                        await UpdateObjectiveAsync(contributor);
                        await notificationService.UpdateContributorsOkrNotifications(contributor, userIdentity, token).ConfigureAwait(false);
                    }

                    // Impersonate Audit Log            
                    if (userIdentity.IsImpersonatedUser)
                    {
                        string goalObjectiveUpdatedJson = JsonConvert.SerializeObject(goalObjective);
                        AuditLogRequest auditLogRequest = new AuditLogRequest
                        {
                            ActivityName = Constants.EditOKR,
                            ActivityDescription = "Objective Updated Details - " + goalObjectiveUpdatedJson,
                            TransactionId = goalObjective.GoalObjectiveId,
                            ActivityPreviousData = "GoalObjective : " + goalObjectiveJson + " Contributors : " + goalContributorsJson
                        };
                        await commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
                    }
                }
            }
            else if (updateGoalDescriptionRequest.GoalType == (int)GoalType.GoalKey)
            {
                GoalKey goalKey = await goalKeyRepo.GetQueryable().FirstOrDefaultAsync(x => x.GoalKeyId == updateGoalDescriptionRequest.GoalId);
                string goalKeyJson = JsonConvert.SerializeObject(goalKey);
                if (goalKey != null)
                {
                    goalKey.KeyDescription = updateGoalDescriptionRequest.Description;
                    goalKey.DueDate = updateGoalDescriptionRequest.DueDate;
                    goalKey.UpdatedOn = DateTime.UtcNow;
                    goalKey.UpdatedBy = userIdentity.EmployeeId;

                    await UpdateKeyResults(goalKey);
                    result = true;


                    List<GoalKey> contributors = goalKeyRepo.GetQueryable().Where(x => x.ImportedId == updateGoalDescriptionRequest.GoalId && (x.IsActive ?? true)).ToList();
                    string goalKeyContributorsJson = JsonConvert.SerializeObject(contributors);
                    foreach (GoalKey contributor in contributors)
                    {
                        contributor.KeyDescription = updateGoalDescriptionRequest.Description;
                        contributor.DueDate = updateGoalDescriptionRequest.DueDate;
                        contributor.UpdatedBy = userIdentity.EmployeeId;
                        contributor.UpdatedOn = DateTime.UtcNow;
                        await UpdateKeyResults(contributor);
                        await notificationService.UpdateContributorsKeyNotifications(contributor, userIdentity, token).ConfigureAwait(false);
                    }

                    // Impersonate Audit Log            
                    if (userIdentity.IsImpersonatedUser)
                    {
                        string goalKeyUpdatedJson = JsonConvert.SerializeObject(goalKey);
                        AuditLogRequest auditLogRequest = new AuditLogRequest
                        {
                            ActivityName = Constants.EditKR,
                            ActivityDescription = "Key Result Updated Details- " + goalKeyUpdatedJson,
                            TransactionId = goalKey.GoalKeyId,
                            ActivityPreviousData = "GoalKey : " + goalKeyJson + " Contributors : " + goalKeyContributorsJson
                        };
                        await commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
                    }
                }
            }
            return result;
        }

        public long GetSourceId(long importedId, int importedType)
        {
            long sourceGoalId = new long();
            if (importedType == (int)GoalType.GoalKey)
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

        public async Task<List<GoalKey>> GetKeyContributorAsync(int goalType, long goalKeyId)
        {
            return await goalKeyRepo.GetQueryable().Where(x => x.ImportedType == goalType && x.ImportedId == goalKeyId && (x.IsActive ?? true)).ToListAsync();
        }

        public async Task<bool> DeleteOkrKrTeam(long employeeId, long goalObjectiveId, int goalType,
            long teamId, UserIdentity userIdentity, string jwtToken)
        {
            bool resultOutput = false;
            OrganisationCycleResponse currentCycle = await commonService.GetCurrentCycleAsync(userIdentity.OrganisationId);
            if (currentCycle != null)
            {
                await DeleteTeamOkrKr(employeeId, goalObjectiveId, teamId, currentCycle.CycleStartDate, Convert.ToDateTime(currentCycle.CycleEndDate));
                resultOutput = true;
            }

            // Impersonate Audit Log
            if (userIdentity.IsImpersonatedUser)
            {
                AuditLogRequest auditLogRequest = new AuditLogRequest
                {
                    ActivityName = Constants.DeleteOKR,
                    ActivityDescription = "Team Objective Deleted.",
                    TransactionId = goalObjectiveId
                };
                await commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
            }

            return resultOutput;
        }

        public async Task<List<DeleteKrResponse>> DeleteTeamOkrKr(long employeeId, long goalObjectiveId, long teamId, DateTime cycleStartDate, DateTime cycleEndDate)
        {
            List<DeleteKrResponse> deleteKrResponses = new List<DeleteKrResponse>();
            await using System.Data.Common.DbCommand command = DBContext.Database.GetDbConnection().CreateCommand();
            command.CommandText = Constants.SpDeleteObjective_Team + employeeId + Constants.Comma + goalObjectiveId + Constants.Comma + Constants.Quotation + cycleStartDate.ToString(Constants.DateFormat, CultureInfo.InvariantCulture) + Constants.Quotation + Constants.Comma + Constants.Quotation + cycleEndDate.ToString(Constants.DateFormat, CultureInfo.InvariantCulture) + Constants.Quotation + Constants.Comma + teamId;
            command.CommandType = CommandType.Text;
            await DBContext.Database.OpenConnectionAsync();
            System.Data.Common.DbDataReader dataReader = await command.ExecuteReaderAsync();
            while (await dataReader.ReadAsync())
            {
                DeleteKrResponse deleteKrResponse = new DeleteKrResponse
                {
                    GoalType = Convert.ToInt32(dataReader["GoalType"].ToString()),
                    GoalId = Convert.ToInt64(dataReader["GoalId"].ToString())
                };
                deleteKrResponses.Add(deleteKrResponse);
            }
            await DBContext.Database.CloseConnectionAsync();
            return deleteKrResponses;
        }

        public async Task<List<LinkedObjectiveResponse>> LinkObjectivesAsync(long searchEmployeeId,
            int searchEmployeeCycleId, string token, UserIdentity identity)
        {
            List<LinkedObjectiveResponse> response = new List<LinkedObjectiveResponse>();
            var currentCycle = (from cd in _teamCycleDetailsRepo.GetQueryable().Where(x => x.TeamCycleDetailId == searchEmployeeCycleId)
                                join cs in _cycleSymbolsRepo.GetQueryable() on cd.CycleSymbolId equals cs.CycleSymbolId
                                select new
                                {
                                    cd.TeamCycleDetailId,
                                    cd.CycleYear,
                                    cs.SymbolName
                                }).FirstOrDefault();



            if (currentCycle != null)
            {
                List<GoalObjective> loginUserObj = await goalObjectiveRepo.GetQueryable().Where(x => x.EmployeeId == identity.EmployeeId && x.ObjectiveCycleId == currentCycle.TeamCycleDetailId && x.GoalStatusId == (int)GoalStatus.Public && x.IsActive).ToListAsync();

                if (searchEmployeeId == Constants.ZeroId)
                {
                    var loginUserTeam = (from eTM in _employeeTeamMappingsRepo.GetQueryable().Where(x => x.EmployeeId == identity.EmployeeId && x.IsActive)
                                         join t in _teamsRepo.GetQueryable().Where(x => x.TeamHead != identity.EmployeeId) on eTM.TeamId equals t.TeamId
                                         select new
                                         {
                                             t.TeamId,
                                             t.TeamName,
                                             t.BackGroundColorCode,
                                             t.Colorcode,
                                             t.TeamHead
                                         }).ToList();
                    List<long> teamIds = loginUserTeam.Select(x => x.TeamId).ToList();
                    List<long> teamHeadIds = loginUserTeam.Select(x => (long)x.TeamHead).ToList();
                    List<GoalObjective> leaderObj = await goalObjectiveRepo.GetQueryable().Where(x => x.ObjectiveCycleId == currentCycle.TeamCycleDetailId && teamIds.Contains(x.TeamId) && teamHeadIds.Contains(x.EmployeeId) && x.GoalStatusId == (int)GoalStatus.Public && x.IsActive).ToListAsync();
                    foreach (GoalObjective item in leaderObj)
                    {
                        var objTeam = loginUserTeam.FirstOrDefault(x => x.TeamId == item.TeamId);
                        GoalObjective importedObj = loginUserObj.FirstOrDefault(x => x.ImportedId == item.GoalObjectiveId);
                        if (importedObj == null)
                        {
                            response.Add(new LinkedObjectiveResponse()
                            {
                                ObjectiveId = item.GoalObjectiveId,
                                ObjectiveName = item.ObjectiveName,
                                DueCycle = currentCycle.SymbolName + " - " + currentCycle.CycleYear,
                                TeamId = item.TeamId,
                                TeamName = objTeam.TeamName,
                                ColorCode = objTeam.Colorcode,
                                BackGroundColorCode = objTeam.BackGroundColorCode
                            });
                        }
                    }
                }

                else if (searchEmployeeId > Constants.ZeroId)
                {
                    List<GoalObjective> searchUserObj = await goalObjectiveRepo.GetQueryable().Where(x => x.EmployeeId == searchEmployeeId && x.ObjectiveCycleId == searchEmployeeCycleId && x.GoalStatusId == (int)GoalStatus.Public && !x.IsPrivate && x.IsActive).ToListAsync();
                    List<long> teamIds = searchUserObj.Where(x => x.TeamId > 0).Select(x => x.TeamId).ToList();
                    List<Teams> okrTeams = new List<Teams>();
                    if (teamIds.Count > 0)
                        okrTeams = _teamsRepo.GetQueryable().Where(x => teamIds.Contains(x.TeamId)).ToList();
                    foreach (GoalObjective objective in searchUserObj)
                    {
                        Teams teamDetails = new Teams();
                        if (objective.TeamId > 0)
                            teamDetails = okrTeams.FirstOrDefault(x => x.TeamId == objective.TeamId);

                        List<GoalKey> goalDetails = await goalKeyRepo.GetQueryable()
                            .Where(x => x.GoalObjectiveId == objective.GoalObjectiveId
                        && x.GoalStatusId == (int)GoalStatus.Public
                        && x.KrStatusId == (int)KrStatus.Accepted && (x.IsActive ?? true)).ToListAsync();
                        GoalObjective importedObj = loginUserObj.FirstOrDefault(x => x.ImportedId == objective.GoalObjectiveId);
                        AlignStatusResponse isAligned = AlignStatus(identity.EmployeeId, 1, objective.Source, false);
                        if (importedObj == null && goalDetails.Count > 0 && !isAligned.IsAligned)
                        {
                            response.Add(new LinkedObjectiveResponse()
                            {
                                ObjectiveId = objective.GoalObjectiveId,
                                ObjectiveName = objective.ObjectiveName,
                                DueCycle = currentCycle.SymbolName + " - " + currentCycle.CycleYear,
                                TeamId = objective.TeamId,
                                TeamName = teamDetails != null ? teamDetails.TeamName : "",
                                ColorCode = teamDetails != null ? teamDetails.Colorcode : "",
                                BackGroundColorCode = teamDetails != null ? teamDetails.BackGroundColorCode : ""
                            });
                        }
                    }
                }
            }
            return response;
        }

        public async Task<bool> ChangeOwner(UserIdentity identity, long goalObjectiveId, long newOwner, string jwtToken)
        {
            bool result = false;
            GoalObjective getObjectiveDetail = goalObjectiveRepo.GetQueryable().AsTracking().FirstOrDefault(x => x.GoalObjectiveId == goalObjectiveId && x.IsActive);

            if (getObjectiveDetail != null)
            {
                if (getObjectiveDetail.GoalStatusId == (int)GoalStatus.Public)
                {
                    string objectiveDetailsJosn = JsonConvert.SerializeObject(getObjectiveDetail);
                    List<GoalKey> keyDetails = await DeleteNewOwnerFromContributor(identity, goalObjectiveId, newOwner, jwtToken);
                    foreach (GoalKey key in keyDetails)
                    {
                        key.Owner = newOwner;
                        key.EmployeeId = newOwner;
                        key.UpdatedBy = identity.EmployeeId;
                        key.UpdatedOn = DateTime.UtcNow;
                        UpdateKeyResultNonAsync(key);
                        await UpdateOwnerInKeyContributor(identity, key.GoalKeyId, newOwner);
                    }

                    getObjectiveDetail.Owner = newOwner;
                    getObjectiveDetail.EmployeeId = newOwner;
                    getObjectiveDetail.UpdatedBy = identity.EmployeeId;
                    getObjectiveDetail.UpdatedOn = DateTime.UtcNow;
                    await UpdateObjectiveAsync(getObjectiveDetail);

                    List<GoalObjective> objectiveContributor = goalObjectiveRepo.GetQueryable().AsNoTracking().Where(x => x.ImportedId == goalObjectiveId && x.IsActive).ToList();
                    foreach (GoalObjective obj in objectiveContributor)
                    {
                        obj.Owner = newOwner;
                        obj.UpdatedBy = identity.EmployeeId;
                        obj.UpdatedOn = DateTime.UtcNow;
                        await UpdateObjectiveAsync(obj);
                    }
                    result = true;

                    // Impersonate Audit Log            
                    if (identity.IsImpersonatedUser)
                    {
                        AuditLogRequest auditLogRequest = new AuditLogRequest
                        {
                            ActivityName = Constants.ChangeOwner,
                            ActivityDescription = "Owner Changed with new OwnerId :" + newOwner,
                            TransactionId = goalObjectiveId,
                            ActivityPreviousData = objectiveDetailsJosn
                        };
                        await commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
                    }
                }
            }
            return result;
        }

        public List<CteResponse> GetSubCascading(long goalKeyId)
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
                        Score = itemResult.Score,
                        StartValue = itemResult.StartValue ?? 0,
                        CurrentValue = itemResult.CurrentValue ?? 0,
                        ContributorValue = itemResult.ContributorValue ?? 0,
                        TargetValue = itemResult.TargetValue ?? 0,
                        ImportedId = itemResult.ImportedId ?? 0,
                        Source = itemResult.Source,
                        IsActive = itemResult.IsActive ?? true
                    };
                    matches.Add(goalKey);
                }
            }
            if (matches.Any())
                cteList.AddRange(TraverseSubs(matches));

            return cteList;
        }

        public List<CteResponse> TraverseSubs(List<CteResponse> resultSet)
        {
            List<CteResponse> compList = new List<CteResponse>();
            compList.AddRange(resultSet);
            List<CteResponse> childrenList = new List<CteResponse>();
            for (int i = 0; i < resultSet.Count; i++)
            {
                // Get all subCompList of each                 
                List<GoalKey> keyDetails = goalKeyRepo.GetQueryable()
                    .Where(x => x.ImportedId == resultSet[i].GoalKeyId
                && (x.IsActive ?? true)).ToList();

                if (keyDetails.Count > 0)
                {
                    foreach (GoalKey itemResult in keyDetails)
                    {
                        CteResponse goalKey = new CteResponse
                        {
                            GoalKeyId = itemResult.GoalKeyId,
                            GoalObjectiveId = itemResult.GoalObjectiveId,
                            Score = itemResult.Score,
                            StartValue = itemResult.StartValue ?? 0,
                            CurrentValue = itemResult.CurrentValue ?? 0,
                            ContributorValue = itemResult.ContributorValue ?? 0,
                            TargetValue = itemResult.TargetValue ?? 0,
                            ImportedId = itemResult.ImportedId ?? 0,
                            Source = itemResult.Source,
                            IsActive = itemResult.IsActive ?? true
                        };
                        childrenList.Add(goalKey);
                    }
                }

                if (childrenList.Any())
                    compList.AddRange(TraverseSubs(childrenList));
            }
            return compList;
        }

        public async Task<bool> ResetOkr(long employeeId, long goalObjectiveId, int goalType, UserIdentity userIdentity, string jwtToken)
        {
            bool resultOutput = false;
            List<GoalKey> getAllActiveKr = goalKeyRepo.GetQueryable().AsTracking().Where(x => x.GoalObjectiveId == goalObjectiveId && (x.IsActive ?? true)).ToList();
            await DeleteOkr(employeeId, goalObjectiveId, goalType, userIdentity, jwtToken, true);

            bool isGroup = getAllActiveKr != null && getAllActiveKr.FirstOrDefault().IsGroupTarget;
            GoalObjective getGoalObjective = goalObjectiveRepo.GetQueryable().AsTracking().FirstOrDefault(x => x.GoalObjectiveId == goalObjectiveId);
            if (getGoalObjective != null)
            {
                getGoalObjective.TeamId = 0;
                if (getGoalObjective.ImportedId > 0)
                {
                    GoalObjective parentOkr = await goalObjectiveRepo.GetQueryable().FirstOrDefaultAsync(x => x.IsActive && x.GoalObjectiveId == getGoalObjective.ImportedId);
                    getGoalObjective.TeamId = parentOkr == null ? 0 : parentOkr.TeamId;
                    getGoalObjective.GoalTypeId = parentOkr == null ? (int)GoalTypeId.Individual : parentOkr.GoalTypeId;
                }
                getGoalObjective.IsActive = true;
                if (!isGroup)
                {
                    getGoalObjective.Score = 0;
                }

                getGoalObjective.UpdatedBy = userIdentity.EmployeeId;
                getGoalObjective.UpdatedOn = DateTime.UtcNow;
                await UpdateObjectiveAsync(getGoalObjective);
            }
            List<long?> parentKrIds = getAllActiveKr.Select(x => x.ImportedId).Distinct().ToList();
            List<GoalKey> parentKrs = goalKeyRepo.GetQueryable().Where(x => parentKrIds.Contains(x.GoalKeyId)).ToList();
            foreach (GoalKey item in getAllActiveKr)
            {

                item.IsActive = true;
                item.TeamId = 0;
                if (item.ImportedId > 0)
                {
                    GoalKey itemKr = parentKrs.FirstOrDefault(x => x.GoalKeyId == item.ImportedId);
                    item.TeamId = itemKr == null ? 0 : itemKr.TeamId;
                }
                if (!item.IsGroupTarget)
                {
                    item.CurrentValue = item.StartValue;
                    item.Score = 0;
                    item.ContributorValue = 0;
                }

                item.UpdatedBy = userIdentity.EmployeeId;
                item.UpdatedOn = DateTime.UtcNow;
                await UpdateKeyResults(item);
            }

            resultOutput = true;
            return resultOutput;
        }
        public async Task<bool> UpdateTeamLeaderOkr(UpdateTeamLeaderOkrRequest teamLeaderOkrRequest, UserIdentity identity, string jwtToken)
        {
            List<GoalKey> goalKeyList = new List<GoalKey>();
            bool result = false;
            List<long> allCycleIds = await _teamCycleDetailsRepo.GetQueryable().Where(x => x.CycleEndDate.Date >= DateTime.UtcNow.Date && x.IsActive).Select(y => y.TeamCycleDetailId).ToListAsync();
            List<GoalObjective> allGoalObjectiveDetails = await goalObjectiveRepo.GetQueryable().AsTracking()
                .Where(x => x.TeamId == teamLeaderOkrRequest.TeamId
                && allCycleIds.Contains(x.ObjectiveCycleId)
                && (x.EmployeeId == teamLeaderOkrRequest.OldLeader
                || x.Owner == teamLeaderOkrRequest.OldLeader)
                && x.IsActive).ToListAsync();


            foreach (long item in allCycleIds)
            {
                List<GoalObjective> goalObjectiveDetails = allGoalObjectiveDetails.Where(x => x.ObjectiveCycleId == item).ToList();
                foreach (GoalObjective goalObjective in goalObjectiveDetails)
                {
                    if (goalObjective.EmployeeId == teamLeaderOkrRequest.OldLeader && goalObjective.Owner == teamLeaderOkrRequest.OldLeader)
                    {
                        goalObjective.EmployeeId = teamLeaderOkrRequest.NewLeader;
                        goalObjective.Owner = teamLeaderOkrRequest.NewLeader;
                        goalObjective.UpdatedBy = identity.EmployeeId;
                        goalObjective.UpdatedOn = DateTime.UtcNow;
                        await UpdateObjectiveAsync(goalObjective);
                    }
                    else if (goalObjective.EmployeeId == teamLeaderOkrRequest.OldLeader && goalObjective.Owner != teamLeaderOkrRequest.OldLeader)
                    {
                        goalObjective.EmployeeId = teamLeaderOkrRequest.NewLeader;
                        goalObjective.UpdatedBy = identity.EmployeeId;
                        goalObjective.UpdatedOn = DateTime.UtcNow;
                        await UpdateObjectiveAsync(goalObjective);
                        if (teamLeaderOkrRequest.NewLeader == goalObjective.Owner)
                        {
                            await DeleteNewOwnerFromContributor(identity, goalObjective.ImportedId, teamLeaderOkrRequest.NewLeader, jwtToken);
                        }
                    }
                    else if (goalObjective.EmployeeId != teamLeaderOkrRequest.OldLeader && goalObjective.Owner == teamLeaderOkrRequest.OldLeader)
                    {
                        goalObjective.Owner = teamLeaderOkrRequest.NewLeader;
                        goalObjective.UpdatedBy = identity.EmployeeId;
                        goalObjective.UpdatedOn = DateTime.UtcNow;
                        await UpdateObjectiveAsync(goalObjective);
                        if (teamLeaderOkrRequest.NewLeader == goalObjective.EmployeeId)
                        {
                            List<GoalKey> goalList = await DeleteNewOwnerFromContributor(identity, goalObjective.ImportedId, teamLeaderOkrRequest.NewLeader, jwtToken);
                            goalKeyList.AddRange(goalList);
                        }
                    }
                    result = true;
                }
                List<long> goalId = goalKeyList.Select(x => x.GoalKeyId).Distinct().ToList();
                List<GoalKey> goalKeyDetails = await goalKeyRepo.GetQueryable().AsTracking().Where(x => x.TeamId == teamLeaderOkrRequest.TeamId && x.CycleId == item && (x.EmployeeId == teamLeaderOkrRequest.OldLeader || x.Owner == teamLeaderOkrRequest.OldLeader) && (x.IsActive ?? true) && !goalId.Contains(x.GoalKeyId)).ToListAsync();
                goalKeyList.AddRange(goalKeyDetails);
                foreach (GoalKey goalKey in goalKeyList)
                {
                    if (goalKey.EmployeeId == teamLeaderOkrRequest.OldLeader && goalKey.Owner == teamLeaderOkrRequest.OldLeader)
                    {
                        goalKey.EmployeeId = teamLeaderOkrRequest.NewLeader;
                        goalKey.Owner = teamLeaderOkrRequest.NewLeader;
                        goalKey.UpdatedBy = identity.EmployeeId;
                        goalKey.UpdatedOn = DateTime.UtcNow;
                        await UpdateKeyResults(goalKey);
                    }
                    else if (goalKey.EmployeeId == teamLeaderOkrRequest.OldLeader && goalKey.Owner != teamLeaderOkrRequest.OldLeader)
                    {
                        goalKey.EmployeeId = teamLeaderOkrRequest.NewLeader;
                        goalKey.UpdatedBy = identity.EmployeeId;
                        goalKey.UpdatedOn = DateTime.UtcNow;
                        await UpdateKeyResults(goalKey);
                    }
                    else if (goalKey.EmployeeId != teamLeaderOkrRequest.OldLeader && goalKey.Owner == teamLeaderOkrRequest.OldLeader)
                    {
                        goalKey.Owner = teamLeaderOkrRequest.NewLeader;
                        goalKey.UpdatedBy = identity.EmployeeId;
                        goalKey.UpdatedOn = DateTime.UtcNow;
                        await UpdateKeyResults(goalKey);
                    }
                    List<GoalKeyHistory> goalKeyHistoryDetails = await goalKeyHistoryRepo.GetQueryable().AsTracking().Where(x => x.GoalKeyId == goalKey.GoalKeyId && x.CreatedBy == teamLeaderOkrRequest.OldLeader).ToListAsync();
                    foreach (GoalKeyHistory goalKeyHistory in goalKeyHistoryDetails)
                    {
                        goalKeyHistory.CreatedBy = teamLeaderOkrRequest.NewLeader;
                        goalKeyHistoryRepo.Update(goalKeyHistory);
                        await UnitOfWorkAsync.SaveChangesAsync();
                    }
                    result = true;
                }
            }

            // Impersonate Audit Log            
            if (identity.IsImpersonatedUser)
            {
                string goalObjectvesDetailsJson = JsonConvert.SerializeObject(allGoalObjectiveDetails);
                string teamLeaderRequestJson = JsonConvert.SerializeObject(teamLeaderOkrRequest);
                AuditLogRequest auditLogRequest = new AuditLogRequest
                {
                    ActivityName = Constants.ChangeTeamLeader,
                    ActivityDescription = "Team Leader Changed with Details - " + teamLeaderRequestJson,
                    TransactionId = 0,
                    ActivityPreviousData = goalObjectvesDetailsJson
                };
                await commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
            }


            return result;
        }

        public bool IsTeamObjectiveImported(long goalObjectiveId, long empId, long teamId)
        {
            int goalObjectiveDetail = goalObjectiveRepo.GetQueryable().Count(x => x.ImportedType == 1 && x.ImportedId == goalObjectiveId && x.EmployeeId == empId && x.IsActive);
            return (goalObjectiveDetail != 0);
        }

        public GoalObjective GetTeamGoalObjectiveByImportedId(long importedId, long empId, long teamId)
        {
            return goalObjectiveRepo.GetQueryable()
                .FirstOrDefault(x => x.ImportedType == 1
                && x.ImportedId == importedId && x.EmployeeId == empId && x.IsActive);
        }

        public async Task<ObjectiveDetailsResponse> GetObjectiveDetailsAsync(long goalObjectiveId,
            int goalType, UserIdentity identity, string jwtToken)
        {
            ObjectiveDetailsResponse objectiveDetailsResponse = new ObjectiveDetailsResponse();
            GoalObjective goalObjective = await goalObjectiveRepo.GetQueryable().FirstOrDefaultAsync(x => x.GoalObjectiveId == goalObjectiveId && x.IsActive);
            if (goalObjective != null)
            {
                TeamCycleDetails quarterDetails = await _teamCycleDetailsRepo.GetQueryable().FirstOrDefaultAsync(x => x.TeamCycleDetailId == goalObjective.ObjectiveCycleId && x.IsActive);
                if (quarterDetails == null) return objectiveDetailsResponse;
                {
                    int objProgressId = commonService.GetProgressIdWithFormula(goalObjective.EndDate, Convert.ToDateTime(quarterDetails?.CycleStartDate), Convert.ToDateTime(quarterDetails?.CycleEndDate), goalObjective.Score, quarterDetails.CycleId);
                    objectiveDetailsResponse.GoalObjectiveId = goalObjective.GoalObjectiveId;
                    objectiveDetailsResponse.ObjectiveName = goalObjective.ObjectiveName;
                    objectiveDetailsResponse.Score = commonService.KeyScore(goalObjective.Score);
                    objectiveDetailsResponse.Progress = objProgressId;

                    List<KrDetailsResponse> keyDetails = new List<KrDetailsResponse>();
                    List<GoalKey> goalKey = await goalKeyRepo.GetQueryable().Where(x => x.GoalObjectiveId == goalObjectiveId && (x.IsActive ?? true) && x.GoalStatusId != (int)GoalStatus.Archived).ToListAsync();
                    foreach (GoalKey key in goalKey)
                    {
                        int keyProgressId = commonService.GetProgressIdWithFormula(key.DueDate, Convert.ToDateTime(quarterDetails?.CycleStartDate), Convert.ToDateTime(quarterDetails?.CycleEndDate), key.Score, quarterDetails.CycleId);
                        keyDetails.Add(new KrDetailsResponse
                        {
                            GoalKeyId = key.GoalKeyId,
                            KeyDescription = key.KeyDescription,
                            Score = commonService.KeyScore(key.Score),
                            Progress = keyProgressId
                        });
                    }
                    objectiveDetailsResponse.KeyDetails = keyDetails;
                }
            }
            return objectiveDetailsResponse;
        }

        public async Task<bool> IsAnyTeamOkr(long teamId)
        {
            GoalObjective isAnyOkr = await goalObjectiveRepo.GetQueryable().FirstOrDefaultAsync(x => x.TeamId == teamId && x.IsActive && x.GoalStatusId != (int)GoalStatus.Draft);
            return (isAnyOkr != null);
        }

        public async Task<List<CheckInKeyResultResponse>> GetCheckInKeyResult(long empId)
        {
            List<CheckInKeyResultResponse> checkInKeyResult = new List<CheckInKeyResultResponse>();
            Teams parentOrg = await _teamsRepo.FirstOrDefaultAsync(x => x.ParentId == 0 && x.IsActive);
            List<TeamCycleDetails> currentCycle = await _teamCycleDetailsRepo.GetQueryable().OrderBy(x => x.TeamCycleDetailId)
                .Where(x => x.TeamId == parentOrg.TeamId && x.IsActive).ToListAsync();
            TeamCycleDetails teamcycleDetails = currentCycle.FirstOrDefault(x =>
                    x.CycleStartDate.Date <= DateTime.UtcNow.Date && x.CycleEndDate.Date >= DateTime.UtcNow.Date);
            CycleSymbols cycleSymbols = await _cycleSymbolsRepo.FirstOrDefaultAsync(x => x.CycleId == teamcycleDetails.CycleId && x.CycleSymbolId == teamcycleDetails.CycleSymbolId);
            List<GoalKey> allkeyResults = await goalKeyRepo.GetQueryable().Where(x =>
            x.CycleId == teamcycleDetails.TeamCycleDetailId && x.IsActive == true && x.EmployeeId == empId).ToListAsync();
            List<Teams> teams = await _teamsRepo.GetQueryable().Where(x => x.IsActive && allkeyResults.Select(x => x.TeamId).Contains(x.TeamId)).ToListAsync();
            checkInKeyResult.AddRange(from key in allkeyResults
                                      let teamDetails = teams.FirstOrDefault(x => x.TeamId == key.TeamId && x.IsActive)
                                      select new CheckInKeyResultResponse
                                      {
                                          GoalKeyId = key.GoalKeyId,
                                          KeyDescription = key.KeyDescription,
                                          TeamName = teamDetails == null ? "" : teamDetails.TeamName,
                                          TeamLogo = teamDetails == null ? "" : teamDetails.LogoImagePath,
                                          ColorCode = teamDetails == null ? "" : teamDetails.Colorcode,
                                          BackGroundColorCode = teamDetails == null ? "" : teamDetails.BackGroundColorCode,
                                          DueCycle = Convert.ToDateTime(key.DueDate).ToString("dd MMM") + " " + "(" + cycleSymbols.SymbolName + ")",
                                          ParentTeamDetail = key.ImportedId > 0 ? commonService.ParentTeamDetailsImportOkr((int)GoalType.GoalKey, key.ImportedId ?? 0, teams, key.TeamId ?? 0, allkeyResults, new List<GoalObjective>()) : null,
                                      });
            return checkInKeyResult;
        }

        public async Task<bool> ResetOkrType(long goalObjectiveId, int teamId, UserIdentity userIdentity)
        {
            bool resultOutput = false;
            GoalObjective getGoalObjective = goalObjectiveRepo.GetQueryable().AsTracking().FirstOrDefault(x => x.GoalObjectiveId == goalObjectiveId && x.IsActive);
            if (getGoalObjective != null)
            {
                getGoalObjective.GoalTypeId = teamId == 0 ? (int)GoalTypeId.Individual : Constants.Zero;
                getGoalObjective.TeamId = teamId;
                getGoalObjective.UpdatedBy = userIdentity.EmployeeId;
                getGoalObjective.UpdatedOn = DateTime.UtcNow;
                await UpdateObjectiveAsync(getGoalObjective);
            }
            GoalKey getKr = goalKeyRepo.GetQueryable().FirstOrDefault(x => x.GoalObjectiveId == goalObjectiveId && (x.IsActive ?? true));
            if (getKr != null)
            {
                getKr.TeamId = teamId;
                getKr.UpdatedBy = userIdentity.EmployeeId;
                getKr.UpdatedOn = DateTime.UtcNow;
                await UpdateKeyResults(getKr);
            }

            resultOutput = true;
            return resultOutput;
        }

        public async Task<long> AddObjective(AddObjRequest addObjRequest, long loginEmpId)
        {

            GoalObjective goalObjective = new GoalObjective
            {
                Progress = (int)ProgressMaster.NotStarted,
                Sequence = (int)GoalRequest.Sequence,
                CreatedBy = loginEmpId,
                CreatedOn = DateTime.UtcNow,
                EmployeeId = loginEmpId,
                Owner = loginEmpId,
                EndDate = addObjRequest.EndDate,
                StartDate = addObjRequest.StartDate,
                ObjectiveCycleId = addObjRequest.ObjectiveCycleId,
                ObjectiveName = addObjRequest.ObjectiveName,
                Year = addObjRequest.Year,
                GoalStatusId = (int)GoalStatus.Draft,
                GoalTypeId = (int)GoalTypeId.Individual
            };

            GoalObjective data = await InsertObjective(goalObjective);


            // Call signalR to broadcast the Contributor details
            if (data.GoalObjectiveId > 0 && data.EmployeeId > 0)
            {
                SignalrRequestModel signalrRequestModel = new SignalrRequestModel()
                {
                    EmployeeId = data.EmployeeId,
                    BroadcastTopic = Constants.TopicAddContributor
                };
                await commonService.CallSignalRFunctionForContributors(signalrRequestModel);
            }
            return data.GoalObjectiveId;

        }

        public async Task<KrResponse> AddKr(AddKrRequest addKrRequest, long loginEmpId)
        {
            KrResponse krResponse = new KrResponse();
            long objId = addKrRequest.ObjectiveId;
            if (objId == 0)
            {
                GoalObjective goalObjective = new GoalObjective
                {
                    Progress = (int)ProgressMaster.NotStarted,
                    Sequence = (int)GoalRequest.Sequence,
                    CreatedBy = loginEmpId,
                    CreatedOn = DateTime.UtcNow,
                    EmployeeId = loginEmpId,
                    Owner = loginEmpId,
                    EndDate = addKrRequest.DueDate,
                    StartDate = addKrRequest.StartDate,
                    ObjectiveCycleId = addKrRequest.CycleId,
                    ObjectiveName = addKrRequest.ObjectiveName,
                    Year = addKrRequest.Year,
                    GoalStatusId = (int)GoalStatus.Draft,
                    GoalTypeId = (int)GoalTypeId.Individual
                };

                GoalObjective objective = await InsertObjective(goalObjective);
                objId = objective.GoalObjectiveId;
            }
            GoalKey kr = new GoalKey
            {
                Progress = (int)ProgressMaster.NotStarted,
                CreatedBy = loginEmpId,
                CreatedOn = DateTime.UtcNow,
                EmployeeId = loginEmpId,
                Owner = loginEmpId,
                DueDate = addKrRequest.DueDate,
                StartDate = addKrRequest.StartDate,
                CycleId = addKrRequest.CycleId,
                GoalObjectiveId = objId,
                GoalStatusId = (int)GoalStatus.Draft,
                KrStatusId = (int)KrStatus.Accepted,
                KeyDescription = addKrRequest.KrName
            };

            GoalKey data = await InsertKeyResults(kr);
            krResponse.GoalKeyId = data.GoalKeyId;
            krResponse.GoalObjectiveId = objId;


            // Call signalR to broadcast the Contributor details
            if (data.GoalKeyId > 0 && data.EmployeeId > 0)
            {
                SignalrRequestModel signalrRequestModel = new SignalrRequestModel()
                {
                    EmployeeId = data.EmployeeId,
                    BroadcastTopic = Constants.TopicAddContributor
                };
                await commonService.CallSignalRFunctionForContributors(signalrRequestModel);
            }

            return krResponse;

        }
        public async Task<RecommendationFilterResponse> RecommendationFilter(long loginEmployeeId, int searchType)
        {

            List<SoDetailsRecommendation> soDetails = new List<SoDetailsRecommendation>();
            RecommendationFilterResponse response = new RecommendationFilterResponse();
            response.IsSoVisible = await strategicObjective.IsSoVisible(loginEmployeeId);

            List<TimeframeResponse> currentTimeFrame = await commonService.GetAllTimeframe();
            long currentTimeframeId = currentTimeFrame.Count == 0 ? 0 : currentTimeFrame.FirstOrDefault(x => x.IsSelectedTimeFrame).SoTimeframeId;
            List<SoDetails> getAllSoDetails = await _soDetailsRepo.GetQueryable().Where(x => x.SoTimeframeId == currentTimeframeId && x.IsActive).ToListAsync();

            Employees loginemployee = _employeeRepo.GetQueryable().FirstOrDefault(x => x.EmployeeId == loginEmployeeId);
            Teams parentTeamDetails = _teamsRepo.GetQueryable().FirstOrDefault(x => x.IsActive == true && x.ParentId == 0);
            response.Designation = loginemployee == null ? "" : loginemployee.Designation;
            response.Department = loginemployee == null ? "" : loginemployee.Department;
            response.soDetails = await GetSoDetailsForRecommendation(getAllSoDetails, "");

            response.Industry = parentTeamDetails == null ? "" : parentTeamDetails.IndustryType;


            return response;
        }


        public async Task<List<GoalKey>> DeleteNewOwnerFromContributor(UserIdentity identity,
            long goalObjectiveId, long newOwner, string jwtToken)
        {
            List<GoalKey> goalKeyList = new List<GoalKey>();
            GoalObjective getNewOwnerObjective = goalObjectiveRepo.GetQueryable().AsTracking().FirstOrDefault(x =>
                x.ImportedId == goalObjectiveId && x.EmployeeId == newOwner && x.IsActive);
            if (getNewOwnerObjective != null)
            {
                List<GoalKey> getNewOwnerKey = goalKeyRepo.GetQueryable().AsNoTracking().Where(x =>
                    x.GoalObjectiveId == getNewOwnerObjective.GoalObjectiveId && (x.IsActive ?? true)).ToList();
                foreach (GoalKey key in getNewOwnerKey)
                {
                    GoalKey getSourceKey = goalKeyRepo.GetQueryable().AsTracking()
                        .FirstOrDefault(x => x.GoalKeyId == key.ImportedId && (x.IsActive ?? true));
                    if (getSourceKey != null)
                    {
                        if (key.MetricId == (int)Metrics.Boolean)
                        {
                            getSourceKey.CurrentValue = key.CurrentValue == 0 ? (getSourceKey.CurrentValue + key.CurrentValue) : key.CurrentValue;
                            getSourceKey.Score = key.Score == 0 ? (getSourceKey.Score + key.Score) : key.Score;
                            UpdateKeyResultNonAsync(getSourceKey);
                            await DeleteContributors(identity.EmployeeId, key.GoalKeyId, (int)GoalType.GoalKey, identity, jwtToken);
                        }
                        else
                        {
                            if (getSourceKey.StartValue > getSourceKey.TargetValue)
                            {
                                getSourceKey.CurrentValue = getSourceKey.CurrentValue + getSourceKey.ContributorValue;
                                getSourceKey.ContributorValue = 0.0M;
                                UpdateKeyResultNonAsync(getSourceKey);
                                key.IsActive = false;
                                UpdateKeyResultNonAsync(key);

                                int count = goalKeyRepo.GetQueryable().Count(x => x.GoalObjectiveId == key.GoalObjectiveId && (x.IsActive ?? true) && x.EmployeeId == key.EmployeeId);
                                if (count == 0)
                                {
                                    GoalObjective objective = goalObjectiveRepo.GetQueryable().AsTracking().FirstOrDefault(x => x.GoalObjectiveId == key.GoalObjectiveId && x.IsActive);
                                    if (objective != null)
                                    {
                                        objective.IsActive = false;
                                        await UpdateObjectiveAsync(objective);
                                    }
                                }
                            }
                            else
                            {
                                getSourceKey.CurrentValue = getSourceKey.CurrentValue + key.CurrentValue;
                                UpdateKeyResultNonAsync(getSourceKey);
                                await DeleteContributors(identity.EmployeeId, key.GoalKeyId, (int)GoalType.GoalKey, identity, jwtToken);
                            }
                        }

                        goalKeyList.Add(getSourceKey);
                    }
                }
            }
            else
                goalKeyList = goalKeyRepo.GetQueryable().AsNoTracking().Where(x => x.GoalObjectiveId == goalObjectiveId && (x.IsActive ?? true)).ToList();

            return goalKeyList;
        }

        public async Task UpdateOwnerInKeyContributor(UserIdentity identity, long goalKeyId, long newOwner)
        {
            List<GoalKey> getKeyContributor = await goalKeyRepo.GetQueryable().Where(x => x.ImportedId == goalKeyId && (x.IsActive ?? true)).ToListAsync();
            foreach (GoalKey key in getKeyContributor)
            {
                key.Owner = newOwner;
                key.UpdatedBy = identity.EmployeeId;
                key.UpdatedOn = DateTime.UtcNow;
                await UpdateKeyResults(key);
            }
        }

        public async Task<List<AlignKeyResponse>> SeparationAlignKeyResponse_AlignObjective
            (long goalId, List<UserResponse> allEmployee, UserIdentity loginUser)
        {
            List<AlignKeyResponse> alignKeyResponses = new List<AlignKeyResponse>();
            List<GoalKey> keyDetail = GetGoalKey(goalId);
            foreach (GoalKey key in keyDetail)
            {
                alignKeyResponses.Add(new AlignKeyResponse
                {
                    GoalKeyId = key.GoalKeyId,
                    DueDate = key.DueDate,
                    Score = key.Score,
                    Source = key.Source,
                    ImportedType = key.ImportedType ?? 0,
                    ImportedId = key.ImportedId ?? 0,
                    KeyDescription = key.KeyDescription,
                    Contributors = await commonService.GetContributorAsync((int)GoalType.GoalKey, key.GoalKeyId, allEmployee),
                    IsKeyDisabled = commonService.GetGoalKeySource(loginUser.EmployeeId, key.Source == 0 ? key.GoalKeyId : key.Source, false).Result.IsAligned,
                    MetricId = key.MetricId ?? 0,
                    CurrencyId = key.CurrencyId ?? 0,
                    CurrentValue = key.CurrentValue ?? 0,
                    CurrencyCode = key.CurrencyCode,
                    TargetValue = key.TargetValue ?? 0,
                    AssignmentTypeId = key.AssignmentTypeId ?? 0,
                    KrStatusId = key.KrStatusId ?? 0,
                    GoalStatusId = key.GoalStatusId ?? 0,
                    ContributorValue = key.ContributorValue ?? 0
                });
            }
            return alignKeyResponses;
        }

        public async Task SeparationAddObjForContributor_InsertGoalObjective
            (List<ContributorDetails> contributorDetails, GoalObjective goalObjective,
            UserIdentity loginUser, string jwtToken, List<GoalObjective> ObjectiveImported)
        {
            List<long> employeeIds = contributorDetails.Select(x => x.EmployeeId).ToList();
            List<GoalObjective> objImport = goalObjectiveRepo.GetQueryable().Where(x => x.ImportedId == goalObjective.GoalObjectiveId && employeeIds.Contains(x.EmployeeId)).ToList();
            foreach (ContributorDetails item in contributorDetails)
            {
                if (item.AssignmentTypeId == 2)
                {
                    if (goalObjective.EmployeeId != item.EmployeeId)
                    {
                        bool isObjectiveImported = objImport.Any(x => x.ImportedId == goalObjective.GoalObjectiveId && x.EmployeeId == item.EmployeeId);
                        if (!isObjectiveImported)
                            await InsertGoal(goalObjective, item, loginUser, item.EmployeeId, jwtToken);
                    }

                }
            }
        }

        public async Task<GoalObjective> InsertGoal(GoalObjective goalObjective,
            ContributorDetails contributorDetails, UserIdentity loginEmpId, long contributorEmpId, string jwtToken)
        {

            GoalObjective goalObjectives = new GoalObjective
            {
                Year = contributorDetails.Year,
                ObjectiveCycleId = contributorDetails.CycleId,
                ObjectiveName = contributorDetails.ObjectiveName ?? goalObjective.ObjectiveName,
                StartDate = goalObjective.StartDate,
                EndDate = goalObjective.EndDate,
                ImportedId = goalObjective.GoalObjectiveId,
                ImportedType = (int)GoalRequest.ImportedType,
                Source = goalObjective.Source == 0 ? goalObjective.GoalObjectiveId : goalObjective.Source,
                CreatedBy = loginEmpId.EmployeeId,
                Score = 0,
                Progress = (int)ProgressMaster.NotStarted,
                EmployeeId = contributorEmpId,
                Sequence = (int)GoalRequest.Sequence,
                GoalStatusId = goalObjective.GoalStatusId,
                GoalTypeId = goalObjective.GoalTypeId,
                Owner = goalObjective.Owner,
                GoalNatureId = goalObjective.GoalNatureId

            };
            await InsertObjective(goalObjectives);
            return goalObjectives;
        }

        public async Task SeparationAddKeyForContributor_InsertGoalObjective
            (List<ContributorDetails> contributorDetails, GoalObjective goalObjective,
            GoalKey goalKey, UserIdentity loginUser, string jwtToken)
        {
            List<GoalObjective> contributorGoals = goalObjectiveRepo.GetQueryable().Where(x => x.ImportedType == 1 && x.ImportedId == goalObjective.GoalObjectiveId && x.IsActive).ToList();
            List<ContributorGoalKeyMapping> lstContributorGoalKeyMapping = new List<ContributorGoalKeyMapping>();
            List<GoalKey> lstGoalKeys = new List<GoalKey>();
            foreach (ContributorDetails item in contributorDetails)
            {
                if (goalKey.EmployeeId == item.EmployeeId)
                {
                    goalKey.OwnStartValue = item.StartValue;
                    goalKey.OwnTargetValue = item.TargetValue;
                    await UpdateKeyResults(goalKey);
                    await UnitOfWorkAsync.SaveChangesAsync();
                    KrValueUpdate updateKrValue = new KrValueUpdate
                    {
                        GoalKeyId = goalKey.GoalKeyId,
                        CurrentValue = goalKey.CurrentValue ?? 0,
                        Year = goalObjective.Year,
                        ConfidenceId = goalKey.IsGroupTarget ? goalKey.ConfidenceId : (int)ConfidenceName.NotSet
                    };
                    await progressBarCalculationService.UpdateKrValue(updateKrValue, loginUser, jwtToken, goalKey);
                }
                else
                {
                    GoalObjective contributorGoalDetails = contributorGoals.FirstOrDefault(x => x.EmployeeId == item.EmployeeId);
                    GoalKey goalKeys = new GoalKey
                    {
                        StartDate = item.StartDate < goalKey.StartDate ? DateTime.Now : item.StartDate,
                        DueDate = item.DueDate > goalKey.DueDate ? goalKey.DueDate : item.DueDate,
                        GoalObjectiveId = item.AssignmentTypeId == 2 && contributorGoalDetails != null ? contributorGoalDetails.GoalObjectiveId : 0,
                        KeyDescription = item.KeyResult,
                        CreatedBy = loginUser.EmployeeId,
                        Score = 0,
                        ImportedType = (int)GoalRequest.KeyImportedType,
                        EmployeeId = item.EmployeeId,
                        ImportedId = goalKey.GoalKeyId,
                        CycleId = item.CycleId,
                        Source = goalKey.ImportedId == 0 ? goalKey.GoalKeyId : goalKey.Source,
                        Progress = (int)ProgressMaster.NotStarted,
                        MetricId = goalKey.MetricId,
                        CurrencyId = goalKey.CurrencyId,
                        CurrentValue = item.StartValue,
                        TargetValue = goalKey.MetricId == (int)Metrics.Boolean || goalKey.MetricId == (int)Metrics.NoUnits ? Constants.DefaultTargetValue : item.TargetValue,
                        AssignmentTypeId = item.AssignmentTypeId,
                        KrStatusId = (int)KrStatus.Accepted,
                        GoalStatusId = goalObjective.GoalStatusId,
                        StartValue = item.StartValue,
                        Owner = goalKey.Owner,
                        WeightId = goalKey.WeightId,
                        OwnStartValue = item.StartValue,
                        OwnTargetValue = item.TargetValue,
                        IsGroupTarget = item.IsGroupTarget,
                        ConfidenceId = goalKey.IsGroupTarget ? goalKey.ConfidenceId : (int)ConfidenceName.NotSet

                    };
                    await InsertKeyResults(goalKeys);
                    KrValueUpdate updateKrValue = new KrValueUpdate
                    {
                        GoalKeyId = goalKeys.GoalKeyId,
                        CurrentValue = goalKeys.CurrentValue ?? 0,
                        Year = goalObjective.Year,
                        ConfidenceId = goalKey.IsGroupTarget ? goalKey.ConfidenceId : (int)ConfidenceName.NotSet
                    };
                    //  await progressBarCalculationService.UpdateKrValue(updateKrValue, loginUser, jwtToken, goalKeys);
                    ContributorGoalKeyMapping ContribuGoalKey = new ContributorGoalKeyMapping { GoalKeyId = goalKey.GoalKeyId, ContributorEmployeeId = item.EmployeeId, ContributorGoalKeyId = goalKeys.GoalKeyId, GoalStatusId = goalKeys.GoalStatusId ?? 0 };
                    if (ContribuGoalKey.GoalStatusId == (int)GoalStatus.Public)
                        lstContributorGoalKeyMapping.Add(ContribuGoalKey);

                    lstGoalKeys.Add(goalKeys);
                }

            }
            await UnitOfWorkAsync.SaveChangesAsync();
            if (lstContributorGoalKeyMapping.Count > 0)
            {
                List<long> dataKeys = lstContributorGoalKeyMapping.Select(x => x.GoalKeyId).ToList();
                List<GoalKey> keyAlldetails = goalKeyRepo.GetQueryable().Where(x => dataKeys.Contains(x.GoalKeyId) && (x.IsActive ?? true)).ToList();
                bool isGroupTarget = keyAlldetails.Any(x => x.IsGroupTarget);
                List<long> goalObjectiveId = keyAlldetails.Select(x => x.GoalObjectiveId).ToList();
                List<GoalObjective> objectiveDetails = goalObjectiveRepo.GetQueryable().Where(x => goalObjectiveId.Contains(x.GoalObjectiveId) && x.IsActive).ToList();
                if (!isGroupTarget)
                    await notificationService.KeyContributorsNotifications2(jwtToken, loginUser.EmployeeId, lstContributorGoalKeyMapping, lstGoalKeys, keyAlldetails, objectiveDetails).ConfigureAwait(false);
                else if (isGroupTarget)
                    await notificationService.GroupTargetNotifications(jwtToken, loginUser.EmployeeId, lstContributorGoalKeyMapping, lstGoalKeys, keyAlldetails, objectiveDetails).ConfigureAwait(false);
            }

        }

        public async Task<bool> DeleteScoreAndContributorDownwards(long goalKeyId,
            DateTime cycleStartDate, DateTime cycleEndDate, long cycleDurationId, UserIdentity userIdentity, bool IsResetCall = false)
        {
            ////Get all GoalKeys downward the tree
            List<CteResponse> tempGoalKeyNuList = IsResetCall ? GetSubCascading(goalKeyId).Where(x => x.GoalKeyId != goalKeyId).ToList() : GetSubCascading(goalKeyId);

            ////Get Only GoalKeyId from tempGoalKeyNuList for using filter
            List<long> goalKeyIdList = new List<long>();

            ////Get Only GoalObjectiveId from tempGoalKeyNuList for using filter
            List<long> goalObjectiveIdList = new List<long>();

            foreach (CteResponse item in tempGoalKeyNuList)
            {
                goalKeyIdList.Add(item.GoalKeyId);
                if (item.GoalObjectiveId != 0)
                    goalObjectiveIdList.Add(item.GoalObjectiveId);
            }

            //// Delete all task of deleted KR
            await DeleteAllKrTaskAtTheTimeOfKrDelet(goalKeyIdList, userIdentity).ConfigureAwait(false);

            ////update the status of GoalKeys downward the tree as inactive
            List<GoalKey> goalKeyRecords = await goalKeyRepo.GetQueryable().AsTracking()
                .Where(x => goalKeyIdList.Contains(x.GoalKeyId)).ToListAsync();
            if (goalKeyRecords.Count > 0)
            {
                goalKeyRecords.ForEach(a =>
                {
                    a.IsActive = false;
                    a.UpdatedBy = userIdentity.EmployeeId;
                    a.UpdatedOn = DateTime.UtcNow;
                    goalKeyRepo.Update(a);

                });
                UnitOfWorkAsync.SaveChanges();
            }

            List<GoalScore> tempGoalObjectiveNu = new List<GoalScore>();

            if (goalObjectiveIdList.Count > 0)
            {
                ////get updated score for GoalObjectives due to deleted GoalKeys
                List<GoalScore> goalObjectiveScore = (from gob in goalObjectiveRepo.GetQueryable()
                                                      join goalKey in goalKeyRepo.GetQueryable().Where(x => (x.IsActive ?? true))
                                                      on gob.GoalObjectiveId equals goalKey.GoalObjectiveId
                                                      into orderTemp
                                                      from ord in orderTemp.DefaultIfEmpty()
                                                      where goalObjectiveIdList.Contains(ord.GoalObjectiveId)
                                                      select new GoalScore
                                                      {
                                                          GoalObjectiveId = ord.GoalObjectiveId,
                                                          Score = ord.Score
                                                      }).ToList();

                tempGoalObjectiveNu = (from ab in goalObjectiveScore
                                       group ab by new { ab.GoalObjectiveId } into summary
                                       select new GoalScore
                                       {
                                           GoalObjectiveId = summary.Key.GoalObjectiveId,
                                           Score = summary.Average(m => m == null ? 0 : m.Score)
                                       }).ToList();
            }

            ////Get Only GoalObjectiveId from temp_GoalObjective_NU_list for using filter
            List<long> tempGoalObjectiveIdNuList = new List<long>();
            if (tempGoalObjectiveNu.Count > 0)
            {
                foreach (GoalScore item in tempGoalObjectiveNu)
                {
                    tempGoalObjectiveIdNuList.Add(item.GoalObjectiveId);
                }

                ////update the score and progress on GoalObjectives                        
                foreach (GoalScore item in tempGoalObjectiveNu)
                {
                    GoalObjective goalDetails = goalObjectiveRepo.GetQueryable().AsTracking().FirstOrDefault(x => x.GoalObjectiveId == item.GoalObjectiveId);
                    if (goalDetails != null)
                    {
                        int sourceProgress = commonService.GetProgressIdWithFormula(goalDetails.EndDate, cycleStartDate, cycleEndDate, item.Score, cycleDurationId);
                        goalDetails.Progress = sourceProgress;
                        goalDetails.Score = item.Score;
                        goalDetails.UpdatedBy = userIdentity.EmployeeId;
                        goalDetails.UpdatedOn = DateTime.UtcNow;
                        goalObjectiveRepo.Update(goalDetails);
                    }
                }

                UnitOfWorkAsync.SaveChanges();

                ////Delete Objectives not containing any active KR
                foreach (long item in tempGoalObjectiveIdNuList)
                {
                    List<GoalKey> objKey = goalKeyRepo.GetQueryable().Where(x => x.GoalObjectiveId == item && (x.IsActive ?? true)).ToList();
                    int keyCount = objKey.Count;
                    bool isAnyImportedKey = objKey.Any(x => x.ImportedId > 0);
                    List<GoalObjective> goalObjectiveRecords = goalObjectiveRepo.GetQueryable().AsTracking().Where(x => x.GoalObjectiveId == item && x.IsActive).ToList();
                    if (keyCount == 0)
                    {
                        goalObjectiveRecords.ForEach(a =>
                        {
                            a.IsActive = false;
                            a.UpdatedBy = userIdentity.EmployeeId;
                            a.UpdatedOn = DateTime.UtcNow;
                            goalObjectiveRepo.Update(a);
                        });
                        UnitOfWorkAsync.SaveChanges();
                    }
                    else if (!isAnyImportedKey && goalObjectiveRecords.FirstOrDefault().ImportedId > 0 && !IsResetCall)
                    {
                        GoalObjective obj = goalObjectiveRecords.FirstOrDefault();
                        bool isAnyTeamKR = objKey.Any(x => x.TeamId > 0);
                        if (!isAnyTeamKR)
                        {
                            obj.TeamId = 0;
                            obj.GoalTypeId = (int)GoalTypeId.Individual;
                        }

                        obj.ImportedId = 0;
                        obj.ImportedType = 0;
                        obj.UpdatedBy = userIdentity.EmployeeId;
                        obj.UpdatedOn = DateTime.UtcNow;
                        goalObjectiveRepo.Update(obj);
                        UnitOfWorkAsync.SaveChanges();
                    }
                }
            }

            List<long> goalKeyObjectiveIds = goalKeyRepo.GetQueryable().AsNoTracking().Where(x => (x.IsActive ?? true) && x.CycleId == cycleDurationId).Select(x => x.GoalObjectiveId).Distinct().ToList();
            List<GoalObjective> final = (from gob in goalObjectiveRepo.GetQueryable()
                                         where !goalKeyObjectiveIds.Contains(gob.GoalObjectiveId) &&
                                               gob.GoalStatusId == (int)GoalStatus.Public && gob.ObjectiveCycleId == cycleDurationId && gob.IsActive
                                         select gob).AsTracking().ToList();

            if (final.Count > 0)
            {
                foreach (GoalObjective finalList in final)
                {
                    finalList.IsActive = false;
                    goalObjectiveRepo.Update(finalList);
                }
                UnitOfWorkAsync.SaveChanges();
            }
            await DeleteOkrSoGoalMapping(userIdentity).ConfigureAwait(false);
            return true;
        }

        public async Task<List<DueDateResponse>> UpdateOkrDueDate(UpdateDueDateRequest updateDueDateRequest,
            UserIdentity userIdentity, string jwtToken, bool IsNotifications, GoalObjective goalObjective,
            List<GoalKey> goalKeys, bool isAlignment, List<long> contributorId)
        {
            List<DueDateResponse> dueDates = new List<DueDateResponse>();

            if (updateDueDateRequest.GoalType == Constants.GoalObjectiveType)
            {
                if (goalObjective != null)
                {
                    string goalKeysJson = JsonConvert.SerializeObject(goalKeys);
                    string goalObjectiveJson = JsonConvert.SerializeObject(goalObjective);

                    if (isAlignment)
                    {
                        /// Source Objective & KR update
                        DueDateResponse dueDateResponse = new DueDateResponse();
                        goalObjective.EndDate = updateDueDateRequest.EndDate;
                        goalObjective.UpdatedOn = DateTime.UtcNow;
                        goalObjective.UpdatedBy = userIdentity.EmployeeId;
                        goalObjective.StartDate = updateDueDateRequest.StartDate;

                        //update score to 0 when cycle change
                        if (goalObjective.ObjectiveCycleId != updateDueDateRequest.ObjectiveCycleId)
                            goalObjective.Score = 0;

                        goalObjective.ObjectiveCycleId = updateDueDateRequest.ObjectiveCycleId;
                        goalObjective.Year = updateDueDateRequest.Year;

                        //update goalobjective
                        goalObjectiveRepo.Update(goalObjective);
                        UnitOfWorkAsync.SaveChanges();

                        dueDateResponse.DueDate = goalObjective.EndDate;
                        dueDateResponse.OkrId = updateDueDateRequest.GoalId;
                        dueDateResponse.EmployeeId = goalObjective.EmployeeId;

                        foreach (GoalKey keys in goalKeys)
                        {
                            keys.DueDate = updateDueDateRequest.EndDate;
                            keys.StartDate = updateDueDateRequest.StartDate;

                            //update score to 0 when cycle change
                            if (keys.CycleId != updateDueDateRequest.ObjectiveCycleId)
                            {

                                keys.Score = 0;
                                keys.CurrentValue = 0;
                                keys.ContributorValue = 0;
                                keys.ConfidenceId = Constants.DefaultConfidenceId;
                                keys.WeightId = Constants.DefaultWeightId;
                            }
                            keys.CycleId = updateDueDateRequest.ObjectiveCycleId;
                            keys.UpdatedOn = DateTime.UtcNow;
                            keys.UpdatedBy = userIdentity.EmployeeId;
                            dueDateResponse.KrId.Add(keys.GoalKeyId);

                            goalKeyRepo.Update(keys);

                            //insert record in Confidence Audit
                            ConfidenceAuditRequest confidenceAuditRequest = new ConfidenceAuditRequest()
                            {
                                GoalKeyId = keys.GoalKeyId,
                                ImportedId = keys.ImportedId ?? 0,
                                EmployeeId = keys.EmployeeId.GetValueOrDefault(),
                                ConfidenceId = keys.ConfidenceId,
                                CycleId = keys.CycleId ?? 0
                            };
                            await _confidenceService.Audit(confidenceAuditRequest, userIdentity).ConfigureAwait(false);
                        }

                        //update goalkey
                        UnitOfWorkAsync.SaveChanges();
                        dueDates.Add(dueDateResponse);
                    }

                    /// With Parent OKR Update of contributor
                    List<AllLevelObjectiveResponse> allLevelObjContributors = new List<AllLevelObjectiveResponse>();
                    allLevelObjContributors = commonService.GetObjectiveSubCascading(updateDueDateRequest.GoalId).Where(x => x.GoalId != updateDueDateRequest.GoalId && x.GoalId > 0).ToList();

                    if (!isAlignment)
                    {
                        foreach (long item in contributorId)
                        {
                            AllLevelObjectiveResponse list = allLevelObjContributors.FirstOrDefault(x => x.EmployeeId == item);
                            if (list != null)
                            {
                                DueDateResponse due = new DueDateResponse
                                {
                                    DueDate = list.EndDate,
                                    OkrId = list.GoalId,
                                    EmployeeId = list.EmployeeId
                                };
                                dueDates.Add(due);
                            }
                            allLevelObjContributors.RemoveAll(x => x.EmployeeId == item);
                        }
                    }

                    if (allLevelObjContributors.Count > 0)
                    {
                        List<GoalObjective> objcontri = allLevelObjContributors
                        .Select(x => new GoalObjective()
                        {
                            GoalObjectiveId = x.GoalId,
                            EmployeeId = x.EmployeeId,
                            StartDate = x.StartDate,
                            EndDate = x.EndDate,
                            ImportedType = x.ImportedType,
                            IsActive = x.IsActive,
                            ObjectiveCycleId = x.ObjectiveCycleId,
                            CreatedBy = x.CreatedBy,
                            CreatedOn = x.CreatedOn,
                            Year = x.Year,
                            Source = x.Source,
                            Sequence = x.Sequence,
                            GoalStatusId = x.GoalStatusId,
                            GoalTypeId = x.GoalTypeId,
                            TeamId = x.TeamId,
                            IsCoachCreation = x.IsCoachCreation,
                            ImportedId = x.ImportedId,
                            Score = x.Score,
                            ObjectiveName = x.ObjectiveName,
                            ObjectiveDescription = x.ObjectiveDescription,
                            Progress = x.Progress,
                            Owner = x.Owner,
                            LinkedObjectiveId = x.LinkedObjectiveId,
                            UpdatedOn = x.UpdatedOn,
                            UpdatedBy = x.UpdatedBy
                        }).GroupBy(x => x.GoalObjectiveId).Select(x => x.FirstOrDefault()).ToList();

                        List<GoalKey> allKeyResults = await goalKeyRepo.GetQueryable().Where(x => objcontri.ToList().Select(y => y.GoalObjectiveId).Contains(x.GoalObjectiveId)).ToListAsync();

                        foreach (GoalObjective obj in objcontri)
                        {
                            DueDateResponse dateResponse = new DueDateResponse();
                            obj.EndDate = updateDueDateRequest.EndDate;
                            obj.StartDate = updateDueDateRequest.StartDate;
                            obj.UpdatedBy = userIdentity.EmployeeId;
                            obj.UpdatedOn = DateTime.UtcNow;
                            obj.ObjectiveName = goalObjective.ObjectiveName;
                            obj.ObjectiveDescription = goalObjective.ObjectiveDescription;
                            obj.GoalNatureId = goalObjective.GoalNatureId;

                            //update score to 0 when cycle change
                            if (obj.ObjectiveCycleId != updateDueDateRequest.ObjectiveCycleId)
                                obj.Score = 0;

                            obj.ObjectiveCycleId = updateDueDateRequest.ObjectiveCycleId;
                            obj.Year = updateDueDateRequest.Year;

                            //update goal objective
                            goalObjectiveRepo.Update(obj);
                            UnitOfWorkAsync.SaveChanges();
                            await UpdateTaskDate((int)GoalType.GoalObjective, obj.GoalObjectiveId, obj.EndDate).ConfigureAwait(false);
                            dateResponse.OkrId = obj.GoalObjectiveId;
                            dateResponse.DueDate = obj.EndDate;
                            dateResponse.EmployeeId = obj.EmployeeId;

                            List<GoalKey> keyResults = allKeyResults.Where(x => x.GoalObjectiveId == obj.GoalObjectiveId).ToList();
                            if (keyResults != null)
                            {
                                foreach (GoalKey key in keyResults)
                                {
                                    key.DueDate = updateDueDateRequest.EndDate;
                                    key.StartDate = updateDueDateRequest.StartDate;
                                    key.UpdatedOn = DateTime.UtcNow;
                                    key.UpdatedBy = userIdentity.EmployeeId;

                                    //update score to 0 when cycle change
                                    if (key.CycleId != updateDueDateRequest.ObjectiveCycleId)
                                    {
                                        //insert record in Confidence Audit
                                        if (key.ConfidenceId != Constants.DefaultConfidenceId)
                                        {
                                            ConfidenceAuditRequest confidenceAuditRequest = new ConfidenceAuditRequest()
                                            {
                                                GoalKeyId = key.GoalKeyId,
                                                ImportedId = key.ImportedId ?? 0,
                                                EmployeeId = key.EmployeeId.GetValueOrDefault(),
                                                ConfidenceId = key.ConfidenceId,
                                                CycleId = key.CycleId ?? 0
                                            };
                                            await _confidenceService.Audit(confidenceAuditRequest, userIdentity).ConfigureAwait(false);
                                        }

                                        key.Score = 0;
                                        key.CurrentValue = 0;
                                        key.ContributorValue = 0;
                                        key.ConfidenceId = Constants.DefaultConfidenceId;
                                    }
                                    key.CycleId = updateDueDateRequest.ObjectiveCycleId;

                                    //update goalkey
                                    goalKeyRepo.Update(key);
                                    dateResponse.KrId.Add(key.GoalKeyId);
                                    await UpdateTaskDate((int)GoalType.GoalKey, obj.GoalObjectiveId, obj.EndDate).ConfigureAwait(false);
                                }
                            }
                            dueDates.Add(dateResponse);
                        }
                        UnitOfWorkAsync.SaveChanges();
                    }
                    if (IsNotifications && goalObjective.GoalStatusId == (int)GoalStatus.Public)
                    {
                        List<DueDateResponse> notifications = dueDates.GroupBy(x => x.EmployeeId).Select(x => x.FirstOrDefault()).ToList();
                        if (notifications.Count > 0)
                        {
                            await notificationService.UpdateDueDateNotifications(notifications, updateDueDateRequest.GoalType, jwtToken, userIdentity.EmployeeId);

                            // Call signalR to broadcast
                            SignalrRequestModel signalrRequestModel = new SignalrRequestModel()
                            {
                                BroadcastValue = notifications.Select(x => x.EmployeeId).ToList(),
                                BroadcastTopic = Constants.TopicUpdateOKRDueDate
                            };
                            await commonService.CallSignalRFunctionForContributors(signalrRequestModel);
                        }
                    }


                    // Impersonate Audit Log            
                    if (userIdentity.IsImpersonatedUser)
                    {
                        string dueDateChangeRequestJson = JsonConvert.SerializeObject(updateDueDateRequest);
                        AuditLogRequest auditLogRequest = new AuditLogRequest
                        {
                            ActivityName = Constants.EditOKR,
                            ActivityDescription = "Due Date Updated With Details - " + dueDateChangeRequestJson,
                            TransactionId = goalObjective.GoalObjectiveId,
                            ActivityPreviousData = "GoalObjective: " + goalObjectiveJson + " GolKeys : " + goalKeysJson
                        };
                        await commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
                    }
                }
            }
            return dueDates;
        }

        public async Task<List<DueDateResponse>> UpdateKrDueDate(UpdateDueDateRequest updateDueDateRequest,
            UserIdentity userIdentity, string jwtToken, bool IsNotifications, List<long> contributorId,
            bool isAlignment, DateTime startDate, DateTime dueDate)
        {
            List<DueDateResponse> dueDates = new List<DueDateResponse>();
            List<GoalKey> goalKeys = new List<GoalKey>();
            List<GoalKey> updatedGoalKeys = new List<GoalKey>();
            List<KrContributors> allLevelKrContributors = commonService.GetAllLevelKrContributors(updateDueDateRequest.GoalType, updateDueDateRequest.GoalId, userIdentity.EmployeeId);

            if (!isAlignment)
            {
                GoalKey goalKeyDetail = goalKeyRepo.GetQueryable().AsTracking().FirstOrDefault(x => x.GoalKeyId == updateDueDateRequest.GoalId && (x.IsActive ?? true));
                allLevelKrContributors = allLevelKrContributors.Where(x => x.EmployeeId != goalKeyDetail.EmployeeId).ToList();


                foreach (long item in contributorId)
                {
                    allLevelKrContributors.RemoveAll(x => x.EmployeeId == item);
                }
            }

            if (allLevelKrContributors.Count > 0)
            {
                List<GoalKey> contri = allLevelKrContributors.Select(x => new GoalKey()
                {
                    GoalKeyId = x.GoalId,
                    EmployeeId = x.EmployeeId,
                    StartDate = x.StartDate,
                    KeyDescription = x.KeyDescription,
                    Score = x.Score,
                    ImportedType = x.ImportedType,
                    CreatedBy = x.CreatedBy,
                    CreatedOn = x.CreatedOn,
                    Progress = x.Progress,
                    Source = x.Source,
                    MetricId = x.MetricId,
                    AssignmentTypeId = x.AssignmentTypeId,
                    CurrencyId = x.CurrencyId,
                    CurrentValue = x.CurrentValue,
                    TargetValue = x.TargetValue,
                    KrStatusId = x.KrStatusId,
                    CycleId = x.CycleId,
                    CurrencyCode = x.CurrencyCode,
                    GoalStatusId = x.GoalStatusId,
                    ContributorValue = x.ContributorValue,
                    StartValue = x.StartValue,
                    KeyNotes = x.KeyNotes,
                    TeamId = x.TeamId,
                    ImportedId = x.ImportedId,
                    UpdatedOn = x.UpdatedOn,
                    UpdatedBy = x.UpdatedBy,
                    DueDate = x.DueDate,
                    Owner = x.Owner,
                    GoalObjectiveId = x.GoalObjectiveId,
                    WeightId = x.WeightId,
                    ConfidenceId = x.ConfidenceId
                }).GroupBy(x => x.GoalKeyId).Select(x => x.FirstOrDefault()).ToList();

                goalKeys.AddRange(contri);
                foreach (GoalKey contriKeys in contri)
                {
                    DateTime StartDate = contriKeys.StartDate ?? DateTime.UtcNow;
                    DateTime DueDate = contriKeys.DueDate;
                    DueDateResponse due = new DueDateResponse();

                    contriKeys.StartDate = updateDueDateRequest.StartDate;
                    contriKeys.DueDate = updateDueDateRequest.EndDate;

                    //update score to 0 when cycle change
                    if (contriKeys.CycleId != updateDueDateRequest.ObjectiveCycleId)
                    {
                        //insert record in Confidence Audit
                        if (contriKeys.ConfidenceId != Constants.DefaultConfidenceId)
                        {
                            ConfidenceAuditRequest confidenceAuditRequest = new ConfidenceAuditRequest()
                            {
                                GoalKeyId = contriKeys.GoalKeyId,
                                ImportedId = contriKeys.ImportedId ?? 0,
                                EmployeeId = contriKeys.EmployeeId.GetValueOrDefault(),
                                ConfidenceId = contriKeys.ConfidenceId,
                                CycleId = contriKeys.CycleId ?? 0
                            };
                            await _confidenceService.Audit(confidenceAuditRequest, userIdentity).ConfigureAwait(false);
                        }

                        contriKeys.Score = 0;
                        contriKeys.CurrentValue = 0;
                        contriKeys.ContributorValue = 0;
                        contriKeys.ConfidenceId = Constants.DefaultConfidenceId;
                        contriKeys.WeightId = Constants.DefaultWeightId;
                    }

                    contriKeys.CycleId = updateDueDateRequest.ObjectiveCycleId;
                    contriKeys.UpdatedOn = DateTime.UtcNow;
                    contriKeys.UpdatedBy = userIdentity.EmployeeId;

                    //update goalkey                    
                    goalKeyRepo.Update(contriKeys);
                    updatedGoalKeys.Add(contriKeys);

                    if (StartDate.Date != contriKeys.StartDate || DueDate.Date != contriKeys.DueDate)
                    {
                        due.DueDate = contriKeys.DueDate;
                        due.KrId.Add(contriKeys.GoalKeyId);
                        due.EmployeeId = (long)contriKeys.EmployeeId;
                        dueDates.Add(due);
                    }
                    await UpdateTaskDate((int)GoalType.GoalKey, contriKeys.GoalKeyId, contriKeys.DueDate).ConfigureAwait(false);
                }
                UnitOfWorkAsync.SaveChanges();
            }

            if (IsNotifications)
            {
                List<DueDateResponse> notifications = dueDates.GroupBy(x => x.EmployeeId).Select(x => x.FirstOrDefault()).ToList();
                if (notifications.Count > 0)
                {
                    await notificationService.UpdateDueDateNotifications(notifications, updateDueDateRequest.GoalType, jwtToken, userIdentity.EmployeeId);

                    // Call signalR to broadcast
                    SignalrRequestModel signalrRequestModel = new SignalrRequestModel()
                    {
                        BroadcastValue = notifications.Select(x => x.EmployeeId).ToList(),
                        BroadcastTopic = Constants.TopicUpdateKRDueDate
                    };
                    await commonService.CallSignalRFunctionForContributors(signalrRequestModel);
                }
            }

            // Impersonate Audit Log            
            if (userIdentity.IsImpersonatedUser)
            {
                string goalKeysJson = JsonConvert.SerializeObject(goalKeys);
                string goalKeyUpdatedJson = JsonConvert.SerializeObject(updatedGoalKeys);
                AuditLogRequest auditLogRequest = new AuditLogRequest
                {
                    ActivityName = Constants.EditKR,
                    ActivityDescription = "Due Date Updated Details - " + goalKeyUpdatedJson,
                    TransactionId = 0,
                    ActivityPreviousData = goalKeysJson
                };
                await commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
            }

            return dueDates;
        }

        public async Task<long> UpdateTeamOkr(MyGoalsRequest myGoalsRequest, UserIdentity loginUser, string jwtToken)
        {
            int teamCount = 1;
            List<GoalObjective> goalObjectives = new List<GoalObjective>();
            foreach (TeamOkrRequest item in myGoalsRequest.TeamOkrRequests)
            {
                GoalObjective goalObjectiveForOwner = new GoalObjective();
                if (teamCount == 1)
                {
                    goalObjectiveForOwner = GetGoalObjective(myGoalsRequest.GoalObjectiveId);
                    goalObjectives.Add(goalObjectiveForOwner);
                    goalObjectiveForOwner.ObjectiveDescription = myGoalsRequest.ObjectiveDescription;
                    goalObjectiveForOwner.ObjectiveName = myGoalsRequest.ObjectiveName;
                    goalObjectiveForOwner.StartDate = myGoalsRequest.StartDate;
                    goalObjectiveForOwner.EndDate = myGoalsRequest.EndDate;
                    goalObjectiveForOwner.GoalStatusId = myGoalsRequest.GoalStatusId;
                    goalObjectiveForOwner.GoalTypeId = myGoalsRequest.GoalTypeId;
                    goalObjectiveForOwner.UpdatedOn = DateTime.UtcNow;
                    goalObjectiveForOwner.UpdatedBy = loginUser.EmployeeId;
                    goalObjectiveForOwner.TeamId = item.TeamId;
                    goalObjectiveForOwner.Owner = myGoalsRequest.Owner;
                    goalObjectiveForOwner.EmployeeId = (myGoalsRequest.GoalStatusId == (int)GoalStatus.Public && myGoalsRequest.ImportedId == 0)
                        ? myGoalsRequest.Owner : myGoalsRequest.EmployeeId;
                    goalObjectiveForOwner.LinkedObjectiveId = myGoalsRequest.LinkedObjectiveId;
                    goalObjectiveForOwner.IsCoachCreation = myGoalsRequest.IsCoach;
                    goalObjectiveForOwner.GoalNatureId = myGoalsRequest.GoalNatureId;
                    goalObjectiveForOwner.ObjectiveCycleId = myGoalsRequest.ObjectiveCycleId;
                    UpdateObjective(goalObjectiveForOwner);
                    await CreateAndUpdateTeamKr(goalObjectiveForOwner, myGoalsRequest.MyGoalsDetails, loginUser, jwtToken, false);

                }
                else
                {
                    goalObjectiveForOwner = new()
                    {
                        Year = myGoalsRequest.Year,
                        ObjectiveName = myGoalsRequest.ObjectiveName,
                        ObjectiveDescription = myGoalsRequest.ObjectiveDescription,
                        ImportedType = myGoalsRequest.ImportedType,
                        ImportedId = myGoalsRequest.ImportedId,
                        StartDate = myGoalsRequest.StartDate,
                        EndDate = myGoalsRequest.EndDate,
                        Source = myGoalsRequest.Source,
                        Score = myGoalsRequest.Score,
                        GoalNatureId = myGoalsRequest.GoalNatureId,
                        GoalObjectiveId = 0,
                        CreatedBy = loginUser.EmployeeId,
                        Progress = (int)ProgressMaster.NotStarted,
                        Sequence = (int)GoalRequest.Sequence,
                        GoalStatusId = myGoalsRequest.GoalStatusId,
                        GoalTypeId = myGoalsRequest.GoalTypeId,
                        TeamId = item.TeamId,
                        Owner = myGoalsRequest.Owner,
                        EmployeeId = (myGoalsRequest.GoalStatusId == (int)GoalStatus.Public && myGoalsRequest.ImportedId == 0)
                        ? myGoalsRequest.Owner == 0 ? myGoalsRequest.EmployeeId : myGoalsRequest.Owner
                        : myGoalsRequest.EmployeeId,
                        LinkedObjectiveId = myGoalsRequest.LinkedObjectiveId,
                        IsCoachCreation = myGoalsRequest.IsCoach,
                        ObjectiveCycleId = myGoalsRequest.ObjectiveCycleId,
                    };
                    InsertObjectiveNonAsync(goalObjectiveForOwner);
                    await CreateAndUpdateTeamKr(goalObjectiveForOwner, myGoalsRequest.MyGoalsDetails, loginUser, jwtToken, true);
                    if (goalObjectiveForOwner.GoalStatusId == (int)GoalStatus.Public && myGoalsRequest.IsCoach && loginUser.EmployeeId != myGoalsRequest.Owner)
                        await notificationService.CoachPublicOkrNotificationsForTeamLeader(jwtToken, loginUser, goalObjectiveForOwner).ConfigureAwait(false);
                }

                teamCount++;
            }
            // Impersonate Audit Log
            if (loginUser.IsImpersonatedUser)
            {
                string objectiveJson = JsonConvert.SerializeObject(goalObjectives);
                string objectiveUpdatedJson = JsonConvert.SerializeObject(myGoalsRequest);
                AuditLogRequest auditLogRequest = new()
                {
                    ActivityName = Constants.EditOKR,
                    ActivityDescription = "Team Objective Updated With Details: - " + objectiveUpdatedJson,
                    TransactionId = myGoalsRequest.GoalObjectiveId,
                    ActivityPreviousData = "Team Objective : " + objectiveJson
                };
                await commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
            }

            return 1;
        }

        public async Task<long> InsertTeamOkr(MyGoalsRequest myGoalsRequest, UserIdentity loginUser, string jwtToken)
        {
            foreach (TeamOkrRequest item in myGoalsRequest.TeamOkrRequests)
            {
                TeamOkrRequest teamDetail = item;
                GoalObjective goalObjectiveOwner = new()
                {
                    GoalObjectiveId = myGoalsRequest.GoalObjectiveId,
                    Year = myGoalsRequest.Year,
                    ObjectiveName = myGoalsRequest.ObjectiveName,
                    ObjectiveDescription = myGoalsRequest.ObjectiveDescription,
                    ObjectiveCycleId = myGoalsRequest.ObjectiveCycleId,
                    ImportedType = myGoalsRequest.ImportedType,
                    ImportedId = myGoalsRequest.ImportedId,
                    StartDate = myGoalsRequest.StartDate,
                    EndDate = myGoalsRequest.EndDate,
                    Source = myGoalsRequest.Source,
                    Score = myGoalsRequest.Score,
                    CreatedBy = loginUser.EmployeeId,
                    EmployeeId =
                    (myGoalsRequest.GoalStatusId == (int)GoalStatus.Public && myGoalsRequest.ImportedId == 0)
                        ? myGoalsRequest.Owner
                        : myGoalsRequest.EmployeeId,
                    Progress = (int)ProgressMaster.NotStarted,
                    Sequence = (int)GoalRequest.Sequence,
                    GoalStatusId = myGoalsRequest.GoalStatusId,
                    GoalTypeId = myGoalsRequest.GoalTypeId,
                    TeamId = teamDetail.TeamId,
                    Owner = myGoalsRequest.Owner,
                    LinkedObjectiveId = myGoalsRequest.LinkedObjectiveId,
                    IsCoachCreation = myGoalsRequest.GoalStatusId == (int)GoalStatus.Draft && myGoalsRequest.IsCoach,
                    GoalNatureId = myGoalsRequest.GoalNatureId,
                };
                await InsertObjective(goalObjectiveOwner);

                await CreateAndUpdateTeamKr(goalObjectiveOwner, myGoalsRequest.MyGoalsDetails, loginUser, jwtToken, true);

                if (goalObjectiveOwner.GoalStatusId == (int)GoalStatus.Public
                    && myGoalsRequest.IsCoach && loginUser.EmployeeId != myGoalsRequest.Owner && myGoalsRequest.Owner != 0)
                {
                    await notificationService.CoachPublicOkrNotificationsForTeamLeader(jwtToken, loginUser, goalObjectiveOwner).ConfigureAwait(false);

                    // Call signalR to broadcast the Contributor details
                    SignalrRequestModel signalrRequestModel = new()
                    {
                        EmployeeId = myGoalsRequest.Owner,
                        BroadcastTopic = Constants.TopicOKRCoach
                    };
                    await commonService.CallSignalRFunctionForContributors(signalrRequestModel);
                }
            }

            return 1;
        }

        public async Task<long> CreateAndUpdateTeamKr(GoalObjective goalObjective, List<MyGoalsDetails> myGoalsDetails,
            UserIdentity loginUser, string jwtToken, bool isNewTeamKr)
        {
            List<GoalKey> goalKeyList = new();
            foreach (MyGoalsDetails data in myGoalsDetails)
            {
                GoalKey goalKey = new();
                GoalKey goalKeyDetails = new();
                data.GoalKeyId = isNewTeamKr ? 0 : data.GoalKeyId;
                DateTime dueDateOwner = data.DueDate > goalObjective.EndDate ? goalObjective.EndDate : data.DueDate;
                if (data.GoalKeyId > 0)
                {
                    goalKey = GetGoalKeyDetails(data.GoalKeyId);
                    if (goalKey != null)
                    {
                        goalKeyList.Add(goalKey);
                        goalKey.DueDate = data.DueDate > goalObjective.EndDate ? goalObjective.EndDate : data.DueDate;
                        goalKey.KeyDescription = data.KeyDescription;
                        goalKey.UpdatedBy = loginUser.EmployeeId;
                        goalKey.UpdatedOn = DateTime.UtcNow;
                        goalKey.StartDate = data.StartDate;
                        goalKey.CurrentValue = data.CurrentValue == 0 ? data.StartValue : data.CurrentValue;
                        goalKey.CurrencyId = data.CurrencyId;
                        goalKey.CurrencyCode = data.CurrencyCode;
                        goalKey.TargetValue = data.MetricId == (int)Metrics.Boolean || data.MetricId == (int)Metrics.NoUnits ? Constants.DefaultTargetValue : data.TargetValue;
                        goalKey.KrStatusId = (int)KrStatus.Accepted;
                        goalKey.GoalStatusId = data.GoalStatusId;
                        goalKey.KeyNotes = data.KeyNotes;
                        goalKey.MetricId = data.MetricId;
                        goalKey.AssignmentTypeId = data.AssignmentTypeId;
                        goalKey.StartValue = data.StartValue;
                        //goalKey.TeamId = goalObjective.TeamId;
                        goalKey.Owner = data.Owner;
                        goalKey.EmployeeId = goalKey.ImportedId > 0 ? goalKey.EmployeeId : data.Owner; ////(data.GoalStatusId == (int)GoalStatus.Public && data.ImportedId == 0) ? data.Owner == 0 ? goalKey.EmployeeId : data.Owner : goalKey.EmployeeId;
                        goalKey.ConfidenceId = data.ConfidenceId;
                        goalKey.WeightId = data.WeightId;
                        UpdateKeyResultNonAsync(goalKey);
                        goalKeyDetails = goalKey;
                    }
                }
                else
                {
                    GoalKey goals = new()
                    {
                        DueDate = dueDateOwner,
                        GoalObjectiveId = goalObjective.GoalObjectiveId,
                        KeyDescription = data.KeyDescription,
                        CreatedBy = loginUser.EmployeeId,
                        Score = data.Score,
                        EmployeeId = data.Owner,
                        ImportedType = data.ImportedType,
                        ImportedId = data.ImportedId,
                        Source = data.Source,
                        Progress = (int)ProgressMaster.NotStarted,
                        StartDate = data.StartDate,
                        MetricId = data.MetricId,
                        AssignmentTypeId = data.AssignmentTypeId,
                        CurrencyId = data.CurrencyId,
                        CurrentValue = data.GoalKeyId > 0 ? data.CurrentValue : data.StartValue,
                        TargetValue = data.MetricId == (int)Metrics.Boolean || data.MetricId == (int)Metrics.NoUnits ? Constants.DefaultTargetValue : data.TargetValue,
                        CycleId = goalObjective.ObjectiveCycleId,
                        CurrencyCode = data.CurrencyCode,
                        GoalStatusId = goalObjective.GoalStatusId,
                        ContributorValue = data.ContributorValue,
                        KrStatusId = (int)KrStatus.Accepted,
                        StartValue = data.StartValue,
                        KeyNotes = data.KeyNotes,
                        TeamId = (goalObjective.TeamId != 0 && goalObjective.Owner == loginUser.EmployeeId) ? goalObjective.TeamId : 0,
                        Owner = data.Owner,
                        ConfidenceId = data.ConfidenceId,
                        WeightId = data.WeightId,
                        OwnStartValue = data.StartValue,
                        OwnTargetValue = data.TargetValue,
                        IsGroupTarget = data.IsGroupTarget
                    };

                    goalKeyDetails = InsertKeyResultNonAsync(goals);
                    data.GoalKeyId = goalKeyDetails.GoalKeyId;

                    KrValueUpdate updateKrValue = new()
                    {
                        GoalKeyId = goalKeyDetails.GoalKeyId,
                        CurrentValue = goalKeyDetails.CurrentValue ?? 0,
                        Year = goalObjective.Year,
                        ConfidenceId = goalKeyDetails.ConfidenceId
                    };

                    if (data.MetricId != 0)
                        await progressBarCalculationService.UpdateKrValue(updateKrValue, loginUser, jwtToken, goalKeyDetails);
                }

                if (data.Contributors.Any())
                {
                    List<ContributorGoalKeyMapping> lstContributorGoalKeyMapping = new();
                    List<GoalKey> lstGoalKeys = new();
                    foreach (ContributorDetails item in data.Contributors)
                    {
                        if (goalKeyDetails.EmployeeId == item.EmployeeId)
                        {
                            goalKeyDetails.OwnStartValue = item.StartValue;
                            goalKeyDetails.OwnTargetValue = item.TargetValue;
                            await UpdateKeyResults(goalKeyDetails);
                            await UnitOfWorkAsync.SaveChangesAsync();
                            KrValueUpdate updateKrValue = new()
                            {
                                GoalKeyId = goalKeyDetails.GoalKeyId,
                                CurrentValue = goalKeyDetails.CurrentValue ?? 0,
                                Year = goalObjective.Year,
                                ConfidenceId = goalKeyDetails.ConfidenceId
                            };
                            await progressBarCalculationService.UpdateKrValue(updateKrValue, loginUser, jwtToken, goalKeyDetails);
                        }
                        else
                        {
                            ////if contributor exists or not                           
                            GoalKey contributors = GetKeyContributor((int)GoalType.GoalKey, data.GoalKeyId, item.EmployeeId);
                            ////If null add the contributor otherwise update the existing contributor
                            if (contributors == null)
                            {
                                GoalObjective goalObjectives = new();
                                bool isObjectiveImported = IsTeamObjectiveImported(goalObjective.GoalObjectiveId, item.EmployeeId, goalObjective.TeamId);
                                if (!isObjectiveImported)
                                {
                                    if (item.AssignmentTypeId == (int)AssignmentType.WithParentObjective)
                                    {
                                        goalObjectives.Year = item.Year;
                                        goalObjectives.ObjectiveCycleId = item.CycleId;
                                        goalObjectives.ObjectiveDescription = goalObjective.ObjectiveDescription;
                                        goalObjectives.ObjectiveName = item.ObjectiveName;
                                        goalObjectives.StartDate = goalObjective.StartDate;
                                        goalObjectives.EndDate = goalObjective.EndDate;
                                        goalObjectives.ImportedId = goalObjective.GoalObjectiveId;
                                        goalObjectives.ImportedType = (int)GoalRequest.ImportedType;
                                        goalObjectives.Source = goalObjective.Source == 0 ? goalObjective.GoalObjectiveId : goalObjective.Source;
                                        goalObjectives.CreatedBy = loginUser.EmployeeId;
                                        goalObjectives.Score = 0;
                                        goalObjectives.Progress = (int)ProgressMaster.NotStarted;
                                        goalObjectives.EmployeeId = item.EmployeeId;
                                        goalObjectives.Sequence = (int)GoalRequest.Sequence;
                                        goalObjectives.GoalStatusId = item.GoalStatusId;
                                        goalObjectives.GoalTypeId = (int)GoalTypeId.Individual;//goalObjective.GoalTypeId;
                                        goalObjectives.TeamId = 0;//goalObjective.TeamId;
                                        goalObjectives.Owner = goalObjective.Owner;
                                        goalObjectives.GoalNatureId = goalObjective.GoalNatureId;
                                        InsertObjectiveNonAsync(goalObjectives);
                                    }
                                }
                                else
                                    goalObjectives = GetTeamGoalObjectiveByImportedId(goalObjective.GoalObjectiveId, item.EmployeeId, goalObjective.TeamId);

                                GoalKey goalKeys = new()
                                {
                                    StartDate = item.StartDate < data.StartDate ? DateTime.Now : item.StartDate,
                                    DueDate = item.DueDate > data.DueDate ? data.DueDate : item.DueDate,
                                    GoalObjectiveId = item.AssignmentTypeId == (int)AssignmentType.WithParentObjective ? goalObjectives.GoalObjectiveId : 0,
                                    KeyDescription = item.KeyResult,
                                    CreatedBy = loginUser.EmployeeId,
                                    Score = 0,
                                    ImportedType = (int)GoalRequest.KeyImportedType,
                                    EmployeeId = item.EmployeeId,
                                    ImportedId = data.GoalKeyId,
                                    Source = data.ImportedId == 0 ? data.GoalKeyId : data.Source,
                                    Progress = (int)ProgressMaster.NotStarted,
                                    MetricId = data.MetricId,
                                    CurrencyId = data.CurrencyId,
                                    CurrentValue = item.StartValue,
                                    TargetValue = data.MetricId == (int)Metrics.Boolean || data.MetricId == (int)Metrics.NoUnits ? Constants.DefaultTargetValue : item.TargetValue,
                                    CycleId = item.CycleId,
                                    KrStatusId = (int)KrStatus.Accepted,
                                    GoalStatusId = item.GoalStatusId,
                                    AssignmentTypeId = item.AssignmentTypeId,
                                    StartValue = item.StartValue,
                                    TeamId = goalObjectives.TeamId > 0 ? goalObjectives.TeamId : 0,
                                    Owner = data.Owner,
                                    KeyNotes = data.KeyNotes,
                                    WeightId = data.WeightId,
                                    OwnStartValue = item.StartValue,
                                    OwnTargetValue = item.TargetValue,
                                    IsGroupTarget = item.IsGroupTarget
                                };
                                InsertKeyResultNonAsync(goalKeys);
                                //Start DC
                                if (goalKeys.GoalStatusId != (int)GoalStatus.Draft)
                                {
                                    ContributorGoalKeyMapping ContribuGoalKey = new ContributorGoalKeyMapping { GoalKeyId = data.GoalKeyId, ContributorEmployeeId = item.EmployeeId, ContributorGoalKeyId = goalKeys.GoalKeyId, GoalStatusId = goalKeys.GoalStatusId ?? 0 };

                                    if (ContribuGoalKey.GoalStatusId == (int)GoalStatus.Public)
                                        lstContributorGoalKeyMapping.Add(ContribuGoalKey);
                                    lstGoalKeys.Add(goalKeys);
                                }
                            }
                            ////Updating the existing contributor
                            else
                            {
                                if (item.AssignmentTypeId == contributors.AssignmentTypeId)
                                {
                                    int? contributorsOldGoalStatusId = contributors.GoalStatusId;
                                    contributors.StartDate = item.StartDate < data.StartDate ? DateTime.Now : item.StartDate;
                                    contributors.DueDate = item.DueDate > data.DueDate ? data.DueDate : item.DueDate;
                                    if (item.AssignmentTypeId == 2 && contributors.GoalObjectiveId > 0)
                                    {
                                        GoalObjective goalDetails = GetGoalObjective(contributors.GoalObjectiveId);
                                        if (goalDetails != null)
                                        {
                                            goalDetails.ObjectiveName = item.ObjectiveName;
                                            goalDetails.ObjectiveDescription = goalObjective.ObjectiveDescription;
                                            goalDetails.GoalStatusId = item.GoalStatusId;
                                            goalDetails.GoalNatureId = goalObjective.GoalNatureId;
                                            UpdateObjective(goalDetails);
                                        }
                                    }

                                    contributors.KeyDescription = item.KeyResult;
                                    contributors.KeyNotes = data.KeyNotes;
                                    contributors.CurrentValue = item.CurrentValue;
                                    contributors.TargetValue = item.TargetValue;
                                    contributors.GoalStatusId = item.GoalStatusId;
                                    contributors.UpdatedOn = DateTime.UtcNow;
                                    contributors.UpdatedBy = loginUser.EmployeeId;
                                    UpdateKeyResultNonAsync(contributors);

                                    if (contributorsOldGoalStatusId == (int)GoalStatus.Draft && contributors.GoalStatusId != (int)GoalStatus.Draft)
                                    {
                                        ContributorGoalKeyMapping ContribuGoalKey = new ContributorGoalKeyMapping { GoalKeyId = data.GoalKeyId, ContributorEmployeeId = item.EmployeeId, ContributorGoalKeyId = contributors.GoalKeyId, GoalStatusId = contributors.GoalStatusId ?? 0 };
                                        if (ContribuGoalKey.GoalStatusId == (int)GoalStatus.Public)
                                            lstContributorGoalKeyMapping.Add(ContribuGoalKey);

                                        lstGoalKeys.Add(contributors);
                                    }
                                }
                            }
                        }
                    }
                    await UnitOfWorkAsync.SaveChangesAsync();

                    if (lstContributorGoalKeyMapping.Count > 0)
                    {
                        List<long> dataKeys = lstContributorGoalKeyMapping.Select(x => x.GoalKeyId).ToList();
                        List<GoalKey> keyAlldetails = goalKeyRepo.GetQueryable().Where(x => dataKeys.Contains(x.GoalKeyId) && (x.IsActive ?? true)).ToList();
                        List<long> goalObjectiveId = keyAlldetails.Select(x => x.GoalObjectiveId).ToList();
                        List<GoalObjective> objectiveDetails = goalObjectiveRepo.GetQueryable().Where(x => goalObjectiveId.Contains(x.GoalObjectiveId) && x.IsActive).ToList();
                        await notificationService.TeamKeyContributorsNotifications2(jwtToken, loginUser.EmployeeId, lstContributorGoalKeyMapping, lstGoalKeys, keyAlldetails, objectiveDetails).ConfigureAwait(false);

                        // Call signalR for notification
                        List<long> getContributorList = data.Contributors.Select(x => x.EmployeeId).ToList();

                        if (getContributorList.Count > 0)
                        {
                            SignalrRequestModel signalrRequestModelContributor = new SignalrRequestModel()
                            {
                                BroadcastValue = getContributorList,
                                BroadcastTopic = Constants.TopicAddContributor
                            };
                            await commonService.CallSignalRFunctionForContributors(signalrRequestModelContributor);
                        }
                    }
                }

                //insert record in Confidence Audit
                ConfidenceAuditRequest confidenceAuditRequest = new()
                {
                    GoalKeyId = data.GoalKeyId,
                    ImportedId = data.ImportedId,
                    EmployeeId = goalObjective.EmployeeId,
                    ConfidenceId = data.ConfidenceId,
                    CycleId = goalObjective.ObjectiveCycleId
                };
                await _confidenceService.Audit(confidenceAuditRequest, loginUser).ConfigureAwait(false);
            }

            // Impersonate Audit Log
            if (loginUser.IsImpersonatedUser)
            {
                string goalKeyListJson = JsonConvert.SerializeObject(goalKeyList);
                string objectiveUpdatedJson = JsonConvert.SerializeObject(myGoalsDetails);
                AuditLogRequest auditLogRequest = new()
                {
                    ActivityName = Constants.EditOKR,
                    ActivityDescription = "Team KR Updated With Details: - " + objectiveUpdatedJson,
                    TransactionId = goalObjective.GoalObjectiveId,
                    ActivityPreviousData = "GoalKeys: " + goalKeyListJson
                };
                await commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
            }
            return 1;
        }

        public async Task<GoalKey> InsertKeyResults(DateTime dueDate, GoalObjective goalObjective,
            long loginEmpId, MyGoalsDetails data, UserIdentity loginUser, string jwToken)
        {
            GoalKey goalKey = new GoalKey
            {
                DueDate = dueDate,
                GoalObjectiveId = goalObjective.GoalObjectiveId,
                KeyDescription = data.KeyDescription,
                CreatedBy = loginEmpId,
                Score = data.Score,
                EmployeeId = (data.GoalStatusId == (int)GoalStatus.Public && data.ImportedId == 0)
                    ? data.Owner == 0 ? goalObjective.EmployeeId : data.Owner
                    : goalObjective.EmployeeId,
                ImportedType = data.ImportedType,
                ImportedId = data.ImportedId,
                Source = data.Source,
                Progress = (int)ProgressMaster.NotStarted,
                StartDate = data.StartDate,
                MetricId = data.MetricId,
                AssignmentTypeId = data.AssignmentTypeId,
                CurrencyId = data.CurrencyId,
                CurrentValue = data.GoalKeyId > 0 ? data.CurrentValue : data.StartValue,
                TargetValue = data.MetricId == (int)Metrics.Boolean || data.MetricId == (int)Metrics.NoUnits ? Constants.DefaultTargetValue : data.TargetValue,
                CycleId = goalObjective.ObjectiveCycleId,
                CurrencyCode = data.CurrencyCode,
                GoalStatusId = goalObjective.GoalStatusId,
                ContributorValue = data.ContributorValue,
                KrStatusId = (int)KrStatus.Accepted,
                StartValue = data.StartValue,
                KeyNotes = data.KeyNotes,
                Owner = data.Owner,
                ConfidenceId = data.ConfidenceId,
                WeightId = data.WeightId,
                IsGroupTarget = data.IsGroupTarget,
            };

            if (data.GoalKeyId > 0)
                await UpdateKeyResults(goalKey);
            else
            {
                GoalKey goalDetail = await InsertKeyResults(goalKey);
                data.GoalKeyId = goalDetail.GoalKeyId;
                KrValueUpdate updateKrValue = new()
                {
                    GoalKeyId = data.GoalKeyId,
                    CurrentValue = goalDetail.CurrentValue ?? 0,
                    Year = goalObjective.Year,
                    ConfidenceId = goalDetail.ConfidenceId
                };
                await progressBarCalculationService.UpdateKrValue(updateKrValue, loginUser, jwToken, goalKey).ConfigureAwait(false);
            }

            //insert record in Confidence Audit
            ConfidenceAuditRequest confidenceAuditRequest = new ConfidenceAuditRequest()
            {
                GoalKeyId = goalKey.GoalKeyId,
                ImportedId = goalKey.ImportedId ?? 0,
                EmployeeId = goalKey.EmployeeId.GetValueOrDefault(),
                ConfidenceId = goalKey.ConfidenceId,
                CycleId = goalKey.CycleId ?? 0
            };
            await _confidenceService.Audit(confidenceAuditRequest, loginUser).ConfigureAwait(false);

            return goalKey;
        }

        public async Task<long> BecomeContributorWithTeam(AddContributorRequest addContributorRequest,
            UserIdentity loginUser, string jwtToken, GoalKey goalKey)
        {
            GoalObjective myGoalsRequest = GetGoalObjective(addContributorRequest.GoalObjectiveId);
            if (myGoalsRequest != null)
            {
                GoalObjective goalObjectiveForOwner = new GoalObjective();
                List<GoalObjective> ObjectiveImported = GetAllGoalObjectiveForContributors(addContributorRequest.GoalObjectiveId);
                bool isObjectiveImported = ObjectiveImported.Count(x => x.ImportedId == myGoalsRequest.GoalObjectiveId
                && x.EmployeeId == addContributorRequest.EmployeeId
                && x.TeamId == addContributorRequest.TeamId) != 0;
                if (!isObjectiveImported)
                {
                    goalObjectiveForOwner.Year = myGoalsRequest.Year;
                    goalObjectiveForOwner.ObjectiveName = addContributorRequest.ObjectiveName;
                    goalObjectiveForOwner.GoalStatusId = addContributorRequest.GoalStatusId;
                    goalObjectiveForOwner.StartDate = addContributorRequest.StartDate;
                    goalObjectiveForOwner.EndDate = addContributorRequest.DueDate;
                    goalObjectiveForOwner.EmployeeId = addContributorRequest.EmployeeId;
                    goalObjectiveForOwner.ImportedId = myGoalsRequest.GoalObjectiveId;
                    goalObjectiveForOwner.ImportedType = (int)GoalRequest.ImportedType;
                    goalObjectiveForOwner.GoalTypeId = (int)GoalTypeId.Team;
                    goalObjectiveForOwner.Progress = (int)ProgressMaster.NotStarted;
                    goalObjectiveForOwner.Sequence = (int)GoalRequest.Sequence;
                    goalObjectiveForOwner.Source = myGoalsRequest.Source == 0 ? myGoalsRequest.GoalObjectiveId : myGoalsRequest.Source;
                    goalObjectiveForOwner.CreatedBy = loginUser.EmployeeId;
                    goalObjectiveForOwner.Score = 0;
                    goalObjectiveForOwner.ObjectiveCycleId = addContributorRequest.ObjectiveCycleId;
                    goalObjectiveForOwner.TeamId = addContributorRequest.TeamId;
                    goalObjectiveForOwner.Owner = addContributorRequest.EmployeeId;
                    goalObjectiveForOwner.GoalNatureId = myGoalsRequest.GoalNatureId;
                    await InsertObjective(goalObjectiveForOwner);
                }
                else
                {
                    goalObjectiveForOwner = ObjectiveImported.FirstOrDefault(x => x.ImportedId == myGoalsRequest.GoalObjectiveId && x.EmployeeId == addContributorRequest.EmployeeId && x.TeamId == addContributorRequest.TeamId);
                    goalObjectiveForOwner.ObjectiveName = addContributorRequest.ObjectiveName;
                    await UpdateObjectiveAsync(goalObjectiveForOwner);
                }

                await BecomeContributorWithTeamKrUpdate(goalObjectiveForOwner, addContributorRequest, loginUser, jwtToken, goalKey, ObjectiveImported);
            }
            return 1;
        }

        public async Task<long> BecomeContributorWithTeamKrUpdate(GoalObjective goalObjective,
            AddContributorRequest contriRequest, UserIdentity loginUser, string jwtToken, GoalKey goalKey,
            List<GoalObjective> ObjectiveImported)
        {
            bool isGroupTarget = goalKey.IsGroupTarget;
            GoalKey goals = new GoalKey
            {
                StartDate = contriRequest.StartDate < goalKey.StartDate ? DateTime.Now : contriRequest.StartDate,
                DueDate = contriRequest.DueDate > goalKey.DueDate ? goalKey.DueDate : contriRequest.DueDate,
                GoalObjectiveId = goalObjective.GoalObjectiveId,
                KeyDescription = contriRequest.KeyDescription,
                CreatedBy = loginUser.EmployeeId,
                Score = isGroupTarget ? goalKey.Score : 0,
                ImportedType = (int)GoalRequest.KeyImportedType,
                EmployeeId = contriRequest.EmployeeId,
                ImportedId = goalKey.GoalKeyId,
                Source = goalKey.ImportedId == 0 ? goalKey.GoalKeyId : goalKey.Source,
                Progress = isGroupTarget ? goalKey.Progress : (int)ProgressMaster.NotStarted,
                MetricId = contriRequest.MetricId,
                CurrencyId = contriRequest.CurrencyId,
                CurrentValue = isGroupTarget ? goalKey.CurrentValue : contriRequest.StartValue,
                TargetValue = isGroupTarget ? goalKey.TargetValue : contriRequest.TargetValue,
                CycleId = contriRequest.ObjectiveCycleId,
                StartValue = isGroupTarget ? goalKey.StartValue : contriRequest.StartValue,
                KrStatusId = (int)KrStatus.Accepted,
                AssignmentTypeId = contriRequest.AssignmentTypeId,
                GoalStatusId = contriRequest.GoalStatusId,
                Owner = contriRequest.EmployeeId,
                TeamId = contriRequest.TeamId,
                ConfidenceId = contriRequest.ConfidenceId,
                WeightId = goalKey.WeightId,
                IsScored = isGroupTarget && goalKey.IsScored,
                OwnStartValue = isGroupTarget ? goalKey.OwnStartValue : 0,
                OwnTargetValue = isGroupTarget ? goalKey.OwnTargetValue : 0,
                MyScore = isGroupTarget ? goalKey.MyScore : 0,
                IsGroupTarget = goalKey.IsGroupTarget,

            };
            await InsertKeyResults(goals);

            //insert record in Confidence Audit
            ConfidenceAuditRequest confidenceAuditRequest = new()
            {
                GoalKeyId = goals.GoalKeyId,
                ImportedId = goals.ImportedId ?? 0,
                EmployeeId = goals.EmployeeId.GetValueOrDefault(),
                ConfidenceId = goals.ConfidenceId,
                CycleId = goals.CycleId ?? 0
            };
            await _confidenceService.Audit(confidenceAuditRequest, loginUser).ConfigureAwait(false);
            if (!contriRequest.IsGroupTarget)
                await notificationService.AligningParentObjective(jwtToken, loginUser.EmployeeId, contriRequest, goals).ConfigureAwait(false);
            else if (contriRequest.IsGroupTarget)
                await notificationService.AligningGroupTargetParentObjective(jwtToken, loginUser.EmployeeId, contriRequest, goals).ConfigureAwait(false);
            if (contriRequest.Contributors.Any())
            {
                List<ContributorGoalKeyMapping> lstContributorGoalKeyMapping = new List<ContributorGoalKeyMapping>();
                List<GoalKey> lstGoalKeys = new();
                List<GoalKey> KeyContributors = goalKeyRepo.GetQueryable().Where(x => x.ImportedId == goals.GoalKeyId && x.ImportedType == (int)GoalType.GoalKey && (x.IsActive ?? true)).ToList();
                foreach (ContributorDetails item in contriRequest.Contributors)
                {
                    if (goals.EmployeeId == item.EmployeeId)
                    {
                        goals.OwnStartValue = item.StartValue;
                        goals.OwnTargetValue = item.TargetValue;
                        goals.ConfidenceId = item.IsGroupTarget ? contriRequest.ConfidenceId : goals.ConfidenceId;
                        await UpdateKeyResults(goals);
                        await UnitOfWorkAsync.SaveChangesAsync();
                        if (!isGroupTarget)
                        {
                            KrValueUpdate updateKrValue = new()
                            {
                                GoalKeyId = goals.GoalKeyId,
                                CurrentValue = goals.CurrentValue ?? 0,
                                Year = goalObjective.Year,
                                ConfidenceId = goals.ConfidenceId
                            };
                            await progressBarCalculationService.UpdateKrValue(updateKrValue, loginUser, jwtToken, goals);
                        }
                    }
                    else
                    {
                        ////if contributor exists or not
                        GoalKey contributors = KeyContributors.FirstOrDefault(x => x.EmployeeId == item.EmployeeId);
                        ////If null add the contributor otherwise update the existing contributor
                        if (contributors == null)
                        {
                            GoalObjective goalObjectives = new();
                            bool isObjectiveImported = ObjectiveImported.Count(x => x.ImportedId == goalObjective.GoalObjectiveId && x.EmployeeId == item.EmployeeId && x.TeamId == goalObjective.TeamId) != 0;
                            if (!isObjectiveImported)
                            {
                                if (item.AssignmentTypeId == (int)AssignmentType.WithParentObjective)
                                {
                                    goalObjectives.Year = item.Year;
                                    goalObjectives.ObjectiveCycleId = item.CycleId;
                                    goalObjectives.ObjectiveDescription = goalObjective.ObjectiveDescription;
                                    goalObjectives.ObjectiveName = item.ObjectiveName;
                                    goalObjectives.StartDate = goalObjective.StartDate;
                                    goalObjectives.EndDate = goalObjective.EndDate;
                                    goalObjectives.ImportedId = goalObjective.GoalObjectiveId;
                                    goalObjectives.ImportedType = (int)GoalRequest.ImportedType;
                                    goalObjectives.Source = goalObjective.Source == 0 ? goalObjective.GoalObjectiveId : goalObjective.Source;
                                    goalObjectives.CreatedBy = loginUser.EmployeeId;
                                    goalObjectives.Score = 0;
                                    goalObjectives.Progress = (int)ProgressMaster.NotStarted;
                                    goalObjectives.EmployeeId = item.EmployeeId;
                                    goalObjectives.Sequence = (int)GoalRequest.Sequence;
                                    goalObjectives.GoalStatusId = item.GoalStatusId;
                                    goalObjectives.GoalTypeId = (int)GoalTypeId.Individual;
                                    goalObjectives.TeamId = 0;
                                    goalObjectives.Owner = goalObjective.Owner;
                                    goalObjectives.GoalNatureId = goalObjective.GoalNatureId;
                                    InsertObjectiveNonAsync(goalObjectives);
                                }
                            }
                            else
                            {
                                goalObjective = ObjectiveImported.FirstOrDefault(x => x.ImportedId == goalObjective.GoalObjectiveId && x.EmployeeId == item.EmployeeId && x.TeamId == goalObjective.TeamId);
                                goalObjectives.ObjectiveName = item.ObjectiveName;
                                await UpdateObjectiveAsync(goalObjectives);
                            }

                            GoalKey goalKeys = new()
                            {
                                StartDate = item.StartDate < goals.StartDate ? DateTime.Now : item.StartDate,
                                DueDate = item.DueDate > goals.DueDate ? goals.DueDate : item.DueDate,
                                GoalObjectiveId = item.AssignmentTypeId == (int)AssignmentType.WithParentObjective ? goalObjectives.GoalObjectiveId : 0,
                                KeyDescription = item.KeyResult,
                                CreatedBy = loginUser.EmployeeId,
                                Score = isGroupTarget ? goals.Score : 0,
                                ImportedType = (int)GoalRequest.KeyImportedType,
                                EmployeeId = item.EmployeeId,
                                ImportedId = goals.GoalKeyId,
                                Source = goals.ImportedId == 0 ? goals.GoalKeyId : goals.Source,
                                Progress = isGroupTarget ? goals.Progress : (int)ProgressMaster.NotStarted,
                                MetricId = goals.MetricId,
                                CurrencyId = goals.CurrencyId,
                                CurrentValue = isGroupTarget ? goals.CurrentValue : item.StartValue,
                                TargetValue = isGroupTarget ? goals.TargetValue : item.TargetValue,
                                CycleId = item.CycleId,
                                KrStatusId = (int)KrStatus.Accepted,
                                GoalStatusId = item.GoalStatusId,
                                AssignmentTypeId = item.AssignmentTypeId,
                                StartValue = isGroupTarget ? goals.StartValue : item.StartValue,
                                TeamId = 0,
                                Owner = goals.Owner,
                                KeyNotes = goals.KeyNotes,
                                WeightId = goalKey.WeightId,
                                OwnStartValue = isGroupTarget ? goals.OwnStartValue : item.StartValue,
                                OwnTargetValue = isGroupTarget ? goals.OwnTargetValue : item.TargetValue,
                                MyScore = isGroupTarget ? goals.MyScore : 0,
                                IsScored = isGroupTarget ? goals.IsScored : false,
                                IsGroupTarget = goalKey.IsGroupTarget,
                                ConfidenceId = goalKey.IsGroupTarget ? contriRequest.ConfidenceId : (int)ConfidenceName.NotSet

                            };
                            InsertKeyResultNonAsync(goalKeys);
                            if (goalKeys.GoalStatusId != (int)GoalStatus.Draft)
                            {
                                ContributorGoalKeyMapping ContribuGoalKey = new ContributorGoalKeyMapping { GoalKeyId = contriRequest.GoalKeyId, ContributorEmployeeId = item.EmployeeId, ContributorGoalKeyId = goalKeys.GoalKeyId };
                                lstContributorGoalKeyMapping.Add(ContribuGoalKey);
                                lstGoalKeys.Add(goalKeys);
                            }
                        }
                    }
                }
                await UnitOfWorkAsync.SaveChangesAsync();
                if (lstContributorGoalKeyMapping.Count > 0)
                {
                    List<long> dataKeys = lstContributorGoalKeyMapping.Select(x => x.GoalKeyId).ToList();
                    List<GoalKey> keyAlldetails = goalKeyRepo.GetQueryable().Where(x => dataKeys.Contains(x.GoalKeyId) && (x.IsActive ?? true)).ToList();
                    List<long> goalObjectiveId = keyAlldetails.Select(x => x.GoalObjectiveId).ToList();
                    List<GoalObjective> objectiveDetails = goalObjectiveRepo.GetQueryable().Where(x => goalObjectiveId.Contains(x.GoalObjectiveId) && x.IsActive).ToList();
                    await notificationService.TeamKeyContributorsNotifications2(jwtToken, loginUser.EmployeeId, lstContributorGoalKeyMapping, lstGoalKeys, keyAlldetails, objectiveDetails).ConfigureAwait(false);

                }
            }
            if (isGroupTarget)
            {
                KrValueUpdate updateKrValue = new()
                {
                    GoalKeyId = goals.GoalKeyId,
                    CurrentValue = goals.CurrentValue ?? 0,
                    Year = goalObjective.Year,
                    ConfidenceId = goals.ConfidenceId
                };
                await progressBarCalculationService.UpdateKrValue(updateKrValue, loginUser, jwtToken, goals);
            }
            return 1;
        }

        public async Task<bool> DeleteAllDownwardContributor(long goalKeyId, UserIdentity userIdentity, string jwtToken, bool isMetricChange, bool isGroupTargetChanged, MyGoalsDetails data)
        {
            List<GoalKey> keyContri = goalKeyRepo.GetQueryable().Where(x => x.ImportedId == goalKeyId && x.ImportedType == (int)GoalType.GoalKey && (x.IsActive ?? true)).ToList();
            foreach (GoalKey key in keyContri)
            {
                await DeleteContributorsOnMetricIdChanged((long)key.EmployeeId, key.GoalKeyId, 2, userIdentity, jwtToken, key, isMetricChange, isGroupTargetChanged, data);
            }
            return true;
        }

        public async Task<string> DeleteContributorsOnMetricIdChanged(long employeeId, long goalKeyId,
            int goalType, UserIdentity userIdentity, string jwtToken, GoalKey sourceKeyDetails, bool isMetricChange, bool isGroupTargetChanged, MyGoalsDetails data)
        {
            string result = "";
            if (sourceKeyDetails != null)
            {
                List<KrContributors> getAllLevelContributorsList = commonService.GetAllLevelKrContributors((int)GoalType.GoalKey, goalKeyId, employeeId);//// KR contributors for Notifications             
                int? objectiveCycleId = sourceKeyDetails.CycleId;
                await DeleteMetricNotifications(getAllLevelContributorsList).ConfigureAwait(false);
                TeamCycleDetails currentCycle = _teamCycleDetailsRepo.GetQueryable().FirstOrDefault(x => x.TeamCycleDetailId == objectiveCycleId);
                if (currentCycle == null) return result;
                await DeleteScoreAndContributorDownwards(goalKeyId, Convert.ToDateTime(currentCycle.CycleStartDate), Convert.ToDateTime(currentCycle.CycleEndDate), currentCycle.TeamCycleDetailId, userIdentity, false);

                if (sourceKeyDetails.MetricId == (int)MetricType.NoUnits)
                {
                    if (sourceKeyDetails.ImportedId > 0)
                    {
                        long? importedId = sourceKeyDetails.ImportedId;
                        do
                        {
                            GoalKey goalKeyDetails = goalKeyRepo.GetQueryable().AsTracking()
                                .FirstOrDefault(x => x.GoalKeyId == importedId);
                            if (goalKeyDetails == null)
                                break;

                            List<GoalKey> upperLevelContributors = goalKeyRepo.GetQueryable().AsNoTracking().Where(x => x.ImportedId == goalKeyDetails.GoalKeyId && (x.IsActive ?? true)).ToList();
                            goalKeyDetails.Score = Math.Round((upperLevelContributors.Select(x => x.Score).Sum() + (goalKeyDetails.CurrentValue ?? 0)) / (upperLevelContributors.Count + 1), 2);
                            int sourceProgress = commonService.GetProgressIdWithFormula(sourceKeyDetails.DueDate, Convert.ToDateTime(currentCycle.CycleStartDate), Convert.ToDateTime(currentCycle.CycleEndDate), sourceKeyDetails.Score, currentCycle.TeamCycleDetailId);
                            goalKeyDetails.Progress = sourceProgress;
                            goalKeyDetails.UpdatedBy = userIdentity.EmployeeId;
                            goalKeyDetails.UpdatedOn = Convert.ToDateTime(DateTime.UtcNow.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));

                            progressBarCalculationService.UpdateGoalKeyAndMaintainHistory(goalKeyDetails, userIdentity);
                            //insert record in progress Audit                  
                            KRProgressAuditRequest krProgressAuditRequest = new()
                            {
                                GoalKeyId = goalKeyDetails.GoalKeyId,
                                ImportedId = goalKeyDetails.ImportedId ?? 0,
                                EmployeeId = (long)goalKeyDetails.EmployeeId,
                                Score = goalKeyDetails.Score,
                                CurrentValue = goalKeyDetails.CurrentValue ?? 0,
                                MyScore = goalKeyDetails.MyScore,
                                ContributorValue = goalKeyDetails.ContributorValue ?? 0
                            };
                            await commonService.KrProgressAudit(krProgressAuditRequest, userIdentity).ConfigureAwait(false);
                            if (goalKeyDetails.GoalObjectiveId != 0)
                            {
                                GoalObjective objectiveDetails = goalObjectiveRepo.GetQueryable().AsTracking().FirstOrDefault(x => x.GoalObjectiveId == goalKeyDetails.GoalObjectiveId);
                                if (objectiveDetails != null)
                                {
                                    IQueryable<GoalKey> objectiveKeyDetails = goalKeyRepo.GetQueryable().Where(x => x.GoalObjectiveId == objectiveDetails.GoalObjectiveId);
                                    objectiveDetails.Score = objectiveKeyDetails.Select(x => x.Score).Average();
                                    goalObjectiveRepo.Update(objectiveDetails);
                                    UnitOfWorkAsync.SaveChanges();
                                }
                            }
                            importedId = goalKeyDetails.ImportedId;
                        }
                        while (importedId != 0);
                    }
                }
                else if (sourceKeyDetails.MetricId == (int)MetricType.Boolean)
                {
                    if (sourceKeyDetails.ImportedId > 0)
                    {
                        long? importedId = sourceKeyDetails.ImportedId;
                        do
                        {
                            GoalKey goalKeyDetails = goalKeyRepo.GetQueryable().AsTracking().FirstOrDefault(x => x.GoalKeyId == importedId);
                            if (goalKeyDetails == null)
                                break;

                            List<GoalKey> allContributors = commonService.GetKRContributorAsync(2, goalKeyDetails.GoalKeyId).Result;
                            goalKeyDetails.ContributorValue = 0;
                            if (goalKeyDetails.CurrentValue > 0 || (goalKeyDetails.ContributorValue > 0 && allContributors.Count > 0 && allContributors.All(x => x.Score == 100)))
                                goalKeyDetails.Score = 100;
                            else
                                goalKeyDetails.Score = 0;
                            goalKeyDetails.UpdatedBy = userIdentity.EmployeeId;
                            goalKeyDetails.UpdatedOn = Convert.ToDateTime(DateTime.UtcNow.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));
                            int sourceProgress = commonService.GetProgressIdWithFormula(goalKeyDetails.DueDate, Convert.ToDateTime(currentCycle.CycleStartDate), Convert.ToDateTime(currentCycle.CycleEndDate), goalKeyDetails.Score, currentCycle.TeamCycleDetailId);
                            goalKeyDetails.Progress = sourceProgress;

                            progressBarCalculationService.UpdateGoalKeyAndMaintainHistory(goalKeyDetails, userIdentity);
                            //insert record in progress Audit                  
                            KRProgressAuditRequest krProgressAuditRequest = new KRProgressAuditRequest()
                            {
                                GoalKeyId = goalKeyDetails.GoalKeyId,
                                ImportedId = goalKeyDetails.ImportedId ?? 0,
                                EmployeeId = (long)goalKeyDetails.EmployeeId,
                                Score = goalKeyDetails.Score,
                                CurrentValue = goalKeyDetails.CurrentValue ?? 0,
                                MyScore = goalKeyDetails.MyScore,
                                ContributorValue = goalKeyDetails.ContributorValue ?? 0,
                                CycleId = goalKeyDetails.CycleId ?? 0
                            };
                            await commonService.KrProgressAudit(krProgressAuditRequest, userIdentity).ConfigureAwait(false);
                            importedId = goalKeyDetails.ImportedId;

                            if (goalKeyDetails.GoalObjectiveId != 0)
                            {
                                GoalObjective objectiveDetails = goalObjectiveRepo.GetQueryable().AsTracking().FirstOrDefault(x => x.GoalObjectiveId == goalKeyDetails.GoalObjectiveId);
                                if (objectiveDetails != null)
                                {
                                    IQueryable<GoalKey> objectiveKeyDetails = goalKeyRepo.GetQueryable().Where(x => x.GoalObjectiveId == objectiveDetails.GoalObjectiveId);
                                    objectiveDetails.Score = objectiveKeyDetails.Select(x => x.Score).Average();
                                    goalObjectiveRepo.Update(objectiveDetails);
                                    UnitOfWorkAsync.SaveChanges();
                                }
                            }
                        }
                        while (importedId != 0);
                    }
                }
                else
                {
                    if (sourceKeyDetails.ImportedId > 0 && sourceKeyDetails.KrStatusId == (int)KrStatus.Accepted)
                    {
                        long? importedId = sourceKeyDetails.ImportedId;
                        do
                        {
                            decimal? actualCurrentValue = sourceKeyDetails.StartValue == sourceKeyDetails.CurrentValue ? 0 : sourceKeyDetails.CurrentValue;
                            decimal? variance = actualCurrentValue + sourceKeyDetails.ContributorValue;
                            GoalKey goalKeyDetails = goalKeyRepo.GetQueryable().AsTracking().FirstOrDefault(x => x.GoalKeyId == importedId);
                            if (goalKeyDetails == null)
                                break;
                            decimal? contributorValue = goalKeyDetails.ContributorValue - variance;
                            goalKeyDetails.ContributorValue = contributorValue;

                            decimal? sourceScore = (contributorValue + (goalKeyDetails.CurrentValue - goalKeyDetails.StartValue)) / Math.Round((goalKeyDetails.TargetValue ?? 0) - (goalKeyDetails.StartValue ?? 0)) * 100;
                            if (sourceScore < 0)
                                goalKeyDetails.Score = 0;
                            else if (sourceScore > 100)
                                goalKeyDetails.Score = 100;
                            else
                                goalKeyDetails.Score = Math.Round(sourceScore ?? 0);

                            int sourceProgress = commonService.GetProgressIdWithFormula(goalKeyDetails.DueDate, Convert.ToDateTime(currentCycle.CycleStartDate), Convert.ToDateTime(currentCycle.CycleEndDate), goalKeyDetails.Score, currentCycle.TeamCycleDetailId);
                            goalKeyDetails.Progress = sourceProgress;
                            goalKeyDetails.UpdatedBy = userIdentity.EmployeeId;
                            goalKeyDetails.UpdatedOn = Convert.ToDateTime(DateTime.UtcNow.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));

                            progressBarCalculationService.UpdateGoalKeyAndMaintainHistory(goalKeyDetails, userIdentity);
                            //insert record in progress Audit                  
                            KRProgressAuditRequest krProgressAuditRequest = new KRProgressAuditRequest()
                            {
                                GoalKeyId = goalKeyDetails.GoalKeyId,
                                ImportedId = goalKeyDetails.ImportedId ?? 0,
                                EmployeeId = (long)goalKeyDetails.EmployeeId,
                                Score = goalKeyDetails.Score,
                                CurrentValue = goalKeyDetails.CurrentValue ?? 0,
                                MyScore = goalKeyDetails.MyScore,
                                ContributorValue = goalKeyDetails.ContributorValue ?? 0,
                                CycleId = goalKeyDetails.CycleId ?? 0
                            };
                            await commonService.KrProgressAudit(krProgressAuditRequest, userIdentity).ConfigureAwait(false);

                            importedId = goalKeyDetails.ImportedId;
                            if (goalKeyDetails.GoalObjectiveId != 0)
                            {
                                GoalObjective objectiveDetails = goalObjectiveRepo.GetQueryable().AsTracking().FirstOrDefault(x => x.GoalObjectiveId == goalKeyDetails.GoalObjectiveId);
                                if (objectiveDetails != null)
                                {
                                    IQueryable<GoalKey> objectiveKeyDetails = goalKeyRepo.GetQueryable().Where(x => x.GoalObjectiveId == objectiveDetails.GoalObjectiveId && (x.IsActive ?? true));
                                    objectiveDetails.Score = objectiveKeyDetails.Select(x => x.Score).Average();
                                    goalObjectiveRepo.Update(objectiveDetails);
                                    UnitOfWorkAsync.SaveChanges();
                                }
                            }
                        }
                        while (importedId != 0);
                    }
                }
                if (goalType == 2 && isMetricChange && !isGroupTargetChanged)
                    await notificationService.MetricTypeChange(sourceKeyDetails, jwtToken, userIdentity, getAllLevelContributorsList).ConfigureAwait(false);

                if (goalType == 2 && isGroupTargetChanged && !isMetricChange)
                    await notificationService.GroupTargetChange(userIdentity, getAllLevelContributorsList, jwtToken, sourceKeyDetails, data).ConfigureAwait(false);

                // Call SignalR to Broadcast
                SignalrRequestModel signalrRequestModel = new()
                {
                    BroadcastValue = getAllLevelContributorsList.Where(x => x.EmployeeId != userIdentity.EmployeeId)
                    .Select(x => x.EmployeeId).ToList(),

                    BroadcastTopic = Constants.TopicDeleteOKR
                };
                await commonService.CallSignalRFunctionForContributors(signalrRequestModel);
            }
            return result;
        }

        public async Task<bool> UpdateWeightOnAllContributors(GoalKey OwnergoalKey, int newWeightId, UserIdentity loginUser, string jwtToken, bool isWeightChanged)
        {

            List<GoalObjective> getAllContributorOkr = await goalObjectiveRepo.GetQueryable().AsTracking().Where(x => x.GoalObjectiveId == OwnergoalKey.GoalObjectiveId || x.Source == OwnergoalKey.GoalObjectiveId && x.IsActive).ToListAsync();

            IEnumerable<long> getAllGoalObjectIds = getAllContributorOkr.Select(x => x.GoalObjectiveId).Distinct();
            List<GoalKey> getAllGoalKeyDetails = await goalKeyRepo.GetQueryable().AsTracking().Where(x => getAllGoalObjectIds.Contains(x.GoalObjectiveId) && (x.IsActive ?? true)).ToListAsync();
            List<GoalKey> getAllSourceKey = getAllGoalKeyDetails.Where(x => x.GoalKeyId == OwnergoalKey.GoalKeyId || x.Source == OwnergoalKey.GoalKeyId && (x.IsActive ?? true)).ToList();
            string goalKeysJson = JsonConvert.SerializeObject(getAllSourceKey);
            string goalObjectivesJson = JsonConvert.SerializeObject(getAllContributorOkr);
            List<GoalKey> updatedGoalKeys = new();
            List<GoalObjective> updatedGoalObjectives = new();

            foreach (GoalKey kr in getAllSourceKey)
            {
                kr.WeightId = newWeightId;
                kr.UpdatedOn = DateTime.UtcNow;
                kr.UpdatedBy = loginUser.EmployeeId;
                UpdateKeyResultNonAsync(kr);
                updatedGoalKeys.Add(kr);
            }
            foreach (GoalObjective okr in getAllContributorOkr)
            {
                List<GoalKey> getAllKrOfOkr = getAllGoalKeyDetails.Where(x => x.GoalObjectiveId == okr.GoalObjectiveId && x.KrStatusId == (int)KrStatus.Accepted).ToList();
                if (getAllKrOfOkr != null)
                {
                    decimal totalKrScore = getAllKrOfOkr.Sum(x => x.Score * x.WeightId) / (getAllKrOfOkr.Sum(x => x.WeightId) == 0 ? 1 : getAllKrOfOkr.Sum(x => x.WeightId));
                    okr.Score = totalKrScore;
                    goalObjectiveRepo.Update(okr);
                    UnitOfWorkAsync.SaveChanges();
                    updatedGoalObjectives.Add(okr);
                }
            }
            if (isWeightChanged)
                await notificationService.WeightChange(getAllSourceKey, loginUser, getAllContributorOkr, jwtToken).ConfigureAwait(false);
            // Impersonate Audit Log            
            if (loginUser.IsImpersonatedUser)
            {
                string updatedGoalKeysJson = JsonConvert.SerializeObject(updatedGoalKeys);
                string updatedObjectivesJson = JsonConvert.SerializeObject(updatedGoalObjectives);
                AuditLogRequest auditLogRequest = new AuditLogRequest
                {
                    ActivityName = Constants.EditKR,
                    ActivityDescription = "Weight Updated Details:" + updatedGoalKeysJson + "Score Updated Details:" + updatedObjectivesJson,
                    TransactionId = 0,
                    ActivityPreviousData = "Weight Details:" + goalKeysJson + "Score Details:" + goalObjectivesJson,
                };
                await commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
            }

            return true;
        }

        public async Task<UnderAssignOverAssignValueResponse> UnderAndOverAssign(UnderAssignAndOverAssignRequest underAssignAndOverAssignRequest)
        {
            decimal keyValueToBeAcheived = underAssignAndOverAssignRequest.KrStartValue < underAssignAndOverAssignRequest.KrTargetValue ? (underAssignAndOverAssignRequest.KrTargetValue - underAssignAndOverAssignRequest.KrStartValue) : (underAssignAndOverAssignRequest.KrStartValue - underAssignAndOverAssignRequest.KrTargetValue);
            decimal contributorValueToBeAcheived = underAssignAndOverAssignRequest.UnderAssignAndOverAssign.Sum(x => x.StartValue < x.TargetValue ? x.TargetValue - x.StartValue : x.StartValue - x.TargetValue);
            decimal deviationValue = contributorValueToBeAcheived - keyValueToBeAcheived;
            UnderAssignOverAssignValueResponse response = new()
            {
                DeviationValue = deviationValue,
                AssignMessage = deviationValue < 0 ? "Under Assigned" : "Over Assigned",
            };
            response.IsReverseProgress = underAssignAndOverAssignRequest.KrStartValue > underAssignAndOverAssignRequest.KrTargetValue;
            return response;
        }


        #region Private Methods
        private async Task DeleteNotifications(List<KrContributors> getAllLevelContributorsList, UserIdentity userIdentity, GoalKey goalKey, GoalObjective goalObjective, string jwtToken)
        {
            List<long> goalKeyIds = getAllLevelContributorsList.Select(x => x.GoalId).ToList();
            List<NotificationsDetails> notifications = await _notificationsDetailsRepo.GetQueryable().Where(x => x.NotificationOnTypeId == 2 && goalKeyIds.Contains((long)x.NotificationOnId) && (x.NotificationTypeId == 28 || x.NotificationTypeId == 29)).ToListAsync();
            List<long> notiEmpIds = notifications.Where(x => (long)x.NotificationsTo != userIdentity.EmployeeId).Select(x => (long)x.NotificationsTo).ToList();
            foreach (NotificationsDetails item in notifications)
            {
                item.IsDeleted = true;
                item.UpdatedOn = DateTime.UtcNow;
                _notificationsDetailsRepo.Update(item);
            }
            await UnitOfWorkAsync.SaveChangesAsync();

            await notificationService.DeleteContributorsOnDeletingKr(notiEmpIds, userIdentity, goalKey, goalObjective, jwtToken).ConfigureAwait(false);
        }

        private async Task DeleteMetricNotifications(List<KrContributors> getAllLevelContributorsList)
        {
            List<long> goalKeyIds = getAllLevelContributorsList.Select(x => x.GoalId).ToList();
            List<NotificationsDetails> notifications = await _notificationsDetailsRepo.GetQueryable().Where(x => x.NotificationOnTypeId == 2 && goalKeyIds.Contains((long)x.NotificationOnId) && (x.NotificationTypeId == 28 || x.NotificationTypeId == 29)).ToListAsync();
            foreach (NotificationsDetails item in notifications)
            {
                item.IsDeleted = true;
                item.UpdatedOn = DateTime.UtcNow;
                _notificationsDetailsRepo.Update(item);
            }
            await UnitOfWorkAsync.SaveChangesAsync();
        }

        private async Task<List<TaskDetail>> UpdateTaskDate(int goalType, long goalId, DateTime endDate)
        {
            List<TaskDetail> taskDetail = await _taskRepo.GetQueryable().Where(x => x.TaskType == 1 && x.GoalTypeId == goalType && x.GoalId == goalId && x.IsActive).ToListAsync();
            foreach (TaskDetail item in taskDetail)
            {
                item.DueDate = endDate;
                _taskRepo.Update(item);
                await UnitOfWorkAsync.SaveChangesAsync();
            }
            return taskDetail;
        }

        private async Task<bool> DeleteAllKrTaskAtTheTimeOfKrDelet(List<long> krIds, UserIdentity userIdentity)
        {
            List<TaskDetail> krTask = new();
            if (krIds.Count > 0)
            {
                krTask = await _taskRepo.GetQueryable().Where(x => x.TaskType == 1 && x.IsActive && x.GoalTypeId == 2 && krIds.Contains(x.GoalId)).ToListAsync();
            }
            foreach (TaskDetail item in krTask)
            {
                item.IsActive = false;
                item.UpdatedBy = userIdentity.EmployeeId;
                item.UpdatedOn = DateTime.UtcNow;
                _taskRepo.Update(item);
            }

            await UnitOfWorkAsync.SaveChangesAsync();
            return true;
        }

        private async Task<bool> DeleteOkrSoGoalMapping(UserIdentity userIdentity)
        {
            List<long> soObj = new();
            List<long> empIds = new();

            List<SoGoalMapping> soObjective = _soGoalMappingRepo.GetQueryable()
                            .Where(s => s.IsActive && s.GoalTypeId == (int)GoalType.GoalObjective && goalObjectiveRepo.GetQueryable()
                            .Where(g => !g.IsActive)
                            .Select(g => g.GoalObjectiveId)
                            .Contains(s.GoalId))
                            .ToList();


            List<SoGoalMapping> soKeyResults = _soGoalMappingRepo.GetQueryable()
                          .Where(s => s.IsActive && s.GoalTypeId == (int)GoalType.GoalKey && goalKeyRepo.GetQueryable()
                          .Where(g => g.IsActive == false)
                          .Select(g => g.GoalKeyId)
                          .Contains(s.GoalId))
                          .ToList();

            foreach (SoGoalMapping item in soObjective)
            {
                item.IsActive = false;
                item.UpdatedBy = userIdentity.EmployeeId;
                item.UpdatedOn = DateTime.UtcNow;
                _soGoalMappingRepo.Update(item);
                soObj.Add(item.SoDetailsId);
                empIds.Add(item.EmployeeId);
            }
            foreach (SoGoalMapping item in soKeyResults)
            {
                item.IsActive = false;
                item.UpdatedBy = userIdentity.EmployeeId;
                item.UpdatedOn = DateTime.UtcNow;
                _soGoalMappingRepo.Update(item);
                soObj.Add(item.SoDetailsId);
                empIds.Add(item.EmployeeId);
            }
            await UnitOfWorkAsync.SaveChangesAsync();
            List<long> soDetailIds = soObjective.Select(x => x.SoDetailsId).ToList();
            soDetailIds.AddRange(soKeyResults.Select(x => x.SoDetailsId).ToList());
            IEnumerable<long> distinctIds = soDetailIds.Distinct();
            foreach (long item in distinctIds)
            {
                await strategicObjective.UpdateSoScoreAfterUpdatingKr(item).ConfigureAwait(false);
            }
            await DeleteNotificationsUnlink(soObj, empIds).ConfigureAwait(false);
            return true;
        }

        private async Task DeleteNotificationsUnlink(List<long> soDetailsId, List<long> empIds)
        {
            List<NotificationsDetails> notifications = await _notificationsDetailsRepo.GetQueryable().Where(x => x.NotificationOnTypeId == 1 && soDetailsId.Contains((long)x.NotificationOnId) && x.NotificationTypeId == 42 && empIds.Contains((long)x.NotificationsTo)).ToListAsync();
            foreach (NotificationsDetails item in notifications)
            {
                item.IsDeleted = true;
                item.UpdatedOn = DateTime.UtcNow;
                _notificationsDetailsRepo.Update(item);
            }
            await UnitOfWorkAsync.SaveChangesAsync();
        }

        private async Task<decimal> ScoreRoleOverKrValue(GoalKey goalKey, UserIdentity userIdentity, bool isNegativeFlow, GoalObjective goalObjective, string jwtToken, bool isKrDelete)
        {
            decimal remainingBucket = 0.0M;
            GoalKey parentGoalKeyDetails = await goalKeyRepo.FirstOrDefaultAsync(x => x.GoalKeyId == goalKey.ImportedId && x.IsActive == true);
            if (parentGoalKeyDetails != null)
            {
                List<GoalKey> allContributors = await goalKeyRepo.GetQueryable().Where(x => x.ImportedId == goalKey.ImportedId && x.IsActive == true).ToListAsync();
                decimal allAssignValue = 0.0M;

                allAssignValue = isNegativeFlow ? Convert.ToDecimal(parentGoalKeyDetails.OwnStartValue - parentGoalKeyDetails.OwnTargetValue) : Convert.ToDecimal(parentGoalKeyDetails.OwnTargetValue - parentGoalKeyDetails.OwnStartValue);

                if (isKrDelete)
                    allContributors = allContributors.Where(x => x.GoalKeyId != goalKey.GoalKeyId).ToList(); //remove delete contributor from list

                decimal valueToBeAchive = isNegativeFlow ? Convert.ToDecimal(parentGoalKeyDetails.StartValue - parentGoalKeyDetails.TargetValue) : Convert.ToDecimal(parentGoalKeyDetails.TargetValue - parentGoalKeyDetails.StartValue);
                foreach (GoalKey item in allContributors)
                {
                    allAssignValue = isNegativeFlow ? allAssignValue + Convert.ToDecimal(item.StartValue - item.TargetValue) : allAssignValue + Convert.ToDecimal(item.TargetValue - item.StartValue);
                }
                if (valueToBeAchive > allAssignValue)
                {
                    remainingBucket = valueToBeAchive - allAssignValue;
                    if (!isKrDelete)
                        await notificationService.ContributorReducedTarget(goalKey, goalObjective, userIdentity, parentGoalKeyDetails, jwtToken).ConfigureAwait(false);
                }
            }
            return remainingBucket;
        }
        private async Task RoleOverUpdate(GoalKey goalKey, UserIdentity userIdentity, string jwtToken, GoalObjective goalObjective)
        {
            if (goalKey.ImportedId > 0)
            {
                bool isNegativeFlow = goalKey.StartValue > goalKey.TargetValue;
                decimal remainingParentKrScore = await ScoreRoleOverKrValue(goalKey, userIdentity, isNegativeFlow, goalObjective, jwtToken, true).ConfigureAwait(false);
                KrValueUpdate krValueUpdate = new()
                {
                    GoalKeyId = goalKey.GoalKeyId,
                    CurrentValue = goalKey.CurrentValue ?? 0,
                    Year = goalObjective.Year,
                    ConfidenceId = goalKey.ConfidenceId
                };
                await progressBarCalculationService.UpdateKrValue(krValueUpdate, userIdentity, jwtToken, goalKey, false, false, true, remainingParentKrScore);
                GoalKey goalKeyDetails = await goalKeyRepo.FirstOrDefaultAsync(x => x.GoalKeyId == goalKey.ImportedId && x.IsActive == true);
                await notificationService.ContributorAssignedDeleted(goalKey, goalObjective, userIdentity, goalKeyDetails, jwtToken).ConfigureAwait(false);
            }

        }

        private async Task<List<SoDetailsRecommendation>> GetSoDetailsForRecommendation(List<SoDetails> soDetails, string selectdSo)
        {
            List<SoDetailsRecommendation> soRecommendations = new();
            foreach (SoDetails item in soDetails)
            {
                SoDetailsRecommendation data = new ();
                data.SoDetailsId = item.SoDetailsId;
                data.SoName = item.SoName;
                data.isSelected = item.SoName == selectdSo;
                soRecommendations.Add(data);
            }
            return soRecommendations;

        }


        #endregion
    }
}
