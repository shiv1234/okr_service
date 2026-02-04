using CsvHelper.Configuration;
using CsvHelper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OKRService.Common;
using OKRService.EF;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using DocumentFormat.OpenXml.Spreadsheet;

namespace OKRService.Service
{
    public class ImportService : BaseService, IImportService
    {
        private readonly IRepositoryAsync<GoalKey> _goalKeyRepo;
        private readonly ICommonService _commonService;
        private readonly IDapper _dapper;
        private readonly IRepositoryAsync<GoalObjective> _goalObjectiveRepo;
        private readonly IRepositoryAsync<ImportLibraryCategory> _importLibraryCategoryRepo;
        private readonly IRepositoryAsync<ImportLibrarySubCategory> _importLibrarySubCategoryRepo;
        private readonly IRepositoryAsync<ImportLibraryOkr> _importLibraryOkrRepo;
        private readonly IRepositoryAsync<ImportLibraryKr> _importLibraryKrRepo;
        private readonly IRepositoryAsync<TeamCycleDetails> _teamCycleDetailsRepo;
        private readonly IRepositoryAsync<Teams> _teamsRepo;
        private readonly IRepositoryAsync<CycleSymbols> _cycleSymbolsRepo;
        private readonly IRepositoryAsync<Employees> _employeesRepo;


        public ILogger<ImportService> _logger { get; set; }
        public ImportService(IServicesAggregator servicesAggregateService,
            ICommonService commonServices, ILogger<ImportService> logger, IDapper dapper) : base(servicesAggregateService, logger)
        {
            _goalKeyRepo = UnitOfWorkAsync.RepositoryAsync<GoalKey>();
            _goalObjectiveRepo = UnitOfWorkAsync.RepositoryAsync<GoalObjective>();
            _commonService = commonServices;
            _logger = logger;
            _importLibraryCategoryRepo = UnitOfWorkAsync.RepositoryAsync<ImportLibraryCategory>();
            _importLibrarySubCategoryRepo = UnitOfWorkAsync.RepositoryAsync<ImportLibrarySubCategory>();
            _importLibraryOkrRepo = UnitOfWorkAsync.RepositoryAsync<ImportLibraryOkr>();
            _importLibraryKrRepo = UnitOfWorkAsync.RepositoryAsync<ImportLibraryKr>();
            _teamCycleDetailsRepo = UnitOfWorkAsync.RepositoryAsync<TeamCycleDetails>();
            _teamsRepo = UnitOfWorkAsync.RepositoryAsync<Teams>();
            _cycleSymbolsRepo = UnitOfWorkAsync.RepositoryAsync<CycleSymbols>();
            _employeesRepo = UnitOfWorkAsync.RepositoryAsync<Employees>();
            _dapper = dapper;
        }

        public async Task<List<ImportObjectivesRequest>> ImportOkr(List<ImportObjectivesRequest> importObjectivesRequests, UserIdentity loginUser)
        {
            List<ImportObjectivesRequest> importOkr = new List<ImportObjectivesRequest>();
            List<long> objectiveIdList = new List<long>();
            List<long> cycleId = importObjectivesRequests.Select(x => x.ObjectiveCycleId).ToList();
            List<long> teamHeadIds = importObjectivesRequests.Select(x => x.EmployeeId).ToList();
            List<TeamCycleDetails> cycleDetails = _teamCycleDetailsRepo.GetQueryable().Where(x => cycleId.Contains(x.TeamCycleDetailId)).ToList();
            List<Teams> teamDetails = _teamsRepo.GetQueryable().Where(x => x.IsActive && teamHeadIds.Contains((long)x.TeamHead)).ToList();
            foreach (ImportObjectivesRequest item in importObjectivesRequests)
            {
                TeamCycleDetails cycle = cycleDetails.FirstOrDefault(x => x.TeamCycleDetailId == item.ObjectiveCycleId);
                bool isCurrentCycle = cycle.CycleStartDate.Date <= DateTime.UtcNow.Date && cycle.CycleEndDate.Date >= DateTime.UtcNow.Date;
                bool isTeamHead = teamDetails.Any(x => x.TeamHead == item.EmployeeId);
                GoalObjective objective = new GoalObjective
                {
                    ObjectiveName = item.ObjectiveName,
                    ObjectiveCycleId = (int)item.ObjectiveCycleId,
                    Year = item.Year,
                    StartDate = isCurrentCycle ? DateTime.UtcNow.Date : cycle.CycleStartDate.Date,
                    EndDate = cycle.CycleEndDate.Date,
                    GoalNatureId = item.GoalNatureId,
                    GoalStatusId = (int)GoalStatus.Draft,
                    EmployeeId = item.EmployeeId,
                    Progress = (int)ProgressMaster.NotStarted,
                    Sequence = (int)GoalRequest.Sequence,
                    Owner = item.EmployeeId,
                    CreatedBy = loginUser.EmployeeId,
                    CreatedOn = DateTime.UtcNow,
                    GoalTypeId = (int)GoalTypeId.Individual
                };
                _goalObjectiveRepo.Add(objective);
                await UnitOfWorkAsync.SaveChangesAsync();

                foreach (ImportKeyResults data in item.ImportKeyResults)
                {
                    GoalKey keyResult = new GoalKey
                    {
                        KeyDescription = data.KeyDescription,
                        GoalObjectiveId = objective.GoalObjectiveId,
                        CycleId = objective.ObjectiveCycleId,
                        StartDate = objective.StartDate,
                        DueDate = objective.EndDate,
                        Progress = (int)ProgressMaster.NotStarted,
                        ImportedType = Constants.Zero,
                        MetricId = data.MetricId == (int)MetricType.NoUnits || data.MetricId == (int)MetricType.Boolean ? (int)MetricType.Percentage : data.MetricId,
                        CurrencyCode = data.CurrencyCode,
                        CurrencyId = data.CurrencyId,
                        GoalStatusId = (int)GoalStatus.Draft,
                        KrStatusId = (int)KrStatus.Accepted,
                        Owner = objective.EmployeeId,
                        EmployeeId = objective.EmployeeId,
                        ConfidenceId = Constants.DefaultConfidenceId,
                        WeightId = Constants.DefaultWeightId,
                        AssignmentTypeId = Constants.AssignmentTypeId,
                        CreatedBy = loginUser.EmployeeId,
                        CreatedOn = DateTime.UtcNow,
                    };
                    _goalKeyRepo.Add(keyResult);
                }

                await UnitOfWorkAsync.SaveChangesAsync();
                importOkr.Add(item);
                objectiveIdList.Add(objective.GoalObjectiveId);
            }


            /// Impersonate Audit Log            
            if (loginUser.IsImpersonatedUser)
            {
                AuditLogRequest auditLogRequest = new AuditLogRequest
                {
                    ActivityName = Constants.ImportOKRs,
                    ActivityDescription = "OKRs Imported Ids - " + string.Join(",", objectiveIdList),
                    TransactionId = 0
                };
                await _commonService.ImpersonateAuditLog(auditLogRequest).ConfigureAwait(false);
            }

            return importOkr;
        }

        public async Task<List<ImportCategoryResponse>> ImportLibrary()
        {
            List<ImportCategoryResponse> finalResult = new List<ImportCategoryResponse>();
            //var functionalRole = _employeesRepo.GetQueryable().FirstOrDefault(x => x.EmployeeId == loginUser.EmployeeId).FunctionalRole;
            //if (functionalRole != "")
            //{
            //    finalResult.Add(new ImportCategoryResponse
            //    {
            //        ImportLibraryCategoryId = 0,
            //        CategoryName = "My Role OKRs",
            //        Sequence = 0
            //    });
            //}

            List<ImportCategoryResponse> result = await (from ilc in _importLibraryCategoryRepo.GetQueryable()
                                                         where ilc.IsActive
                                                         select new ImportCategoryResponse
                                                         {
                                                             ImportLibraryCategoryId = ilc.ImportLibraryCategoryId,
                                                             CategoryName = ilc.Name,
                                                             Sequence = ilc.Sequence
                                                         }).OrderBy(x => x.Sequence).ToListAsync();
            finalResult.AddRange(result);
            return finalResult;
        }

        public async Task<ImportLibraryResponse> ImportOkrLibrary(UserIdentity loginUser)
        {
            ImportLibraryResponse ImportLibraryResponse = new ImportLibraryResponse();
            List<ImportLibraryCategoryResponse> finalResult = new List<ImportLibraryCategoryResponse>();
            string functionalRole = _employeesRepo.GetQueryable().FirstOrDefault(x => x.EmployeeId == loginUser.EmployeeId).FunctionalRole;
            if (functionalRole != "")
            {
                finalResult = await _importLibraryCategoryRepo.GetQueryable().Where(ilc => ilc.IsActive).OrderBy(o => o.Sequence)
                                .Select(c => new ImportLibraryCategoryResponse()
                                {
                                    ImportLibraryCategoryId = c.ImportLibraryCategoryId,
                                    Name = c.Name,
                                    Sequence = c.Sequence,
                                    ImportLibrarySubcategoryResponse = _importLibrarySubCategoryRepo.GetQueryable().Where(x => x.ImportLibraryCategoryId == c.ImportLibraryCategoryId && x.IsActive && x.Name == functionalRole).OrderBy(o => o.Sequence)
                                .Select(y => new ImportLibrarySubcategoryResponse()
                                {
                                    ImportLibrarySubCategoryId = y.ImportLibraryCategoryId,
                                    Name = y.Name,
                                    Sequence = y.Sequence,
                                    ImportLibraryOkrResponse = _importLibraryOkrRepo.GetQueryable().Where(x => x.ImportLibrarySubCategoryId == y.ImportLibrarySubCategoryId && x.IsActive).OrderBy(o => o.Sequence)
                                        .Select(z => new ImportLibraryOkrResponse()
                                        {
                                            ImportLibraryOkrId = z.ImportLibraryOkrId,
                                            OkrName = z.OkrName,
                                            Sequence = z.Sequence,
                                            ImportLibrarykrResponse = _importLibraryKrRepo.GetQueryable().Where(x => x.ImportLibraryOkrId == z.ImportLibraryOkrId && x.IsActive).OrderBy(o => o.Sequence)
                                            .Select(k => new ImportLibrarykrResponse()
                                            {
                                                ImportLibraryKrId = k.ImportLibraryKrId,
                                                krName = k.krName,
                                                Sequence = k.Sequence
                                            }).ToList()
                                        }).ToList()
                                }).ToList()
                                }).ToListAsync();
            }
            else
            {
                finalResult = await _importLibraryCategoryRepo.GetQueryable().Where(ilc => ilc.IsActive).OrderBy(o => o.Sequence)
                                .Select(c => new ImportLibraryCategoryResponse()
                                {
                                    ImportLibraryCategoryId = c.ImportLibraryCategoryId,
                                    Name = c.Name,
                                    Sequence = c.Sequence,
                                    ImportLibrarySubcategoryResponse = _importLibrarySubCategoryRepo.GetQueryable().Where(x => x.ImportLibraryCategoryId == c.ImportLibraryCategoryId && x.IsActive).OrderBy(o => o.Sequence)
                                .Select(y => new ImportLibrarySubcategoryResponse()
                                {
                                    ImportLibrarySubCategoryId = y.ImportLibraryCategoryId,
                                    Name = y.Name,
                                    Sequence = y.Sequence,
                                    ImportLibraryOkrResponse = _importLibraryOkrRepo.GetQueryable().Where(x => x.ImportLibrarySubCategoryId == y.ImportLibrarySubCategoryId && x.IsActive).OrderBy(o => o.Sequence)
                                        .Select(z => new ImportLibraryOkrResponse()
                                        {
                                            ImportLibraryOkrId = z.ImportLibraryOkrId,
                                            OkrName = z.OkrName,
                                            Sequence = z.Sequence,
                                            ImportLibrarykrResponse = _importLibraryKrRepo.GetQueryable().Where(x => x.ImportLibraryOkrId == z.ImportLibraryOkrId && x.IsActive).OrderBy(o => o.Sequence)
                                            .Select(k => new ImportLibrarykrResponse()
                                            {
                                                ImportLibraryKrId = k.ImportLibraryKrId,
                                                krName = k.krName,
                                                Sequence = k.Sequence
                                            }).ToList()
                                        }).ToList()
                                }).ToList()
                                }).ToListAsync();
            }
            ImportLibraryResponse.ImportLibraryCategoryResponse = finalResult.Where(x => x.ImportLibrarySubcategoryResponse.Count() > 0).ToList();
            return ImportLibraryResponse;
        }


        public async Task<PageResults<ImportResponse>> GetImportOkr(ImportOkrRequest importOkrRequest)
        {
            PageResults<ImportResponse> response = new PageResults<ImportResponse>();
            List<GoalObjective> objectives;
            List<ImportOkrResponse> importOkrResponse = new List<ImportOkrResponse>();
            List<TeamCycleDetails> teamCycles = await _teamCycleDetailsRepo.GetQueryable().ToListAsync();
            if (!string.IsNullOrEmpty(importOkrRequest.Search))
                objectives = await (from go in _goalObjectiveRepo.GetQueryable()
                                    join tc in _teamCycleDetailsRepo.GetQueryable() on go.ObjectiveCycleId equals tc.TeamCycleDetailId
                                    where go.IsActive && go.EmployeeId == importOkrRequest.EmployeeId
                                    && go.GoalStatusId != (int)GoalStatus.Archived && !go.IsDefaultGoalObjective && go.ObjectiveName.ToLower().Contains(importOkrRequest.Search.ToLower())
                                    select new GoalObjective
                                    {
                                        ObjectiveName = go.ObjectiveName,
                                        GoalNatureId = go.GoalNatureId,
                                        GoalObjectiveId = go.GoalObjectiveId,
                                        ObjectiveCycleId = go.ObjectiveCycleId,
                                        TeamId = go.TeamId,
                                        Score = go.Score,
                                        EmployeeId = go.EmployeeId,
                                        Year = go.Year,
                                        GoalStatusId = go.GoalStatusId,
                                        EndDate = go.EndDate,
                                        CreatedOn = go.CreatedOn
                                    }).OrderByDescending(x => x.CreatedOn).ToListAsync();

            else
                objectives = await _goalObjectiveRepo.GetQueryable()
                    .Where(x => x.IsActive && importOkrRequest.CycleId.Contains(x.ObjectiveCycleId)
                && x.EmployeeId == importOkrRequest.EmployeeId && x.GoalStatusId != (int)GoalStatus.Archived && !x.IsDefaultGoalObjective)
                    .OrderByDescending(x => x.CreatedOn).ToListAsync();

            IEnumerable<long> objectivesId = objectives.Select(x => x.GoalObjectiveId);
            List<GoalKey> allkeyResults = await _goalKeyRepo.GetQueryable().Where(x => objectivesId.Contains(x.GoalObjectiveId) && (bool)x.IsActive && x.KrStatusId == (int)KrStatus.Accepted && x.GoalStatusId != (int)GoalStatus.Archived).ToListAsync();
            List<Teams> teams = await _teamsRepo.GetQueryable().Where(x => x.IsActive).ToListAsync();
            List<CycleSymbols> cycleSymbols = await _cycleSymbolsRepo.GetQueryable().ToListAsync();
            foreach (GoalObjective obj in objectives)
            {
                List<ImportKrResponse> importKeyResponse = new List<ImportKrResponse>();
                List<GoalKey> keyResults = allkeyResults.Where(x => x.GoalObjectiveId == obj.GoalObjectiveId).ToList();
                foreach (GoalKey key in keyResults)
                {
                    Teams teamDetails = teams.FirstOrDefault(x => x.TeamId == key.TeamId);
                    importKeyResponse.Add(new ImportKrResponse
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
                        ParentTeamDetail = key.ImportedId > 0 ? _commonService.ParentTeamDetailsImportOkr((int)GoalType.GoalKey, key.ImportedId ?? 0, teams, key.TeamId ?? 0, allkeyResults, objectives) : null,

                    });
                }
                if (keyResults.Count > 0)
                {
                    Teams teamDetails = teams.FirstOrDefault(x => x.TeamId == obj.TeamId);
                    importOkrResponse.Add(new ImportOkrResponse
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
                        ImportKrResponses = importKeyResponse,
                        Year = obj.Year,
                        GoalNatureId = obj.GoalNatureId,
                        DueCycle = GetDueCycle(teamCycles, cycleSymbols, obj),
                        IsDraft = obj.GoalStatusId == (int)GoalStatus.Draft,
                        DueDate = obj.EndDate,
                        CycleOrdering = GetCycleOrdering(teamCycles, obj),
                        ParentTeamDetail = obj.ImportedId > 0 ? _commonService.ParentTeamDetailsImportOkr((int)GoalType.GoalObjective, obj.ImportedId, teams, obj.TeamId, allkeyResults, objectives) : null,

                    });
                }
            }
            if (!string.IsNullOrEmpty(importOkrRequest.Search))
            {
                importOkrRequest.PageIndex = importOkrRequest.PageIndex <= 0 ? 1 : importOkrRequest.PageIndex;
                int skipAmount = importOkrRequest.PageSize * (importOkrRequest.PageIndex - 1);
                int totalRecords = importOkrResponse.Count;
                int totalPages = totalRecords / importOkrRequest.PageSize;
                if (totalRecords % importOkrRequest.PageSize > 0)
                    totalPages++;
                List<ImportOkrResponse> currentOkrsList = importOkrResponse.Where(x => x.CycleOrdering == 1).ToList();
                List<ImportOkrResponse> pastOkrsList = importOkrResponse.Where(x => x.CycleOrdering == 2).OrderByDescending(x => x.ObjectiveCycleId).ToList();
                List<ImportOkrResponse> futureOkrsList = importOkrResponse.Where(x => x.CycleOrdering == 3).OrderBy(x => x.ObjectiveCycleId).ToList();
                List<ImportOkrResponse> filteredList = new List<ImportOkrResponse>();
                filteredList.AddRange(currentOkrsList);
                filteredList.AddRange(pastOkrsList);
                filteredList.AddRange(futureOkrsList);
                filteredList = filteredList.Skip(skipAmount).Take(importOkrRequest.PageSize).ToList();
                response.PageIndex = importOkrRequest.PageIndex;
                response.PageSize = importOkrRequest.PageSize;
                response.TotalRecords = totalRecords;
                response.TotalPages = totalPages;
                response.Records = GetGroupByList(filteredList);
            }
            else
            {
                response.Records = GetGroupByList(importOkrResponse);
            }
            return response;
        }

        public async Task<PayloadCustom<bool>> BulkUploadImportLibrary(IFormFile formFile,long loginUserId)
        {
            PayloadCustom<bool> result = new PayloadCustom<bool>();
            List<BulkImportLibraryRequest> _distinctRecord = new List<BulkImportLibraryRequest>();
            try
            {
                if (formFile != null && formFile.Length > 0)
                {
                    string fileName = formFile.FileName;
                    await using MemoryStream stream = new MemoryStream();
                    await formFile.CopyToAsync(stream);
                    string fileExt = Path.GetExtension(fileName);
                    if (fileExt.ToLower() == ".csv")
                    {
                        stream.Position = 0;
                        Encoding encoding = Encoding.GetEncoding("ISO-8859-1");
                        // UTF-8, UTF-16, ISO-8859-1, 
                        TextReader textReader = new StreamReader(stream, encoding);
                        CsvConfiguration config = new CsvConfiguration(CultureInfo.InvariantCulture)
                        {
                            HasHeaderRecord = false,
                            HeaderValidated = null,
                            Delimiter = ",",
                            MissingFieldFound = null
                        };
                        CsvReader csv = new CsvReader(textReader, config);
                        List<BulkImportLibraryRequest> bulkList = csv.GetRecords<BulkImportLibraryRequest>().ToList();
                        if (_distinctRecord.Count == 0)
                            _distinctRecord = bulkList.Skip(1).ToList();
                        foreach (var record in _distinctRecord)
                        {
                            // Check properties of BulkImportLibraryRequest for null or whitespace
                            if (string.IsNullOrWhiteSpace(record.Category))
                                return GetPayloadStatus(result, "message", $"Error: Null value found in row Category.");
                            
                            if (string.IsNullOrWhiteSpace(record.Okr))
                                return GetPayloadStatus(result, "message", $"Error: Null value found in row Okr.");
                            
                            if (string.IsNullOrWhiteSpace(record.SubCategory))
                                return GetPayloadStatus(result, "message", $"Error: Null value found in row SubCategory.");
                                
                            if (string.IsNullOrWhiteSpace(record.Kr))
                                return GetPayloadStatus(result, "message", $"Error: Null value found in row Kr.");
                            
                        }
                        if (bulkList.Count < 1)
                            return GetPayloadStatus(result, "message", Constants.RecordNotFound);
                      
                        // call SP 
                        _dapper.UploadBulkImportLibraryDetails(_distinctRecord, loginUserId);

                        result.Entity = true;

                    }

                }
            }
            catch (Exception ex)
            {
                return GetPayloadStatus(result, "message", Constants.WrongFileFormat);
            }
            return result;

        }


        private List<ImportResponse> GetGroupByList(List<ImportOkrResponse> importOkrList)
        {
            List<ImportResponse> resp = new List<ImportResponse>();
            List<ImportOkrResponse> distinctRecords = importOkrList.GroupBy(x => x.DueCycle).Select(x => x.FirstOrDefault()).ToList();
            foreach (ImportOkrResponse item in distinctRecords)
            {
                ImportResponse import = new ImportResponse()
                {
                    DueCycle = item.DueCycle,
                    ImportOkrResponses = importOkrList.Where(x => x.ObjectiveCycleId == item.ObjectiveCycleId).ToList()
                };
                resp.Add(import);
            }

            return resp;
        }


        private string GetDueCycle(List<TeamCycleDetails> cycleDetails, List<CycleSymbols> cycleSymbols, GoalObjective obj)
        {
            TeamCycleDetails details = cycleDetails.FirstOrDefault(x => x.TeamCycleDetailId == obj.ObjectiveCycleId);
            string symbols = cycleSymbols.FirstOrDefault(x => x.CycleSymbolId == details.CycleSymbolId).SymbolName;
            return symbols + ", " + obj.Year;
        }
        private int GetCycleOrdering(List<TeamCycleDetails> cycleDetails, GoalObjective importOkr)
        {
            int result = 0;
            TeamCycleDetails details = cycleDetails.FirstOrDefault(x => x.TeamCycleDetailId == importOkr.ObjectiveCycleId);
            if (details.CycleStartDate.Date <= DateTime.UtcNow.Date && details.CycleEndDate.Date >= DateTime.UtcNow.Date)
                return 1;
            else if (details.CycleEndDate.Date > DateTime.UtcNow.Date)
                return 3;
            else if (details.CycleStartDate.Date < DateTime.UtcNow.Date)
                return 2;
            else return result;
        }
    }
}
