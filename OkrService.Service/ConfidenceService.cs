using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OKRService.Common;
using OKRService.EF;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace OKRService.Service
{
    public class ConfidenceService : BaseService, IConfidenceService
    {
        private readonly IRepositoryAsync<GoalKey> _goalKeyRepo;
        private readonly ICommonService _commonService;
        private readonly IRepositoryAsync<ConfidenceAudit> _confidenceAuditRepo;
        private readonly IRepositoryAsync<Constant> _constantRepo;
        private readonly IRepositoryAsync<TeamCycleDetails> _teamCycleDetailsRepo;
        public ILogger<DashboardService> _logger { get; set; }
        public ConfidenceService(IServicesAggregator servicesAggregateService,
            ICommonService commonServices, ILogger<DashboardService> logger) : base(servicesAggregateService, logger)
        {
            _goalKeyRepo = UnitOfWorkAsync.RepositoryAsync<GoalKey>();
            _confidenceAuditRepo = UnitOfWorkAsync.RepositoryAsync<ConfidenceAudit>();
            _commonService = commonServices;
            _constantRepo = UnitOfWorkAsync.RepositoryAsync<Constant>();
            _teamCycleDetailsRepo = UnitOfWorkAsync.RepositoryAsync<TeamCycleDetails>();
            _logger = logger;
        }

        public async Task<bool> Audit(ConfidenceAuditRequest request, UserIdentity userIdentity)
        {
            ConfidenceAudit confidenceAudit = await _confidenceAuditRepo
                .GetQueryable().AsTracking().FirstOrDefaultAsync(x => x.GoalKeyId == request.GoalKeyId
                && x.ImportedId == request.ImportedId && x.EmployeeId == request.EmployeeId
                && x.UpdatedOn.Date == DateTime.Now.Date);

            int confidenceAvg = await _commonService.GetContributorConfidenceAverage(request.GoalKeyId);
            if (confidenceAudit == null)
            {
                ConfidenceAudit confidence = new ConfidenceAudit
                {
                    GoalKeyId = request.GoalKeyId,
                    ImportedId = request.ImportedId,
                    ConfidenceId = request.ConfidenceId,
                    EmployeeId = request.EmployeeId,
                    ContributorAverage = confidenceAvg,
                    UpdatedBy = userIdentity.EmployeeId,
                    CycleId = request.CycleId

                };
                _confidenceAuditRepo.Add(confidence);
            }
            else
            {
                confidenceAudit.ConfidenceId = request.ConfidenceId;
                confidenceAudit.ContributorAverage = confidenceAvg;
                confidenceAudit.UpdatedBy = userIdentity.EmployeeId;
                confidenceAudit.UpdatedOn = DateTime.UtcNow;
                confidenceAudit.CycleId = request.CycleId;
                _confidenceAuditRepo.Update(confidenceAudit);
            }
            await UnitOfWorkAsync.SaveChangesAsync();
            if (request.ImportedId > 0)
            {
                GoalKey ownerGoalKey = _goalKeyRepo.FirstOrDefaultAsync(x => x.GoalKeyId == request.ImportedId).Result;

                ConfidenceAudit ownerConfidenceAudit = await _confidenceAuditRepo.GetQueryable().FirstOrDefaultAsync(x => x.GoalKeyId == request.ImportedId && x.UpdatedOn.Date == DateTime.Now.Date);
                int ownerconfidenceAvg = await _commonService.GetContributorConfidenceAverage(request.ImportedId);
                if (ownerConfidenceAudit == null)
                {
                    ConfidenceAudit confidence = new ConfidenceAudit
                    {
                        GoalKeyId = request.ImportedId,
                        ImportedId = ownerGoalKey.ImportedId ?? 0,
                        ConfidenceId = ownerGoalKey.ConfidenceId,
                        EmployeeId = (long)ownerGoalKey.EmployeeId,
                        ContributorAverage = ownerconfidenceAvg,
                        UpdatedBy = userIdentity.EmployeeId,
                        CycleId = request.CycleId

                    };
                    _confidenceAuditRepo.Add(confidence);
                }
                else
                {
                    if (ownerConfidenceAudit.UpdatedBy == ownerGoalKey.EmployeeId)
                        ownerConfidenceAudit.UpdatedBy = (long)ownerGoalKey.EmployeeId;
                    else
                        ownerConfidenceAudit.UpdatedBy = userIdentity.EmployeeId;

                    ownerConfidenceAudit.ConfidenceId = ownerGoalKey.ConfidenceId;
                    ownerConfidenceAudit.ContributorAverage = ownerconfidenceAvg;
                    ownerConfidenceAudit.UpdatedOn = DateTime.UtcNow;
                    ownerConfidenceAudit.CycleId = request.CycleId;
                    _confidenceAuditRepo.Update(ownerConfidenceAudit);
                }
                await UnitOfWorkAsync.SaveChangesAsync();
            }
            return true;
        }

        public async Task<bool> UpdateConfidence(ConfidenceRequest confidenceRequest, UserIdentity loginUser)
        {
            bool result = false;
            GoalKey getConfidence = _goalKeyRepo.GetQueryable().FirstOrDefault(x => x.GoalKeyId == confidenceRequest.GoalKeyId && (x.IsActive ?? true));
            if (getConfidence != null)
            {

                if (getConfidence.IsGroupTarget)
                {
                    long sourceId = (getConfidence.Source == 0 ? getConfidence.GoalKeyId : getConfidence.Source);
                    System.Collections.Generic.List<GoalKey> getAllGoalKey = _goalKeyRepo.GetQueryable().Where(x => (x.IsActive ?? true) && (x.Source == sourceId || x.GoalKeyId == sourceId)).AsNoTracking().ToList();
                    getAllGoalKey.ForEach(x =>
                    {
                        x.ConfidenceId = confidenceRequest.ConfidenceId;
                        x.UpdatedBy = loginUser.EmployeeId;
                        x.UpdatedOn = DateTime.UtcNow;
                    });

                    _goalKeyRepo.UpdateRange(getAllGoalKey);
                    await UnitOfWorkAsync.SaveChangesAsync();


                    //signal R for group target
                    System.Collections.Generic.List<long> contributorEmpId = getAllGoalKey.Select(p => p.EmployeeId.GetValueOrDefault()).ToList();
                    // contributorEmpId.Add(getConfidence.EmployeeId.GetValueOrDefault());
                    if (contributorEmpId.Count > 0)
                    {
                        SignalrRequestModel signalrRequestModel = new SignalrRequestModel()
                        {
                            BroadcastValue = contributorEmpId,
                            BroadcastTopic = Constants.TopicAddContributor
                        };
                        await _commonService.CallSignalRFunctionForContributors(signalrRequestModel).ConfigureAwait(false);
                    }
                }
                else
                {
                    getConfidence.ConfidenceId = confidenceRequest.ConfidenceId;
                    getConfidence.UpdatedBy = loginUser.EmployeeId;
                    getConfidence.UpdatedOn = DateTime.UtcNow;
                    await UpdateKeyResults(getConfidence);

                }

                ConfidenceAuditRequest audit = new ConfidenceAuditRequest
                {
                    ConfidenceId = getConfidence.ConfidenceId,
                    EmployeeId = (long)getConfidence.EmployeeId,
                    ImportedId = getConfidence.ImportedId ?? 0,
                    GoalKeyId = getConfidence.GoalKeyId,
                    CycleId = getConfidence.CycleId ?? 0
                };
                await Audit(audit, loginUser).ConfigureAwait(false);

                // Impersonate Audit Log            
                if (loginUser.IsImpersonatedUser)
                {
                    AuditLogRequest auditLogRequest = new AuditLogRequest
                    {
                        ActivityName = Constants.UpdateConfidence,
                        ActivityDescription = "Confidence Updated To - " + Enum.GetName(typeof(ConfidenceName), getConfidence.ConfidenceId),
                        TransactionId = getConfidence.GoalKeyId
                    };
                    await _commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
                }

                // Call AuditEngagementReport for Confidence
                await _commonService.AuditEngagementReport(new CreateEngagementReportRequest
                {
                    EmployeeId = loginUser.EmployeeId,
                    EngagementTypeId = Constants.Engagement_ConfidenceUpdate
                }).ConfigureAwait(false);

                return true;
            }

            return result;
        }

        public async Task<ConfidenceAlertResponse> GetConfidenceAlert(UserIdentity loginUser, int cycle)
        {
            TeamCycleDetails currentCycle = _teamCycleDetailsRepo.GetQueryable().FirstOrDefault(x => x.CycleStartDate.Date <= DateTime.UtcNow.Date && x.CycleEndDate.Date >= DateTime.UtcNow.Date);
            if (currentCycle != null && currentCycle.TeamCycleDetailId == cycle)
            {
                long currentCycleId = currentCycle.TeamCycleDetailId;
                string confidenceAlertDays = _constantRepo.GetQueryable()
                    .FirstOrDefault(x => x.ConstantName == Constants.ConfidenceAlertDays).ConstantValue;
                System.Collections.Generic.List<GoalKey> activeKr = await _goalKeyRepo.GetQueryable()
                    .Where(x => x.EmployeeId == loginUser.EmployeeId
                    && (x.IsActive ?? true)
                    && x.CycleId == currentCycleId && x.Score < 100).ToListAsync();

                bool isConfAlert = false;
                System.Collections.Generic.List<ConfidenceAudit> confidenceAudits = await _confidenceAuditRepo.GetQueryable().Where(x => x.EmployeeId == loginUser.EmployeeId && x.UpdatedBy == loginUser.EmployeeId && x.CycleId == currentCycleId).ToListAsync();

                foreach (GoalKey item in activeKr
                    .Where(x => x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId == (int)GoalStatus.Public))
                {
                    //record exists in audit table or not
                    ConfidenceAudit krConfidenseAudit = confidenceAudits.OrderByDescending(x => x.UpdatedOn).FirstOrDefault(x => x.GoalKeyId == item.GoalKeyId);
                    isConfAlert = item.ConfidenceId <= 0 && krConfidenseAudit == null && item.CreatedOn.Date.AddDays(Convert.ToInt16(confidenceAlertDays)) < DateTime.UtcNow.Date;
                    if (isConfAlert)
                        break;
                }

                return new ConfidenceAlertResponse()
                {
                    IsNewOkrAlert = activeKr.Any(x => x.EmployeeId == loginUser.EmployeeId && x.CycleId == currentCycleId && x.KrStatusId == (int)KrStatus.Pending && x.GoalStatusId == (int)GoalStatus.Public),
                    IsConfidenceAlert = isConfAlert
                };
            }
            else
            {
                return new ConfidenceAlertResponse()
                {
                    IsNewOkrAlert = false,
                    IsConfidenceAlert = false
                };
            }
        }

        public async Task UpdateKeyResults(GoalKey goalKey)
        {
            _goalKeyRepo.Update(goalKey);
            await UnitOfWorkAsync.SaveChangesAsync();
        }
    }
}
