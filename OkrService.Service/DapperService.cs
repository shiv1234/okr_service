using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OKRService.Common;
//using MoreLinq;
using OKRService.EF;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace OKRService.Service
{
    public class DapperService : BaseService, IDapper
    {
        protected ILogger<DapperService> Logger { get; private set; }
        public ISystemService _systemService { get; set; }
        public IServicesAggregator _servicesAggregateService { get; set; }
        public DapperService(IServicesAggregator servicesAggregateService, ILogger<DapperService> _logger
            , ISystemService systemService) : base(servicesAggregateService, _logger)
        {
            Logger = _logger;
            _systemService = systemService;
            _servicesAggregateService = servicesAggregateService;
        }

        #region SP
        public AlignmentMapsData GetAllAlignmentMapsData(long cycleId, long empId,
            DateTime? lastLogin, string krIds, string teamIds, string userIds, string myokrkrIds)
        {
            string key = _systemService.TenantId + "-Connection" +
                _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            AlignmentMapsData alignmentMapsData = new AlignmentMapsData();

            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                {
                    SqlMapper.GridReader reader = conn.QueryMultiple("GetAlignmentMapsData", param: new { CycleId = cycleId, EmployeeId = empId, LastLogin = lastLogin, TeamIds = teamIds, KRIds = krIds, UserIds = userIds, MyKrIds = myokrkrIds }, commandType: CommandType.StoredProcedure);
                    alignmentMapsData.CycleMapResponse = reader.Read<CycleDashboardResponse>()?.First();
                    alignmentMapsData.TeamMapResponse = reader.Read<TeamMapResponse>()?.ToList();
                    alignmentMapsData.AuditMapResponse = reader.Read<GoalKeyAuditMapResponse>()?.ToList();
                    alignmentMapsData.HistoryMapResponse = reader.Read<GoalKeyHistoryMapResponse>()?.ToList();
                    alignmentMapsData.UserResponse = reader.Read<UserMapResponse>().ToList();
                }
            }

            return alignmentMapsData;
        }

        public async Task<bool> UpdateParentDetails(long goalKeyId, decimal score, bool isNegativeFlow, long loginUserId)
        {
            bool result = false;
            string key = _systemService.TenantId + "-Connection" +
                _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                {
                    bool reader = await conn.ExecuteScalarAsync<bool>("UpdateParentDetails", param: new { goalKeyId = goalKeyId, score = score, isNegativeFlow = isNegativeFlow, loginUserId = loginUserId }, commandType: CommandType.StoredProcedure);


                }
            }
            return result;
        }

        public List<GoalObjective> GetAllObjectives(long cycleId, long empId)
        {
            string key = _systemService.TenantId + "-Connection" +
                _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            SqlConnection conn = new SqlConnection(dapperConnectionString);
            List<GoalObjective> goalObjResponse = new List<GoalObjective>();

            string sqlQuery = @"select gob.*, gk.*  from
                                        (select GoalObjectiveId, EmployeeId, IsPrivate, convert(nvarchar(800), ObjectiveName)[ObjectiveName], convert(varchar(2000),ObjectiveDescription)[ObjectiveDescription], ObjectiveCycleId, StartDate, EndDate, ImportedType, ImportedId, Score, CreatedBy, CreatedOn, UpdatedBy, UpdatedOn, IsActive, Year, Progress, Source, Sequence, GoalStatusId, GoalTypeId, TeamId, Owner, LinkedObjectiveId, IsCoachCreation, GoalNatureId -- get own original okrs
                                        from GoalObjective
                                        where EmployeeId = " + empId + @"
                                        and ObjectiveCycleId = " + cycleId + @"
                                        and GoalStatusId = 2
                                        and IsActive = 1
                                        and Source = 0
                                        union all
                                        select gob1.GoalObjectiveId, gob1.EmployeeId, gob1.IsPrivate, convert(nvarchar(800), gob1.ObjectiveName)[ObjectiveName], convert(varchar(2000),gob1.ObjectiveDescription)[ObjectiveDescription], gob1.ObjectiveCycleId, gob1.StartDate, gob1.EndDate, gob1.ImportedType, gob1.ImportedId, gob1.Score, gob1.CreatedBy, gob1.CreatedOn, gob1.UpdatedBy, gob1.UpdatedOn, gob1.IsActive, gob1.Year, gob1.Progress, gob1.Source, gob1.Sequence, gob1.GoalStatusId, gob1.GoalTypeId, gob1.TeamId, gob1.Owner, gob1.LinkedObjectiveId, gob1.IsCoachCreation, gob1.GoalNatureId -- get all okrs with same source
                                        from GoalObjective gob1 join (select Source
                                        from GoalObjective
                                        where EmployeeId = " + empId + @"
                                        and ObjectiveCycleId = " + cycleId + @"
                                        and GoalStatusId = 2
                                        and IsActive = 1
                                        and Source <> 0
                                        union all
                                        select GoalObjectiveId [Source]
                                        from GoalObjective
                                        where EmployeeId = " + empId + @"
                                        and ObjectiveCycleId = " + cycleId + @"
                                        and GoalStatusId = 2
                                        and IsActive = 1
                                        and Source = 0) gob2
                                        on gob1.Source = gob2.Source
                                        where gob1.GoalStatusId = 2
                                        and gob1.IsActive = 1
                                        union all
                                        select gob1.GoalObjectiveId, gob1.EmployeeId, gob1.IsPrivate, convert(nvarchar(800), gob1.ObjectiveName)[ObjectiveName], convert(varchar(2000),gob1.ObjectiveDescription)[ObjectiveDescription], gob1.ObjectiveCycleId, gob1.StartDate, gob1.EndDate, gob1.ImportedType, gob1.ImportedId, gob1.Score, gob1.CreatedBy, gob1.CreatedOn, gob1.UpdatedBy, gob1.UpdatedOn, gob1.IsActive, gob1.Year, gob1.Progress, gob1.Source, gob1.Sequence, gob1.GoalStatusId, gob1.GoalTypeId, gob1.TeamId, gob1.Owner, gob1.LinkedObjectiveId, gob1.IsCoachCreation, gob1.GoalNatureId -- get parent okrs of all sources
                                        from GoalObjective gob1 join (select Source
                                        from GoalObjective
                                        where EmployeeId = " + empId + @"
                                        and ObjectiveCycleId = " + cycleId + @"
                                        and GoalStatusId = 2
                                        and IsActive = 1
                                        and Source <> 0) gob2
                                        on gob1.GoalObjectiveId = gob2.Source
                                        where gob1.GoalStatusId = 2
                                        and gob1.IsActive = 1
                                        union
                                        select gob1.GoalObjectiveId, gob1.EmployeeId, gob1.IsPrivate, convert(nvarchar(800), gob1.ObjectiveName)[ObjectiveName], convert(varchar(2000),gob1.ObjectiveDescription)[ObjectiveDescription], gob1.ObjectiveCycleId, gob1.StartDate, gob1.EndDate, gob1.ImportedType, gob1.ImportedId, gob1.Score, gob1.CreatedBy, gob1.CreatedOn, gob1.UpdatedBy, gob1.UpdatedOn, gob1.IsActive, gob1.Year, gob1.Progress, gob1.Source, gob1.Sequence, gob1.GoalStatusId, gob1.GoalTypeId, gob1.TeamId, gob1.Owner, gob1.LinkedObjectiveId, gob1.IsCoachCreation, gob1.GoalNatureId -- get linked okrs
                                        from GoalObjective gob1 join (select GoalObjectiveId, LinkedObjectiveId
                                        from GoalObjective
                                        where GoalStatusId = 2
                                        and IsActive = 1
                                        and EmployeeId = " + empId + @"
                                        and ObjectiveCycleId = " + cycleId + @") as gob2
                                        on gob1.LinkedObjectiveId = gob2.GoalObjectiveId
                                        or gob1.GoalObjectiveId = gob2.LinkedObjectiveId
                                        where gob1.GoalStatusId = 2 and gob1.IsActive = 1
                                        ) gob
                                         join GoalKey gk
                                        on gob.GoalObjectiveId = gk.GoalObjectiveId
                                        where gk.IsActive = 1
                                        and gk.KrStatusId != 3
                                        and gk.GoalStatusId = 2;";

            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection connection = new SqlConnection(dapperConnectionString))
                {
                    Dictionary<long, GoalObjective> objDictionary = new Dictionary<long, GoalObjective>();
                    goalObjResponse = connection.Query<GoalObjective, GoalKey, GoalObjective>(
                        sqlQuery,
                        (goalObj, goalKey) =>
                        {
                            GoalObjective objEntry;
                            if (!objDictionary.TryGetValue(goalObj.GoalObjectiveId, out objEntry))
                            {
                                objEntry = goalObj;
                                objEntry.GoalKey = new List<GoalKey>();
                                objDictionary.Add(objEntry.GoalObjectiveId, objEntry);
                            }
                            GoalKey goalKeyList = goalKey;
                            objEntry.GoalKey.Add(goalKey);
                            return objEntry;
                        },
                        splitOn: "GoalKeyId")
                    .DistinctBy(x => x.GoalObjectiveId).OrderByDescending(x => x.GoalObjectiveId).ThenBy(x => x.Sequence).ToList()
                    .ToList();
                }
            }

            return goalObjResponse;
        }

        public List<GoalObjective> GetAllTeamsObjectives(long cycleId, long teamId)
        {
            string key = _systemService.TenantId + "-Connection" + _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            SqlConnection conn = new SqlConnection(dapperConnectionString);
            List<GoalObjective> goalObjResponse = new List<GoalObjective>();

            string sqlQuery = @"select gob.*, gk.*  from
                                        (select GoalObjectiveId, EmployeeId, IsPrivate, convert(nvarchar(800), ObjectiveName)[ObjectiveName], convert(varchar(2000),ObjectiveDescription)[ObjectiveDescription], ObjectiveCycleId, StartDate, EndDate, ImportedType, ImportedId, Score, CreatedBy, CreatedOn, UpdatedBy, UpdatedOn, IsActive, Year, Progress, Source, Sequence, GoalStatusId, GoalTypeId, TeamId, Owner, LinkedObjectiveId, IsCoachCreation, GoalNatureId -- get own original okrs
                                        from GoalObjective
                                        where TeamId = " + teamId + @"
                                        and ObjectiveCycleId = " + cycleId + @"
                                        and GoalStatusId = 2
                                        and IsActive = 1
                                        and Source = 0
                                        union all
                                        select gob1.GoalObjectiveId, gob1.EmployeeId, gob1.IsPrivate, convert(nvarchar(800), gob1.ObjectiveName)[ObjectiveName], convert(varchar(2000),gob1.ObjectiveDescription)[ObjectiveDescription], gob1.ObjectiveCycleId, gob1.StartDate, gob1.EndDate, gob1.ImportedType, gob1.ImportedId, gob1.Score, gob1.CreatedBy, gob1.CreatedOn, gob1.UpdatedBy, gob1.UpdatedOn, gob1.IsActive, gob1.Year, gob1.Progress, gob1.Source, gob1.Sequence, gob1.GoalStatusId, gob1.GoalTypeId, gob1.TeamId, gob1.Owner, gob1.LinkedObjectiveId, gob1.IsCoachCreation, gob1.GoalNatureId -- get all okrs with same source
                                        from GoalObjective gob1 join (select Source
                                        from GoalObjective
                                        where TeamId = " + teamId + @"
                                        and ObjectiveCycleId = " + cycleId + @"
                                        and GoalStatusId = 2
                                        and IsActive = 1
                                        and Source <> 0
                                        union all
                                        select GoalObjectiveId [Source]
                                        from GoalObjective
                                        where TeamId = " + teamId + @"
                                        and ObjectiveCycleId = " + cycleId + @"
                                        and GoalStatusId = 2
                                        and IsActive = 1
                                        and Source = 0) gob2
                                        on gob1.Source = gob2.Source
                                        where gob1.GoalStatusId = 2
                                        and gob1.IsActive = 1
                                        union all
                                        select gob1.GoalObjectiveId, gob1.EmployeeId, gob1.IsPrivate, convert(nvarchar(800), gob1.ObjectiveName)[ObjectiveName], convert(varchar(2000),gob1.ObjectiveDescription)[ObjectiveDescription], gob1.ObjectiveCycleId, gob1.StartDate, gob1.EndDate, gob1.ImportedType, gob1.ImportedId, gob1.Score, gob1.CreatedBy, gob1.CreatedOn, gob1.UpdatedBy, gob1.UpdatedOn, gob1.IsActive, gob1.Year, gob1.Progress, gob1.Source, gob1.Sequence, gob1.GoalStatusId, gob1.GoalTypeId, gob1.TeamId, gob1.Owner, gob1.LinkedObjectiveId, gob1.IsCoachCreation, gob1.GoalNatureId -- get parent okrs of all sources
                                        from GoalObjective gob1 join (select Source
                                        from GoalObjective
                                        where TeamId = " + teamId + @"
                                        and ObjectiveCycleId = " + cycleId + @"
                                        and GoalStatusId = 2
                                        and IsActive = 1
                                        and Source <> 0) gob2
                                        on gob1.GoalObjectiveId = gob2.Source
                                        where gob1.GoalStatusId = 2
                                        and gob1.IsActive = 1
                                        union
                                        select gob1.GoalObjectiveId, gob1.EmployeeId, gob1.IsPrivate, convert(nvarchar(800), gob1.ObjectiveName)[ObjectiveName], convert(varchar(2000),gob1.ObjectiveDescription)[ObjectiveDescription], gob1.ObjectiveCycleId, gob1.StartDate, gob1.EndDate, gob1.ImportedType, gob1.ImportedId, gob1.Score, gob1.CreatedBy, gob1.CreatedOn, gob1.UpdatedBy, gob1.UpdatedOn, gob1.IsActive, gob1.Year, gob1.Progress, gob1.Source, gob1.Sequence, gob1.GoalStatusId, gob1.GoalTypeId, gob1.TeamId, gob1.Owner, gob1.LinkedObjectiveId, gob1.IsCoachCreation, gob1.GoalNatureId -- get linked okrs
                                        from GoalObjective gob1 join (select GoalObjectiveId, LinkedObjectiveId
                                        from GoalObjective
                                        where GoalStatusId = 2
                                        and IsActive = 1
                                        and TeamId = " + teamId + @"
                                        and ObjectiveCycleId = " + cycleId + @") as gob2
                                        on gob1.LinkedObjectiveId = gob2.GoalObjectiveId
                                        or gob1.GoalObjectiveId = gob2.LinkedObjectiveId
                                        where gob1.GoalStatusId = 2 and gob1.IsActive = 1
                                        ) gob
                                        join GoalKey gk
                                        on gob.GoalObjectiveId = gk.GoalObjectiveId
                                        where gk.IsActive = 1
                                        and gk.KrStatusId != 3
                                        and gk.GoalStatusId = 2;";
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection connection = new SqlConnection(dapperConnectionString))
                {
                    Dictionary<long, GoalObjective> objDictionary = new Dictionary<long, GoalObjective>();
                    goalObjResponse = connection.Query<GoalObjective, GoalKey, GoalObjective>(
                        sqlQuery,
                        (goalObj, goalKey) =>
                        {
                            GoalObjective objEntry;
                            if (!objDictionary.TryGetValue(goalObj.GoalObjectiveId, out objEntry))
                            {
                                objEntry = goalObj;
                                objEntry.GoalKey = new List<GoalKey>();
                                objDictionary.Add(objEntry.GoalObjectiveId, objEntry);
                            }
                            GoalKey goalKeyList = goalKey;
                            objEntry.GoalKey.Add(goalKey);
                            return objEntry;
                        },
                        splitOn: "GoalKeyId")
                    .DistinctBy(x => x.GoalObjectiveId).OrderByDescending(x => x.GoalObjectiveId).ThenBy(x => x.Sequence).ToList()
                    .ToList();
                }
            }

            return goalObjResponse;
        }

        public DashboardDatabaseResponse GetAllDataFromDBForDashboard(long cycleId, long empId, DateTime? lastLogin, string krIds, string teamIds, string userIds, string okrIds)
        {
            string key = _systemService.TenantId + "-Connection" +
                _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            DashboardDatabaseResponse dashboardDatabaseData = new DashboardDatabaseResponse();

            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                {
                    SqlMapper.GridReader reader = conn.QueryMultiple("GetDashboardData", param: new { CycleId = cycleId, EmployeeId = empId, TeamIds = teamIds, LastLogin = lastLogin, KRIds = krIds, UserIds = userIds, MyKrIds = okrIds, OkrIds = okrIds }, commandType: CommandType.StoredProcedure);
                    dashboardDatabaseData.TaskDashboardResponses = reader.Read<TaskDashboardResponse>()?.ToList();
                    dashboardDatabaseData.NoteDashboardResponses = reader.Read<NoteDashboardResponse>()?.ToList();
                    dashboardDatabaseData.GoalSequenceResponses = reader.Read<GoalSequenceResponse>()?.ToList();
                    dashboardDatabaseData.MessageMasterResponses = reader.Read<MessageMasterResponse>()?.ToList();
                    dashboardDatabaseData.ConstantResponse = reader.Read<ConstantResponse>()?.FirstOrDefault();
                    dashboardDatabaseData.ConversationDashboardResponse = reader.Read<ConversationDashboardResponse>()?.ToList();
                    dashboardDatabaseData.KrStatusMessageResponse = reader.Read<KrStatusMessageResponse>()?.ToList();
                    dashboardDatabaseData.CycleDashboardResponse = reader.Read<CycleDashboardResponse>()?.FirstOrDefault();
                    dashboardDatabaseData.TeamDashboardResponses = reader.Read<TeamDashboardResponse>()?.ToList();
                    dashboardDatabaseData.goalKeyAuditDashboardResponses = reader.Read<GoalKeyAuditDashboardResponse>()?.ToList();
                    dashboardDatabaseData.goalKeyHistoryDashboardResponses = reader.Read<GoalKeyHistoryDashboardResponse>()?.ToList();
                    dashboardDatabaseData.UserDashboardResponses = reader.Read<UserDashboardResponse>()?.ToList();
                    dashboardDatabaseData.GoalKeys = reader.Read<GoalKeyResponse>()?.ToList();
                    dashboardDatabaseData.SoGoalMappings = reader.Read<SoGoalMappingResponse>()?.ToList();
                }
            }

            return dashboardDatabaseData;
        }

        public EmployeeViewDatabaseResponse GetAllDataFromDBForEmployeeView(long cycleId, long empId,
            DateTime? lastLogin, string krIds, string teamIds, string userIds, string okrIds)
        {
            string key = _systemService.TenantId + "-Connection" +
                _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            EmployeeViewDatabaseResponse employeeViewDatabaseData = new EmployeeViewDatabaseResponse();
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                {
                    SqlMapper.GridReader reader = conn.QueryMultiple("GetEmployeeViewData", param: new { CycleId = cycleId, EmployeeId = empId, TeamIds = teamIds, LastLogin = lastLogin, KRIds = krIds, UserIds = userIds, MyKrIds = okrIds, OkrIds = okrIds }, commandType: CommandType.StoredProcedure);
                    employeeViewDatabaseData.TaskDashboardResponses = reader.Read<TaskDashboardResponse>()?.ToList();
                    employeeViewDatabaseData.NoteDashboardResponses = reader.Read<NoteDashboardResponse>()?.ToList();
                    employeeViewDatabaseData.GoalSequenceResponses = reader.Read<GoalSequenceResponse>()?.ToList();
                    employeeViewDatabaseData.KrStatusMessageResponse = reader.Read<KrStatusMessageResponse>()?.ToList();
                    employeeViewDatabaseData.CycleDashboardResponse = reader.Read<CycleDashboardResponse>()?.FirstOrDefault();
                    employeeViewDatabaseData.TeamDashboardResponses = reader.Read<TeamDashboardResponse>()?.ToList();
                    employeeViewDatabaseData.goalKeyAuditDashboardResponses = reader.Read<GoalKeyAuditDashboardResponse>()?.ToList();
                    employeeViewDatabaseData.goalKeyHistoryDashboardResponses = reader.Read<GoalKeyHistoryDashboardResponse>()?.ToList();
                    employeeViewDatabaseData.UserDashboardResponses = reader.Read<UserDashboardResponse>()?.ToList();
                    employeeViewDatabaseData.EmployeeViewTeamDetail = reader.Read<EmployeeViewTeamDetail>()?.FirstOrDefault();
                    employeeViewDatabaseData.GoalKeys = reader.Read<GoalKeyResponse>()?.ToList();
                }

            }

            return employeeViewDatabaseData;
        }

        public CommonDataBaseResponse GetCommonDataBaseFromDB(long cycleId, long empId)
        {
            string key = _systemService.TenantId + "-Connection" +
                _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            CommonDataBaseResponse commonDatabaseData = new CommonDataBaseResponse();
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                {
                    SqlMapper.GridReader reader = conn.QueryMultiple("GetCommonData", param: new { CycleId = cycleId, EmployeeId = empId }, commandType: CommandType.StoredProcedure);

                    commonDatabaseData.UnLockLogResponse = reader.Read<UnLockLogResponse>()?.ToList();
                    commonDatabaseData.CycleDashboardResponse = reader.Read<CycleDashboardResponse>()?.FirstOrDefault();
                }
            }

            return commonDatabaseData;
        }

        public TeamOkrProgressCardDataResponse TeamOkrProgressCardData(long cycleId, long teamid, int year)
        {
            string key = _systemService.TenantId + "-Connection" +
                _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            TeamOkrProgressCardDataResponse TeamOkrProgressCardData = new TeamOkrProgressCardDataResponse();
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                {
                    SqlMapper.GridReader reader = conn.QueryMultiple("GetTeamOkrProgressCardData", param: new { CycleId = cycleId, teamId = teamid, year = year }, commandType: CommandType.StoredProcedure);
                    TeamOkrProgressCardData.CycleDashboardResponse = reader.Read<CycleDashboardResponse>()?.FirstOrDefault();
                    TeamOkrProgressCardData.TeamWithLeaderDetailsResponse = reader.Read<TeamWithLeaderDetailsResponse>()?.FirstOrDefault();
                    TeamOkrProgressCardData.OkrStatusDetails = reader.Read<OkrStatusDetails>()?.ToList();
                    TeamOkrProgressCardData.ConstantResponse = reader.Read<ConstantResponse>()?.First();
                    TeamOkrProgressCardData.CardTeamProgressResponses = reader.Read<CardTeamProgressResponse>()?.ToList();
                    TeamOkrProgressCardData.CardGoalObjectiveResponse = reader.Read<CardGoalObjectiveResponse>()?.ToList();
                    TeamOkrProgressCardData.CardGoalKeyResponse = reader.Read<CardGoalKeyResponse>()?.ToList();
                }
            }


            return TeamOkrProgressCardData;
        }
        public DirectReportData GetDirectReportData(long empId, int cycleId)
        {
            string key = _systemService.TenantId + "-Connection" +
                _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            DirectReportData directReportData = new DirectReportData();
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                {
                    SqlMapper.GridReader reader = conn.QueryMultiple("GetDirectReportData", param: new { CycleId = cycleId, EmployeeId = empId }, commandType: CommandType.StoredProcedure);
                    directReportData.CycleResponse = reader.Read<CycleDirectReportResponse>()?.First();
                    directReportData.DirectReportedUser = reader.Read<DirectReportsDetails>()?.ToList();
                    directReportData.GoalObjectivesResponse = reader.Read<GoalObjectiveDirectReport>()?.ToList();
                    directReportData.GoalKeyResponse = reader.Read<GoalKeyDirectReport>()?.ToList();
                    directReportData.TeamResponse = reader.Read<TeamDirectReport>()?.ToList();
                    directReportData.OkrStatusResponse = reader.Read<OkrStatusMasterDirectReport>()?.ToList();
                    directReportData.Constant = reader.Read<ConstantResponse>()?.First();
                    directReportData.Histories = reader.Read<DeltaGoalKeyHistory>()?.ToList();
                }
            }
            return directReportData;
        }
        public PeopleViewData GetPeopleViewData(long empId, int cycleId, long teamId)
        {
            string key = _systemService.TenantId + "-Connection" +
                _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            PeopleViewData peopleViewData = new PeopleViewData();
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                {
                    SqlMapper.GridReader reader = conn.QueryMultiple("GetPeopleViewData", param: new { CycleId = cycleId, EmployeeId = empId, TeamId = teamId }, commandType: CommandType.StoredProcedure);
                    peopleViewData.Objectives = reader.Read<PeopleViewObjectiveData>()?.ToList();
                    peopleViewData.KeyResults = reader.Read<PeopleViewKeyResultData>()?.ToList();
                    peopleViewData.Cycle = reader.Read<CycleDashboardResponse>()?.First();
                    peopleViewData.Users = reader.Read<UserPeopleView>()?.ToList();
                    peopleViewData.Teams = reader.Read<PeopleViewTeamData>()?.ToList();
                    peopleViewData.Audits = reader.Read<GoalKeyAuditMapResponse>()?.ToList();
                }
            }
            return peopleViewData;
        }

        public DeltaScoreData GetDeltaScoreData(long empId, int cycleId, long teamId)
        {
            string key = _systemService.TenantId + "-Connection" +
                _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            DeltaScoreData deltaScoreData = new DeltaScoreData();
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                {
                    SqlMapper.GridReader reader = conn.QueryMultiple("GetDeltaScoreData", param: new { CycleId = cycleId, EmployeeId = empId, TeamId = teamId }, commandType: CommandType.StoredProcedure);
                    deltaScoreData.Objectives = reader.Read<DeltaObjectives>()?.ToList();
                    deltaScoreData.KeyResults = reader.Read<DeltaKeyResults>()?.ToList();
                    deltaScoreData.Cycle = reader.Read<CycleDashboardResponse>()?.First();
                    deltaScoreData.Users = reader.Read<UserCommonResponse>()?.ToList();
                    deltaScoreData.Constant = reader.Read<ConstantResponse>()?.First();
                    deltaScoreData.Histories = reader.Read<DeltaGoalKeyHistory>()?.ToList();
                }
            }
            return deltaScoreData;
        }

        public DeltaScoreData GetRecentContributorData(long empId, int cycleId)
        {
            string key = _systemService.TenantId + "-Connection" +
                _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            DeltaScoreData recentContributorData = new DeltaScoreData();
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                {
                    SqlMapper.GridReader reader = conn.QueryMultiple("GetRecentContributorData", param: new { CycleId = cycleId, EmployeeId = empId }, commandType: CommandType.StoredProcedure);
                    recentContributorData.KeyResults = reader.Read<DeltaKeyResults>()?.ToList();
                    recentContributorData.Users = reader.Read<UserCommonResponse>()?.ToList();
                    recentContributorData.Histories = reader.Read<DeltaGoalKeyHistory>()?.ToList();
                }
            }
            return recentContributorData;
        }

        public AllOkrDashboardCardDataResponse GetAllOkrDashboardCardData(long empId, long cycleId, int year)
        {
            string key = _systemService.TenantId + "-Connection" +
                _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            AllOkrDashboardCardDataResponse allOkrDashboardCardData = new AllOkrDashboardCardDataResponse();
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                {
                    SqlMapper.GridReader reader = conn.QueryMultiple("sp_GetAllOkrDashboardCardData", param: new { cycleId = cycleId, employeeId = empId, year = year }, commandTimeout: 0, commandType: CommandType.StoredProcedure);

                    allOkrDashboardCardData.CycleDashboardResponse = reader.Read<CycleDashboardResponse>()?.First();
                    allOkrDashboardCardData.ProgressRecordResponse = reader.Read<ProgressRecordResponse>()?.ToList();
                    allOkrDashboardCardData.ConstantResponse = reader.Read<ConstantResponse>()?.First();
                    allOkrDashboardCardData.CardEmployeeProgressResponse = reader.Read<CardEmployeeProgressResponse>()?.ToList();
                    allOkrDashboardCardData.CardGoalObjectiveResponse = reader.Read<CardGoalObjectiveResponse>()?.ToList();
                    allOkrDashboardCardData.CardGoalKeyResponse = reader.Read<CardGoalKeyResponse>()?.ToList();

                }
            }
            return allOkrDashboardCardData;
        }

        public List<ProgressReportResponse> ProgressReportData(long cycleId, int year, long empId)
        {
            List<ProgressReportResponse> progressReportResponse = new List<ProgressReportResponse>();
            string key = _systemService.TenantId + "-Connection" +
                _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                {
                    SqlMapper.GridReader reader = conn.QueryMultiple("sp_ProgressReportData", param: new { CycleId = cycleId, Year = year, EmpId = empId }, commandType: CommandType.StoredProcedure);
                    progressReportResponse = reader.Read<ProgressReportResponse>()?.ToList();
                }
            }

            return progressReportResponse;
        }

        public List<QuarterReportResponse> QuarterReportData(long cycleId, int year, long empId)
        {
            List<QuarterReportResponse> quarterReportResponses = new List<QuarterReportResponse>();

            string key = _systemService.TenantId + "-Connection" +
                _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");

            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                {
                    SqlMapper.GridReader reader = conn.QueryMultiple("ProgressDetailReport",
                        param: new { CycleId = cycleId, Year = year, EmpId = empId },
                        commandType: CommandType.StoredProcedure);
                    quarterReportResponses = reader.Read<QuarterReportResponse>()?.ToList();
                }
            }

            return quarterReportResponses;
        }
        public WeeklyTrendDataFromDbResponse GetWeeklyTrendFromDB(long goalKeyId, long cycleId)
        {
            string key = _systemService.TenantId + "-Connection" +
                _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            WeeklyTrendDataFromDbResponse weeklyTrendDatabaseData = new WeeklyTrendDataFromDbResponse();
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                {
                    SqlMapper.GridReader reader = conn.QueryMultiple("Sp_GetWeeklyTrendData", param: new { GoalKeyId = goalKeyId, CycleId = cycleId }, commandType: CommandType.StoredProcedure);
                    weeklyTrendDatabaseData.WeeklyTrendDate = reader.Read<WeeklyTrendDate>()?.First();
                    weeklyTrendDatabaseData.WeeklyTrendContributorsResponses = reader.Read<WeeklyTrendContributorsResponse>()?.ToList();
                    weeklyTrendDatabaseData.WeeklyTrendConfidenceAuditResponses = reader.Read<WeeklyTrendConfidenceAuditResponse>()?.ToList();
                    weeklyTrendDatabaseData.WeeklyTrendProgressAuditResponses = reader.Read<WeeklyTrendProgressAuditResponse>()?.ToList();
                }
            }

            return weeklyTrendDatabaseData;
        }

        public List<GoalObjective> GetObjective(long employeeId, long cycleId, int year, UserIdentity userIdentity)
        {
            string key = _systemService.TenantId + "-Connection" + _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            List<GoalObjective> goalObjResponse = new List<GoalObjective>();
            string sqlQuery = @"select GoalObjectives.*,GoalKey.* from (select GoalObjectiveId, EmployeeId, IsPrivate, convert(nvarchar(800), ObjectiveName)[ObjectiveName], convert(varchar(2000),ObjectiveDescription)[ObjectiveDescription], ObjectiveCycleId, StartDate, EndDate, ImportedType, ImportedId, Score, CreatedBy, CreatedOn, UpdatedBy, UpdatedOn, IsActive, Year, Progress, Source, Sequence, GoalStatusId, GoalTypeId,Owner ,TeamId, LinkedObjectiveId, IsCoachCreation, GoalNatureId from GoalObjective as goalObj Where
                                goalObj.ObjectiveCycleId = " + cycleId + @" and 
                                goalObj.EmployeeId = " + employeeId + @" and 
                                goalObj.IsActive = 1 and 
                                goalObj.Year = " + year + @" and
                                goalObj.GoalStatusId <> 3
                                union all
                                Select GOC.GoalObjectiveId, GOC.EmployeeId, GOC.IsPrivate, convert(nvarchar(800), GOC.ObjectiveName)[ObjectiveName], convert(varchar(2000),GOC.ObjectiveDescription)[ObjectiveDescription], GOC.ObjectiveCycleId, GOC.StartDate, GOC.EndDate, GOC.ImportedType, GOC.ImportedId, GOC.Score, GOC.CreatedBy, GOC.CreatedOn, GOC.UpdatedBy, GOC.UpdatedOn, GOC.IsActive, GOC.Year, GOC.Progress, GOC.Source, GOC.Sequence, GOC.GoalStatusId, GOC.GoalTypeId,GOC.Owner ,GOC.TeamId, GOC.LinkedObjectiveId, GOC.IsCoachCreation, GOC.GoalNatureId from GoalObjective as GOC Join 
                                (select ImportedId as ImpID from GoalObjective where 
                                ObjectiveCycleId = " + cycleId + @" and 
                                EmployeeId = " + employeeId + @" and 
                                IsActive = 1 and 
                                Year = " + year + @" and
                                GoalStatusId <> 3) GOBC
                                on GOC.GoalObjectiveId = GOBC.ImpID Where 
                                GOC.GoalStatusId <> 3 and GOC.IsActive = 1
                                union all
                                Select GOP.GoalObjectiveId, GOP.EmployeeId, GOP.IsPrivate, convert(nvarchar(800), GOP.ObjectiveName)[ObjectiveName], convert(varchar(2000),GOP.ObjectiveDescription)[ObjectiveDescription], GOP.ObjectiveCycleId, GOP.StartDate, GOP.EndDate, GOP.ImportedType, GOP.ImportedId, GOP.Score, GOP.CreatedBy, GOP.CreatedOn, GOP.UpdatedBy, GOP.UpdatedOn, GOP.IsActive, GOP.Year, GOP.Progress, GOP.Source, GOP.Sequence, GOP.GoalStatusId, GOP.GoalTypeId,GOP.Owner , GOP.TeamId, GOP.LinkedObjectiveId, GOP.IsCoachCreation, GOP.GoalNatureId from GoalObjective as GOP Join 
                                (select GoalObjectiveId as GoalOBjID from GoalObjective where 
                                ObjectiveCycleId = " + cycleId + @" and 
                                EmployeeId = " + employeeId + @" and 
                                IsActive = 1 and 
                                Year = " + year + @" and
                                GoalStatusId <> 3) GOBP
                                on GOP.ImportedId = GOBP.GoalOBjID where
                                GOP.GoalStatusId <> 3 and GOP.IsActive = 1                                
                                ) as GoalObjectives join GoalKey on 
                                GoalObjectives.GoalObjectiveId = GoalKey.GoalObjectiveId where 
                                GoalKey.IsActive = 1 and  
                                GoalKey.GoalStatusId <> 3";
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection connection = new SqlConnection(dapperConnectionString))
                {
                    Dictionary<long, GoalObjective> objDictionary = new Dictionary<long, GoalObjective>();
                    goalObjResponse = connection.Query<GoalObjective, GoalKey, GoalObjective>(
                        sqlQuery,
                        (goalObj, goalKey) =>
                        {
                            GoalObjective objEntry;
                            if (!objDictionary.TryGetValue(goalObj.GoalObjectiveId, out objEntry))
                            {
                                objEntry = goalObj;
                                objEntry.GoalKey = new List<GoalKey>();
                                objDictionary.Add(objEntry.GoalObjectiveId, objEntry);
                            }
                            objEntry.GoalKey.Add(goalKey);
                            return objEntry;
                        },
                        splitOn: "GoalKeyId")
                    .DistinctBy(x => x.GoalObjectiveId).OrderByDescending(x => x.GoalObjectiveId).ThenBy(x => x.Sequence)
                    .ToList();

                }
            }
            return goalObjResponse;
        }
        public DashboardDatabaseResponse GetAllGoalObjectives(long employeeId, long cycleId, int year, UserIdentity userIdentity)
        {
            string key = _systemService.TenantId + "-Connection" + _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);

            DashboardDatabaseResponse dashboardDatabaseData = new DashboardDatabaseResponse();

            string sqlQuery = @"select GoalObjectives.*,GoalKey.* from (select GoalObjectiveId, EmployeeId, IsPrivate, convert(nvarchar(800), ObjectiveName)[ObjectiveName], convert(varchar(2000),ObjectiveDescription)[ObjectiveDescription], ObjectiveCycleId, StartDate, EndDate, ImportedType, ImportedId, Score, CreatedBy, CreatedOn, UpdatedBy, UpdatedOn, IsActive, Year, Progress, Source, Sequence, GoalStatusId, GoalTypeId,Owner ,TeamId, LinkedObjectiveId, IsCoachCreation, GoalNatureId,IsDefaultGoalObjective,DefaultGoalObjectiveId from GoalObjective as goalObj Where
                                goalObj.ObjectiveCycleId = " + cycleId + @" and 
                                goalObj.EmployeeId = " + employeeId + @" and 
                                goalObj.IsActive = 1 and 
                                goalObj.Year = " + year + @" and
                                goalObj.GoalStatusId <> 3
                                union all
                                Select GOC.GoalObjectiveId, GOC.EmployeeId, GOC.IsPrivate, convert(nvarchar(800), GOC.ObjectiveName)[ObjectiveName], convert(varchar(2000),GOC.ObjectiveDescription)[ObjectiveDescription], GOC.ObjectiveCycleId, GOC.StartDate, GOC.EndDate, GOC.ImportedType, GOC.ImportedId, GOC.Score, GOC.CreatedBy, GOC.CreatedOn, GOC.UpdatedBy, GOC.UpdatedOn, GOC.IsActive, GOC.Year, GOC.Progress, GOC.Source, GOC.Sequence, GOC.GoalStatusId, GOC.GoalTypeId,GOC.Owner ,GOC.TeamId, GOC.LinkedObjectiveId, GOC.IsCoachCreation, GOC.GoalNatureId,GOC.IsDefaultGoalObjective,GOC.DefaultGoalObjectiveId from GoalObjective as GOC Join 
                                (select ImportedId as ImpID from GoalObjective where 
                                ObjectiveCycleId = " + cycleId + @" and 
                                EmployeeId = " + employeeId + @" and 
                                IsActive = 1 and 
                                Year = " + year + @" and
                                GoalStatusId <> 3) GOBC
                                on GOC.GoalObjectiveId = GOBC.ImpID Where 
                                GOC.GoalStatusId <> 3 and GOC.IsActive = 1
                                union all
                                Select GOP.GoalObjectiveId, GOP.EmployeeId, GOP.IsPrivate, convert(nvarchar(800), GOP.ObjectiveName)[ObjectiveName], convert(varchar(2000),GOP.ObjectiveDescription)[ObjectiveDescription], GOP.ObjectiveCycleId, GOP.StartDate, GOP.EndDate, GOP.ImportedType, GOP.ImportedId, GOP.Score, GOP.CreatedBy, GOP.CreatedOn, GOP.UpdatedBy, GOP.UpdatedOn, GOP.IsActive, GOP.Year, GOP.Progress, GOP.Source, GOP.Sequence, GOP.GoalStatusId, GOP.GoalTypeId,GOP.Owner , GOP.TeamId, GOP.LinkedObjectiveId, GOP.IsCoachCreation, GOP.GoalNatureId,GOP.IsDefaultGoalObjective,GOP.DefaultGoalObjectiveId from GoalObjective as GOP Join 
                                (select GoalObjectiveId as GoalOBjID from GoalObjective where 
                                ObjectiveCycleId = " + cycleId + @" and 
                                EmployeeId = " + employeeId + @" and 
                                IsActive = 1 and 
                                Year = " + year + @" and
                                GoalStatusId <> 3) GOBP
                                on GOP.ImportedId = GOBP.GoalOBjID where
                                GOP.GoalStatusId <> 3 and GOP.IsActive = 1                                
                                ) as GoalObjectives join GoalKey on 
                                GoalObjectives.GoalObjectiveId = GoalKey.GoalObjectiveId where 
                                GoalKey.IsActive = 1 and  
                                GoalKey.GoalStatusId <> 3";
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection connection = new SqlConnection(dapperConnectionString))
                {
                    Dictionary<long, GoalObjective> objDictionary = new Dictionary<long, GoalObjective>();
                    List<GoalObjective> goalObjResponse = connection.Query<GoalObjective, GoalKey, GoalObjective>(
                        sqlQuery,
                        (goalObj, goalKey) =>
                        {
                            GoalObjective objEntry;
                            if (!objDictionary.TryGetValue(goalObj.GoalObjectiveId, out objEntry))
                            {
                                objEntry = goalObj;
                                objEntry.GoalKey = new List<GoalKey>();
                                objDictionary.Add(objEntry.GoalObjectiveId, objEntry);
                            }
                            objEntry.GoalKey.Add(goalKey);
                            return objEntry;
                        },
                        splitOn: "GoalKeyId")
                    .DistinctBy(x => x.GoalObjectiveId).OrderByDescending(x => x.GoalObjectiveId).ThenBy(x => x.Sequence)
                    .ToList();

                    SqlMapper.GridReader readerDraftObj = connection.QueryMultiple("GetDraftObjective", param: new { CycleId = cycleId, EmployeeId = employeeId, Year = year }, commandType: CommandType.StoredProcedure);
                    List<GoalObjective> draftObjectives = readerDraftObj.Read<GoalObjective>()?.ToList();
                    goalObjResponse.AddRange(draftObjectives);

                    SqlMapper.GridReader readerLinkObj = connection.QueryMultiple("GetLinkObjective", param: new { CycleId = cycleId, EmployeeId = employeeId, Year = year }, commandType: CommandType.StoredProcedure);
                    dashboardDatabaseData.LinkObjectives = readerLinkObj.Read<GoalObjective>()?.ToList();
                    List<GoalObjective> userObjectives = goalObjResponse.Where(x => x.EmployeeId == employeeId).ToList();
                    List<GoalKey> allKeyResults = (from b in goalObjResponse from a in b.GoalKey select a).Distinct().ToList();

                    List<long> allKrIds = (from a in allKeyResults select a.GoalKeyId).Distinct().ToList();
                    List<long> allUserIds = (from a in allKeyResults select a.EmployeeId ?? 0).Distinct().ToList();
                    List<long> allkrOwnerId = (from a in allKeyResults select a.Owner ?? 0).Distinct().ToList();
                    List<long> allOkrOwnerId = (from a in goalObjResponse select a.Owner).Distinct().ToList();
                    List<long> myObjIds = (from b in userObjectives select b.GoalObjectiveId).Distinct().ToList();
                    List<GoalObjective> userLinkObjectives = dashboardDatabaseData.LinkObjectives;
                    List<long> allLinkUserIds = (from a in userLinkObjectives select a.EmployeeId).Distinct().ToList();
                    List<long> allTeamIds = allKeyResults.Select(x => x.TeamId ?? 0)?.Distinct()?.ToList();
                    List<long> allObjTeamId = goalObjResponse.Select(x => x.TeamId)?.Distinct()?.ToList();
                    List<long> allLinkTeamIds = (from a in userLinkObjectives select a.TeamId).Distinct().ToList();

                    allUserIds.AddRange(allkrOwnerId);
                    allUserIds.AddRange(allOkrOwnerId);
                    allUserIds.AddRange(allLinkUserIds);
                    allUserIds.Add(employeeId);
                    allUserIds.Add(userIdentity.EmployeeId);
                    allTeamIds.Add(userIdentity.OrganisationId);
                    allTeamIds.AddRange(allLinkTeamIds);
                    allTeamIds.AddRange(allObjTeamId);

                    SqlMapper.GridReader reader = connection.QueryMultiple("GetDashboardData", param: new { CycleId = cycleId, EmployeeId = employeeId, TeamIds = string.Join(",", allTeamIds), LastLogin = userIdentity.LastLoginDateTime, KRIds = string.Join(",", allKrIds), UserIds = string.Join(",", allUserIds), MyKrIds = string.Join(",", myObjIds), OkrIds = string.Join(",", myObjIds) }, commandType: CommandType.StoredProcedure);
                    dashboardDatabaseData.TaskDashboardResponses = reader.Read<TaskDashboardResponse>()?.ToList();
                    dashboardDatabaseData.NoteDashboardResponses = reader.Read<NoteDashboardResponse>()?.ToList();
                    dashboardDatabaseData.GoalSequenceResponses = reader.Read<GoalSequenceResponse>()?.ToList();
                    dashboardDatabaseData.MessageMasterResponses = reader.Read<MessageMasterResponse>()?.ToList();
                    dashboardDatabaseData.ConstantResponse = reader.Read<ConstantResponse>()?.FirstOrDefault();
                    dashboardDatabaseData.ConversationDashboardResponse = reader.Read<ConversationDashboardResponse>()?.ToList();
                    dashboardDatabaseData.KrStatusMessageResponse = reader.Read<KrStatusMessageResponse>()?.ToList();
                    dashboardDatabaseData.CycleDashboardResponse = reader.Read<CycleDashboardResponse>()?.FirstOrDefault();
                    dashboardDatabaseData.TeamDashboardResponses = reader.Read<TeamDashboardResponse>()?.ToList();
                    dashboardDatabaseData.goalKeyAuditDashboardResponses = reader.Read<GoalKeyAuditDashboardResponse>()?.ToList();
                    dashboardDatabaseData.goalKeyHistoryDashboardResponses = reader.Read<GoalKeyHistoryDashboardResponse>()?.ToList();
                    dashboardDatabaseData.UserDashboardResponses = reader.Read<UserDashboardResponse>()?.ToList();
                    dashboardDatabaseData.GoalKeys = reader.Read<GoalKeyResponse>()?.ToList();
                    dashboardDatabaseData.SoGoalMappings = reader.Read<SoGoalMappingResponse>()?.ToList();
                    dashboardDatabaseData.GoalObjectives = goalObjResponse;
                }
            }

            return dashboardDatabaseData;
        }

        public DataTable GetEngagementReports(long employeeId, int year, int cycleId, bool isOwnTeam)
        {
            DataTable dtEngagementReport = new DataTable();
            string key = _systemService.TenantId + "-Connection" +
                _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            List<EngagementReportResponse> engagementReports = new List<EngagementReportResponse>();
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                {
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@CycleId", cycleId);
                    parameters.Add("@Year", year);
                    parameters.Add("@EmployeeId", employeeId);
                    parameters.Add("@IsOwnTeam", isOwnTeam);
                    dtEngagementReport.Load(conn.ExecuteReader("EngagementReport", parameters, null, null, CommandType.StoredProcedure));
                }

            }
            return dtEngagementReport;

        }

        public List<EngagementReportResponse> GetEngagementReports1(long employeeId, int year, int cycleId, bool isOwnTeam)
        {
            //cycleId = 823;
            //year = 0;
            //employeeId = 1498;
            //isOwnTeam = false;
            DataTable dtEngagementReport = new DataTable();
            string key = _systemService.TenantId + "-Connection" +
                _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            List<EngagementReportResponse> engagementReports = new List<EngagementReportResponse>();
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                {
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@CycleId", cycleId);
                    parameters.Add("@Year", year);
                    parameters.Add("@EmployeeId", employeeId);
                    parameters.Add("@IsOwnTeam", isOwnTeam);
                    dtEngagementReport.Load(conn.ExecuteReader("EngagementReport", parameters, null, null, CommandType.StoredProcedure));


                    //var result = conn.Query<DataTable>("EngagementReport", parameters, commandType: CommandType.StoredProcedure);

                    SqlMapper.GridReader reader = conn.QueryMultiple("EngagementReport_Test", param: new
                    {
                        CycleId = cycleId,
                        Year = year,
                        EmployeeId = employeeId,
                        isOwnTeam
                    }, commandType: CommandType.StoredProcedure);
                    engagementReports = reader.Read<EngagementReportResponse>().ToList();

                }

            }
            return engagementReports;

        }

        #endregion

        public DefaultGoalObjectiveData GetDefaultGoalObjectiveData(DefaultOkrListRequest request, long defaultGoalObjectiveId = 0)
        {
            string key = _systemService.TenantId + "-Connection" +
                _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            DefaultGoalObjectiveData defaultGoalObjectiveData = new DefaultGoalObjectiveData();
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                {
                    string statusString = request.Status.Count > 0 ? string.Join(",", request.Status) : "";
                    string designationAssignIdString = request.DesignationAssignId.Count > 0 ? string.Join(",", request.DesignationAssignId) : "";
                    string jobLevelAssignIdString = request.JobLevelAssignId.Count > 0 ? string.Join(",", request.JobLevelAssignId) : "";
                    SqlMapper.GridReader reader = conn.QueryMultiple("GetDefaultGoalObjectiveData", param: new
                    {
                        CycleId = request.CycleId,
                        SearchText = string.IsNullOrEmpty(request.SearchText) ? "" : request.SearchText,
                        Status = statusString,
                        DesignationAssignId = designationAssignIdString,
                        JobLevelAssignId = jobLevelAssignIdString,
                        DefaultGoalObjectiveId = defaultGoalObjectiveId
                    }, commandType: CommandType.StoredProcedure);
                    defaultGoalObjectiveData.DefaultGoalObjectiveResponse = reader.Read<DefaultGoalObjectiveResponse>()?.ToList();
                    defaultGoalObjectiveData.DefaultGoalObjectiveAssignDetails = reader.Read<DefaultGoalObjectiveAssignDetails>()?.ToList();
                    defaultGoalObjectiveData.DefaultGoalKeyResponse = reader.Read<DefaultGoalKeyResponse>()?.ToList();
                    defaultGoalObjectiveData.DefaultGoalKeyDetailResponse = reader.Read<DefaultGoalKeyDetailResponse>()?.ToList();
                    defaultGoalObjectiveData.DefaultGoalKeyAssignDetails = reader.Read<DefaultGoalKeyAssignDetails>()?.ToList();
                    defaultGoalObjectiveData.UnpublishedMessage = reader.Read<string>()?.First();

                }
            }
            return defaultGoalObjectiveData;
        }

        public bool RepublishOkrs(long teamcycleDetailId, long loginUserId)
        {
            string key = _systemService.TenantId + "-Connection" +
               _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                {
                    SqlMapper.GridReader reader = conn.QueryMultiple("sp_DeleteDefaultGoalsOnCycleChange", param: new
                    {
                        TeamCycleDetailsId = teamcycleDetailId,
                        loginUserId = loginUserId

                    }, commandType: CommandType.StoredProcedure);
                }
            }
            return true;
        }

        public bool DeleteDefaultOkrNotifications(DeleteDefaultOkrNotificationRequest request)
        {
            string key = _systemService.TenantId + "-Connection" +
               _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                {
                    SqlMapper.GridReader reader = conn.QueryMultiple("DeleteDefaultOkrNotifications", param: new
                    {
                        IsGoalObjective = request.IsGoalObjective,
                        Id = request.Id,
                        loginUserId = request.LoginUserId
                    }, commandType: CommandType.StoredProcedure);
                }
            }
            return true;
        }

        public async Task PublishDefaultOkrs(PublishOkrRequest request)
        {
            string key = _systemService.TenantId + "-Connection" +
             _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                Task.Run(async () =>
                      {
                          using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                          {
                              SqlMapper.GridReader reader = conn.QueryMultiple("sp_PublishDefaultOkrs", param: new
                              {
                                  teamCycleDetailId = request.TeamCycleDetailId,
                                  loginUserId = request.LoginUserId,
                                  objectiveId = request.ObjectiveId

                              }, commandTimeout: 0, commandType: CommandType.StoredProcedure);
                          }
                      });

            }
        }

        public async Task UpdateStatusAfterRepublish(long id, long empId, long teamcyleDetailsId)
        {
            string key = _systemService.TenantId + "-Connection" +
             _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                await Task.Run(async () =>
                {
                    using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                    {
                        SqlMapper.GridReader reader = conn.QueryMultiple("sp_ChangeTheDefaultOkrStatusAfterRepublish", param: new
                        {
                            employeeId = empId,
                            teamCycleDetailId = teamcyleDetailsId,
                            defaultGoalObjectiveId = id

                        }, commandTimeout: 0, commandType: CommandType.StoredProcedure);
                    }
                });

            }
        }






        #region OrgReport
        public DataTable GetOrgReports(long employeeId, int year, int cycleId, bool isOwnTeam)
        {
            DataTable dtOrgReport = new DataTable();
            string key = _systemService.TenantId + "-Connection" +
                _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                {
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@CycleId", cycleId);
                    parameters.Add("@Year", year);
                    parameters.Add("@EmpId", employeeId);
                    dtOrgReport.Load(conn.ExecuteReader("ProgressDetailReport", parameters, null, null, CommandType.StoredProcedure));
                }

            }
            return dtOrgReport;
        }

        #endregion

        #region DefaultBulkUpload

        public DefaultOKRMastersResponse GetAllMasters()
        {
            string key = _systemService.TenantId + "-Connection" +
                _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            DefaultOKRMastersResponse defaultOKRMaster = new DefaultOKRMastersResponse();
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                {

                    SqlMapper.GridReader reader = conn.QueryMultiple("Proc_GetAllMasters", null, commandType: CommandType.StoredProcedure);
                    defaultOKRMaster.Cycles = reader.Read<CycleResponse>()?.ToList();
                    defaultOKRMaster.Designations = reader.Read<DesignationResponse>()?.ToList();
                    defaultOKRMaster.PerformanceRoles = reader.Read<PerformanceRoleResponse>()?.ToList();
                    defaultOKRMaster.Employees = reader.Read<EmployeeResponse>()?.ToList();
                    defaultOKRMaster.Metrics = reader.Read<MetricResponse>()?.ToList();


                }
            }
            return defaultOKRMaster;
        }


        public PayloadCustom<bool> UploadBulk(List<BulkDefultOkrRequest> bulkDefults, long employeeId, int actionType)
        {
            PayloadCustom<bool> payload = new PayloadCustom<bool>();
            string key = _systemService.TenantId + "-Connection" +
                _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            DefaultOKRMastersResponse defaultOKRMaster = new DefaultOKRMastersResponse();
            DataTable dt = new DataTable();
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("CycleName", typeof(string));
            dt.Columns.Add("ActionTypeName", typeof(string));
            dt.Columns.Add("ObjectiveName", typeof(string));
            dt.Columns.Add("ObjectiveStartDate", typeof(string));
            dt.Columns.Add("ObjectiveEndDate", typeof(string));
            dt.Columns.Add("KRName", typeof(string));
            dt.Columns.Add("KRStartDate", typeof(DateTime));
            dt.Columns.Add("KREndDate", typeof(DateTime));
            dt.Columns.Add("Weight", typeof(string));
            dt.Columns.Add("MetricType", typeof(string));
            dt.Columns.Add("CurrencyType", typeof(string));
            dt.Columns.Add("StartValue", typeof(decimal));
            dt.Columns.Add("TargetValue", typeof(decimal));
            int rowIndex = 0;
            foreach (BulkDefultOkrRequest bulkDefult in bulkDefults)
            {
                dt.Rows.Add(rowIndex++, bulkDefult.CycleName, bulkDefult.ActionName,
                       bulkDefult.ObjectiveName, ConvertDateFormat(bulkDefult.ObjectiveStartDate),
                       ConvertDateFormat(bulkDefult.ObjectiveEndDate), bulkDefult.KrName,
                       ConvertDateFormat(bulkDefult.KrStartDate),
                       ConvertDateFormat(bulkDefult.KrEndDate),
                       bulkDefult.KrWeigthage, bulkDefult.MetricName,
                       bulkDefult.CurrenyName, bulkDefult.StartValue,
                       bulkDefult.TargetValue);
            }


            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {

                            SqlMapper.GridReader reader = conn.QueryMultiple("Proc_DefaultOkrBulkUpload", new
                            {
                                UT_DefaultOkrBulkUploadType = dt.AsTableValuedParameter("dbo.UT_DefaultOkrBulkUploadType")
                              ,
                                EmployeeId = employeeId
                              ,
                                ActionTypeId = actionType
                            }, transaction: transaction, commandType: CommandType.StoredProcedure);
                            int sqlValue = reader.Read<int>().FirstOrDefault();
                            if (sqlValue > 0)
                            {
                                transaction.Commit();
                                payload.IsSuccess = true;
                                payload.Status = (int)HttpStatusCode.OK;
                                payload.MessageType = EnumMessageType.Success.ToString();
                                payload.MessageList.Add("Bulkupload", Common.Constants.FileUploadSuccessfully);

                            }
                            else
                            {
                                transaction.Rollback();
                                payload.IsSuccess = false;
                                payload.Status = (int)HttpStatusCode.BadRequest;
                                payload.MessageType = EnumMessageType.Success.ToString();
                                payload.MessageList.Add("Bulkupload", "Bulk default OKR upload execution failed or didn't affect any rows.");

                            }
                        }
                        catch (Exception ex)
                        {

                            transaction.Rollback();
                            payload.IsSuccess = false;
                            payload.Status = (int)HttpStatusCode.BadRequest;
                            payload.MessageType = EnumMessageType.Success.ToString();
                            payload.MessageList.Add("Bulkupload", $"Transaction rolled back due to an error: {ex.Message}");


                        }
                    }
                }
            }
            return payload;
        }

        public PayloadCustom<bool> UploadBulk(Dictionary<string, List<BulkDefultOkrRequest>> bulkDefults, long employeeId)
        {
            PayloadCustom<bool> payload = new PayloadCustom<bool>();
            string key = _systemService.TenantId + "-Connection" +
                _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            int actionType = 0;
            bool isSuccess = false;
            using (SqlConnection conn = new SqlConnection(dapperConnectionString))
            {

                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    foreach (KeyValuePair<string, List<BulkDefultOkrRequest>> worksheet in bulkDefults)
                    {
                        actionType = worksheet.Key == "Designations" ? 1 : worksheet.Key == "Joblevels" ? 2 :
                            worksheet.Key == "Users" ? 3 : worksheet.Key == "All Users" ? 4 : 1;

                        int rowIndex = 0;
                        IEnumerable<BulkDefultOkrRequest> worksheetRows = worksheet.Value.Skip(1);
                        if (worksheetRows.Any())
                        {
                            DataTable dt = new DataTable();
                            dt.Columns.Add("Id", typeof(int));
                            dt.Columns.Add("CycleName", typeof(string));
                            dt.Columns.Add("ActionTypeName", typeof(string));
                            dt.Columns.Add("ObjectiveName", typeof(string));
                            dt.Columns.Add("ObjectiveStartDate", typeof(string));
                            dt.Columns.Add("ObjectiveEndDate", typeof(string));
                            dt.Columns.Add("KRName", typeof(string));
                            dt.Columns.Add("KRStartDate", typeof(DateTime));
                            dt.Columns.Add("KREndDate", typeof(DateTime));
                            dt.Columns.Add("Weight", typeof(string));
                            dt.Columns.Add("MetricType", typeof(string));
                            dt.Columns.Add("CurrencyType", typeof(string));
                            dt.Columns.Add("StartValue", typeof(decimal));
                            dt.Columns.Add("TargetValue", typeof(decimal));
                            foreach (BulkDefultOkrRequest bulkDefult in worksheetRows)
                            {

                                dt.Rows.Add(rowIndex++, bulkDefult.CycleName, bulkDefult.ActionName,
                                                    bulkDefult.ObjectiveName, ConvertDateFormat(bulkDefult.ObjectiveStartDate),
                                                    ConvertDateFormat(bulkDefult.ObjectiveEndDate), bulkDefult.KrName,
                                                    ConvertDateFormat(bulkDefult.KrStartDate),
                                                    ConvertDateFormat(bulkDefult.KrEndDate),
                                                    bulkDefult.KrWeigthage, bulkDefult.MetricName,
                                                    bulkDefult.CurrenyName, bulkDefult.StartValue,
                                                    bulkDefult.TargetValue);

                            }
                            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
                            {

                                try
                                {

                                    SqlMapper.GridReader reader = conn.QueryMultiple("Proc_DefaultOkrBulkUpload", new
                                    {
                                        UT_DefaultOkrBulkUploadType = dt.AsTableValuedParameter("dbo.UT_DefaultOkrBulkUploadType")
                                      ,
                                        EmployeeId = employeeId
                                      ,
                                        ActionTypeId = actionType
                                    }, transaction: transaction, commandType: CommandType.StoredProcedure);
                                    int sqlValue = reader.Read<int>().FirstOrDefault();
                                    if (sqlValue > 0)
                                    {
                                        isSuccess = true;
                                    }
                                    else
                                    {
                                        isSuccess = false;
                                        transaction.Rollback();
                                        payload.IsSuccess = false;
                                        payload.Status = (int)HttpStatusCode.BadRequest;
                                        payload.MessageType = EnumMessageType.Success.ToString();
                                        payload.MessageList.Add("Bulkupload", "Bulk default OKR upload execution failed or didn't affect any rows.");
                                        return payload;
                                    }
                                }
                                catch (Exception ex)
                                {

                                    transaction.Rollback();
                                    payload.IsSuccess = false;
                                    payload.Status = (int)HttpStatusCode.BadRequest;
                                    payload.MessageType = EnumMessageType.Success.ToString();
                                    payload.MessageList.Add("Bulkupload", $"Transaction rolled back due to an error: {ex.Message}");
                                    return payload;

                                }


                            }
                        }
                    }

                    if (isSuccess)
                    {
                        transaction.Commit();
                        payload.IsSuccess = true;
                        payload.Status = (int)HttpStatusCode.OK;
                        payload.MessageType = EnumMessageType.Success.ToString();
                        payload.MessageList.Add("Bulkupload", Common.Constants.FileUploadSuccessfully);
                    }
                }
            }

            return payload;
        }

        public bool UploadBulkImportLibraryDetails(List<BulkImportLibraryRequest> request, long loginUserId)
        {
            var key = _systemService.TenantId + "-Connection" +
                   _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            var dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (var conn = new SqlConnection(dapperConnectionString))
                {
                    DataTable bulkUserDetailsTable = new DataTable();
                    bulkUserDetailsTable.Columns.Add("Category", typeof(string));
                    bulkUserDetailsTable.Columns.Add("SubCategory", typeof(string));
                    bulkUserDetailsTable.Columns.Add("Okr", typeof(string));
                    bulkUserDetailsTable.Columns.Add("Kr", typeof(string));
                    foreach (var item in request)
                    {
                        bulkUserDetailsTable.Rows.Add(
                             string.IsNullOrEmpty(item.Category) ? "" : item.Category.Trim(),
                            string.IsNullOrEmpty(item.SubCategory) ? "" : item.SubCategory.Trim(),
                            string.IsNullOrEmpty(item.Okr) ? "" : item.Okr.Trim(),
                            string.IsNullOrEmpty(item.Kr) ? "" : item.Kr.Trim()
                            );
                    }

                    var reader = conn.QueryMultiple("sp_BulkImportLibrary", param: new
                    {
                        BulkImportLibrary = bulkUserDetailsTable,
                        LoginUserId = loginUserId,
                    }, commandType: CommandType.StoredProcedure);

                    var message = reader.Read<bool>()?.First();
                }
            }
            return true;
        }
        public class CustomDateTimeConverter : DateTimeConverter
        {
            public override object ConvertFromString(string text, IReaderRow row, MemberMapData memberMapData)
            {
                if (DateTime.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
                {
                    return result;
                }
                return base.ConvertFromString(text, row, memberMapData);
            }
        }
        private string ConvertDateFormat(string dateString)
        {
            //string dateString = "09/21/2023"; // Replace with your date string
            string[] formats = new string[] { "M/d/yyyy", "MM/dd/yyyy", "M/d/yyyy hh:mm:ss tt", "MM/d/yyyy hh:mm:ss tt" };
            CultureInfo culture = CultureInfo.InvariantCulture; // You can change this to the specific culture you want to use

            DateTime parsedDate;

            if (DateTime.TryParseExact(dateString, formats, culture, DateTimeStyles.None, out parsedDate))
            {
                // Parsed successfully, parsedDate contains the DateTime object


                return new DateTime(parsedDate.Year, parsedDate.Month, parsedDate.Day).ToString("yyyy-MM-dd HH:mm:ss.fff"); ;
            }
            else
            {
                // Parsing failed
                return new DateTime(parsedDate.Year, parsedDate.Month, parsedDate.Day).ToString("yyyy-MM-dd HH:mm:ss.fff"); ;
            }

        }
        public CreateDefaultOkrRequest GetCloneOKR(long defaultGoalObjectiveId)
        {
            CreateDefaultOkrRequest createDefaultOkr = new CreateDefaultOkrRequest();
            string key = _systemService.TenantId + "-Connection" +
                 _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);


            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                {

                    SqlMapper.GridReader reader = conn.QueryMultiple("Proc_GetDefaultOkrCloneById", param: new { DefaultGoalObjectiveId = defaultGoalObjectiveId }, commandType: CommandType.StoredProcedure);
                    CreateDefaultOkrRequest createDefaultOkrRequest = reader.Read<CreateDefaultOkrRequest>()?.FirstOrDefault();
                    List<DefaultGoalObjectiveAssignMappingRequest> assignIds = reader.Read<DefaultGoalObjectiveAssignMappingRequest>()?.ToList();
                    List<DefaultGoalKeyRequest> defaultGoalKeys = reader.Read<DefaultGoalKeyRequest>()?.ToList();
                    List<DefaultGoalKeyAssignMappingRequest> defaultGoalKeyAssigns = reader.Read<DefaultGoalKeyAssignMappingRequest>()?.ToList();

                    if (createDefaultOkrRequest != null)
                    {
                        createDefaultOkr = createDefaultOkrRequest;
                        foreach (DefaultGoalObjectiveAssignMappingRequest item in assignIds)
                        {
                            createDefaultOkr.AssignIds.Add(item);
                        }
                        foreach (DefaultGoalKeyRequest item in defaultGoalKeys)
                        {
                            IEnumerable<DefaultGoalKeyAssignMappingRequest> goalKeyAssigns = defaultGoalKeyAssigns.Where(x => x.DefaultGoalKeyId == item.DefaultGoalKeyId);
                            if (goalKeyAssigns.Any())
                            {
                                item.DefaultGoalKeyAssignMappings.AddRange(goalKeyAssigns);
                            }
                            createDefaultOkr.DefaultGoalKeys.Add(item);
                        }

                    }

                }
            }
            return createDefaultOkr;
        }

        #endregion

        public TeamAndDrEmployeeDb GetTeamAndDrEmployeeData(long empId, long cycleId, List<long> teamToFilter)
        {
            string key = _systemService.TenantId + "-Connection" +
                _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            int type = teamToFilter.Count > 0 ? 1 : 0;
            string teamIds = string.Join(",", teamToFilter);
            TeamAndDrEmployeeDb directReportData = new TeamAndDrEmployeeDb();
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                {
                    SqlMapper.GridReader reader = conn.QueryMultiple("proc_GetTeamAndDrEmployee", param: new { employeeId = empId, cycleId = cycleId, type = type, teamIds = teamIds }, commandType: CommandType.StoredProcedure);
                    directReportData.EmployeeTeamDbRequests = reader.Read<EmployeeTeam>()?.ToList();
                    directReportData.TeamAndDrEmployeeDbRequests = reader.Read<TeamAndDrEmployeeDbRequest>()?.ToList();
                    directReportData.cycleDetailsDb = reader.Read<CycleDetailsDb>()?.FirstOrDefault(); 

                }
            }
            return directReportData;
        }

        public List<TeamFilterDb> GetTeamFilterDb(long empId, long cycleId)
        {
            string key = _systemService.TenantId + "-Connection" +
                _servicesAggregateService.Configuration.GetValue<string>("KeyVaultConfig:PostFix");
            string dapperConnectionString = _servicesAggregateService.Configuration.GetValue<string>(key);
            
            List <TeamFilterDb> directReportData = new List<TeamFilterDb>();
            if (!string.IsNullOrWhiteSpace(dapperConnectionString))
            {
                using (SqlConnection conn = new SqlConnection(dapperConnectionString))
                {
                    SqlMapper.GridReader reader = conn.QueryMultiple("proc_TeamDetailsForDirectReport", param: new { employeeId = empId, cycleId = cycleId }, commandType: CommandType.StoredProcedure);
                    directReportData = reader.Read<TeamFilterDb>()?.ToList();  
                }
            }
            return directReportData;
        }
    }
}
