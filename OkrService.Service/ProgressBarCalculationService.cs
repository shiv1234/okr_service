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
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;


namespace OKRService.Service
{
    public class ProgressBarCalculationService : BaseService, IProgressBarCalculationService
    {
        private readonly ICommonService commonService;
        private readonly INotificationService notificationService;
        private readonly IConfidenceService _confidenceService;
        private readonly IRepositoryAsync<GoalKey> goalKeyRepo;
        private readonly IRepositoryAsync<GoalObjective> goalObjectiveRepo;
        private readonly IRepositoryAsync<GoalKeyHistory> goalKeyHistoryRepo;
        private readonly IRepositoryAsync<TeamCycleDetails> _teamCycleDetailsRepo;
        private readonly IRepositoryAsync<RecognitionAudit> _recognitionAuditRepo;
        private readonly IRepositoryAsync<NotificationsDetails> _NotificationsDetailsRepo;
        private readonly IRepositoryAsync<SoSettings> _soSettingsRepo;
        private readonly IStrategicObjectiveService strategicObjective;
        private readonly IRepositoryAsync<SoGoalMapping> _soGoalMapping;

        public ILogger<ProgressBarCalculationService> logger { get; set; }
        public ProgressBarCalculationService(IServicesAggregator servicesAggregateService,
            ILogger<ProgressBarCalculationService> _logger, ICommonService commonServices, IConfidenceService confidenceService,
            INotificationService notification, IStrategicObjectiveService _strategicObjective) : base(servicesAggregateService, _logger)
        {
            goalKeyRepo = UnitOfWorkAsync.RepositoryAsync<GoalKey>();
            goalObjectiveRepo = UnitOfWorkAsync.RepositoryAsync<GoalObjective>();
            commonService = commonServices;
            _confidenceService = confidenceService;
            goalKeyHistoryRepo = UnitOfWorkAsync.RepositoryAsync<GoalKeyHistory>();
            notificationService = notification;
            logger = _logger;
            _teamCycleDetailsRepo = UnitOfWorkAsync.RepositoryAsync<TeamCycleDetails>();
            _recognitionAuditRepo = UnitOfWorkAsync.RepositoryAsync<RecognitionAudit>();
            _NotificationsDetailsRepo = UnitOfWorkAsync.RepositoryAsync<NotificationsDetails>();
            _soSettingsRepo = UnitOfWorkAsync.RepositoryAsync<SoSettings>();
            strategicObjective = _strategicObjective;
            _soGoalMapping = UnitOfWorkAsync.RepositoryAsync<SoGoalMapping>();
        }
        public async Task<KrCalculationResponse> UpdateKrValue(KrValueUpdate krValueUpdate, UserIdentity userIdentity,
            string token, GoalKey goalKeyRecord = null, bool isScoreUpdate = false, bool isEngagement = false, bool isScoreRoleOverRequired = false, decimal remainingParentKrScore = 0, bool IsContriMetricValueChanged = false)
        {
            KrCalculationResponse krCalculationResponse = new();
            bool isAchieved = false;
            decimal objectiveScore = 0.00M;
            decimal realScore = 0.00M;
            bool isScoreChanged = false;
            List<long> krIds = new();
            List<long> objIds = new();
            List<long> empIdsForSignalR = new();
            GoalKey keyDetails = new();
            if (goalKeyRecord == null)
                keyDetails = goalKeyRepo.GetQueryable().AsNoTracking().FirstOrDefault(x => x.GoalKeyId == krValueUpdate.GoalKeyId && (x.IsActive ?? true));
            else
                keyDetails = goalKeyRecord;

            if (keyDetails == null) return krCalculationResponse;
            if (keyDetails.CurrentValue != krValueUpdate.CurrentValue)
                isScoreChanged = true;
            string goalKeyJson = JsonConvert.SerializeObject(keyDetails);
            TeamCycleDetails quarterDetails = _teamCycleDetailsRepo.FirstOrDefaultAsync(x => x.TeamCycleDetailId == keyDetails.CycleId).Result;
            if (quarterDetails == null) return krCalculationResponse;

            if (quarterDetails != null)
            {
                decimal ownProgress = Convert.ToDecimal(krValueUpdate.CurrentValue - keyDetails.StartValue);
                decimal totalProgressToAchive = Convert.ToDecimal(keyDetails.TargetValue - keyDetails.StartValue);

                decimal MyownProgress = Convert.ToDecimal(krValueUpdate.CurrentValue - keyDetails.OwnStartValue);
                decimal MytotalProgressToAchive = Convert.ToDecimal(keyDetails.OwnTargetValue - keyDetails.OwnStartValue);
                int mailLoop = 0;
                string updatedGoalKeyJson = string.Empty;
                //bool isConfidenceChanged = false;
                //if (keyDetails.ConfidenceId != krValueUpdate.ConfidenceId)
                //{
                //    isConfidenceChanged = true;
                //    // Call AuditEngagementReport for Confidence
                //    await commonService.AuditEngagementReport(new CreateEngagementReportRequest
                //    {
                //        EmployeeId = userIdentity.EmployeeId,
                //        EngagementTypeId = Constants.Engagement_ConfidenceUpdate,
                //    }).ConfigureAwait(false);
                //}
                if (keyDetails.MetricId == (int)Metrics.Currency || keyDetails.MetricId == (int)Metrics.Numbers)
                {
                    long finalGoalKeyId = 0;
                    GoalKey finalKey = new();
                    decimal? variance = krValueUpdate.CurrentValue - keyDetails.CurrentValue;
                    decimal? currentValue = ownProgress + keyDetails.ContributorValue;
                    keyDetails.CurrentValue = krValueUpdate.CurrentValue;
                    keyDetails.UpdatedBy = userIdentity.EmployeeId;
                    keyDetails.UpdatedOn = Convert.ToDateTime(DateTime.UtcNow.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));
                    decimal? score = (currentValue / totalProgressToAchive) * 100;
                    if (score < 0)
                        keyDetails.Score = 0;
                    else
                        keyDetails.Score = Math.Round(score ?? 0) > 100 ? 100 : Math.Round(score ?? 0);
                    decimal myscore = MytotalProgressToAchive == 0 ? 0 : (MyownProgress / MytotalProgressToAchive) * 100;
                    realScore = myscore;
                    keyDetails.MyScore = commonService.KeyScore(myscore);
                    int progress = commonService.GetProgressIdWithFormula(keyDetails.DueDate, Convert.ToDateTime(quarterDetails.CycleStartDate), Convert.ToDateTime(quarterDetails.CycleEndDate), keyDetails.Score, Constants.Zero);
                    keyDetails.Progress = progress;
                    //keyDetails.ConfidenceId = krValueUpdate.ConfidenceId;
                    krIds.Add(keyDetails.GoalKeyId);
                    if (isScoreUpdate)
                        keyDetails.IsScored = true;

                    UpdateGoalKeyAndMaintainHistory(keyDetails, userIdentity);
                    // empIdsForSignalR.Add((long)keyDetails.EmployeeId);
                    if (keyDetails.Score < 100)
                        await RemoveRecognition(keyDetails.GoalKeyId, userIdentity).ConfigureAwait(false);
                    updatedGoalKeyJson = JsonConvert.SerializeObject(keyDetails);
                    if (keyDetails.IsGroupTarget)
                    {
                        finalGoalKeyId = keyDetails.GoalKeyId;
                        finalKey = keyDetails;
                    }
                    //insert record in confidence Audit       
                    //if (isConfidenceChanged)
                    //{
                    //    var audit = new ConfidenceAuditRequest
                    //    {
                    //        ConfidenceId = keyDetails.ConfidenceId,
                    //        EmployeeId = (long)keyDetails.EmployeeId,
                    //        ImportedId = keyDetails.ImportedId ?? 0,
                    //        GoalKeyId = keyDetails.GoalKeyId,
                    //        CycleId = keyDetails.CycleId ?? 0
                    //    };
                    //    await _confidenceService.Audit(audit, userIdentity).ConfigureAwait(false);
                    //}

                    //insert record in progress Audit                  
                    KRProgressAuditRequest krProgressAuditRequest = new KRProgressAuditRequest()
                    {
                        GoalKeyId = keyDetails.GoalKeyId,
                        ImportedId = keyDetails.ImportedId ?? 0,
                        EmployeeId = (long)keyDetails.EmployeeId,
                        Score = keyDetails.Score,
                        CurrentValue = keyDetails.CurrentValue ?? 0,
                        MyScore = keyDetails.MyScore,
                        ContributorValue = keyDetails.ContributorValue ?? 0,
                        CycleId = keyDetails.CycleId ?? 0
                    };
                    await commonService.KrProgressAudit(krProgressAuditRequest, userIdentity).ConfigureAwait(false);
                    long? previousContributor = 0;

                    if (keyDetails.ImportedId > 0)
                    {
                        long importedId = keyDetails.ImportedId ?? 0;
                        do
                        {
                            mailLoop += 1;
                            GoalKey goalKeyDetails = goalKeyRepo.GetQueryable().AsTracking().FirstOrDefault(x => x.GoalKeyId == importedId);
                            if (goalKeyDetails == null)
                                break;

                            decimal? contributorValue = goalKeyDetails.ContributorValue;
                            if (goalKeyDetails.IsGroupTarget && keyDetails.IsGroupTarget)
                            {
                                //contributorValue = goalKeyDetails.ContributorValue + variance;
                                goalKeyDetails.ContributorValue = contributorValue;
                                //if (goalKeyDetails.IsGroupTarget && keyDetails.IsGroupTarget)
                                goalKeyDetails.CurrentValue = keyDetails.CurrentValue;

                            }
                            else
                            {

                                contributorValue = keyDetails.TargetValue > keyDetails.StartValue ? goalKeyDetails.ContributorValue + variance : goalKeyDetails.ContributorValue - variance;
                                goalKeyDetails.ContributorValue = contributorValue;
                            }

                            decimal? sourceScore = (contributorValue + (goalKeyDetails.CurrentValue - goalKeyDetails.StartValue)) / Math.Round((goalKeyDetails.TargetValue ?? 0) - (goalKeyDetails.StartValue ?? 0)) * 100;
                            if (sourceScore < 0)
                                goalKeyDetails.Score = 0;
                            else if (sourceScore > 100)
                                goalKeyDetails.Score = 100;
                            else
                                goalKeyDetails.Score = Math.Round(sourceScore ?? 0);

                            int sourceProgress = commonService.GetProgressIdWithFormula(goalKeyDetails.DueDate, Convert.ToDateTime(quarterDetails.CycleStartDate), Convert.ToDateTime(quarterDetails.CycleEndDate), goalKeyDetails.Score, Constants.Zero);
                            goalKeyDetails.Progress = sourceProgress;
                            goalKeyDetails.UpdatedBy = userIdentity.EmployeeId;
                            goalKeyDetails.UpdatedOn = Convert.ToDateTime(DateTime.UtcNow.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));
                            krIds.Add(goalKeyDetails.GoalKeyId);
                            //update parent score
                            if (isScoreRoleOverRequired && remainingParentKrScore > 0)
                            {
                                bool isNegativeFlow = goalKeyDetails.StartValue > goalKeyDetails.TargetValue;
                                if (isNegativeFlow)
                                    goalKeyDetails.OwnStartValue = goalKeyDetails.OwnStartValue + remainingParentKrScore;
                                else
                                    goalKeyDetails.OwnTargetValue = goalKeyDetails.OwnTargetValue + remainingParentKrScore;

                                //reset remainingParentKrScore
                                remainingParentKrScore = 0;
                            }

                            UpdateGoalKeyAndMaintainHistory(goalKeyDetails, userIdentity);
                            empIdsForSignalR.Add((long)goalKeyDetails.EmployeeId);
                            if (goalKeyDetails.IsGroupTarget)
                            {
                                finalGoalKeyId = goalKeyDetails.GoalKeyId;
                                finalKey = goalKeyDetails;
                            }
                            if (goalKeyDetails.Score < 100)
                                await RemoveRecognition(goalKeyDetails.GoalKeyId, userIdentity).ConfigureAwait(false);

                            importedId = goalKeyDetails.ImportedId ?? 0;

                            if (isScoreUpdate && mailLoop == 1)
                            {
                                if (isScoreChanged)
                                    await notificationService.UpdateProgress(previousContributor == 0 ? userIdentity.EmployeeId : previousContributor, goalKeyDetails, token, krValueUpdate.GoalKeyId, krValueUpdate.CurrentValue, krValueUpdate.Year).ConfigureAwait(false);
                                // Call signalR to broadcast
                                if (goalKeyDetails.EmployeeId > 0 && goalKeyDetails.EmployeeId != null)
                                {
                                    SignalrRequestModel signalrRequestModel = new SignalrRequestModel()
                                    {
                                        EmployeeId = goalKeyDetails.EmployeeId,
                                        BroadcastTopic = Constants.TopicUpdateKrScore
                                    };
                                    await commonService.CallSignalRFunctionForContributors(signalrRequestModel).ConfigureAwait(false);
                                }
                            }

                            previousContributor = goalKeyDetails.EmployeeId;

                            if (goalKeyDetails.GoalObjectiveId != 0)
                            {
                                ///Update OKR score
                                UpdateGoalObjectScore(goalKeyDetails, quarterDetails);
                                objIds.Add(goalKeyDetails.GoalObjectiveId);
                            }
                        }
                        while (importedId != 0);
                    }
                    if (finalGoalKeyId > 0 && keyDetails.IsGroupTarget)
                    {
                        await UpdateGroupAlignmentScore(finalKey, quarterDetails, userIdentity);
                    }
                }
                else if (keyDetails.MetricId == (int)Metrics.Percentage)
                {
                    long sourceId = keyDetails.Source != 0 ? keyDetails.Source : keyDetails.GoalKeyId;

                    keyDetails.CurrentValue = krValueUpdate.CurrentValue;
                    keyDetails.UpdatedBy = userIdentity.EmployeeId;
                    keyDetails.UpdatedOn = Convert.ToDateTime(DateTime.UtcNow.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));
                    decimal myscore = MytotalProgressToAchive == 0 ? (krValueUpdate.CurrentValue > 0 ? 100 : 0) : (MyownProgress / MytotalProgressToAchive) * 100;
                    realScore = myscore;
                    keyDetails.MyScore = commonService.KeyScore(myscore);
                    keyDetails.Score = Score(keyDetails, keyDetails.MyScore, totalProgressToAchive, ownProgress, MytotalProgressToAchive);
                    int progress = commonService.GetProgressIdWithFormula(keyDetails.DueDate, Convert.ToDateTime(quarterDetails.CycleStartDate), Convert.ToDateTime(quarterDetails.CycleEndDate), keyDetails.Score, Constants.Zero);
                    keyDetails.Progress = progress;
                    //keyDetails.ConfidenceId = krValueUpdate.ConfidenceId;
                    //if (keyDetails.GoalStatusId == (int)GoalStatus.Public && isScoreUpdate)
                    //{
                    //    //var allKeys = goalKeyRepo.GetQueryable().AsNoTracking().Where(x => (x.GoalKeyId == keyDetails.GoalKeyId || x.ImportedId == keyDetails.GoalKeyId) && x.IsActive == true).ToList().ToList();
                    //    //keyDetails.ContributorValue = await GetContributorScoreForPercentage(allKeys, keyDetails).ConfigureAwait(true);
                    //    var allKeys = goalKeyRepo.GetQueryable().AsNoTracking().Where(x => x.ImportedId == keyDetails.GoalKeyId && x.IsActive == true).ToList().ToList();
                    //    //keyDetails.ContributorValue = allKeys.Sum(x => x.CurrentValue);
                    //    keyDetails.ContributorValue = await GetContributorValueForPercentage(allKeys);
                    //}

                    krIds.Add(keyDetails.GoalKeyId);
                    if (isScoreUpdate)
                        keyDetails.IsScored = true;
                    await UpdateGoalKeyAndMaintainHistoryAsync(keyDetails, userIdentity);
                    //empIdsForSignalR.Add((long)keyDetails.EmployeeId);
                    if (keyDetails.Score < 100)
                        await RemoveRecognition(keyDetails.GoalKeyId, userIdentity).ConfigureAwait(false);
                    updatedGoalKeyJson = JsonConvert.SerializeObject(keyDetails);

                    //insert record in progress Audit                  
                    KRProgressAuditRequest krProgressAuditRequest = new()
                    {
                        GoalKeyId = keyDetails.GoalKeyId,
                        ImportedId = keyDetails.ImportedId ?? 0,
                        EmployeeId = (long)keyDetails.EmployeeId,
                        Score = keyDetails.Score,
                        CurrentValue = keyDetails.CurrentValue ?? 0,
                        MyScore = keyDetails.MyScore,
                        ContributorValue = keyDetails.ContributorValue ?? 0,
                        CycleId = keyDetails.CycleId ?? 0
                    };
                    await commonService.KrProgressAudit(krProgressAuditRequest, userIdentity).ConfigureAwait(false);
                    long? previousContributor = 0;

                    if (keyDetails.ImportedId > 0 && !keyDetails.IsGroupTarget)
                    {
                        long importedId = keyDetails.ImportedId ?? 0;
                        do
                        {
                            mailLoop += 1;
                            GoalKey goalKeyDetails = goalKeyRepo.GetQueryable().AsNoTracking().FirstOrDefault(x => x.GoalKeyId == importedId);
                            if (goalKeyDetails == null)
                                break;

                            goalKeyDetails.ContributorValue = 0;
                            decimal ownerProgress = Convert.ToDecimal(goalKeyDetails.CurrentValue - goalKeyDetails.StartValue);
                            decimal ownerOwnTargetToAchive = Convert.ToDecimal(goalKeyDetails.OwnTargetValue - goalKeyDetails.OwnStartValue);
                            decimal ownertotalProgressToAchive = Convert.ToDecimal(goalKeyDetails.TargetValue - goalKeyDetails.StartValue);
                            goalKeyDetails.Score = Score(goalKeyDetails, goalKeyDetails.MyScore, ownertotalProgressToAchive, ownerProgress, ownerOwnTargetToAchive);

                            int sourceProgress = commonService.GetProgressIdWithFormula(goalKeyDetails.DueDate, Convert.ToDateTime(quarterDetails.CycleStartDate), Convert.ToDateTime(quarterDetails.CycleEndDate), goalKeyDetails.Score, Constants.Zero);
                            goalKeyDetails.Progress = sourceProgress;
                            goalKeyDetails.UpdatedBy = userIdentity.EmployeeId;
                            goalKeyDetails.UpdatedOn = Convert.ToDateTime(DateTime.UtcNow.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));
                            krIds.Add(goalKeyDetails.GoalKeyId);
                            //update parent score
                            if (isScoreRoleOverRequired && remainingParentKrScore > 0)
                            {
                                bool isNegativeFlow = goalKeyDetails.StartValue > goalKeyDetails.TargetValue;
                                if (isNegativeFlow)
                                    goalKeyDetails.OwnStartValue = goalKeyDetails.OwnStartValue + remainingParentKrScore;
                                else
                                    goalKeyDetails.OwnTargetValue = goalKeyDetails.OwnTargetValue + remainingParentKrScore;

                                //reset remainingParentKrScore
                                remainingParentKrScore = 0;
                            }
                            //if (keyDetails.GoalStatusId == (int)GoalStatus.Public && isScoreUpdate)
                            //{
                            //    //var keys = goalKeyRepo.GetQueryable().AsNoTracking().Where(x => (x.GoalKeyId == goalKeyDetails.GoalKeyId || x.ImportedId == goalKeyDetails.GoalKeyId) && x.IsActive == true).ToList().ToList();
                            //    //goalKeyDetails.ContributorValue = await GetContributorScoreForPercentage(keys, goalKeyDetails).ConfigureAwait(true); ;
                            //    var keys = goalKeyRepo.GetQueryable().AsNoTracking().Where(x => x.ImportedId == goalKeyDetails.GoalKeyId && x.IsActive == true).ToList().ToList();
                            //    //await GetContributorScoreForPercentage(keys, goalKeyDetails).ConfigureAwait(true); 
                            //    goalKeyDetails.ContributorValue = await GetContributorValueForPercentage(keys);

                            //}
                            await UpdateGoalKeyAndMaintainHistoryAsync(goalKeyDetails, userIdentity);
                            empIdsForSignalR.Add((long)goalKeyDetails.EmployeeId);
                            if (goalKeyDetails.Score < 100)
                                await RemoveRecognition(goalKeyDetails.GoalKeyId, userIdentity).ConfigureAwait(false);
                            //insert record in progress Audit                  
                            KRProgressAuditRequest krProgressAuditRequestForSource = new()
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
                            await commonService.KrProgressAudit(krProgressAuditRequestForSource, userIdentity).ConfigureAwait(false);

                            importedId = goalKeyDetails.ImportedId ?? 0;

                            if (isScoreUpdate && mailLoop == 1)
                            {
                                if (isScoreChanged)
                                    await notificationService.UpdateProgress(previousContributor == 0 ? userIdentity.EmployeeId : previousContributor, goalKeyDetails, token, krValueUpdate.GoalKeyId, krValueUpdate.CurrentValue, krValueUpdate.Year).ConfigureAwait(false);
                                // Call signalR to broadcast
                                if (goalKeyDetails.EmployeeId > 0 && goalKeyDetails.EmployeeId != null)
                                {
                                    SignalrRequestModel signalrRequestModel = new()
                                    {
                                        EmployeeId = goalKeyDetails.EmployeeId,
                                        BroadcastTopic = Constants.TopicUpdateKrScore
                                    };
                                    await commonService.CallSignalRFunctionForContributors(signalrRequestModel).ConfigureAwait(false);
                                }
                            }

                            previousContributor = goalKeyDetails.EmployeeId;

                            if (goalKeyDetails.GoalObjectiveId != 0)
                            {
                                ///Update OKR score
                                UpdateGoalObjectScore(goalKeyDetails, quarterDetails);
                                objIds.Add(goalKeyDetails.GoalObjectiveId);
                            }
                        }
                        while (importedId != 0);
                    }

                    if (keyDetails.IsGroupTarget)
                    {
                        await UpdateGroupAlignmentScoreForPercentageMetric(keyDetails, quarterDetails, userIdentity, sourceId, isScoreUpdate, token);
                    }
                }
                if (keyDetails.GoalObjectiveId != 0)
                {
                    ///Update OKR score
                    GoalObjective obj = UpdateGoalObjectScore(keyDetails, quarterDetails);
                    objectiveScore = obj.Score;
                    objIds.Add(keyDetails.GoalObjectiveId);
                }

                krCalculationResponse = new KrCalculationResponse()
                {
                    GoalKeyId = keyDetails.GoalKeyId,
                    GoalObjectiveId = keyDetails.GoalObjectiveId,
                    KeyDescription = keyDetails.KeyDescription,
                    Score = keyDetails.Score,
                    DueDate = keyDetails.DueDate,
                    ImportedType = keyDetails.ImportedType.GetValueOrDefault(),
                    ImportedId = keyDetails.ImportedId.GetValueOrDefault(),
                    CreatedBy = keyDetails.CreatedBy,
                    CreatedOn = keyDetails.CreatedOn,
                    UpdatedBy = keyDetails.UpdatedBy,
                    UpdatedOn = keyDetails.UpdatedOn,
                    IsActive = keyDetails.IsActive.GetValueOrDefault(),
                    Progress = keyDetails.Progress.GetValueOrDefault(),
                    EmployeeId = keyDetails.EmployeeId,
                    Source = keyDetails.Source,
                    StartDate = keyDetails.StartDate.GetValueOrDefault(),
                    MetricId = keyDetails.MetricId.GetValueOrDefault(),
                    AssignmentTypeId = keyDetails.AssignmentTypeId.GetValueOrDefault(),
                    CurrencyId = keyDetails.CurrencyId.GetValueOrDefault(),
                    CurrentValue = keyDetails.CurrentValue.GetValueOrDefault(),
                    TargetValue = keyDetails.TargetValue.GetValueOrDefault(),
                    KrStatusId = keyDetails.KrStatusId.GetValueOrDefault(),
                    CycleId = keyDetails.CycleId.GetValueOrDefault(),
                    CurrencyCode = keyDetails.CurrencyCode,
                    GoalStatusId = keyDetails.GoalStatusId.GetValueOrDefault(),
                    ContributorValue = keyDetails.ContributorValue.GetValueOrDefault(),
                    StartValue = keyDetails.StartValue.GetValueOrDefault(),
                    KeyNotes = keyDetails.KeyNotes,
                    MyScore = keyDetails.MyScore,
                    OwnStartValue = keyDetails.OwnStartValue,
                    OwnTargetValue = keyDetails.OwnTargetValue,
                    isAchieved = isAchieved,
                    OkrScore = objectiveScore,
                    ActualValue = commonService.GetActualScore(keyDetails.CurrentValue ?? 0, keyDetails.ContributorValue ?? 0, keyDetails.Score, keyDetails.MetricId ?? 0),
                    RealScore = commonService.GetRealScore(keyDetails, keyDetails),
                    ActualContribution = keyDetails.GoalStatusId == (int)GoalStatus.Public && !keyDetails.IsGroupTarget ? commonService.GetActualContribution(keyDetails, keyDetails) : 0,
                    OverallScorePercentage = keyDetails.MetricId == (int)MetricType.Percentage ? keyDetails.Score : keyDetails.IsGroupTarget ? keyDetails.Score : commonService.GetOverallScorePercentage(keyDetails),
                    OverallScore = Convert.ToDecimal(keyDetails?.CurrentValue + keyDetails?.ContributorValue) - Convert.ToDecimal(keyDetails?.StartValue),
                };

                // Call signalR to broadcast the all Contributor after group alignment score details
                if (isScoreUpdate && empIdsForSignalR.Count > 0)
                {
                    SignalrRequestModel signalrRequestModel = new()
                    {
                        BroadcastValue = empIdsForSignalR,
                        BroadcastTopic = Constants.TopicAddContributor
                    };
                    await commonService.CallSignalRFunctionForContributors(signalrRequestModel);
                }

                //call AuditEngagementReport
                if (isEngagement)//&& !isConfidenceChanged)
                {
                    await commonService.AuditEngagementReport(new CreateEngagementReportRequest
                    {
                        EmployeeId = userIdentity.EmployeeId,
                        EngagementTypeId = Constants.Engagement_UpdateOkrProgress
                    }).ConfigureAwait(false);

                }

                // Impersonate Audit Log
                if (userIdentity.IsImpersonatedUser && isScoreUpdate)
                {
                    AuditLogRequest auditLogRequest = new AuditLogRequest
                    {
                        ActivityName = Constants.UpdateProgress,
                        ActivityDescription = "Progress Updated Details- " + updatedGoalKeyJson,
                        TransactionId = keyDetails.GoalKeyId,
                        ActivityPreviousData = "GoalKey :" + goalKeyJson
                    };
                    await commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
                }
                if (isScoreUpdate)
                    await UpdateScore(krIds, objIds).ConfigureAwait(false);
            }

            return krCalculationResponse;
        }

        public async Task UpdateScore(List<long> krIds, List<long> objIds)
        {
            SoSettings soSettings = await _soSettingsRepo.FirstOrDefaultAsync(x => x.IsActive);
            if (soSettings.CalculationTechnique == (int)CalculationRollUp.AutoRollUp)
            {
                List<SoGoalMapping> soObjective = await _soGoalMapping.GetQueryable().Where(x => objIds.Contains(x.GoalId) && x.GoalTypeId == (int)GoalType.GoalObjective && x.IsActive).ToListAsync();
                List<SoGoalMapping> soKeyResults = await _soGoalMapping.GetQueryable().Where(x => krIds.Contains(x.GoalId) && x.GoalTypeId == (int)GoalType.GoalKey && x.IsActive).ToListAsync();
                List<long> soDetailIds = soObjective.Select(x => x.SoDetailsId).ToList();
                soDetailIds.AddRange(soKeyResults.Select(x => x.SoDetailsId).ToList());
                IEnumerable<long> distinctIds = soDetailIds.Distinct();
                foreach (long item in distinctIds)
                {
                    await strategicObjective.UpdateSoScoreAfterUpdatingKr(item).ConfigureAwait(false);
                }
            }
        }

        public void MaintainGoalKeyHistory(GoalKey goalKey, UserIdentity userIdentity)
        {
            GoalKeyHistory goalKeyHistory = new()
            {
                GoalKeyId = goalKey.GoalKeyId,
                CurrentValue = goalKey.CurrentValue,
                ContributorValue = goalKey.ContributorValue,
                Score = goalKey.Score,
                CreatedBy = userIdentity.EmployeeId,
                CreatedOn = DateTime.UtcNow,
                Progress = goalKey.Progress
            };
            goalKeyHistoryRepo.Add(goalKeyHistory);
            UnitOfWorkAsync.SaveChanges();
        }

        public void UpdateGoalKeyAndMaintainHistory(GoalKey goalKey, UserIdentity userIdentity)
        {
            goalKeyRepo.Update(goalKey);
            UnitOfWorkAsync.SaveChanges();
            MaintainGoalKeyHistory(goalKey, userIdentity);
        }


        public async Task MaintainGoalKeyHistoryAsync(GoalKey goalKey, UserIdentity userIdentity)
        {
            GoalKeyHistory goalKeyHistory = new GoalKeyHistory
            {
                GoalKeyId = goalKey.GoalKeyId,
                CurrentValue = goalKey.CurrentValue,
                ContributorValue = goalKey.ContributorValue,
                Score = goalKey.Score,
                CreatedBy = userIdentity.EmployeeId,
                CreatedOn = DateTime.UtcNow,
                Progress = goalKey.Progress
            };
            goalKeyHistoryRepo.Add(goalKeyHistory);
            UnitOfWorkAsync.SaveChanges();
        }

        public async Task UpdateGoalKeyAndMaintainHistoryAsync(GoalKey goalKey, UserIdentity userIdentity)
        {
            goalKeyRepo.Update(goalKey);
            UnitOfWorkAsync.SaveChanges();
            await MaintainGoalKeyHistoryAsync(goalKey, userIdentity);
        }

        public async Task<List<KrCalculationAlignmentMapResponse>> UpdateKrValueAlignmentMap(KrValueUpdate krValueUpdate,
            UserIdentity userIdentity, string token, GoalKey goalKeyRecord = null, bool isScoreUpdate = false)
        {
            KrCalculationAlignmentMapResponse krCalculationResponse;
            List<KrCalculationAlignmentMapResponse> krCalculationAlignmentMapResponses = new List<KrCalculationAlignmentMapResponse>();

            GoalKey keyDetails = new();
            if (goalKeyRecord == null)
                keyDetails = goalKeyRepo.GetQueryable().AsNoTracking().FirstOrDefault(x => x.GoalKeyId == krValueUpdate.GoalKeyId && (x.IsActive ?? true));
            else
                keyDetails = goalKeyRecord;

            string goalKeyJson = JsonConvert.SerializeObject(keyDetails);
            TeamCycleDetails quarterDetails = _teamCycleDetailsRepo.FirstOrDefaultAsync(x => x.TeamCycleDetailId == keyDetails.CycleId).Result;
            if (quarterDetails == null) return krCalculationAlignmentMapResponses;
            string updatedGoalKeyJson = string.Empty;
            if (quarterDetails != null)
            {
                decimal ownProgress = Convert.ToDecimal(krValueUpdate.CurrentValue - keyDetails.StartValue);
                decimal totalProgressToAchive = Convert.ToDecimal(keyDetails.TargetValue - keyDetails.StartValue);

                decimal MyownProgress = Convert.ToDecimal(krValueUpdate.CurrentValue - keyDetails.OwnStartValue);
                decimal MytotalProgressToAchive = Convert.ToDecimal(keyDetails.OwnTargetValue - keyDetails.OwnStartValue);

                decimal? variance = krValueUpdate.CurrentValue - keyDetails.CurrentValue;
                decimal? currentValue = (krValueUpdate.CurrentValue - keyDetails.StartValue) +
                                   keyDetails.ContributorValue;
                keyDetails.CurrentValue = krValueUpdate.CurrentValue;
                keyDetails.UpdatedBy = userIdentity.EmployeeId;
                keyDetails.UpdatedOn = Convert.ToDateTime(DateTime.UtcNow.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));
                decimal? score = (currentValue / (keyDetails.TargetValue - keyDetails.StartValue)) * 100;
                if (score < 0)
                {
                    keyDetails.Score = 0;
                }
                else
                {
                    keyDetails.Score = Math.Round(score ?? 0) > 100 ? 100 : Math.Round(score ?? 0);
                }

                int progress = commonService.GetProgressIdWithFormula(keyDetails.DueDate,
                    Convert.ToDateTime(quarterDetails.CycleStartDate), Convert.ToDateTime(quarterDetails.CycleEndDate),
                    keyDetails.Score, Constants.Zero);
                keyDetails.Progress = progress;
                decimal myscore = MytotalProgressToAchive == 0 ? 0 : (MyownProgress / MytotalProgressToAchive) * 100;
                keyDetails.MyScore = commonService.KeyScore(myscore);
                if (isScoreUpdate)
                    keyDetails.IsScored = true;

                UpdateGoalKeyAndMaintainHistory(keyDetails, userIdentity);
                if (keyDetails.Score < 100)
                    await RemoveRecognition(keyDetails.GoalKeyId, userIdentity).ConfigureAwait(false);
                updatedGoalKeyJson = JsonConvert.SerializeObject(keyDetails);
                //insert record in progress Audit                  
                KRProgressAuditRequest krProgressAuditRequest = new KRProgressAuditRequest()
                {
                    GoalKeyId = keyDetails.GoalKeyId,
                    ImportedId = keyDetails.ImportedId ?? 0,
                    EmployeeId = (long)keyDetails.EmployeeId,
                    Score = keyDetails.Score,
                    CurrentValue = keyDetails.CurrentValue ?? 0,
                    MyScore = keyDetails.MyScore,
                    ContributorValue = keyDetails.ContributorValue ?? 0,
                    CycleId = keyDetails.CycleId ?? 0
                };
                await commonService.KrProgressAudit(krProgressAuditRequest, userIdentity).ConfigureAwait(false);

                krCalculationResponse = new()
                {
                    KrId = keyDetails.GoalKeyId,
                    KrScore = Math.Round(keyDetails.Score),
                    KrCurrentValue = keyDetails.CurrentValue.GetValueOrDefault(),
                };

                ///In and Out Value

                if (keyDetails.MetricId == (int)Metrics.Currency && keyDetails.CurrencyId == (int)CurrencyValues.Dollar)
                {
                    krCalculationResponse.CurrencyInValue = Constants.DollarSymbol + Math.Round(Math.Abs(keyDetails.ContributorValue ?? 0));
                    krCalculationResponse.CurrencyOutValue = Constants.DollarSymbol + Math.Abs(krValueUpdate.CurrentValue);
                }
                else if (keyDetails.MetricId == (int)Metrics.Currency && keyDetails.CurrencyId == (int)CurrencyValues.Euro)
                {
                    krCalculationResponse.CurrencyInValue = Constants.EuroSymbol + Math.Round(Math.Abs(keyDetails.ContributorValue ?? 0));
                    krCalculationResponse.CurrencyOutValue = Constants.EuroSymbol + Math.Abs(krValueUpdate.CurrentValue);
                }
                else if (keyDetails.MetricId == (int)Metrics.Currency && keyDetails.CurrencyId == (int)CurrencyValues.Pound)
                {
                    krCalculationResponse.CurrencyInValue = Constants.PoundSymbol + Math.Round(Math.Abs(keyDetails.ContributorValue ?? 0));
                    krCalculationResponse.CurrencyOutValue = Constants.PoundSymbol + Math.Abs(krValueUpdate.CurrentValue);
                }
                else if (keyDetails.MetricId == (int)Metrics.Currency && keyDetails.CurrencyId == (int)CurrencyValues.Rupee)
                {
                    krCalculationResponse.CurrencyInValue = Constants.RupeeSymbol + Math.Round(Math.Abs(keyDetails.ContributorValue ?? 0));
                    krCalculationResponse.CurrencyOutValue = Constants.RupeeSymbol + Math.Abs(krValueUpdate.CurrentValue);
                }
                else if (keyDetails.MetricId == (int)Metrics.Currency && keyDetails.CurrencyId == (int)CurrencyValues.Yen)
                {
                    krCalculationResponse.CurrencyInValue = Constants.YenSymbol + Math.Round(Math.Abs(keyDetails.ContributorValue ?? 0));
                    krCalculationResponse.CurrencyOutValue = Constants.YenSymbol + Math.Abs(krValueUpdate.CurrentValue);
                }
                else
                {
                    krCalculationResponse.InValue = Math.Round(Math.Abs(keyDetails.ContributorValue ?? 0));
                    krCalculationResponse.OutValue = Math.Abs(krValueUpdate.CurrentValue);

                }

                if (keyDetails.GoalObjectiveId != 0)
                {
                    ///Update OKR score
                    GoalObjective objectiveDetails = UpdateGoalObjectScore(keyDetails, quarterDetails);
                    krCalculationResponse.OkrScore = commonService.KeyScore(objectiveDetails.Score);
                    krCalculationResponse.OkrId = keyDetails.GoalObjectiveId;

                }

                krCalculationAlignmentMapResponses.Add(krCalculationResponse);

                long? previousContributor = 0;

                if (keyDetails.ImportedId > 0)
                {
                    int count = 0;
                    long importedId = keyDetails.ImportedId ?? 0;
                    do
                    {
                        GoalKey goalKeyDetails = new ();
                        goalKeyDetails = goalKeyRepo.GetQueryable().AsNoTracking()
                            .FirstOrDefault(x => x.GoalKeyId == importedId && (x.IsActive ?? true));
                        if (goalKeyDetails == null)
                            break;
                        decimal? contributorValue = goalKeyDetails.ContributorValue + variance;
                        goalKeyDetails.ContributorValue = contributorValue;

                        List<GoalKey> upperLevelContributors = goalKeyRepo.GetQueryable().AsNoTracking()
                            .Where(x => x.ImportedId == goalKeyDetails.GoalKeyId && (x.IsActive ?? true)).ToList();

                        decimal? sourceScore =
                            (contributorValue + (goalKeyDetails.CurrentValue - goalKeyDetails.StartValue)) /
                            Math.Round((goalKeyDetails.TargetValue ?? 0) - (goalKeyDetails.StartValue ?? 0)) * 100;
                        if (sourceScore < 0)
                            goalKeyDetails.Score = 0;
                        else if (sourceScore > 100)
                            goalKeyDetails.Score = 100;
                        else
                            goalKeyDetails.Score = Math.Round(sourceScore ?? 0);

                        int sourceProgress = commonService.GetProgressIdWithFormula(goalKeyDetails.DueDate,
                            Convert.ToDateTime(quarterDetails.CycleStartDate),
                            Convert.ToDateTime(quarterDetails.CycleEndDate), goalKeyDetails.Score,
                            Constants.Zero);
                        goalKeyDetails.Progress = sourceProgress;
                        goalKeyDetails.UpdatedBy = userIdentity.EmployeeId;
                        goalKeyDetails.UpdatedOn = Convert.ToDateTime(DateTime.UtcNow.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));

                        UpdateGoalKeyAndMaintainHistory(goalKeyDetails, userIdentity);

                        if (goalKeyDetails.Score < 100)
                            await RemoveRecognition(goalKeyDetails.GoalKeyId, userIdentity).ConfigureAwait(false);
                        //insert record in progress Audit                  
                        KRProgressAuditRequest krProgressAuditRequestForSource = new()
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
                        await commonService.KrProgressAudit(krProgressAuditRequestForSource, userIdentity).ConfigureAwait(false);

                        importedId = goalKeyDetails.ImportedId ?? 0;

                        if (isScoreUpdate)
                        {
                            await Task.Run(async () =>
                            {
                                await notificationService
                                    .UpdateProgress(
                                        previousContributor == 0
                                            ? userIdentity.EmployeeId
                                            : previousContributor, goalKeyDetails, token, krValueUpdate.GoalKeyId, krValueUpdate.CurrentValue, krValueUpdate.Year).ConfigureAwait(false);
                            }).ConfigureAwait(false);

                            // Call signalR to broadcast
                            SignalrRequestModel signalrRequestModel = new()
                            {
                                EmployeeId = goalKeyDetails.EmployeeId,
                                BroadcastTopic = Constants.TopicUpdateKrValueAlignmentMap
                            };
                            await commonService.CallSignalRFunctionForContributors(signalrRequestModel);
                        }


                        krCalculationResponse = new()
                        {
                            KrId = goalKeyDetails.GoalKeyId,
                            KrScore = Math.Round(goalKeyDetails.Score),
                            KrCurrentValue = goalKeyDetails.CurrentValue.GetValueOrDefault(),
                        };

                        if (goalKeyDetails.MetricId == (int)Metrics.Currency && goalKeyDetails.CurrencyId == (int)CurrencyValues.Dollar)
                        {
                            decimal scoreInLoop = new decimal();
                            if (count == 0)
                            {
                                List<GoalKey> inValueOfNextLevelUser =
                                    upperLevelContributors.Where(x => x.EmployeeId == userIdentity.EmployeeId).ToList();
                                foreach (GoalKey item in inValueOfNextLevelUser)
                                {
                                    scoreInLoop = scoreInLoop + item.CurrentValue ?? 0;
                                }
                                krCalculationResponse.CurrencyInValue = Constants.DollarSymbol + Math.Round(Math.Abs(scoreInLoop));

                            }
                            else
                            {
                                List<GoalKey> inValueOfNextLevelUser =
                                    upperLevelContributors.Where(x => x.EmployeeId == previousContributor).ToList();
                                foreach (GoalKey item in inValueOfNextLevelUser)
                                {
                                    scoreInLoop = scoreInLoop + item.CurrentValue ?? 0;
                                }
                                krCalculationResponse.CurrencyInValue = Constants.DollarSymbol + Math.Round(Math.Abs(scoreInLoop));
                            }
                            krCalculationResponse.CurrencyOutValue = Constants.DollarSymbol + Math.Round(Math.Abs(goalKeyDetails.CurrentValue ?? 0));


                        }
                        else if (goalKeyDetails.MetricId == (int)Metrics.Currency && goalKeyDetails.CurrencyId == (int)CurrencyValues.Euro)
                        {
                            decimal scoreInLoop = new decimal();
                            if (count == 0)
                            {
                                List<GoalKey> inValueOfNextLevelUser =
                                    upperLevelContributors.Where(x => x.EmployeeId == userIdentity.EmployeeId).ToList();
                                foreach (GoalKey item in inValueOfNextLevelUser)
                                {
                                    scoreInLoop = scoreInLoop + item.CurrentValue ?? 0;
                                }
                                krCalculationResponse.CurrencyInValue = Constants.EuroSymbol + Math.Round(Math.Abs(scoreInLoop));

                            }
                            else
                            {
                                List<GoalKey> inValueOfNextLevelUser =
                                    upperLevelContributors.Where(x => x.EmployeeId == previousContributor).ToList();
                                foreach (GoalKey item in inValueOfNextLevelUser)
                                {
                                    scoreInLoop = scoreInLoop + item.CurrentValue ?? 0;
                                }
                                krCalculationResponse.CurrencyInValue = Constants.EuroSymbol + Math.Round(Math.Abs(scoreInLoop));
                            }
                            krCalculationResponse.CurrencyOutValue = Constants.EuroSymbol + Math.Round(Math.Abs(goalKeyDetails.CurrentValue ?? 0));


                        }
                        else if (goalKeyDetails.MetricId == (int)Metrics.Currency && goalKeyDetails.CurrencyId == (int)CurrencyValues.Pound)
                        {
                            decimal scoreInLoop = new decimal();
                            if (count == 0)
                            {
                                List<GoalKey> inValueOfNextLevelUser =
                                    upperLevelContributors.Where(x => x.EmployeeId == userIdentity.EmployeeId).ToList();
                                foreach (GoalKey item in inValueOfNextLevelUser)
                                {
                                    scoreInLoop = scoreInLoop + item.CurrentValue ?? 0;
                                }
                                krCalculationResponse.CurrencyInValue = Constants.PoundSymbol + Math.Round(Math.Abs(scoreInLoop));

                            }
                            else
                            {
                                List<GoalKey> inValueOfNextLevelUser =
                                    upperLevelContributors.Where(x => x.EmployeeId == previousContributor).ToList();
                                foreach (GoalKey item in inValueOfNextLevelUser)
                                {
                                    scoreInLoop = scoreInLoop + item.CurrentValue ?? 0;
                                }
                                krCalculationResponse.CurrencyInValue = Constants.PoundSymbol + Math.Round(Math.Abs(scoreInLoop));
                            }
                            krCalculationResponse.CurrencyOutValue = Constants.PoundSymbol + Math.Round(Math.Abs(goalKeyDetails.CurrentValue ?? 0));

                        }
                        else if (goalKeyDetails.MetricId == (int)Metrics.Currency && goalKeyDetails.CurrencyId == (int)CurrencyValues.Rupee)
                        {
                            decimal scoreInLoop = new();
                            if (count == 0)
                            {
                                List<GoalKey> inValueOfNextLevelUser =
                                    upperLevelContributors.Where(x => x.EmployeeId == userIdentity.EmployeeId).ToList();
                                foreach (GoalKey item in inValueOfNextLevelUser)
                                {
                                    scoreInLoop = scoreInLoop + item.CurrentValue ?? 0;
                                }
                                krCalculationResponse.CurrencyInValue = Constants.RupeeSymbol + Math.Round(Math.Abs(scoreInLoop));

                            }
                            else
                            {
                                List<GoalKey> inValueOfNextLevelUser =
                                    upperLevelContributors.Where(x => x.EmployeeId == previousContributor).ToList();
                                foreach (GoalKey item in inValueOfNextLevelUser)
                                {
                                    scoreInLoop = scoreInLoop + item.CurrentValue ?? 0;
                                }
                                krCalculationResponse.CurrencyInValue = Constants.RupeeSymbol + Math.Round(Math.Abs(scoreInLoop));
                            }
                            krCalculationResponse.CurrencyOutValue = Constants.RupeeSymbol + Math.Round(Math.Abs(goalKeyDetails.CurrentValue ?? 0));

                        }
                        else if (goalKeyDetails.MetricId == (int)Metrics.Currency && goalKeyDetails.CurrencyId == (int)CurrencyValues.Yen)
                        {
                            decimal scoreInLoop = new();
                            if (count == 0)
                            {
                                List<GoalKey> inValueOfNextLevelUser =
                                    upperLevelContributors.Where(x => x.EmployeeId == userIdentity.EmployeeId).ToList();
                                foreach (GoalKey item in inValueOfNextLevelUser)
                                {
                                    scoreInLoop = scoreInLoop + item.CurrentValue ?? 0;
                                }
                                krCalculationResponse.CurrencyInValue = Constants.YenSymbol + Math.Round(Math.Abs(scoreInLoop));

                            }
                            else
                            {
                                List<GoalKey> inValueOfNextLevelUser =
                                    upperLevelContributors.Where(x => x.EmployeeId == previousContributor).ToList();
                                foreach (GoalKey item in inValueOfNextLevelUser)
                                {
                                    scoreInLoop = scoreInLoop + item.CurrentValue ?? 0;
                                }
                                krCalculationResponse.CurrencyInValue = Constants.YenSymbol + Math.Round(Math.Abs(scoreInLoop));
                            }
                            krCalculationResponse.CurrencyOutValue = Constants.YenSymbol + Math.Round(Math.Abs(goalKeyDetails.CurrentValue ?? 0));
                        }
                        else
                        {
                            decimal scoreInLoop = new();
                            if (count == 0)
                            {
                                List<GoalKey> inValueOfNextLevelUser =
                                    upperLevelContributors.Where(x => x.EmployeeId == userIdentity.EmployeeId).ToList();
                                foreach (GoalKey item in inValueOfNextLevelUser)
                                {
                                    scoreInLoop = scoreInLoop + item.CurrentValue ?? 0;
                                }
                                krCalculationResponse.InValue = Math.Abs(scoreInLoop);

                            }
                            else
                            {
                                List<GoalKey> inValueOfNextLevelUser =
                                    upperLevelContributors.Where(x => x.EmployeeId == previousContributor).ToList();
                                foreach (GoalKey item in inValueOfNextLevelUser)
                                {
                                    scoreInLoop = scoreInLoop + item.CurrentValue ?? 0;
                                }
                                krCalculationResponse.InValue = Math.Abs(scoreInLoop);
                            }
                            krCalculationResponse.OutValue = Math.Abs(goalKeyDetails.CurrentValue ?? 0);
                        }

                        previousContributor = goalKeyDetails.EmployeeId;

                        if (goalKeyDetails.GoalObjectiveId != 0)
                        {
                            ///Update OKR score
                            GoalObjective objectiveDetails = UpdateGoalObjectScore(keyDetails, quarterDetails);
                            krCalculationResponse.OkrScore = objectiveDetails.Score;
                            krCalculationResponse.OkrId = goalKeyDetails.GoalObjectiveId;
                        }

                        krCalculationAlignmentMapResponses.Add(krCalculationResponse);

                    } while (importedId != 0);
                }


                if (keyDetails.GoalObjectiveId != 0)
                {
                    ///Update OKR score
                    UpdateGoalObjectScore(keyDetails, quarterDetails);
                }
            }

            await commonService.AuditEngagementReport(new CreateEngagementReportRequest { EmployeeId = userIdentity.EmployeeId, EngagementTypeId = Constants.Engagement_UpdateOkrProgress }).ConfigureAwait(false);

            // Impersonate Audit Log
            if (userIdentity.IsImpersonatedUser && isScoreUpdate)
            {
                AuditLogRequest auditLogRequest = new()
                {
                    ActivityName = Constants.UpdateProgress,
                    ActivityDescription = "Progress Updated From Alignment Map Details- " + updatedGoalKeyJson,
                    TransactionId = keyDetails.GoalKeyId,
                    ActivityPreviousData = "GoalKey :" + goalKeyJson
                };
                await commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
            }

            return krCalculationAlignmentMapResponses;
        }

        public GoalObjective UpdateGoalObjectScore(GoalKey goalKey, TeamCycleDetails currentCycle)
        {
            GoalObjective objectiveDetails = goalObjectiveRepo.GetQueryable().AsTracking().FirstOrDefault(x => x.GoalObjectiveId == goalKey.GoalObjectiveId);
            List<GoalKey> objectiveKeyDetails = goalKeyRepo.GetQueryable().Where(x => x.GoalObjectiveId == objectiveDetails.GoalObjectiveId && x.KrStatusId == (int)KrStatus.Accepted && (x.IsActive ?? true)).ToList();
            if (objectiveKeyDetails.Count > 0)
            {
                decimal totalKrScore = objectiveKeyDetails.Sum(x => x.Score * x.WeightId) / objectiveKeyDetails.Sum(x => x.WeightId);
                int objProgressId = commonService.GetProgressIdWithFormula(objectiveDetails.EndDate, Convert.ToDateTime(currentCycle.CycleStartDate), Convert.ToDateTime(currentCycle.CycleEndDate), totalKrScore, Constants.Zero);

                objectiveDetails.Score = totalKrScore;
                objectiveDetails.Progress = objProgressId;
                goalObjectiveRepo.Update(objectiveDetails);
                UnitOfWorkAsync.SaveChanges();
            }
            return objectiveDetails;
        }

        private async Task RemoveRecognition(long goalKeyId, UserIdentity identity)
        {
            IQueryable<RecognitionAudit> getAudit = _recognitionAuditRepo.GetQueryable().AsTracking().Where(x => x.OriginalGoalKeyId == goalKeyId && x.IsActive);
            foreach (RecognitionAudit audit in getAudit)
            {
                audit.IsActive = false;
                audit.UpdatedBy = identity.EmployeeId;
                audit.UpdatedOn = DateTime.UtcNow;
                _recognitionAuditRepo.Update(audit);
            }

            //var getNotifications = _NotificationsDetailsRepo.GetQueryable().AsTracking().Where(x => x.NotificationOnId == goalKeyId && x.NotificationOnTypeId == 2 && x.IsDeleted == false && x.NotificationTypeId == 30).ToList();
            //foreach (var item in getNotifications)
            //{
            //    item.IsDeleted = true;
            //    item.UpdatedOn = DateTime.UtcNow;
            //    _NotificationsDetailsRepo.Update(item);
            //}
            //await UnitOfWorkAsync.SaveChangesAsync();
        }

        public decimal Score(GoalKey goalKey, decimal myScore, decimal totalProgressToAchive, decimal ownProgress, decimal ownProgressToAchive)
        {
            decimal finalScore = 0.0M;
            List<GoalKey> getContributoDetails = goalKeyRepo.GetQueryable().AsNoTracking().Where(x => x.IsActive == true && x.ImportedId == goalKey.GoalKeyId).ToList();
            int contriCount = getContributoDetails.Count;
            if (contriCount > 0 && !goalKey.IsGroupTarget)
            {
                decimal contriScore = getContributoDetails.Sum(x => x.Score);
                if (ownProgressToAchive != 0 || myScore != 0)
                {
                    contriScore = contriScore + myScore;
                    contriCount = contriCount + 1;
                }

                finalScore = Convert.ToDecimal(contriScore / contriCount);
                if (finalScore < 0)
                {
                    finalScore = 0;
                }
                else
                {
                    finalScore = Math.Round(finalScore, MidpointRounding.AwayFromZero) > 100 ? 100 : Math.Round(finalScore, MidpointRounding.AwayFromZero);
                }

            }
            else
            {
                decimal score = totalProgressToAchive == 0 ? 0 : Convert.ToDecimal((ownProgress / totalProgressToAchive) * 100);
                if (score < 0)
                {
                    finalScore = 0;
                }
                else
                {
                    finalScore = Math.Round(score) > 100 ? 100 : Math.Round(score, MidpointRounding.AwayFromZero);
                }
            }
            return finalScore;
        }
        public async Task<bool> UpdatePercentageScore(int cycleId)
        {
            List<GoalKey> getAllKr = goalKeyRepo.GetQueryable().Where(x => x.IsActive == true && x.CycleId == cycleId && x.MetricId == (int)Metrics.Percentage).OrderByDescending(x => x.GoalKeyId).ToListAsync().Result;
            foreach (GoalKey keyDetails in getAllKr)
            {
                TeamCycleDetails getCycleDeatails = _teamCycleDetailsRepo.GetQueryable().FirstOrDefaultAsync(x => x.TeamCycleDetailId == cycleId).Result;
                decimal ownProgress = Convert.ToDecimal(keyDetails.CurrentValue - keyDetails.StartValue);
                decimal totalProgressToAchive = Convert.ToDecimal(keyDetails.TargetValue - keyDetails.StartValue);

                decimal MyownProgress = Convert.ToDecimal(keyDetails.CurrentValue - keyDetails.OwnStartValue);
                decimal MytotalProgressToAchive = Convert.ToDecimal(keyDetails.OwnTargetValue - keyDetails.OwnStartValue);
                decimal myscore = MytotalProgressToAchive == 0 ? (keyDetails.CurrentValue > 0 ? 100 : 0) : (MyownProgress / MytotalProgressToAchive) * 100;
                keyDetails.MyScore = commonService.KeyScore(myscore);

                keyDetails.Score = Score(keyDetails, myscore, totalProgressToAchive, ownProgress, MytotalProgressToAchive);

                int progress = commonService.GetProgressIdWithFormula(keyDetails.DueDate, Convert.ToDateTime(getCycleDeatails.CycleStartDate), Convert.ToDateTime(getCycleDeatails.CycleEndDate), keyDetails.Score, Constants.Zero);
                keyDetails.Progress = progress;
                goalKeyRepo.Update(keyDetails);
                UnitOfWorkAsync.SaveChanges();

                GoalObjective obj = UpdateGoalObjectScore(keyDetails, getCycleDeatails);
            }
            return true;
        }

        public async Task UpdateGroupAlignmentScore(GoalKey goalKey, TeamCycleDetails teamCycleDetails, UserIdentity userIdentity)
        {
            List<CteResponse> contriDetails = commonService.GetSubCascadingGroupAlignment(goalKey.GoalKeyId);//.Where(x => x.GoalKeyId != goalKey.GoalKeyId).ToList();
            List<long> goalKeyId = contriDetails.Select(x => x.GoalKeyId).ToList();
            List<GoalKey> allContriKey = goalKeyRepo.GetQueryable().AsTracking().Where(x => goalKeyId.Contains(x.GoalKeyId)).ToList();
            List<long> empIds = new ();
            foreach (GoalKey item in allContriKey)
            {
                if (contriDetails.Any(x => x.GoalKeyId == item.GoalKeyId))
                {
                    item.ContributorValue = 0;
                    item.CurrentValue = goalKey.CurrentValue ?? 0;
                    item.StartValue = goalKey.StartValue;
                    item.CurrentValue = goalKey.CurrentValue;
                    item.OwnStartValue = goalKey.OwnStartValue;
                    item.OwnTargetValue = goalKey.OwnTargetValue;
                    item.Score = goalKey.Score;
                    item.MyScore = goalKey.Score;
                    item.IsScored = true;
                    item.Progress = goalKey.Progress;
                    item.ConfidenceId = goalKey.ConfidenceId;
                    goalKeyRepo.Update(item);
                    if (userIdentity.EmployeeId != (long)item.EmployeeId)
                        empIds.Add((long)item.EmployeeId);


                }

                GoalKeyHistory goalKeyHistory = new()
                {
                    GoalKeyId = item.GoalKeyId,
                    CurrentValue = goalKey.CurrentValue,
                    ContributorValue = goalKey.ContributorValue,
                    Score = goalKey.Score,
                    CreatedBy = userIdentity.EmployeeId,
                    CreatedOn = DateTime.UtcNow,
                    Progress = goalKey.Progress
                };
                goalKeyHistoryRepo.Add(goalKeyHistory);

            }
            await UnitOfWorkAsync.SaveChangesAsync();

            foreach (GoalKey key in allContriKey)
            {
                UpdateGoalObjectScore(key, teamCycleDetails);
            }

            // Call signalR to broadcast the all Contributor after group alignment score details
            if (goalKey.GoalStatusId == (int)GoalStatus.Public && empIds.Count > 0)
            {
                SignalrRequestModel signalrRequestModel = new ()
                {
                    BroadcastValue = empIds,
                    BroadcastTopic = Constants.TopicAddContributor
                };
                await commonService.CallSignalRFunctionForContributors(signalrRequestModel);
            }

        }

        public async Task UpdateGroupAlignmentScoreForPercentageMetric(GoalKey goalKey, TeamCycleDetails teamCycleDetails, UserIdentity userIdentity, long sourceId, bool isScoreUpdate, string token)
        {
            List<GoalKey> allContriKey = goalKeyRepo.GetQueryable().AsTracking().Where(x => x.Source == sourceId || x.GoalKeyId == sourceId && x.IsActive == true).ToList();
            List<long> empIds = new ();
            foreach (GoalKey item in allContriKey)
            {
                item.ContributorValue = 0;
                item.CurrentValue = goalKey.CurrentValue ?? 0;
                item.StartValue = goalKey.StartValue;
                item.CurrentValue = goalKey.CurrentValue;
                item.OwnStartValue = goalKey.OwnStartValue;
                item.OwnTargetValue = goalKey.OwnTargetValue;
                item.Score = goalKey.Score;
                item.MyScore = goalKey.Score;
                item.IsScored = true;
                item.Progress = goalKey.Progress;
                item.ConfidenceId = goalKey.ConfidenceId;
                goalKeyRepo.Update(item);
                if (userIdentity.EmployeeId != (long)item.EmployeeId)
                    empIds.Add((long)item.EmployeeId);

                GoalKeyHistory goalKeyHistory = new()
                {
                    GoalKeyId = item.GoalKeyId,
                    CurrentValue = goalKey.CurrentValue,
                    ContributorValue = goalKey.ContributorValue,
                    Score = goalKey.Score,
                    CreatedBy = userIdentity.EmployeeId,
                    CreatedOn = DateTime.UtcNow,
                    Progress = goalKey.Progress
                };
                goalKeyHistoryRepo.Add(goalKeyHistory);

            }
            await UnitOfWorkAsync.SaveChangesAsync();
            foreach (GoalKey key in allContriKey)
            {
                UpdateGoalObjectScore(key, teamCycleDetails);
            }

            if (isScoreUpdate && goalKey.Source > 0)
            {
                GoalKey ownerKrDetails = allContriKey.FirstOrDefault(x => x.GoalKeyId == goalKey.ImportedId);
                await notificationService.UpdateProgress(goalKey.EmployeeId, ownerKrDetails, token, goalKey.GoalKeyId, (decimal)ownerKrDetails.CurrentValue, (int)teamCycleDetails.CycleYear).ConfigureAwait(false);
            }

            // Call signalR to broadcast the all Contributor after group alignment score details
            if (goalKey.GoalStatusId == (int)GoalStatus.Public && empIds.Count > 0)
            {
                SignalrRequestModel signalrRequestModel = new ()
                {
                    BroadcastValue = empIds,
                    BroadcastTopic = Constants.TopicAddContributor
                };
                await commonService.CallSignalRFunctionForContributors(signalrRequestModel);
            }

        }

        public async Task<decimal> GetContributorValueForPercentage(List<GoalKey> goalKeys)
        {
            decimal currentValues = 0.00M;

            foreach (GoalKey goalKey in goalKeys)
            {
                decimal currentValue = 0.00M;

                //assigenValue = (decimal)(goalKey.TargetValue > goalKey.StartValue ? goalKey.TargetValue - goalKey.StartValue : goalKey.StartValue - goalKey.TargetValue);
                currentValue = goalKey.TargetValue > goalKey.StartValue ? ((decimal)goalKey.CurrentValue - (decimal)goalKey.StartValue) + (decimal)goalKey.ContributorValue
                    : ((decimal)goalKey.StartValue - (decimal)goalKey.CurrentValue) + (decimal)goalKey.ContributorValue;

                currentValues = currentValues + currentValue;
            }

            return Math.Round(currentValues, MidpointRounding.AwayFromZero);
        }

        public async Task<decimal> GetContributorScoreForPercentage(List<GoalKey> goalKeys, GoalKey ownKey)
        {
            decimal contributionValue = 0.00M;

            decimal currentValues = 0.00M;
            decimal actualTargetValue = (decimal)(ownKey.TargetValue > ownKey.StartValue ? ownKey.TargetValue - ownKey.StartValue : ownKey.StartValue - ownKey.TargetValue);
            foreach (GoalKey goalKey in goalKeys)
            {
                decimal assigenValue = 0.00M;
                decimal currentValue = 0.00M;
                if (goalKey.GoalKeyId == ownKey.GoalKeyId)
                {
                    assigenValue = (decimal)(ownKey.OwnTargetValue == 0 && ownKey.OwnStartValue == 0 ? 0 : ownKey.OwnTargetValue > ownKey.OwnStartValue ? ownKey.OwnTargetValue - ownKey.OwnStartValue : ownKey.OwnStartValue - ownKey.OwnTargetValue);
                    currentValue = (decimal)(ownKey.OwnTargetValue == 0 && ownKey.OwnStartValue == 0 ? 0 : ownKey.OwnTargetValue > ownKey.OwnStartValue ? (decimal)ownKey.CurrentValue - ownKey.OwnStartValue : (decimal)ownKey.OwnStartValue - (decimal)ownKey.CurrentValue);
                }
                else
                {
                    assigenValue = (decimal)(goalKey.TargetValue > goalKey.StartValue ? goalKey.TargetValue - goalKey.StartValue : goalKey.StartValue - goalKey.TargetValue);
                    currentValue = goalKey.TargetValue > goalKey.StartValue ? (decimal)goalKey.CurrentValue - (decimal)goalKey.StartValue : (decimal)goalKey.StartValue - (decimal)goalKey.CurrentValue; ;
                }
                currentValues = currentValues + currentValue;
            }
            contributionValue = actualTargetValue == 0 ? 0 : (currentValues / actualTargetValue) * 100;
            return Math.Round(contributionValue, MidpointRounding.AwayFromZero);
        }

        public async Task<bool> UpdateContributorValueOfPercentage()
        {
            bool result = true;
            List<GoalKey> getAllScore = goalKeyRepo.GetQueryable().Where(x => x.IsActive == true && x.MetricId == (int)Metrics.Percentage && x.GoalStatusId == (int)GoalStatus.Public).OrderByDescending(x => x.GoalKeyId).ToListAsync().Result;
            //var getAllScore = goalKeyRepo.GetQueryable().Where(x => x.IsActive == true && (x.Source == 24977 || x.GoalKeyId == 24977)).OrderByDescending(x => x.GoalKeyId).ToListAsync().Result;
            foreach (GoalKey score in getAllScore)
            {
                List<GoalKey> allKeys = getAllScore.Where(x => x.ImportedId == score.GoalKeyId && x.IsActive == true).ToList().ToList();
                decimal contributionValue = await GetContributorValueForPercentage(allKeys);
                score.ContributorValue = contributionValue;
                goalKeyRepo.Update(score);
            }
            UnitOfWorkAsync.SaveChanges();
            return result;
        }

    }
}

