using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OKRService.Common;
using OKRService.EF;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace OKRService.Service
{

    public class ReportService : BaseService, IReportService
    {
        private readonly IRepositoryAsync<GoalObjective> goalObjectiveRepo;
        private readonly IRepositoryAsync<GoalKey> goalKeyRepo;
        private readonly IRepositoryAsync<Constant> constantRepo;
        private readonly IRepositoryAsync<GoalKeyAudit> goalKeyAuditRepo;
        private readonly IRepositoryAsync<GoalKeyHistory> goalKeyHistoryRepo;
        private readonly IRepositoryAsync<UnlockSupportTeam> unlockSupportTeamRepo;
        private readonly IRepositoryAsync<Employees> _employeeRepo;

        private readonly IMyGoalsService myGoalsService;
        private readonly ICommonService commonService;

        private readonly IServicesAggregator _servicesAggregateService;

        private readonly IDapper _dapperService;
        public ILogger<ReportService> logger { get; set; }

        public ReportService(IServicesAggregator servicesAggregateService, ILogger<ReportService> _logger,
            IMyGoalsService myGoalsServices, ICommonService commonServices, IDapper dapperSerive) :
            base(servicesAggregateService, _logger)
        {
            goalObjectiveRepo = UnitOfWorkAsync.RepositoryAsync<GoalObjective>();
            goalKeyRepo = UnitOfWorkAsync.RepositoryAsync<GoalKey>();
            constantRepo = UnitOfWorkAsync.RepositoryAsync<Constant>();
            goalKeyAuditRepo = UnitOfWorkAsync.RepositoryAsync<GoalKeyAudit>();
            goalKeyHistoryRepo = UnitOfWorkAsync.RepositoryAsync<GoalKeyHistory>();
            myGoalsService = myGoalsServices;
            commonService = commonServices;
            unlockSupportTeamRepo = UnitOfWorkAsync.RepositoryAsync<UnlockSupportTeam>();
            logger = _logger;
            _employeeRepo = UnitOfWorkAsync.RepositoryAsync<Employees>();
            _dapperService = dapperSerive;
            _servicesAggregateService = servicesAggregateService;
        }

        public List<ReportContributorsWithScore> GetContributorsByObj(int goalType, long goalId,
            List<UserResponse> allEmployee)
        {
            List<ReportContributorsWithScore> contributorsResponse = new List<ReportContributorsWithScore>();
            List<ObjectiveContributors> contributors = GetObjContributlorsByGolaTypeAndId(goalType, goalId);

            foreach (ObjectiveContributors item in contributors)
            {
                if (allEmployee.Any(x => x.EmployeeId == item.EmployeeId))
                {
                    List<GoalKey> key = new List<GoalKey>();
                    if (goalType == (int)GoalType.GoalObjective)
                    {
                        GoalObjective objective = goalObjectiveRepo.GetQueryable()
                            .Where(x => x.ImportedId == goalId && x.EmployeeId == item.EmployeeId
                            && x.IsActive).FirstOrDefault();
                        key = goalKeyRepo.GetQueryable()
                            .Where(x => x.GoalObjectiveId == objective.GoalObjectiveId
                            && x.EmployeeId == item.EmployeeId && (x.IsActive ?? true)
                            && x.GoalStatusId == (int)GoalStatus.Public && x.KrStatusId == (int)KrStatus.Accepted).ToList();
                    }
                    else if (goalType == (int)GoalType.GoalKey)
                    {
                        key = goalKeyRepo.GetQueryable().Where(x => x.ImportedId == goalId
                        && x.EmployeeId == item.EmployeeId && (x.IsActive ?? true)
                        && x.GoalStatusId == (int)GoalStatus.Public && x.KrStatusId == (int)KrStatus.Accepted).ToList();
                    }

                    string imagePath = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.ImagePath;

                    if (key.Count > 0 && key.Any())
                    {
                        contributorsResponse.Add(new ReportContributorsWithScore
                        {
                            EmployeeId = item.EmployeeId,
                            FirstName = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.FirstName,
                            LastName = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.LastName,
                            ImagePath = imagePath != null ? imagePath.Trim() : imagePath,
                            Designation = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.Designation,
                            Score = item.Score,
                            EndDate = item.EndDate,
                            SecondLevelContributors = NLevelContributors(item.EmployeeId, goalId, goalType, allEmployee)
                        });
                    }
                }
            }

            return contributorsResponse;
        }

        public List<ReportMostLeastObjective> ReportMostLeastObjective(long empId, int cycle, int year,
            long orgId, string token)
        {
            CycleDetails cycleDetail = commonService.GetOrganisationCycleDetail(orgId, token).FirstOrDefault(x => Convert.ToInt32(x.Year) == year);
            QuarterDetails quarterDetails = cycleDetail.QuarterDetails.FirstOrDefault(x => x.OrganisationCycleId == cycle);

            List<ReportMostLeastObjective> objectiveResponses = new List<ReportMostLeastObjective>();
            EmployeeResult allEmployee = commonService.GetAllUserFromUsers(token);
            IOrderedEnumerable<GoalObjective> objectives = myGoalsService.GetEmployeeOkrByCycleId(empId, cycle, year).OrderByDescending(x => x.GoalObjectiveId);
            if (objectives != null)
            {
                foreach (GoalObjective obj in objectives)
                {
                    objectiveResponses.Add(new ReportMostLeastObjective
                    {
                        GoalObjectiveId = obj.GoalObjectiveId,
                        Year = obj.Year,
                        IsPrivate = obj.IsPrivate,
                        ObjectiveDescription = obj.ObjectiveDescription,
                        ObjectiveName = obj.ObjectiveName,
                        EndDate = obj.EndDate,
                        DueCycle = quarterDetails == null ? string.Empty : quarterDetails.Symbol + "-" + year,
                        Score = obj.Score,
                        UpdatedOn = obj.UpdatedOn ?? obj.CreatedOn,
                        Contributors = GetContributorsByObj((int)GoalType.GoalObjective, obj.GoalObjectiveId, allEmployee.Results)
                    });
                }
            }

            return objectiveResponses;
        }

        public async Task<TeamPerformanceResponse> TeamPerformance(long empId, int cycleId, int year,
            string token, UserIdentity user)
        {
            TeamPerformanceResponse teamScore = new TeamPerformanceResponse
            {
                AvgOrganisationalScore = await AvgOrganisationalScore(cycleId, year),
                MinimumOrganisationThreshold = MinimumOrganisationThreshold()
            };

            List<ContributorsKrResponse> contributorsKrResponses = new List<ContributorsKrResponse>();
            List<UserResponse> allEmployee = commonService.GetAllUserFromUsers(token).Results;
            GoalKey[] getAllKr = await goalKeyRepo.GetQueryable()
                .Where(x => x.EmployeeId == empId && x.CycleId == cycleId && (x.IsActive ?? true)
                && x.GoalStatusId == (int)GoalStatus.Public && x.KrStatusId == (int)KrStatus.Accepted).ToArrayAsync();


            if (getAllKr != null)
            {
                foreach (GoalKey kr in getAllKr)
                {
                    List<GoalKey> getKrContributor = await goalKeyRepo.GetQueryable()
                        .Where(x => x.ImportedId == kr.GoalKeyId && (x.IsActive ?? true)
                        && x.GoalStatusId == (int)GoalStatus.Public && x.KrStatusId == (int)KrStatus.Accepted).ToListAsync();

                    if (getKrContributor.Count > 0)
                    {
                        foreach (GoalKey item in getKrContributor)
                        {
                            string imagePath = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.ImagePath;
                            contributorsKrResponses.Add(new ContributorsKrResponse
                            {
                                GoalKeyId = item.GoalKeyId,
                                EmployeeId = item.EmployeeId,
                                FirstName = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.FirstName,
                                LastName = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.LastName,
                                ImagePath = imagePath != null ? imagePath.Trim() : imagePath,
                                Designation = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.Designation,
                                Score = item.Score,
                                ScoreRange = item.Score < Convert.ToDecimal(teamScore.MinimumOrganisationThreshold) ? Constants.Lowest : Constants.Highest,
                                Progress = item.Progress ?? 0,
                                KeyDescription = item.KeyDescription,
                                KeyNote = item.KeyNotes,
                                KrCount = 0,//GetKrCount(item.GoalObjectiveId),
                                OrganisationId = user.OrganisationId,
                                DueDate = item.DueDate
                            });
                        }
                    }
                }

                teamScore.ContributorsKrResponse = contributorsKrResponses;
            }

            return teamScore;
        }
        public async Task<AvgOkrScoreResponse> GetAvgOkrScoreReport(long empId, int cycleId, int year,
            string token, UserIdentity user)
        {
            AvgOkrScoreResponse avgOkr = new AvgOkrScoreResponse
            {
                AvgOrganisationalScore = await AvgOrganisationalScore(cycleId, year),
                MinimumOrganisationThreshold = MinimumOrganisationThreshold()
            };

            List<ContributorsDotResponse> avgOkrScores = new List<ContributorsDotResponse>();
            EmployeeResult allEmployee = commonService.GetAllUserFromUsers(token);
            IOrderedEnumerable<GoalObjective> objectives = GetEmplyeeOkrByCycleId(empId, cycleId, year).OrderByDescending(x => x.GoalObjectiveId);
            if (objectives != null)
            {
                foreach (GoalObjective obj in objectives)
                {
                    List<ContributorsDotResponse> contributorslist = commonService.GetContributors((int)GoalType.GoalObjective, obj.GoalObjectiveId,
                        allEmployee.Results, user.OrganisationId);
                    if (contributorslist.Count > 0)
                    {
                        foreach (ContributorsDotResponse item in contributorslist)
                        {
                            avgOkrScores.Add(item);
                        }
                    }
                }

                avgOkr.ContributorsDotResponses = avgOkrScores;
            }

            return avgOkr;
        }

        public List<ReportMostLeastObjectiveKeyResult> ReportMostLeastObjectiveKeyResult(long empId, int cycle,
            int year, long orgId, string token)
        {
            CycleDetails cycleDetail = commonService.GetOrganisationCycleDetail(orgId, token).FirstOrDefault(x => Convert.ToInt32(x.Year) == year);
            QuarterDetails quarterDetails = cycleDetail.QuarterDetails.FirstOrDefault(x => x.OrganisationCycleId == cycle);

            List<ReportMostLeastObjectiveKeyResult> objectiveResponses = new List<ReportMostLeastObjectiveKeyResult>();
            EmployeeResult allEmployee = commonService.GetAllUserFromUsers(token);

            List<GoalKey> keyDetail = goalKeyRepo.GetQueryable()
                .Where(x => x.CycleId == cycle && x.EmployeeId == empId && (x.IsActive ?? true)).ToList();

            foreach (GoalKey key in keyDetail)
            {
                objectiveResponses.Add(new ReportMostLeastObjectiveKeyResult
                {
                    GoalKeyId = key.GoalKeyId,
                    Year = year,
                    EndDate = key.DueDate,
                    DueCycle = quarterDetails == null ? string.Empty : quarterDetails.Symbol + "-" + year,
                    Score = key.Score,
                    KeyDescription = key.KeyDescription,
                    UpdatedOn = key.UpdatedOn ?? key.CreatedOn,
                    Contributors = GetContributorsByObj((int)GoalType.GoalKey, key.GoalKeyId, allEmployee.Results)
                });
            }

            return objectiveResponses;
        }

        public async Task<List<UserGoalKeyResponse>> GetWeeklyKrUpdatesReport(long empId, int cycleId, int year,
            string token, UserIdentity user)
        {
            List<UserGoalKeyResponse> userGoalKeyResponses = new List<UserGoalKeyResponse>();
            List<UserResponse> allEmployee = commonService.GetAllUserFromUsers(token).Results;

            List<GoalKey> allKr = await goalKeyRepo.GetQueryable().Where(x =>
                x.CycleId == cycleId && x.EmployeeId == empId && x.GoalStatusId == (int)GoalStatus.Public &&
                x.KrStatusId == (int)KrStatus.Accepted && (x.IsActive ?? true)).ToListAsync();
            if (allKr != null)
            {
                foreach (GoalKey key in allKr)
                {
                    List<KeyContributorsResponse> contributorDetails = GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee,
                        user.OrganisationId);
                    int getUserUpdate = GetKrScoreHistory(key.GoalKeyId, empId, false) - 1;
                    userGoalKeyResponses.Add(new UserGoalKeyResponse
                    {
                        GoalKeyId = key.GoalKeyId,
                        ObjectiveName = key.GoalObjectiveId == 0 ? "" : GetObjectiveName(key.GoalObjectiveId),
                        ObjectiveDescription = key.GoalObjectiveId == 0 ? "" : GetObjectiveDescription(key.GoalObjectiveId),
                        EmployeeId = key.EmployeeId,
                        DueDate = key.DueDate,
                        Score = key.Score,
                        FirstName = allEmployee.FirstOrDefault(x => x.EmployeeId == key.EmployeeId)?.FirstName,
                        LastName = allEmployee.FirstOrDefault(x => x.EmployeeId == key.EmployeeId)?.LastName,
                        ImagePath = allEmployee.FirstOrDefault(x => x.EmployeeId == key.EmployeeId)?.ImagePath,
                        KeyDescription = key.KeyDescription,
                        Progress = key.Progress ?? 0,
                        UserKrUpdate = getUserUpdate,
                        KeyContributorsResponses = contributorDetails,
                        KrUpdate = contributorDetails.Any() ? (contributorDetails.Sum(x => x.KrUpdates) + getUserUpdate) : getUserUpdate
                    });

                }
            }

            List<UserGoalKeyResponse> userKrUpdates = userGoalKeyResponses.OrderByDescending(p => p.KrUpdate).Take(6).ToList();
            return userKrUpdates;
        }

        public async Task<WeeklyReportResponse> WeeklyReportResponse(long empId, int cycle, int year,
            string token, UserIdentity identity)
        {
            WeeklyReportResponse weeklyReportResponses = new WeeklyReportResponse();
            OrganisationCycleDetails cycleDurationDetails = commonService.GetOrganisationCycleDurationId(identity.OrganisationId, token);
            CycleDetails cycleDetail = cycleDurationDetails.CycleDetails.FirstOrDefault(x => Convert.ToInt32(x.Year) == year);
            QuarterDetails quarterDetails = cycleDetail.QuarterDetails.FirstOrDefault(x => x.OrganisationCycleId == cycle);
            EmployeeResult allEmployee = commonService.GetAllUserFromUsers(token);

            List<GoalObjective> objectives = GetEmplyeeOkrByCycleIdOrderbyScore(empId, cycle, year);
            if (objectives != null)
            {
                foreach (GoalObjective obj in objectives)
                {
                    List<GoalKey> keyDetail = await GetGoalScoreDesc(obj.GoalObjectiveId);

                    foreach (GoalKey key in keyDetail)
                    {
                        if (cycleDurationDetails.CycleDurationId == 1)
                        {
                            weeklyReportResponses = SeparationQuarterly_WeeklyReportResponse(weeklyReportResponses, quarterDetails, identity, allEmployee.Results, key, obj);
                        }
                        else if (cycleDurationDetails.CycleDurationId == 2)
                        {
                            weeklyReportResponses = SeparationHalfYearly_WeeklyReportResponse(weeklyReportResponses, quarterDetails, identity, allEmployee.Results, key, obj);
                        }
                        else if (cycleDurationDetails.CycleDurationId == 3)
                        {
                            weeklyReportResponses = SeparationYearly_WeeklyReportResponse(weeklyReportResponses, quarterDetails, identity, allEmployee.Results, key, obj);
                        }
                        else if (cycleDurationDetails.CycleDurationId == 4)
                        {
                            weeklyReportResponses = SeparationThreeYearly_WeeklyReportResponse(weeklyReportResponses, quarterDetails, identity, allEmployee.Results, key, obj);
                        }
                    }
                }
            }

            return weeklyReportResponses;
        }

        public List<ProgressReportResponse> ProgressReport(int cycle, int year, string token, UserIdentity identity,
            bool isOwnTeam)
        {
            long empId = isOwnTeam ? identity.EmployeeId : 0;
            List<UnlockSupportTeam> unlockSupportTeam = unlockSupportTeamRepo.GetQueryable().ToList();
            List<ProgressReportResponse> progressData = _dapperService.ProgressReportData(cycle, year, empId);
            if (unlockSupportTeam != null && progressData != null)
            {
                progressData.RemoveAll(x => unlockSupportTeam.Any(y => y.EmailId == x.EmailId));
            }

            // Impersonate Audit Log
            if (identity.IsImpersonatedUser)
            {
                AuditLogRequest auditLogRequest = new AuditLogRequest
                {
                    ActivityName = Constants.AdminReportDownload,
                    ActivityDescription = "Progress Report Downloded.",
                    TransactionId = 0
                };
                commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
            }

            return progressData;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="cycle"></param>
        /// <param name="year"></param>
        /// <param name="token"></param>
        /// <param name="identity"></param>
        /// <param name="isOwnTeam"></param>
        /// <returns></returns>
        public List<QuarterReportResponse> QuarterReport(int cycle, int year, string token, UserIdentity identity, bool isOwnTeam)
        {

            long empId = isOwnTeam ? identity.EmployeeId : 0;
            List<UnlockSupportTeam> unlockSupportTeam = unlockSupportTeamRepo.GetQueryable().ToList();

            List<QuarterReportResponse> quarterReportData = _dapperService.QuarterReportData(cycle, year, empId).ToList();

            if (unlockSupportTeam != null && quarterReportData != null)
            {
                quarterReportData.RemoveAll(x => unlockSupportTeam.Any(y => y.EmailId == x.EmailId));
            }
            quarterReportData = quarterReportData.Where(x => x.KeyDueDate != null).ToList();

            // Impersonate Audit Log
            if (identity.IsImpersonatedUser)
            {
                AuditLogRequest auditLogRequest = new AuditLogRequest
                {
                    ActivityName = Constants.AdminReportDownload,
                    ActivityDescription = "Quarter Report Downloded.",
                    TransactionId = 0
                };
                commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
            }

            return quarterReportData;
        }

        #region "Engagement Report"
        public async Task<XLWorkbook> EngagementReport(int cycle, int year, string token, UserIdentity identity, bool isOwnTeam)
        {
            // var engagementReports = _dapperService.GetEngagementReports(identity.EmployeeId, year, cycle, isOwnTeam);
            List<EngagementReportResponse> engagementReports = _dapperService.GetEngagementReports1(identity.EmployeeId, year, cycle, isOwnTeam);
            if (identity.IsImpersonatedUser)
            {
                AuditLogRequest auditLogRequest = new AuditLogRequest
                {
                    ActivityName = Constants.AdminReportDownload,
                    ActivityDescription = "Engagement Report Downloaded.",
                    TransactionId = 0
                };
                await commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
            }
            return CreateExcelContent(engagementReports, identity, "Engagement Report");


        }
        private XLWorkbook CreateExcelContent(List<EngagementReportResponse> engagementReports, UserIdentity loginUser, string reportname)
        {
            ReadOnlyCollection<string> excelSheets = new ReadOnlyCollection<string>(new List<string> { "Engagement Report" });
            XLWorkbook workBook = new XLWorkbook();
            Dictionary<string, Tuple<string, bool>> excelStaticColumnsConstant = Constants.EngagementReportExceclStaticColumnsConstant;
            Dictionary<string, Tuple<string, bool>> excelStaticColSpanColumnsConstant = Constants.ExcelStaticColSpanColumnsConstant;
            foreach (string worksheetName in excelSheets)
            {
                IXLWorksheet workSheet = workBook.Worksheets.Add(worksheetName);
                Dictionary<string, Tuple<string, bool>> dynamicCols = excelStaticColumnsConstant;
                int totalRowsWithHeader = dynamicCols.Count;
                int totalCols = dynamicCols.Count; //6 static column
                workSheet = ExcelCommonSettings(workSheet, totalRowsWithHeader, totalCols);
                List<KeyValuePair<string, Tuple<string, bool>>> staticColList1 = excelStaticColumnsConstant.ToList();
                workSheet.Range(1, 1, 1, 4).Merge();
                workSheet.Range(1, 5, 1, 7).Merge();
                workSheet.Range(1, 8, 1, 17).Merge();
                workSheet.Range(1, 18, 1, 22).Merge();
                workSheet.Range(1, 23, 1, 25).Merge();
                workSheet.Range(1, 26, 1, 27).Merge();
                workSheet.Cell(1, 1).Value = excelStaticColSpanColumnsConstant.ToList()[0].Value.Item1;

                workSheet.Cell(1, 5).Value = excelStaticColSpanColumnsConstant.ToList()[1].Value.Item1;
                workSheet.Cell(1, 6).Value = excelStaticColSpanColumnsConstant.ToList()[2].Value.Item1;
                workSheet.Cell(1, 7).Value = excelStaticColSpanColumnsConstant.ToList()[3].Value.Item1;
                workSheet.Cell(1, 8).Value = excelStaticColSpanColumnsConstant.ToList()[4].Value.Item1;
                workSheet.Cell(1, 9).Value = excelStaticColSpanColumnsConstant.ToList()[5].Value.Item1;
                int currentCol = 0;
                for (int c = 0; c < staticColList1.Count; c++)
                {
                    currentCol += 1;
                    // workSheet.Range(2, 2, 2, 5).Merge();
                    workSheet.Cell(2, currentCol).Value = staticColList1[c].Value.Item1;
                }

                //bind data
                int rowcount = 2;
                int row = 0;
                List<string> properites = typeof(EngagementReportResponse).GetProperties().Select(x => x.Name.ToLower().Trim()).ToList();
                var headerColNames = excelStaticColumnsConstant.ToList().Select(x => new { x.Value, x.Key }).ToList();
                foreach (EngagementReportResponse item in engagementReports)
                {
                    rowcount += 1;
                    for (int col = 1; col <= totalCols; col++)
                    {

                        string cellColName = workSheet.Cell(2, col).Value.ToString().ToLower().Trim().Replace(" ", "");
                        var currentProperty = headerColNames.FirstOrDefault(x => x.Value.Item1.ToLower().Trim().Replace(" ", "") == cellColName);
                        if (currentProperty != null)
                        {
                            string keyColumnName = currentProperty.Key;
                            object dbValue = item.GetType().GetProperty(keyColumnName == null ? "" : keyColumnName)?.GetValue(item);
                            workSheet.Cell(rowcount, col).Value = (XLCellValue)dbValue;

                        }

                    }
                    row++;

                }
                if (engagementReports.Count == 0)
                {
                    workSheet.Range(1, 5, 2, 5).Merge();
                    workSheet.Cell(1, 1).Value = Constants.EngaEngagementNoRecordFound;
                }
                workSheet.Columns().AdjustToContents();
            }
            return workBook;

        }

        private XLWorkbook CreateExcelContent(DataTable dtEngagementReports, UserIdentity loginUser, string ReportName)
        {
            ReadOnlyCollection<string> excelSheets = new ReadOnlyCollection<string>(new List<string> { ReportName });
            XLWorkbook workBook = new XLWorkbook();
            //Dictionary<string, Tuple<string, bool>> excelStaticColSpanColumnsConstant = Constants.ExcelStaticColSpanColumnsConstant;
            List<DataColumn> dtcolumnNames = (from dc in dtEngagementReports.Columns.Cast<DataColumn>()
                                              select dc).ToList();
            IXLWorksheet workSheet = workBook.Worksheets.Add(dtEngagementReports, ReportName);
            workSheet.Tables.FirstOrDefault().ShowAutoFilter = false;
            workSheet.Table(0).Theme = XLTableTheme.None;// Remove Theme.
            workSheet.Columns().AdjustToContents();
            if (ReportName == "Engagement Report")
            {
                workSheet.Range(1, 1, 1, dtEngagementReports.Columns.Count).InsertRowsAbove(1);
                workSheet.Range(1, 1, 1, 4).Merge();
                workSheet.Range(1, 5, 1, 7).Merge();
                workSheet.Range(1, 8, 1, 17).Merge();
                workSheet.Range(1, 18, 1, 22).Merge();
                workSheet.Range(1, 23, 1, 25).Merge();
                workSheet.Range(1, 26, 1, 27).Merge();
                workSheet.Cell(1, 1).Value = Constants.UserDetails;
                workSheet.Cell(1, 5).Value = Constants.OKRs;
                workSheet.Cell(1, 8).Value = Constants.STATUS;
                workSheet.Cell(1, 18).Value = Constants.Engagement;
                workSheet.Cell(1, 23).Value = Constants.Feedback;
                workSheet.Cell(1, 26).Value = Constants.OneOnOnes;

                // var colCount = dtcolumnNames.Count;
                //workSheet.Range(1, 1, 2, colCount).Style.Fill.BackgroundColor = XLColor.FromTheme(XLThemeColor.Accent1, 0.5);
                // workSheet.Range(1, 1, 2, colCount).Style.Font.Bold = true;
                //workSheet.Range(1, 1, 2, colCount).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }
            //Style Sheet
            //workSheet.Range(1, 1, 1, 27).Style.Border.TopBorder = XLBorderStyleValues.Thin;
            //workSheet.Range(1, 1, row, col).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            //workSheet.Range(1, 1, row, col).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            //workSheet.Range(1, 1, row, col).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
            //workSheet.Range(1, 1, row, col).Style.Border.RightBorder = XLBorderStyleValues.Thin;
            //workSheet.Range(1, 1, row, col).Style.Border.BottomBorder = XLBorderStyleValues.Thin;


            return workBook;

        }

        private IXLWorksheet ExcelCommonSettings(IXLWorksheet workSheet, int row, int col)
        {
            workSheet.Range(1, 1, 2, col).Style.Fill.BackgroundColor = XLColor.FromTheme(XLThemeColor.Accent1, 0.5);
            workSheet.Range(1, 1, 2, col).Style.Font.Bold = true;
            workSheet.Range(1, 1, 2, col).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            workSheet.Range(1, 1, row, col).Style.Border.TopBorder = XLBorderStyleValues.Thin;
            workSheet.Range(1, 1, row, col).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            workSheet.Range(1, 1, row, col).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            workSheet.Range(1, 1, row, col).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
            workSheet.Range(1, 1, row, col).Style.Border.RightBorder = XLBorderStyleValues.Thin;
            workSheet.Range(1, 1, row, col).Style.Border.BottomBorder = XLBorderStyleValues.Thin;

            workSheet.Range(3, 3, row, 3).Style.DateFormat.Format = "dd MMM yyyy";

            return workSheet;
        }

        #endregion
        /// <summary>
        /// 
        /// </summary>
        /// <param name="cycle"></param>
        /// <param name="year"></param>
        /// <param name="token"></param>
        /// <param name="identity"></param>
        /// <param name="isOwnTeam"></param>
        /// <returns></returns>
        #region OrgReport
        public async Task<XLWorkbook> OrgReport(int cycle, int year, string token, UserIdentity identity, bool isOwnTeam)
        {
            DataTable engagementReports = _dapperService.GetOrgReports(identity.EmployeeId, year, cycle, isOwnTeam);
            if (identity.IsImpersonatedUser)
            {
                AuditLogRequest auditLogRequest = new AuditLogRequest
                {
                    ActivityName = Constants.AdminReportDownload,
                    ActivityDescription = "Org Report Downloaded.",
                    TransactionId = 0
                };
                await commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
            }
            return CreateExcelContent(engagementReports, identity, "Org Report");
        }
        #endregion

        public List<StatusReportResponse> StatusReport(int cycle, int year, string token, UserIdentity identity, bool isOwnTeam)
        {

            List<StatusReportResponse> statusReportResponses = new List<StatusReportResponse>();
            List<Employees> employeeResponse = isOwnTeam ? _employeeRepo.GetQueryable()
                .Where(x => x.ReportingTo == identity.EmployeeId && x.IsActive && !x.IsSystemUser).ToList()
                : _employeeRepo.GetQueryable().Where(x => x.IsActive && !x.IsSystemUser).ToList();

            string status = "NotStarted";
            List<UnlockSupportTeam> unlockSupportTeam = unlockSupportTeamRepo.GetQueryable().ToList();
            List<UserResponse> userResponseList = new List<UserResponse>();

            if (unlockSupportTeam != null)
            {
                foreach (UnlockSupportTeam user in unlockSupportTeam)
                {
                    UserResponse userResponse = new UserResponse
                    {
                        EmailId = user.EmailId
                    };
                    userResponseList.Add(userResponse);
                }

                employeeResponse.RemoveAll(x => userResponseList.Any(y => y.EmailId == x.EmailId));
            }

            List<long> allEmployeeIds = employeeResponse.Select(x => x.EmployeeId).Distinct().ToList();
            List<GoalObjective> allObjective = goalObjectiveRepo.GetQueryable().Where(x => allEmployeeIds.Contains(x.EmployeeId) && x.IsActive && x.ObjectiveCycleId == cycle).ToList();

            foreach (Employees item in employeeResponse)
            {

                IEnumerable<GoalObjective> goalObjective = allObjective.Where(x => x.EmployeeId == item.EmployeeId);
                if (goalObjective == null)
                    status = "NotStarted";
                else if (goalObjective.Any(x => x.GoalStatusId == (int)GoalStatus.Draft))
                    status = "Started";
                else if (goalObjective.Any(x => x.GoalStatusId != (int)GoalStatus.Draft))
                    status = "Submitted";

                StatusReportResponse statusReport = new StatusReportResponse
                {
                    EmployeeCode = item.EmployeeCode,
                    FirstName = item.FirstName,
                    LastName = item.LastName,
                    EmailId = item.EmailId,
                    Status = status
                };

                statusReportResponses.Add(statusReport);
            }
            // Impersonate Audit Log
            if (identity.IsImpersonatedUser)
            {
                AuditLogRequest auditLogRequest = new AuditLogRequest
                {
                    ActivityName = Constants.AdminReportDownload,
                    ActivityDescription = "Status Report Downloded.",
                    TransactionId = 0
                };
                commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
            }
            return statusReportResponses;
        }

        public List<ReportContributorsWithScore> NLevelContributors(long empId, long goalId, int goalType,
            List<UserResponse> allEmployee)
        {
            List<ReportContributorsWithScore> result = new List<ReportContributorsWithScore>();
            if (goalType == 1)
            {
                List<GoalObjective> objective = goalObjectiveRepo.GetQueryable().Where(x => x.ImportedId == goalId && x.EmployeeId == empId && x.IsActive).ToList();
                foreach (GoalObjective obj in objective)
                {
                    result = AlignObjectiveSeparation_NLevelContributors(1, obj.GoalObjectiveId, allEmployee);
                }
            }
            else
            {
                List<GoalKey> objective = goalKeyRepo.GetQueryable().Where(x => x.ImportedId == goalId
                && x.EmployeeId == empId && (x.IsActive ?? true)).ToList();
                foreach (GoalKey obj in objective)
                {
                    result = AlignObjectiveSeparation_NLevelContributors((int)GoalType.GoalKey, obj.GoalKeyId, allEmployee);
                }
            }

            return result;
        }

        public List<ObjectiveContributors> GetObjContributlorsByGolaTypeAndId(int goalType, long goalId, long employeeId = 0)
        {
            List<ObjectiveContributors> contributorsList = new List<ObjectiveContributors>();

            if (_servicesAggregateService.DbContext != null)
                using (System.Data.Common.DbCommand command = _servicesAggregateService.DbContext.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "EXEC sp_GetAllContributorsWithScore " + goalType + "," + goalId + "," + employeeId;
                    command.CommandType = CommandType.Text;
                    DBContext.Database.OpenConnection();
                    System.Data.Common.DbDataReader dataReader = command.ExecuteReader();

                    while (dataReader.Read())
                    {
                        ObjectiveContributors item = new ObjectiveContributors
                        {
                            EmployeeId = Convert.ToInt64(dataReader["EmployeeId"].ToString()),
                            GoalType = goalType,
                            GoalId = goalId,
                            Score = Convert.ToDecimal(dataReader["Score"].ToString()),
                            EndDate = Convert.ToDateTime(dataReader["EndDate"])
                        };
                        contributorsList.Add(item);
                    }
                    DBContext.Database.CloseConnection();
                }

            return contributorsList;
        }

        public async Task<decimal> AvgOrganisationalScore(int cycleId, int Year)
        {
            decimal score = 0;

            List<GoalKey> allKr = await goalKeyRepo.GetQueryable().Where(x => x.CycleId == cycleId && (x.IsActive ?? true)).ToListAsync();
            if (allKr.Count > 0)
            {
                score = allKr.Select(x => x.Score).Average();
            }

            return score;
        }

        public string MinimumOrganisationThreshold()
        {
            string result = "";
            result = constantRepo.GetQueryable().FirstOrDefault(x => x.ConstantName == Constants.MinimumOrganisationalThreshold
            && (x.IsActive ?? true)).ConstantValue;
            return result;
        }

        public List<GoalObjective> GetEmplyeeOkrByCycleId(long empId, int cycleId, int year)
        {
            return goalObjectiveRepo.GetQueryable().Where(x => x.ObjectiveCycleId == cycleId && x.EmployeeId == empId && x.IsActive && x.Year == year).ToList();
        }

        public List<GoalObjective> GetEmplyeeOkrByCycleIdOrderbyScore(long empId, int cycleId, int year)
        {
            return goalObjectiveRepo.GetQueryable().Where(x => x.ObjectiveCycleId == cycleId && x.EmployeeId == empId && x.IsActive && x.Year == year).OrderByDescending(x => x.Score).ToList();
        }

        public async Task<List<GoalKey>> GetGoalKey(long goalObjectiveId)
        {
            return await goalKeyRepo.GetQueryable().Where(x => x.GoalObjectiveId == goalObjectiveId && (x.IsActive ?? true)).ToListAsync();
        }

        public int GetKrUpdates(long GoalKeyId)
        {
            return goalKeyAuditRepo.GetQueryable().Count(x => x.UpdatedGoalKeyId == GoalKeyId && x.UpdatedColumn == Constants.Score);
        }

        public int GetKrScoreHistory(long GoalKeyId, long? empId, bool isContributor)
        {
            if (!isContributor)
            {
                return goalKeyHistoryRepo.GetQueryable().Count(x => x.GoalKeyId == GoalKeyId && x.CreatedBy == empId);
            }
            else
            {
                return goalKeyHistoryRepo.GetQueryable().Count(x => x.GoalKeyId == GoalKeyId);
            }

        }

        public string GetObjectiveName(long goalobjectiveId)
        {
            return goalObjectiveRepo.GetQueryable().FirstOrDefault(x => x.GoalObjectiveId == goalobjectiveId).ObjectiveName;
        }

        public string GetObjectiveDescription(long goalobjectiveId)
        {
            return goalObjectiveRepo.GetQueryable().FirstOrDefault(x => x.GoalObjectiveId == goalobjectiveId).ObjectiveDescription;
        }

        public string GetUpdatedScore(DateTime? StartDate, DateTime endDate, long GoalkeyId)
        {
            string score = "";
            IQueryable<GoalKeyAudit> result = goalKeyAuditRepo.GetQueryable().Where(x => x.UpdatedOn >= StartDate
            && x.UpdatedOn <= endDate && x.UpdatedColumn == Constants.Score && x.UpdatedGoalKeyId == GoalkeyId);
            if (result != null)
            {
                foreach (GoalKeyAudit item in result)
                {
                    score = item.NewValue;
                }
            }

            return score;
        }

        public int GetCycleStatus(DateTime? StartDate, DateTime? endDate)
        {
            int result = 0;
            if (endDate < DateTime.Now)
            {
                result = 0;
            }
            else if (StartDate < DateTime.Now)
            {
                result = 1;
            }
            else if (StartDate >= DateTime.Now && endDate >= DateTime.Now)
            {
                result = 2;
            }
            return result;
        }

        public async Task<List<GoalKey>> GetGoalScoreDesc(long goalObjectiveId)
        {
            return await goalKeyRepo.GetQueryable().Where(x => x.GoalObjectiveId == goalObjectiveId && (x.IsActive ?? true)).OrderByDescending(x => x.Score).ToListAsync();
        }

        public GoalObjective GetObjectiveByEmployee(long employeeId, int cycleId, int year)
        {
            return goalObjectiveRepo.GetQueryable().FirstOrDefault(x => x.EmployeeId == employeeId && x.Year == year && x.ObjectiveCycleId == cycleId && x.IsActive);
        }
        public WeeklyTrendResponse WeeklyTrend(long goalKeyId, int cycleId, string token, UserIdentity user)
        {

            WeeklyTrendResponse weeklyTrendResponse = new WeeklyTrendResponse();
            List<AuditReportResponse> auditReportResponses = new List<AuditReportResponse>();
            WeeklyTrendDataFromDbResponse data = _dapperService.GetWeeklyTrendFromDB(goalKeyId, cycleId);
            weeklyTrendResponse.WeeklyTrendContributors = data.WeeklyTrendContributorsResponses;

            DateTime satrtDate = data.WeeklyTrendDate.WeeklyTrendStartDate;
            DateTime endDate = data.WeeklyTrendDate.WeeklyTrendEndDate;
            for (DateTime date = satrtDate.Date; date <= endDate.Date; date = date.AddDays(1))
            {

                AuditReportResponse auditReportResponse = new AuditReportResponse();
                WeeklyTrendProgressAuditResponse progressDate = new WeeklyTrendProgressAuditResponse();
                WeeklyTrendConfidenceAuditResponse confidenceData = new WeeklyTrendConfidenceAuditResponse();
                if (data.WeeklyTrendConfidenceAuditResponses != null)
                {
                    progressDate = GetProgressAuditByDate(date, data.WeeklyTrendProgressAuditResponses);
                }
                if (data.WeeklyTrendConfidenceAuditResponses != null)
                {
                    confidenceData = GetConfidenceAuditByDate(date, data.WeeklyTrendConfidenceAuditResponses);
                }

                auditReportResponse.Date = date;
                auditReportResponse.MyProgress = progressDate != null ? Convert.ToInt32(progressDate.Score) : Constants.Zero;
                auditReportResponse.AverageProgress = progressDate != null ? Convert.ToInt32(progressDate.ContributorAverage) : Constants.Zero;
                auditReportResponse.MyConfidenceId = confidenceData != null ? Convert.ToInt32(confidenceData.MyConfidenceId) : Constants.Zero;
                auditReportResponse.MyConfidence = confidenceData != null ? Convert.ToInt32(confidenceData.MyConfidence) : Constants.Zero;
                auditReportResponse.AverageConfidenceId = confidenceData != null ? Convert.ToInt32(confidenceData.AverageConfidenceId) : Constants.Zero;
                auditReportResponse.AverageConfidence = confidenceData != null ? Convert.ToInt32(confidenceData.AverageConfidence) : Constants.Zero;
                auditReportResponse.Date = date;
                auditReportResponses.Add(auditReportResponse);
            }
            weeklyTrendResponse.AuditReportDetails = auditReportResponses;
            return weeklyTrendResponse;

        }

        #region Private Methods

        public WeeklyReportResponse SeparationQuarterly_WeeklyReportResponse(WeeklyReportResponse weeklyReportResponses,
            QuarterDetails quarterDetails, UserIdentity identity, List<UserResponse> allEmployee, GoalKey key,
            GoalObjective obj)
        {
            DateTime? startdate = quarterDetails.StartDate;
            DateTime endDate2Week = Convert.ToDateTime(quarterDetails.StartDate).AddDays(14);

            DateTime Startdate4week = endDate2Week;
            DateTime endDate4Week = Startdate4week.AddDays(14);

            DateTime StartDate6week = endDate4Week;
            DateTime Endate6week = StartDate6week.AddDays(14);

            DateTime StartDate8week = Endate6week;
            DateTime Endate8week = StartDate8week.AddDays(14);

            DateTime StartDate10week = Endate8week;
            DateTime Endate10week = StartDate10week.AddDays(14);

            DateTime StartDate12week = Endate10week;
            DateTime Endate12week = Convert.ToDateTime(quarterDetails.EndDate);

            weeklyReportResponses.Week2.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(startdate, endDate2Week, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(startdate, endDate2Week),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            weeklyReportResponses.Week4.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(Startdate4week, endDate4Week, key.GoalKeyId) == "" ? GetUpdatedScore(startdate, endDate2Week, key.GoalKeyId) : GetUpdatedScore(Startdate4week, endDate4Week, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(Startdate4week, endDate4Week),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            weeklyReportResponses.Week6.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(StartDate6week, Endate6week, key.GoalKeyId) == "" ? GetUpdatedScore(Startdate4week, endDate4Week, key.GoalKeyId) : GetUpdatedScore(StartDate6week, Endate6week, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(StartDate6week, Endate6week),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            weeklyReportResponses.Week8.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(StartDate8week, Endate8week, key.GoalKeyId) == "" ? GetUpdatedScore(StartDate6week, Endate6week, key.GoalKeyId) : GetUpdatedScore(StartDate8week, Endate8week, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(StartDate8week, Endate8week),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            weeklyReportResponses.Week10.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(StartDate10week, Endate10week, key.GoalKeyId) == "" ? GetUpdatedScore(StartDate8week, Endate8week, key.GoalKeyId) : GetUpdatedScore(StartDate10week, Endate10week, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(StartDate10week, Endate10week),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            weeklyReportResponses.Week12.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(StartDate12week, Endate12week, key.GoalKeyId) == "" ? GetUpdatedScore(StartDate10week, Endate10week, key.GoalKeyId) : GetUpdatedScore(StartDate12week, Endate12week, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(StartDate12week, Endate12week),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            return weeklyReportResponses;
        }

        public WeeklyReportResponse SeparationHalfYearly_WeeklyReportResponse(WeeklyReportResponse weeklyReportResponses,
            QuarterDetails quarterDetails, UserIdentity identity, List<UserResponse> allEmployee, GoalKey key,
            GoalObjective obj)
        {
            DateTime? StartMonth = quarterDetails.StartDate;
            DateTime endMonth1 = Convert.ToDateTime(StartMonth).AddMonths(1);

            DateTime StartMonth2 = endMonth1;
            DateTime EndMonth2 = StartMonth2.AddMonths(1);

            DateTime StartMonth3 = EndMonth2;
            DateTime EndMonth3 = StartMonth3.AddMonths(1);

            DateTime StartMonth4 = EndMonth3;
            DateTime EndMonth4 = StartMonth4.AddMonths(1);

            DateTime StartMonth5 = EndMonth4;
            DateTime EndMonth5 = StartMonth5.AddMonths(1);

            DateTime StartMonth6 = EndMonth5;
            DateTime EndMonth6 = StartMonth6.AddMonths(1);

            weeklyReportResponses.Month1.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(StartMonth, endMonth1, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(StartMonth, endMonth1),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            weeklyReportResponses.Month2.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(StartMonth2, EndMonth2, key.GoalKeyId) == "" ? GetUpdatedScore(StartMonth, endMonth1, key.GoalKeyId) : GetUpdatedScore(StartMonth2, EndMonth2, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(StartMonth2, EndMonth2),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            weeklyReportResponses.Month3.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(StartMonth3, EndMonth3, key.GoalKeyId) == "" ? GetUpdatedScore(StartMonth2, EndMonth2, key.GoalKeyId) : GetUpdatedScore(StartMonth3, EndMonth3, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(StartMonth3, EndMonth3),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            weeklyReportResponses.Month4.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(StartMonth4, EndMonth4, key.GoalKeyId) == "" ? GetUpdatedScore(StartMonth3, EndMonth3, key.GoalKeyId) : GetUpdatedScore(StartMonth4, EndMonth4, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(StartMonth4, StartMonth4),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            weeklyReportResponses.Month5.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(StartMonth5, EndMonth5, key.GoalKeyId) == "" ? GetUpdatedScore(StartMonth4, EndMonth4, key.GoalKeyId) : GetUpdatedScore(StartMonth5, EndMonth5, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(StartMonth5, StartMonth5),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            weeklyReportResponses.Month6.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(StartMonth6, EndMonth6, key.GoalKeyId) == "" ? GetUpdatedScore(StartMonth5, EndMonth5, key.GoalKeyId) : GetUpdatedScore(StartMonth6, EndMonth6, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(StartMonth6, StartMonth6),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            return weeklyReportResponses;
        }

        public WeeklyReportResponse SeparationYearly_WeeklyReportResponse(WeeklyReportResponse weeklyReportResponses,
            QuarterDetails quarterDetails, UserIdentity identity, List<UserResponse> allEmployee, GoalKey key,
            GoalObjective obj)
        {
            DateTime? StartMonth = quarterDetails.StartDate;
            DateTime endMonth1 = Convert.ToDateTime(StartMonth).AddMonths(1);

            DateTime StartMonth2 = endMonth1;
            DateTime EndMonth2 = StartMonth2.AddMonths(1);

            DateTime StartMonth3 = EndMonth2;
            DateTime EndMonth3 = StartMonth3.AddMonths(1);

            DateTime StartMonth4 = EndMonth3;
            DateTime EndMonth4 = StartMonth4.AddMonths(1);

            DateTime StartMonth5 = EndMonth4;
            DateTime EndMonth5 = StartMonth5.AddMonths(1);

            DateTime StartMonth6 = EndMonth5;
            DateTime EndMonth6 = StartMonth6.AddMonths(1);

            DateTime StartMonth7 = EndMonth6;
            DateTime EndMonth7 = StartMonth7.AddMonths(1);

            DateTime StartMonth8 = EndMonth7;
            DateTime EndMonth8 = StartMonth8.AddMonths(1);

            DateTime StartMonth9 = EndMonth8;
            DateTime EndMonth9 = StartMonth9.AddMonths(1);

            DateTime StartMonth10 = EndMonth9;
            DateTime EndMonth10 = StartMonth10.AddMonths(1);

            DateTime StartMonth11 = EndMonth10;
            DateTime EndMonth11 = StartMonth11.AddMonths(1);

            DateTime StartMonth12 = EndMonth11;
            DateTime EndMonth12 = StartMonth12.AddMonths(1);

            weeklyReportResponses.Months1.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(StartMonth, endMonth1, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(StartMonth, endMonth1),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            weeklyReportResponses.Months2.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(StartMonth2, EndMonth2, key.GoalKeyId) == "" ? GetUpdatedScore(StartMonth, endMonth1, key.GoalKeyId) : GetUpdatedScore(StartMonth2, EndMonth2, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(StartMonth2, EndMonth2),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            weeklyReportResponses.Months3.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(StartMonth3, EndMonth3, key.GoalKeyId) == "" ? GetUpdatedScore(StartMonth2, EndMonth2, key.GoalKeyId) : GetUpdatedScore(StartMonth3, EndMonth3, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(StartMonth3, EndMonth3),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            weeklyReportResponses.Months4.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(StartMonth4, EndMonth4, key.GoalKeyId) == "" ? GetUpdatedScore(StartMonth3, EndMonth3, key.GoalKeyId) : GetUpdatedScore(StartMonth4, EndMonth4, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(StartMonth4, EndMonth4),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            weeklyReportResponses.Months5.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(StartMonth5, EndMonth5, key.GoalKeyId) == "" ? GetUpdatedScore(StartMonth4, EndMonth4, key.GoalKeyId) : GetUpdatedScore(StartMonth5, EndMonth5, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(StartMonth5, EndMonth5),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            weeklyReportResponses.Months6.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(StartMonth6, EndMonth6, key.GoalKeyId) == "" ? GetUpdatedScore(StartMonth5, EndMonth5, key.GoalKeyId) : GetUpdatedScore(StartMonth6, EndMonth6, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(StartMonth6, EndMonth6),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            weeklyReportResponses.Months7.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(StartMonth7, EndMonth7, key.GoalKeyId) == "" ? GetUpdatedScore(StartMonth6, EndMonth6, key.GoalKeyId) : GetUpdatedScore(StartMonth7, EndMonth7, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(StartMonth7, EndMonth7),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            weeklyReportResponses.Months8.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(StartMonth8, EndMonth8, key.GoalKeyId) == "" ? GetUpdatedScore(StartMonth7, EndMonth7, key.GoalKeyId) : GetUpdatedScore(StartMonth8, EndMonth8, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(StartMonth8, EndMonth8),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            weeklyReportResponses.Months9.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(StartMonth9, EndMonth9, key.GoalKeyId) == "" ? GetUpdatedScore(StartMonth8, EndMonth8, key.GoalKeyId) : GetUpdatedScore(StartMonth9, EndMonth9, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(StartMonth9, EndMonth9),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            weeklyReportResponses.Months10.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(StartMonth10, EndMonth10, key.GoalKeyId) == "" ? GetUpdatedScore(StartMonth9, EndMonth9, key.GoalKeyId) : GetUpdatedScore(StartMonth10, EndMonth10, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(StartMonth10, EndMonth10),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            weeklyReportResponses.Months11.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(StartMonth11, EndMonth11, key.GoalKeyId) == "" ? GetUpdatedScore(StartMonth10, EndMonth10, key.GoalKeyId) : GetUpdatedScore(StartMonth11, EndMonth11, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(StartMonth11, EndMonth11),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            weeklyReportResponses.Months12.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(StartMonth12, EndMonth12, key.GoalKeyId) == "" ? GetUpdatedScore(StartMonth11, EndMonth11, key.GoalKeyId) : GetUpdatedScore(StartMonth12, EndMonth12, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(StartMonth12, EndMonth12),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            return weeklyReportResponses;
        }

        public WeeklyReportResponse SeparationThreeYearly_WeeklyReportResponse(WeeklyReportResponse weeklyReportResponses,
            QuarterDetails quarterDetails, UserIdentity identity, List<UserResponse> allEmployee, GoalKey key,
            GoalObjective obj)
        {
            DateTime? StartYear = quarterDetails.StartDate;
            DateTime EndYear = Convert.ToDateTime(StartYear).AddYears(1);

            DateTime StartYear1 = EndYear;
            DateTime EndYear1 = StartYear1.AddYears(1);

            DateTime StartYear2 = EndYear1;
            DateTime EndYear2 = StartYear2.AddYears(1);

            weeklyReportResponses.Year1.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(StartYear, EndYear, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(StartYear, EndYear),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            weeklyReportResponses.Year2.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(StartYear1, EndYear1, key.GoalKeyId) == "" ? GetUpdatedScore(StartYear, EndYear, key.GoalKeyId) : GetUpdatedScore(StartYear1, EndYear1, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(StartYear1, EndYear1),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            weeklyReportResponses.Year3.Add(new KrGrowthCycleResponse
            {
                GoalKeyId = key.GoalKeyId,
                ObjectiveName = GetObjectiveName(obj.GoalObjectiveId),
                ObjectiveDescription = GetObjectiveDescription(obj.GoalObjectiveId),
                EmployeeId = key.EmployeeId,
                DueDate = key.DueDate,
                Score = GetUpdatedScore(StartYear2, EndYear2, key.GoalKeyId) == "" ? GetUpdatedScore(StartYear1, EndYear1, key.GoalKeyId) : GetUpdatedScore(StartYear2, EndYear2, key.GoalKeyId),
                GoalScore = key.Score,
                KeyDescription = key.KeyDescription,
                Progress = key.Progress ?? 0,
                KrUpdate = GetKrUpdates(key.GoalKeyId),
                CycleStatus = GetCycleStatus(StartYear2, EndYear2),
                KeyContributorsResponses = commonService.GetKeyContributors((int)GoalType.GoalKey, key.GoalKeyId, allEmployee, identity.OrganisationId)
            });

            return weeklyReportResponses;
        }

        public List<ReportContributorsWithScore> AlignObjectiveSeparation_NLevelContributors(int goalType, long goalId,
            List<UserResponse> allEmployee)
        {
            List<ReportContributorsWithScore> result = new List<ReportContributorsWithScore>();
            dynamic alignObj = null;
            if (goalType == 1)
            {
                alignObj = goalObjectiveRepo.GetQueryable().Where(x => x.ImportedId == goalId
                && x.IsActive && x.GoalStatusId == (int)GoalStatus.Public).ToList();
            }
            else
            {
                alignObj = goalKeyRepo.GetQueryable().Where(x => x.ImportedId == goalId
                && (x.IsActive ?? true) && x.GoalStatusId == (int)GoalStatus.Public
                && x.KrStatusId == (int)KrStatus.Accepted).ToList();
            }

            foreach (dynamic item in alignObj)
            {
                if (allEmployee.Any(x => x.EmployeeId == item.EmployeeId))
                {
                    string imagePath = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.ImagePath;

                    result.Add(new ReportContributorsWithScore
                    {
                        EmployeeId = item.EmployeeId,
                        FirstName = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.FirstName,
                        LastName = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.LastName,
                        ImagePath = imagePath != null ? imagePath.Trim() : imagePath,
                        Designation = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.Designation,
                        Score = item.Score,
                        EndDate = goalType == 1 ? item.EndDate : item.DueDate
                    });
                }
            }

            return result;
        }

        public List<KeyContributorsResponse> GetKeyContributors(int goalType, long goalId, List<UserResponse> allEmployee,
            long organisationId)
        {
            List<KeyContributorsResponse> contributorsKey = new List<KeyContributorsResponse>();
            List<GoalKey> contributors = goalKeyRepo.GetQueryable().Where(x =>
               x.ImportedId == goalId && (x.IsActive ?? true) && x.GoalStatusId == (int)GoalStatus.Public &&
               x.KrStatusId == (int)KrStatus.Accepted && (x.IsActive ?? true)).ToList();

            if (contributors.Count > 0)
            {
                foreach (GoalKey item in contributors)
                {
                    if (allEmployee.Any(x => x.EmployeeId == item.EmployeeId))
                    {
                        string imagePath = allEmployee.FirstOrDefault(x => x.EmployeeId == item.EmployeeId)?.ImagePath;
                        int count_GetKrScoreHistory = GetKrScoreHistory(item.GoalKeyId, item.EmployeeId, true) - 1;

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
                            KrUpdates = count_GetKrScoreHistory == -1 ? 0 : count_GetKrScoreHistory
                        });
                    }
                }
            }

            return contributorsKey;
        }

        public WeeklyTrendProgressAuditResponse GetProgressAuditByDate(DateTime date,
            List<WeeklyTrendProgressAuditResponse> audit)
        {

            WeeklyTrendProgressAuditResponse data = audit.FirstOrDefault(x => x.UpdatedOn.Date == date);
            if (data == null)
            {
                data = audit.OrderByDescending(x => x.UpdatedOn).FirstOrDefault(x => x.UpdatedOn.Date < date);
            }
            return data;
        }
        public WeeklyTrendConfidenceAuditResponse GetConfidenceAuditByDate(DateTime date,
            List<WeeklyTrendConfidenceAuditResponse> audit)
        {

            WeeklyTrendConfidenceAuditResponse data = audit.FirstOrDefault(x => x.UpdatedOn.Date == date);
            if (data == null)
            {
                data = audit.OrderByDescending(x => x.UpdatedOn).FirstOrDefault(x => x.UpdatedOn.Date < date);
            }
            return data;
        }

        #endregion
    }
}

