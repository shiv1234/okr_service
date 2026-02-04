using Azure.Core;
using ClosedXML.Excel;
using CsvHelper;
using CsvHelper.Configuration;
using DocumentFormat.OpenXml.Office2016.Excel;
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
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace OKRService.Service
{
    public class DefaultOkrService : BaseService, IDefaultOkrService
    {
        private readonly IRepositoryAsync<DefaultGoalObjective> _defaultGoalObjectiveRepo;
        private readonly IRepositoryAsync<DefaultGoalObjectiveAssignMapping> _defaultGoalObjectiveAssignMappingRepo;
        private readonly IRepositoryAsync<DefaultGoalKey> _defaultGoalKeyRepo;
        private readonly IRepositoryAsync<DefaultGoalKeyAssignMapping> _defaultGoalKeyAssignMappingRepo;
        private readonly IDapper _dapperService;
        private readonly ICommonService _commonService;
        private readonly IRepositoryAsync<TeamCycleDetails> _teamCycleDetailsRepo;
        private readonly IRepositoryAsync<Teams> _teamsRepo;
        private readonly IRepositoryAsync<CycleSymbols> _cycleSymbolsRepo;
        private readonly IRepositoryAsync<Employees> _employeesRepo;
        private readonly INotificationService _notificationService;
        private readonly IRepositoryAsync<GoalKey> _goalKeyRepo;
        private readonly IRepositoryAsync<GoalObjective> _goalObjectiveRepo;
        public DefaultOkrService(IServicesAggregator servicesAggregateService,
               ILogger<DefaultOkrService> _logger, IDapper dapperSerive, ICommonService commonService, INotificationService notificationService) : base(servicesAggregateService, _logger)
        {
            _defaultGoalObjectiveRepo = UnitOfWorkAsync.RepositoryAsync<DefaultGoalObjective>();
            _defaultGoalObjectiveAssignMappingRepo = UnitOfWorkAsync.RepositoryAsync<DefaultGoalObjectiveAssignMapping>();
            _defaultGoalKeyRepo = UnitOfWorkAsync.RepositoryAsync<DefaultGoalKey>();
            _defaultGoalKeyAssignMappingRepo = UnitOfWorkAsync.RepositoryAsync<DefaultGoalKeyAssignMapping>();
            _dapperService = dapperSerive;
            _commonService = commonService;
            _teamCycleDetailsRepo = UnitOfWorkAsync.RepositoryAsync<TeamCycleDetails>();
            _teamsRepo = UnitOfWorkAsync.RepositoryAsync<Teams>();
            _cycleSymbolsRepo = UnitOfWorkAsync.RepositoryAsync<CycleSymbols>();
            _employeesRepo = UnitOfWorkAsync.RepositoryAsync<Employees>();
            _notificationService = notificationService;
            _goalKeyRepo = UnitOfWorkAsync.RepositoryAsync<GoalKey>();
            _goalObjectiveRepo = UnitOfWorkAsync.RepositoryAsync<GoalObjective>();
        }

        public async Task<PayloadCustom<DefaultOkrListResponse>> GetDefaultOkrList(DefaultOkrListRequest request, UserIdentity loginUser)
        {
            PayloadCustom<DefaultOkrListResponse> payload = new PayloadCustom<DefaultOkrListResponse>();
            DefaultGoalObjectiveData defaultGoalObjectiveData = _dapperService.GetDefaultGoalObjectiveData(request);

            defaultGoalObjectiveData.DefaultGoalObjectiveResponse.ForEach(x =>
            {
                x.DefaultGoalObjectiveAssignDetails = defaultGoalObjectiveData.DefaultGoalObjectiveAssignDetails.Where(y => y.DefaultGoalObjectiveId == x.DefaultGoalObjectiveId).ToList();
                x.DefaultGoalKeyResponse = defaultGoalObjectiveData.DefaultGoalKeyResponse.Where(y => y.DefaultGoalObjectiveId == x.DefaultGoalObjectiveId).ToList();
            });

            payload.Entity = new DefaultOkrListResponse()
            {
                UnpublishedMessage = defaultGoalObjectiveData.UnpublishedMessage,
                DefaultGoalObjectiveResponse = defaultGoalObjectiveData.DefaultGoalObjectiveResponse,
            };
            return payload;
        }

        public async Task<PayloadCustom<GetDefaultOkrDetailsResponse>> GetDefaultOkrDetails(long defaultGoalObjectiveId, UserIdentity loginUser)
        {
            PayloadCustom<GetDefaultOkrDetailsResponse> payload = new PayloadCustom<GetDefaultOkrDetailsResponse>();
            DefaultGoalObjectiveData defaultGoalObjectiveData = _dapperService.GetDefaultGoalObjectiveData(new DefaultOkrListRequest(), defaultGoalObjectiveId);

            DefaultGoalObjectiveResponse objectiveData = defaultGoalObjectiveData.DefaultGoalObjectiveResponse.FirstOrDefault();

            if (objectiveData == null)
                return payload;

            defaultGoalObjectiveData.DefaultGoalKeyDetailResponse.ForEach(x =>
                { x.DefaultGoalKeyAssignMappings = defaultGoalObjectiveData.DefaultGoalKeyAssignDetails.Where(y => y.DefaultGoalKeyId == x.DefaultGoalKeyId).ToList(); });

            payload.Entity = new GetDefaultOkrDetailsResponse
            {
                DefaultGoalObjectiveId = objectiveData.DefaultGoalObjectiveId,
                TeamCycleDetailId = objectiveData.TeamCycleDetailId,
                Name = objectiveData.Name,
                StartDate = objectiveData.StartDate,
                EndDate = objectiveData.EndDate,
                AssignType = objectiveData.AssignType,
                AssignTypeName = objectiveData.AssignTypeName,
                NatureTypeId = objectiveData.NatureTypeId,
                Status = objectiveData.Status,
                StatusName = objectiveData.StatusName,
                PublishedOn = objectiveData.PublishedOn,
                AssignIds = defaultGoalObjectiveData.DefaultGoalObjectiveAssignDetails.Where(y => y.DefaultGoalObjectiveId == objectiveData.DefaultGoalObjectiveId).ToList(),
                DefaultGoalKeys = defaultGoalObjectiveData.DefaultGoalKeyDetailResponse.Where(y => y.DefaultGoalObjectiveId == objectiveData.DefaultGoalObjectiveId).ToList(),
            };
            return payload;
        }

        #region Delete
        public async Task<PayloadCustom<long>> DeleteDefaultOkr(long id, bool isGoalObjective, UserIdentity loginUser, string userToken)
        {
            PayloadCustom<long> payload = new PayloadCustom<long> { Entity = id };

            DeleteDefaultOkrNotificationRequest notifications = new DeleteDefaultOkrNotificationRequest
            {
                LoginUserId = loginUser.EmployeeId,
                IsGoalObjective = isGoalObjective,
                Id = id
            };
            _dapperService.DeleteDefaultOkrNotifications(notifications);
            payload.MessageList.Add("Message", isGoalObjective ? "GoalObjective deleted successfully." : "GoalKey deleted successfully.");
            return payload;
        }

        #endregion

        #region CreateDefaultOKR
        public async Task<PayloadCustom<CreateDefaultOkrRequest>> CreateDefaultOkr(CreateDefaultOkrRequest request, UserIdentity loginUser)
        {
            PayloadCustom<CreateDefaultOkrRequest> payload = new PayloadCustom<CreateDefaultOkrRequest>();
            DefaultGoalObjective defaultGoalObjective = new DefaultGoalObjective()
            {

                TeamCycleDetailId = request.TeamCycleDetailId,
                Name = request.Name,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                AssignType = request.AssignType, //EnumDefaultOkrAssignType
                NatureTypeId = request.NatureTypeId,
                Status = request.Status, //EnumDefaultOkrStatus
                CreatedOn = DateTime.UtcNow,
                CreatedBy = loginUser.EmployeeId,
                IsActive = true,
                PublishedBy = request.Status == (int)EnumDefaultOkrStatus.Published ? loginUser.EmployeeId : null,
                PublishedOn = request.Status == (int)EnumDefaultOkrStatus.Published ? DateTime.UtcNow : null
            };
            DefaultGoalObjective entity = await InsertDefaultGoalObjective(defaultGoalObjective);
            request.DefaultGoalObjectiveId = entity.DefaultGoalObjectiveId;
            List<DefaultGoalObjectiveAssignMapping> defaultGoalObjectiveAssignMappings = new List<DefaultGoalObjectiveAssignMapping>(); ;
            //Roles
            foreach (DefaultGoalObjectiveAssignMappingRequest mapping in request.AssignIds)
            {
                defaultGoalObjectiveAssignMappings.Add(new DefaultGoalObjectiveAssignMapping
                {
                    DefaultGoalObjectiveAssignMappingId = 0,
                    AssignId = mapping.AssignId,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = loginUser.EmployeeId,
                    IsActive = true,
                    DefaultGoalObjectiveId = entity.DefaultGoalObjectiveId

                });
            }

            defaultGoalObjectiveAssignMappings = await InsertDefaultGoalObjectiveAssignMappings(defaultGoalObjectiveAssignMappings);

            //DefaultGoalKey

            List<DefaultGoalKeyAssignMapping> defaultGoalKeyAssignMappings = new List<DefaultGoalKeyAssignMapping>();
            foreach (DefaultGoalKeyRequest defaultGoalKey in request.DefaultGoalKeys)
            {
                DefaultGoalKey dbDefaultGoalKey = (new DefaultGoalKey
                {
                    DefaultGoalKeyId = defaultGoalKey.DefaultGoalKeyId,
                    DefaultGoalObjectiveId = defaultGoalObjective.DefaultGoalObjectiveId,
                    Name = defaultGoalKey.Name,
                    StartDate = defaultGoalKey.StartDate,
                    EndDate = defaultGoalKey.EndDate,
                    MetricType = defaultGoalKey.MetricType,
                    CurrencyId = defaultGoalKey.CurrencyId,
                    IsAddContributorAllow = defaultGoalKey.IsAddContributorAllow,
                    Weight = defaultGoalKey.Weight == 0 ? Constants.DefaultWeightId : defaultGoalKey.Weight,
                    StartValue = defaultGoalKey.StartValue,
                    TargetValue = defaultGoalKey.TargetValue,
                    IsWeightSame = defaultGoalKey.IsWeightSame,
                    IsTargetSame = defaultGoalKey.IsTargetSame,
                    Status = defaultGoalKey.Status, //EnumDefaultOkrStatus
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = loginUser.EmployeeId,
                    IsActive = true,
                    PublishedBy = defaultGoalKey.Status == (int)EnumDefaultOkrStatus.Published ? loginUser.EmployeeId : null,
                    PublishedOn = defaultGoalKey.Status == (int)EnumDefaultOkrStatus.Published ? DateTime.UtcNow : null
                });
                dbDefaultGoalKey = await InsertDefaultGoalKey(dbDefaultGoalKey);

                foreach (DefaultGoalKeyAssignMappingRequest defaultGoalKeyAssignMapping in defaultGoalKey.DefaultGoalKeyAssignMappings)
                {
                    defaultGoalKeyAssignMappings.Add(new DefaultGoalKeyAssignMapping
                    {
                        DefaultGoalKeyAssignMappingId = 0,

                        DefaultGoalObjectiveAssignMappingId =
                        defaultGoalObjectiveAssignMappings.FirstOrDefault(x => x.AssignId == defaultGoalKeyAssignMapping.AssignId) == null ? 0 :
                              defaultGoalObjectiveAssignMappings.FirstOrDefault(x => x.AssignId == defaultGoalKeyAssignMapping.AssignId).DefaultGoalObjectiveAssignMappingId,
                        DefaultGoalKeyId = dbDefaultGoalKey.DefaultGoalKeyId,
                        Weight = defaultGoalKeyAssignMapping.Weight,
                        StartValue = defaultGoalKeyAssignMapping.StartValue,
                        TargetValue = defaultGoalKeyAssignMapping.TargetValue,
                        CreatedOn = DateTime.UtcNow,
                        CreatedBy = loginUser.EmployeeId,
                        IsActive = true
                    });
                }

            }
            await InsertDefaultGoalKeyAssignMapping(defaultGoalKeyAssignMappings);
            if (request.Status == (int)EnumDefaultOkrStatus.Published)
            {
                PublishOkrRequest publishRequest = new PublishOkrRequest
                {
                    TeamCycleDetailId = request.TeamCycleDetailId,
                    ObjectiveId = defaultGoalObjective.DefaultGoalObjectiveId,
                    LoginUserId = loginUser.EmployeeId
                };

                await _dapperService.PublishDefaultOkrs(publishRequest);

            }
            payload.Entity = request;

            return payload;
        }

        public async Task<List<DefaultGoalKeyAssignMapping>> InsertDefaultGoalKeyAssignMapping(List<DefaultGoalKeyAssignMapping> defaultGoalKeyAssignMappings)
        {
            foreach (DefaultGoalKeyAssignMapping mapping in defaultGoalKeyAssignMappings)
            {
                _defaultGoalKeyAssignMappingRepo.Add(mapping);
            }

            await UnitOfWorkAsync.SaveChangesAsync();
            return defaultGoalKeyAssignMappings;
        }

        public async Task<DefaultGoalKey> InsertDefaultGoalKey(DefaultGoalKey defaultGoalKey)
        {

            _defaultGoalKeyRepo.Add(defaultGoalKey);
            await UnitOfWorkAsync.SaveChangesAsync();
            return defaultGoalKey;
        }

        public async Task<DefaultGoalObjective> InsertDefaultGoalObjective(DefaultGoalObjective defaultGoalObjective)
        {
            _defaultGoalObjectiveRepo.Add(defaultGoalObjective);
            await UnitOfWorkAsync.SaveChangesAsync();
            return defaultGoalObjective;
        }

        public async Task<List<DefaultGoalObjectiveAssignMapping>> InsertDefaultGoalObjectiveAssignMappings(List<DefaultGoalObjectiveAssignMapping> DefaultGoalObjectiveAssignMappings)
        {
            foreach (DefaultGoalObjectiveAssignMapping mapping in DefaultGoalObjectiveAssignMappings)
            {
                _defaultGoalObjectiveAssignMappingRepo.Add(mapping);
            }

            await UnitOfWorkAsync.SaveChangesAsync();
            return DefaultGoalObjectiveAssignMappings;
        }
        #endregion

        #region EditDefaultOKR
        public async Task<DefaultGoalObjective> GetDefaultGoalObjective(long defaultGoalObjectiveId)
        {
            return await _defaultGoalObjectiveRepo.GetQueryable().AsTracking().FirstOrDefaultAsync(x => x.DefaultGoalObjectiveId == defaultGoalObjectiveId && x.IsActive);
        }

        public async Task<List<DefaultGoalObjectiveAssignMapping>> DeleteDefaultGoalObjectiveAssignMappings(List<DefaultGoalObjectiveAssignMapping> defaultGoalObjectiveAssignMappings)
        {
            foreach (DefaultGoalObjectiveAssignMapping mapping in defaultGoalObjectiveAssignMappings)
            {
                _defaultGoalObjectiveAssignMappingRepo.Delete(mapping);
            }

            await UnitOfWorkAsync.SaveChangesAsync();
            return defaultGoalObjectiveAssignMappings;
        }

        public async Task<List<DefaultGoalKeyAssignMapping>> DeleteDefaultGoalKeyAssignMappings(List<DefaultGoalKeyAssignMapping> defaultGoalKeyAssignMappings)
        {
            foreach (DefaultGoalKeyAssignMapping mapping in defaultGoalKeyAssignMappings)
            {
                _defaultGoalKeyAssignMappingRepo.Delete(mapping);
            }

            await UnitOfWorkAsync.SaveChangesAsync();
            return defaultGoalKeyAssignMappings;
        }

        public async Task<List<DefaultGoalObjectiveAssignMapping>> DefaultGoalObjectiveAssignMappings(long defaultGoalObjectiveId)
        {
            List<DefaultGoalObjectiveAssignMapping> data = await _defaultGoalObjectiveAssignMappingRepo.GetQueryable().Where(x => x.DefaultGoalObjectiveId == defaultGoalObjectiveId && x.IsActive).ToListAsync();

            return data;
        }

        public async Task<List<DefaultGoalObjectiveAssignMapping>> DefaultGoalObjectiveAssignMappingsAll(long defaultGoalObjectiveId)
        {
            List<DefaultGoalObjectiveAssignMapping> data = await _defaultGoalObjectiveAssignMappingRepo.GetQueryable().Where(x => x.DefaultGoalObjectiveId == defaultGoalObjectiveId).ToListAsync();

            return data;
        }

        public async Task<List<DefaultGoalObjectiveAssignMapping>> InsertUpdateDeletetGoalObjectiveAssignMappings(
            long defaultGoalObjectiveId,
            List<DefaultGoalObjectiveAssignMapping> dbGoalObjectiveAssignMappings,
            List<DefaultGoalObjectiveAssignMappingRequest> assignIds, UserIdentity loginUser)
        {
            List<DefaultGoalObjectiveAssignMapping> allRecords = new List<DefaultGoalObjectiveAssignMapping>();
            List<DefaultGoalObjectiveAssignMapping> inserts = new List<DefaultGoalObjectiveAssignMapping>();


            //set default flag false for all 
            foreach (DefaultGoalObjectiveAssignMapping item in dbGoalObjectiveAssignMappings)
            {
                item.IsActive = false;
                item.UpdatedOn = DateTime.UtcNow;
                item.UpdatedBy = loginUser.EmployeeId;

            }

            foreach (DefaultGoalObjectiveAssignMappingRequest item in assignIds)
            {
                DefaultGoalObjectiveAssignMapping dbAssingObj = dbGoalObjectiveAssignMappings.FirstOrDefault(x => x.AssignId == item.AssignId);
                if (dbAssingObj == null)
                {
                    inserts.Add(new DefaultGoalObjectiveAssignMapping
                    {
                        DefaultGoalObjectiveAssignMappingId = 0,
                        AssignId = item.AssignId,
                        CreatedOn = DateTime.UtcNow,
                        CreatedBy = loginUser.EmployeeId,
                        IsActive = true,
                        DefaultGoalObjectiveId = defaultGoalObjectiveId

                    });
                }
                else
                {
                    dbAssingObj.AssignId = item.AssignId;
                    dbAssingObj.UpdatedOn = DateTime.UtcNow;
                    dbAssingObj.UpdatedBy = loginUser.EmployeeId;
                    dbAssingObj.IsActive = true;
                    dbAssingObj.DefaultGoalObjectiveId = defaultGoalObjectiveId;

                }

            }
            await _defaultGoalObjectiveAssignMappingRepo.AddRangeAsync(inserts);
            _defaultGoalObjectiveAssignMappingRepo.UpdateRange(dbGoalObjectiveAssignMappings);
            await UnitOfWorkAsync.SaveChangesAsync();
            allRecords.AddRange(inserts);
            allRecords.AddRange(dbGoalObjectiveAssignMappings);
            return allRecords;

        }

        public async Task<List<DefaultGoalKeyAssignMapping>> GetDefaultGoalKeyAssignMappings(List<long> defaultGoalKeyIds)
        {
            List<DefaultGoalKeyAssignMapping> data = await _defaultGoalKeyAssignMappingRepo.GetQueryable().Where(x => defaultGoalKeyIds.Contains(x.DefaultGoalKeyId) && x.IsActive).ToListAsync();

            return data;
        }

        public async Task<List<DefaultGoalKeyAssignMapping>> GetDefaultGoalKeyAssignMappingsAll(List<long> defaultGoalKeyIds)
        {
            List<DefaultGoalKeyAssignMapping> data = await _defaultGoalKeyAssignMappingRepo.GetQueryable().Where(x => defaultGoalKeyIds.Contains(x.DefaultGoalKeyId)).ToListAsync();

            return data;
        }

        public async Task<DefaultGoalObjective> UpdateDefaultGoalObjective(DefaultGoalObjective defaultGoalObjective)
        {
            _defaultGoalObjectiveRepo.Update(defaultGoalObjective);
            await UnitOfWorkAsync.SaveChangesAsync();
            return defaultGoalObjective;
        }

        public int IsResetKRAction(DefaultGoalKey dbDefaultGoalKey, List<DefaultGoalKeyAssignMapping>
            dbDefaultGoalKeyAssignMappings, DefaultGoalKeyRequest request)
        {

            if (request.DefaultGoalKeyId == 0)
                return (int)EnumDefaultOkrAction.NoAction;
            else
            {
                DefaultGoalKey key = dbDefaultGoalKey;
                if (key == null)
                    return (int)EnumDefaultOkrAction.Reset;
                else if (dbDefaultGoalKeyAssignMappings.Count != request.DefaultGoalKeyAssignMappings.Count)
                    return (int)EnumDefaultOkrAction.Reset;
                bool isReset = false;
                bool isReCalculate = false;
                foreach (DefaultGoalKeyAssignMapping keyMapping in dbDefaultGoalKeyAssignMappings)
                {
                    DefaultGoalKeyAssignMappingRequest findKeyMapping = request.DefaultGoalKeyAssignMappings.
                                              FirstOrDefault(x => x.DefaultGoalKeyId ==
                                                 keyMapping.DefaultGoalKeyId);
                    if (findKeyMapping == null)
                    {
                        isReset = true;
                        break;
                    }
                    if (key.MetricType != request.MetricType)
                    {
                        isReset = true;
                        break;
                    }
                    else if (findKeyMapping.TargetValue != keyMapping.TargetValue ||
                            findKeyMapping.StartValue != keyMapping.StartValue || findKeyMapping.Weight != keyMapping.Weight)
                    {
                        isReCalculate = true;

                    }
                    else if (key.Name != request.Name ||
                            key.StartDate.GetValueOrDefault().Date != request.StartDate.GetValueOrDefault().Date
                            || key.EndDate.GetValueOrDefault().Date != request.EndDate.GetValueOrDefault().Date)
                    {
                        isReCalculate = true;
                    }
                }
                if (isReset)
                    return (int)EnumDefaultOkrAction.Reset;
                if (isReCalculate)
                    return (int)EnumDefaultOkrAction.ReCalculate;
                else
                    return (int)EnumDefaultOkrAction.NoAction;

            }
        }

        public int IsResetOkrAction(DefaultGoalObjective dbDefaultGoalObjective, CreateDefaultOkrRequest request)
        {
            if (dbDefaultGoalObjective.Status == (int)EnumDefaultOkrStatus.Published
                    || dbDefaultGoalObjective.Status == (int)EnumDefaultOkrStatus.UpdatedNotPublish)
            {
                if (dbDefaultGoalObjective.DefaultGoalObjectiveId == 0)
                    return (int)EnumDefaultOkrAction.NoAction;
                if (dbDefaultGoalObjective.TeamCycleDetailId != request.TeamCycleDetailId)
                    return (int)EnumDefaultOkrAction.Reset;
                if (dbDefaultGoalObjective.StartDate.GetValueOrDefault().Date != request.StartDate.GetValueOrDefault().Date)
                    return (int)EnumDefaultOkrAction.Reset;
                if (dbDefaultGoalObjective.EndDate.GetValueOrDefault().Date != request.EndDate.GetValueOrDefault().Date)
                    return (int)EnumDefaultOkrAction.Reset;
                if (dbDefaultGoalObjective.Name.Trim().ToLower() != request.Name.Trim().ToLower())
                    return (int)EnumDefaultOkrAction.Reset;

            }
            return (int)EnumDefaultOkrAction.NoAction;
        }

        public bool IsResetKrAction(DefaultGoalObjective dbDefaultGoalObjective, CreateDefaultOkrRequest request)
        {
            bool isResetAction = false;
            if (dbDefaultGoalObjective.TeamCycleDetailId != request.TeamCycleDetailId)
                isResetAction = true;
            if (dbDefaultGoalObjective.AssignType != request.AssignType)
                isResetAction = true;

            return isResetAction;
        }

        public bool IsResetKrAction(List<DefaultGoalObjectiveAssignMapping> dbMappings, List<DefaultGoalObjectiveAssignMappingRequest> uiMappings)
        {
            bool isResetAction = false;
            if (dbMappings.Where(x => x.IsActive).Count() != uiMappings.Count)
                return isResetAction = true;
            if (uiMappings.Any(x => x.DefaultGoalObjectiveAssignMappingId == 0))
                return isResetAction = true;
            return isResetAction;
        }

        public async Task<PayloadCustom<CreateDefaultOkrRequest>> EditDefaultOkr(CreateDefaultOkrRequest request, UserIdentity loginUser)
        {
            PayloadCustom<CreateDefaultOkrRequest> payload = new PayloadCustom<CreateDefaultOkrRequest>();
            DefaultGoalObjective defaultGoalObjective = await GetDefaultGoalObjective(request.DefaultGoalObjectiveId);
            bool isKrResetAction = false;

            if (defaultGoalObjective != null && defaultGoalObjective.DefaultGoalObjectiveId > 0)
            {
                defaultGoalObjective.ActionInUserSide = IsResetOkrAction(defaultGoalObjective, request);
                isKrResetAction = IsResetKrAction(defaultGoalObjective, request);
                defaultGoalObjective.TeamCycleDetailId = request.TeamCycleDetailId;
                defaultGoalObjective.Name = request.Name;
                defaultGoalObjective.StartDate = request.StartDate;
                defaultGoalObjective.EndDate = request.EndDate;
                defaultGoalObjective.NatureTypeId = request.NatureTypeId;
                defaultGoalObjective.Status = request.Status; //EnumDefaultOkrStatus
                defaultGoalObjective.UpdatedOn = DateTime.UtcNow;
                defaultGoalObjective.UpdatedBy = loginUser.EmployeeId;
                defaultGoalObjective.IsActive = true;
                defaultGoalObjective.PublishedBy = request.Status == (int)EnumDefaultOkrStatus.Published ? loginUser.EmployeeId : null;
                defaultGoalObjective.PublishedOn = request.Status == (int)EnumDefaultOkrStatus.Published ? DateTime.UtcNow : null;
                //After Published Modification in ActionType then IsAssignTypeChanged will be True
                if (defaultGoalObjective.Status == (int)EnumDefaultOkrStatus.Published
                    || defaultGoalObjective.Status == (int)EnumDefaultOkrStatus.UpdatedNotPublish)
                {
                    if (defaultGoalObjective.AssignType != request.AssignType)
                        defaultGoalObjective.IsAssignTypeChanged = true;
                }
                defaultGoalObjective.AssignType = request.AssignType; //EnumDefaultOkrAssignType
                DefaultGoalObjective entity = await UpdateDefaultGoalObjective(defaultGoalObjective);
                request.DefaultGoalObjectiveId = entity.DefaultGoalObjectiveId;

                List<DefaultGoalObjectiveAssignMapping> defaultGoalObjectiveAssignMappings = new List<DefaultGoalObjectiveAssignMapping>();
                List<DefaultGoalObjectiveAssignMapping> dbdefaultGoalObjectiveAssignMappings = await DefaultGoalObjectiveAssignMappingsAll(entity.DefaultGoalObjectiveId);
                if (!isKrResetAction)
                    isKrResetAction = IsResetKrAction(dbdefaultGoalObjectiveAssignMappings, request.AssignIds);
                //Insert update and Delete(Isactive=0)
                defaultGoalObjectiveAssignMappings = await InsertUpdateDeletetGoalObjectiveAssignMappings(defaultGoalObjective.DefaultGoalObjectiveId, dbdefaultGoalObjectiveAssignMappings, request.AssignIds, loginUser);

                //DefaultGoalKey
                List<DefaultGoalKey> dbDefaultGoalKeys = await GetDefaultGoalKeys(entity.DefaultGoalObjectiveId);
                List<DefaultGoalKeyAssignMapping> defaultGoalKeyAssignMappings = new List<DefaultGoalKeyAssignMapping>();

                List<DefaultGoalKey> defaultGoalKeys = new List<DefaultGoalKey>();
                List<DefaultGoalKeyAssignMapping> dbDefaultGoalKeyAssignMappings = await GetDefaultGoalKeyAssignMappings(dbDefaultGoalKeys.Select(x => x.DefaultGoalKeyId).ToList());

                foreach (DefaultGoalKeyRequest defaultGoalKey in request.DefaultGoalKeys)
                {
                    DefaultGoalKey dbDefaultGoalKey = new DefaultGoalKey();
                    if (defaultGoalKey.DefaultGoalKeyId == 0)
                    {
                        dbDefaultGoalKey = (new DefaultGoalKey
                        {
                            DefaultGoalKeyId = defaultGoalKey.DefaultGoalKeyId,
                            DefaultGoalObjectiveId = defaultGoalObjective.DefaultGoalObjectiveId,
                            Name = defaultGoalKey.Name,
                            StartDate = defaultGoalKey.StartDate,
                            EndDate = defaultGoalKey.EndDate,
                            MetricType = defaultGoalKey.MetricType,
                            CurrencyId = defaultGoalKey.CurrencyId,
                            IsAddContributorAllow = defaultGoalKey.IsAddContributorAllow,
                            Weight = defaultGoalKey.Weight == 0 ? Constants.DefaultWeightId : defaultGoalKey.Weight,
                            StartValue = defaultGoalKey.StartValue,
                            TargetValue = defaultGoalKey.TargetValue,
                            IsWeightSame = defaultGoalKey.IsWeightSame,
                            IsTargetSame = defaultGoalKey.IsTargetSame,
                            Status = defaultGoalKey.Status, //EnumDefaultOkrStatus
                            CreatedOn = DateTime.UtcNow,
                            CreatedBy = loginUser.EmployeeId,
                            IsActive = true,
                            ActionInUserSide = (int)EnumDefaultOkrAction.NoAction,
                            PublishedBy = defaultGoalKey.Status == (int)EnumDefaultOkrStatus.Published ? loginUser.EmployeeId : null,
                            PublishedOn = defaultGoalKey.Status == (int)EnumDefaultOkrStatus.Published ? DateTime.UtcNow : null
                        });
                        dbDefaultGoalKey = await InsertDefaultGoalKey(dbDefaultGoalKey);
                        defaultGoalKeys.Add(dbDefaultGoalKey);
                    }
                    else
                    {
                        dbDefaultGoalKey = dbDefaultGoalKeys.FirstOrDefault(x => x.DefaultGoalKeyId == defaultGoalKey.DefaultGoalKeyId);

                        if (dbDefaultGoalKey != null)
                        {
                            int defaultKeyOKRAction = isKrResetAction ?
                                (int)EnumDefaultOkrAction.Reset : IsResetKRAction(dbDefaultGoalKey, dbDefaultGoalKeyAssignMappings.Where(x => x.DefaultGoalKeyId ==
                                dbDefaultGoalKey.DefaultGoalKeyId).ToList(), defaultGoalKey);

                            if (defaultGoalKey.Status == (int)EnumDefaultOkrStatus.UpdatedNotPublish &&
                                   dbDefaultGoalKey.ActionInUserSide == 0)
                                dbDefaultGoalKey.ActionInUserSide = defaultKeyOKRAction;

                            dbDefaultGoalKey.DefaultGoalKeyId = dbDefaultGoalKey.DefaultGoalKeyId;
                            dbDefaultGoalKey.DefaultGoalObjectiveId = defaultGoalObjective.DefaultGoalObjectiveId;
                            dbDefaultGoalKey.Name = defaultGoalKey.Name;
                            dbDefaultGoalKey.StartDate = defaultGoalKey.StartDate;
                            dbDefaultGoalKey.EndDate = defaultGoalKey.EndDate;
                            dbDefaultGoalKey.MetricType = defaultGoalKey.MetricType;
                            dbDefaultGoalKey.CurrencyId = defaultGoalKey.CurrencyId;
                            dbDefaultGoalKey.IsAddContributorAllow = defaultGoalKey.IsAddContributorAllow;
                            dbDefaultGoalKey.Weight = defaultGoalKey.Weight == 0 ? Constants.DefaultWeightId : defaultGoalKey.Weight;
                            dbDefaultGoalKey.StartValue = defaultGoalKey.StartValue;
                            dbDefaultGoalKey.TargetValue = defaultGoalKey.TargetValue;
                            dbDefaultGoalKey.IsWeightSame = defaultGoalKey.IsWeightSame;
                            dbDefaultGoalKey.IsTargetSame = defaultGoalKey.IsTargetSame;
                            dbDefaultGoalKey.Status = defaultGoalKey.Status; //EnumDefaultOkrStatus
                            dbDefaultGoalKey.UpdatedOn = DateTime.UtcNow;
                            dbDefaultGoalKey.UpdatedBy = loginUser.EmployeeId;
                            dbDefaultGoalKey.IsActive = true;
                            dbDefaultGoalKey.PublishedBy = defaultGoalKey.Status == (int)EnumDefaultOkrStatus.Published ? loginUser.EmployeeId : null;
                            dbDefaultGoalKey.PublishedOn = defaultGoalKey.Status == (int)EnumDefaultOkrStatus.Published ? DateTime.UtcNow : null;
                            dbDefaultGoalKey = await UpdateDefaultGoalKey(dbDefaultGoalKey);
                            defaultGoalKeys.Add(dbDefaultGoalKey);
                        }
                    }

                    foreach (DefaultGoalKeyAssignMappingRequest defaultGoalKeyAssignMapping in defaultGoalKey.DefaultGoalKeyAssignMappings)
                    {
                        defaultGoalKeyAssignMappings.Add(new DefaultGoalKeyAssignMapping
                        {
                            DefaultGoalKeyAssignMappingId = 0,

                            DefaultGoalObjectiveAssignMappingId =
                            defaultGoalObjectiveAssignMappings.FirstOrDefault(x => x.AssignId == defaultGoalKeyAssignMapping.AssignId) == null ? 0 :
                                  defaultGoalObjectiveAssignMappings.FirstOrDefault(x => x.AssignId == defaultGoalKeyAssignMapping.AssignId).DefaultGoalObjectiveAssignMappingId,
                            DefaultGoalKeyId = dbDefaultGoalKey.DefaultGoalKeyId,
                            Weight = defaultGoalKey.IsWeightSame ? defaultGoalKey.Weight : defaultGoalKeyAssignMapping.Weight,
                            StartValue = defaultGoalKey.IsTargetSame ? defaultGoalKey.StartValue : defaultGoalKeyAssignMapping.StartValue,
                            TargetValue = defaultGoalKey.IsTargetSame ? defaultGoalKey.TargetValue : defaultGoalKeyAssignMapping.TargetValue,
                            CreatedOn = DateTime.UtcNow,
                            CreatedBy = loginUser.EmployeeId,
                            IsActive = true
                        });
                    }

                }
                //Delete then Insert
                await DeleteDefaultGoalKeyAssignMappings(dbDefaultGoalKeyAssignMappings);
                await InsertDefaultGoalKeyAssignMapping(defaultGoalKeyAssignMappings);
                if (request.Status == (int)EnumDefaultOkrStatus.Published)
                {
                    PublishOkrRequest publishRequest = new PublishOkrRequest
                    {
                        TeamCycleDetailId = request.TeamCycleDetailId,
                        ObjectiveId = defaultGoalObjective.DefaultGoalObjectiveId,
                        LoginUserId = loginUser.EmployeeId
                    };

                    await _dapperService.PublishDefaultOkrs(publishRequest);

                }

                if (request.Status == (int)EnumDefaultOkrStatus.UpdatedNotPublish && !request.IsUpdatedNotPublished)
                {
                    RepublishRequest updateNotPublishRequest = new RepublishRequest
                    {
                        TeamCycleDetailId = request.TeamCycleDetailId,
                        DefaultGoalObjectiveId = defaultGoalObjective.DefaultGoalObjectiveId,
                        LoginUserId = loginUser.EmployeeId
                    };

                    await RePublishDefaultOkrs(updateNotPublishRequest, loginUser);

                }

            }
            payload.Entity = request;
            return payload;
        }

        public async Task<DefaultGoalKey> UpdateDefaultGoalKey(DefaultGoalKey defaultGoalKey)
        {

            _defaultGoalKeyRepo.Update(defaultGoalKey);
            await UnitOfWorkAsync.SaveChangesAsync();
            return defaultGoalKey;
        }

        public async Task<List<DefaultGoalKey>> GetDefaultGoalKeys(long defaultGoalObjectiveId)
        {
            return await _defaultGoalKeyRepo.GetQueryable().AsTracking().Where(x => x.DefaultGoalObjectiveId == defaultGoalObjectiveId && x.IsActive).ToListAsync();
        }
        #endregion

        #region "Bulk Upload"
        public async Task<PayloadCustom<BulkDefultOkrUploadValidateResponse>> UploadBulkValidate1(BulkDefultOkrUploadValidateRequest request)
        {
            PayloadCustom<BulkDefultOkrUploadValidateResponse> result = new PayloadCustom<BulkDefultOkrUploadValidateResponse>();
            List<KeyValuePair<string, string>> errors = new List<KeyValuePair<string, string>>();
            int totalRowsAffected = 0;
            int totalFailed = 0;
            List<BulkDefultOkrRequest> _distinctRecord = new List<BulkDefultOkrRequest>();
            try
            {

                if (request.FormFile != null && request.FormFile.Length > 0)
                {
                    string fileName = request.FormFile.FileName;
                    await using MemoryStream stream = new MemoryStream();
                    await request.FormFile.CopyToAsync(stream);
                    string fileExt = Path.GetExtension(fileName);
                    if (fileExt == ".csv")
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
                        List<BulkDefultOkrRequest> bulkList = csv.GetRecords<BulkDefultOkrRequest>().ToList();
                        int actionType = GetAssignType(bulkList.FirstOrDefault());
                        if (bulkList.Count < 1)
                            return GetPayloadStatus(result, "message", Constants.RecordNotFound);
                        // Send error if record is greater then 500
                        if (bulkList.Count > 501)
                            return GetPayloadStatus(result, "message", Constants.RecordsMoreThan500);
                        //validate Excel Column
                        //validate Excel Column
                        Tuple<string, List<BulkDefultOkrRequest>> validExcelReport = ValidateExcelColumn(bulkList, actionType);
                        string error = validExcelReport.Item1;
                        bulkList = validExcelReport.Item2;

                        if (!string.IsNullOrEmpty(error))
                        {
                            error = error.TrimStart(',');
                            errors.Add(new KeyValuePair<string, string>(fileName, error));
                            BulkDefultOkrUploadValidateResponse res = new BulkDefultOkrUploadValidateResponse
                            {
                                BulkErrors = errors,
                                FailedRecords = bulkList.Count,
                                RecordsAffected = 0
                            };
                            result.Entity = res;
                            return GetPayloadStatus(result, "message", Constants.FileUploadedDefaultWithError);
                        }


                        int rowIterator = 1;
                        if (_distinctRecord.Count == 0)
                            _distinctRecord = bulkList.Skip(1).ToList();

                        Dictionary<string, List<int>> dict = FilterDuplicates(_distinctRecord);
                        foreach (KeyValuePair<string, List<int>> item in dict.Where(x => x.Value.Count > 1))
                        {
                            foreach (int row in item.Value)
                            {

                                errors.Add(new KeyValuePair<string, string>(
                                 Convert.ToString(row + 1) + "-" + item.Key.Split("`")[0],
                                 Constants.Bulk_RowsNotExists));

                            }
                            totalFailed += item.Value.Count;
                        }
                        //Get All Designation,PerformanceRole,Employees,MetricMaster
                        if (!errors.Any())
                        {
                            DefaultOKRMastersResponse getAllMasters = _dapperService.GetAllMasters();
                            foreach (BulkDefultOkrRequest item in _distinctRecord)
                            {
                                rowIterator += 1;
                                if (string.IsNullOrEmpty(item.KrWeigthage))
                                    item.KrWeigthage = 1.ToString();

                                error = ValidateExcelRecord(_distinctRecord, item, getAllMasters, actionType);
                                if (!string.IsNullOrEmpty(error))
                                {
                                    totalFailed += 1;
                                    error = error.TrimStart(',');
                                    errors.Add(new KeyValuePair<string, string>(
                                        Convert.ToString(rowIterator) + "-" + item.CycleName,
                                        error));
                                }
                            }
                        }



                    }
                    else
                        return GetPayloadStatus(result, "message", Constants.FileSouldCsvOnly);

                    BulkDefultOkrUploadValidateResponse response = new BulkDefultOkrUploadValidateResponse
                    {
                        BulkErrors = errors,
                        FailedRecords = totalFailed,
                        RecordsAffected = totalRowsAffected
                    };

                    result.Entity = response;
                    if (errors.Any())
                        return GetPayloadStatus(result, "message", Constants.FileUploadedWithError);
                    else
                        return GetPayloadStatusSuccess(result, "message", Constants.FileValidatedSuccessfully);
                }
            }
            catch (Exception)
            {
                return GetPayloadStatus(result, "message", Constants.WrongFileFormat);
            }
            return result;
        }

        public async Task<PayloadCustom<BulkDefultOkrUploadValidateResponse>> UploadBulkValidate(BulkDefultOkrUploadValidateRequest request)
        {
            PayloadCustom<BulkDefultOkrUploadValidateResponse> result = new PayloadCustom<BulkDefultOkrUploadValidateResponse>();
            result.EntityList = new List<BulkDefultOkrUploadValidateResponse>();
            //  var errors = new List<KeyValuePair<string, string>>();
            int totalRowsAffected = 0;
            int totalFailed = 0;

            List<BulkDefultOkrUploadValidateResponse> errorLogs = new List<BulkDefultOkrUploadValidateResponse>();
            try
            {

                if (request.FormFile != null && request.FormFile.Length > 0)
                {
                    string fileName = request.FormFile.FileName;
                    await using MemoryStream stream = new MemoryStream();
                    await request.FormFile.CopyToAsync(stream);
                    string fileExt = Path.GetExtension(fileName);
                    if (fileExt.ToLower() == ".xlsx" || fileExt.ToLower() == ".xls")
                    {
                        stream.Position = 0;
                        Encoding encoding = Encoding.GetEncoding("ISO-8859-1");
                        Dictionary<string, List<BulkDefultOkrRequest>> excelSheets = new Dictionary<string, List<BulkDefultOkrRequest>>();
                        using (XLWorkbook workbook = new XLWorkbook(stream))
                        {
                            foreach (IXLWorksheet worksheet in workbook.Worksheets)
                            {
                                string keyName = worksheet.Name;
                                List<BulkDefultOkrRequest> sheetData = new List<BulkDefultOkrRequest>();
                                int cellIndex = 0;
                                foreach (IXLRow row in worksheet.RowsUsed()) // Skip header row
                                {
                                    BulkDefultOkrRequest bulk = new BulkDefultOkrRequest
                                    {
                                        CycleName = row.Cell(cellIndex + 1).Value.ToString(),
                                        ActionName = row.Cell(cellIndex + 2).Value.ToString(),
                                        ObjectiveName = row.Cell(cellIndex + 3).Value.ToString(),
                                        ObjectiveStartDate = row.Cell(cellIndex + 4).Value.ToString(),
                                        ObjectiveEndDate = row.Cell(cellIndex + 5).Value.ToString(),
                                        KrName = row.Cell(cellIndex + 6).Value.ToString(),
                                        KrStartDate = row.Cell(cellIndex + 7).Value.ToString(),
                                        KrEndDate = row.Cell(cellIndex + 8).Value.ToString(),
                                        KrWeigthage = row.Cell(cellIndex + 9).Value.ToString(),
                                        MetricName = row.Cell(cellIndex + 10).Value.ToString(),
                                        CurrenyName = row.Cell(cellIndex + 11).Value.ToString(),
                                        StartValue = row.Cell(cellIndex + 12).Value.ToString(),
                                        TargetValue = row.Cell(cellIndex + 13).Value.ToString(),

                                    };
                                    sheetData.Add(bulk);

                                }
                                excelSheets.Add(keyName, sheetData);
                            }
                        }
                        if (excelSheets.Any())
                        {
                            DefaultOKRMastersResponse getAllMasters = _dapperService.GetAllMasters();
                            foreach (KeyValuePair<string, List<BulkDefultOkrRequest>> sheet in excelSheets)
                            {
                                List<KeyValuePair<string, string>> errors = new List<KeyValuePair<string, string>>();
                                List<BulkDefultOkrRequest> bulkList = sheet.Value.ToList();
                                int actionType = GetAssignType(bulkList.FirstOrDefault());
                                if (bulkList.Count < 1)
                                {
                                    BulkDefultOkrUploadValidateResponse res = new BulkDefultOkrUploadValidateResponse
                                    {
                                        SheetName = sheet.Key,
                                        BulkErrors = errors,
                                        FailedRecords = bulkList.Count,
                                        RecordsAffected = 0
                                    };
                                    result.Entity = res;
                                    return GetPayloadStatus(result, "message", Constants.RecordNotFound);
                                }
                                // Send error if record is greater then 500
                                if (bulkList.Count > 501)
                                {
                                    BulkDefultOkrUploadValidateResponse res = new BulkDefultOkrUploadValidateResponse
                                    {
                                        SheetName = sheet.Key,
                                        BulkErrors = errors,
                                        FailedRecords = bulkList.Count,
                                        RecordsAffected = 0
                                    };
                                    result.Entity = res;
                                    return GetPayloadStatus(result, "message", Constants.RecordsMoreThan500);
                                }
                                Tuple<string, List<BulkDefultOkrRequest>> validExcelReport = ValidateExcelColumn(bulkList, actionType);
                                string error = validExcelReport.Item1;
                                bulkList = validExcelReport.Item2;

                                if (!string.IsNullOrEmpty(error))
                                {
                                    error = error.TrimStart(',');
                                    errors.Add(new KeyValuePair<string, string>(fileName, error));
                                    BulkDefultOkrUploadValidateResponse res = new BulkDefultOkrUploadValidateResponse
                                    {
                                        SheetName = sheet.Key,
                                        BulkErrors = errors,
                                        FailedRecords = bulkList.Count,
                                        RecordsAffected = 0
                                    };
                                    result.Entity = res;
                                    return GetPayloadStatus(result, "message", Constants.FileUploadedDefaultWithError);
                                }

                                List<BulkDefultOkrRequest> _distinctRecord = new List<BulkDefultOkrRequest>();
                                int rowIterator = 1;
                                if (_distinctRecord.Count == 0)
                                    _distinctRecord = bulkList.Skip(1).ToList();

                                Dictionary<string, List<int>> dict = FilterDuplicates(_distinctRecord);
                                foreach (KeyValuePair<string, List<int>> item in dict.Where(x => x.Value.Count > 1))
                                {
                                    foreach (int row in item.Value)
                                    {

                                        errors.Add(new KeyValuePair<string, string>(
                                         Convert.ToString(row + 1) + "-" + item.Key.Split("`")[0],
                                         Constants.Bulk_RowsNotExists));

                                    }
                                    totalFailed += item.Value.Count;
                                }
                                //Get All Designation,PerformanceRole,Employees,MetricMaster
                                if (!errors.Any())
                                {

                                    foreach (BulkDefultOkrRequest item in _distinctRecord)
                                    {
                                        List<BulkDefultOkrUploadValidateResponse> errorsheetLogs = new List<BulkDefultOkrUploadValidateResponse>();
                                        rowIterator += 1;
                                        if (string.IsNullOrEmpty(item.KrWeigthage))
                                            item.KrWeigthage = 1.ToString();

                                        error = ValidateExcelRecord(_distinctRecord, item, getAllMasters, actionType);
                                        if (!string.IsNullOrEmpty(error))
                                        {
                                            totalFailed += 1;
                                            error = error.TrimStart(',');
                                            errors.Add(new KeyValuePair<string, string>(
                                                Convert.ToString(rowIterator) + "-" + item.CycleName,
                                                error));
                                        }
                                    }
                                }
                                BulkDefultOkrUploadValidateResponse response = new BulkDefultOkrUploadValidateResponse
                                {
                                    SheetName = sheet.Key,
                                    BulkErrors = errors,
                                    FailedRecords = totalFailed,
                                    RecordsAffected = totalRowsAffected
                                };
                                errorLogs.Add(response);


                            }
                        }

                    }
                    else
                        return GetPayloadStatus(result, "message", Constants.FileSouldCsvOnly + "File Name=" + fileName + " " + "File Ex=" + fileExt);

                    result.EntityList = errorLogs;
                    if (errorLogs.SelectMany(x => x.BulkErrors).Any())
                        return GetPayloadStatus(result, "message", Constants.FileUploadedWithError);
                    else
                        return GetPayloadStatusSuccess(result, "message", Constants.FileValidatedSuccessfully);
                }
            }
            catch (Exception ex)
            {
                return GetPayloadStatus(result, "message", ex.Message + " " + Constants.WrongFileFormat);
            }
            return result;
        }

        public Dictionary<string, List<int>> FilterDuplicates(List<BulkDefultOkrRequest> list)
        {
            Dictionary<string, List<int>> indices = new Dictionary<string, List<int>>();
            string separator = "`";
            for (int i = 0; i < list.Count; i++)
            {

                string key = $"{list[i].CycleName}{separator}{list[i].ActionName}{separator}{list[i].ObjectiveName}{separator}{list[i].ObjectiveStartDate}" +
                    $"{separator}{list[i].ObjectiveEndDate}{separator}{list[i].KrName}{separator}{list[i].KrStartDate}{separator}{list[i].KrEndDate}_{list[i].KrWeigthage}" +
                    $"{separator}{list[i].MetricName}{separator}{list[i].CurrenyName}{separator}{list[i].StartValue}{separator}{list[i].TargetValue}";

                if (!indices.ContainsKey(key))
                {
                    indices[key] = new List<int> { i };
                }
                else
                {
                    indices[key].Add(i);
                }
            }
            // Find and display duplicate indices
            return indices;
        }

        public string ValidateExcelRecord(List<BulkDefultOkrRequest> distinctRecord,
            BulkDefultOkrRequest request, DefaultOKRMastersResponse getAllMasters, int actionType)
        {
            string error = string.Empty;
            Regex regex = new Regex(Constants.EmailRegex);
            bool isValidCycle = false;
            DateTime CycleStartDate = DateTime.MinValue;
            DateTime CycleEndDate = DateTime.MinValue;

            if (string.IsNullOrWhiteSpace(request.CycleName))
                error += ", " + Constants.CycleNameRequired;
            else
            {
                CycleResponse cycle = getAllMasters.Cycles.FirstOrDefault(x => x.CycleName.Equals(request.CycleName.Trim(), StringComparison.OrdinalIgnoreCase));
                if (cycle == null)
                    error += ", " + Constants.CycleNameInvalidCycleName;
                else
                {
                    isValidCycle = true;
                    CycleStartDate = cycle.CycleStartDate;
                    CycleEndDate = cycle.CycleEndDate;
                    if (cycle.CycleType.Contains(TimeFrameStatus.Past.ToString()))
                        error += ", " + Constants.PastCycleNotAllowMessage;
                }
            }
            //ActionType
            if (string.IsNullOrWhiteSpace(request.ActionName))
            {
                if (actionType == (int)EnumDefaultOkrAssignType.Designation)
                    error += ", " + Constants.Bulk_DesignationRequired;
                else if (actionType == (int)EnumDefaultOkrAssignType.Users)
                    error += ", " + Constants.Bulk_EmployeeRequired;
                else if (actionType == (int)EnumDefaultOkrAssignType.JobLevel)
                    error += ", " + Constants.Bulk_RoleRequired;
            }
            else
            {
                if (actionType == (int)EnumDefaultOkrAssignType.Designation)
                {
                    string[] designations = request.ActionName.Trim().Split("|");
                    IEnumerable<string> duplicatesIgnoreCase = designations
                                .GroupBy(s => s, StringComparer.OrdinalIgnoreCase)
                                  .Where(g => g.Count() > 1)
                             .Select(g => g.Key);
                    if (duplicatesIgnoreCase.Any())
                    {
                        foreach (string item in duplicatesIgnoreCase)
                        {
                            error += ", " + string.Format(Constants.Bulk_DesignationDuplicate, item);
                        }

                    }

                    foreach (string action in designations)
                    {
                        DesignationResponse designation = getAllMasters.Designations.FirstOrDefault(x => x.Name.Trim().Equals(action.Trim(), StringComparison.OrdinalIgnoreCase));
                        if (designation == null)
                            error += ", " + Constants.Bulk_DesignationInvalid;


                    }

                }
                if (actionType == (int)EnumDefaultOkrAssignType.Users)
                {

                    string[] users = request.ActionName.Trim().Split("|");
                    IEnumerable<string> duplicatesIgnoreCase = users
                                .GroupBy(s => s, StringComparer.OrdinalIgnoreCase)
                                  .Where(g => g.Count() > 1)
                             .Select(g => g.Key);
                    if (duplicatesIgnoreCase.Any())
                    {
                        foreach (string item in duplicatesIgnoreCase)
                        {
                            error += ", " + string.Format(Constants.Bulk_UserEmailDuplicate, item);
                        }

                    }

                    foreach (string action in users)
                    {
                        EmployeeResponse emaiId = getAllMasters.Employees.FirstOrDefault(x => x.EmailId.Trim().Equals(action.Trim(), StringComparison.OrdinalIgnoreCase));
                        if (emaiId == null)
                            error += ", " + Constants.Bulk_EmailIdNotExists;
                        else if (emaiId != null)
                        {
                            if (!regex.IsMatch(emaiId.EmailId))
                                error += ", " + Constants.InvalidEmail;

                        }
                    }

                }
                if (actionType == (int)EnumDefaultOkrAssignType.JobLevel)
                {
                    string[] roles = request.ActionName.Trim().Split("|");
                    IEnumerable<string> duplicatesIgnoreCase = roles
                                .GroupBy(s => s, StringComparer.OrdinalIgnoreCase)
                                  .Where(g => g.Count() > 1)
                             .Select(g => g.Key);
                    if (duplicatesIgnoreCase.Any())
                    {
                        foreach (string item in roles)
                        {
                            error += ", " + string.Format(Constants.Bulk_JobLevelDuplicate, item);
                        }

                    }
                    foreach (string action in request.ActionName.Trim().Split("|"))
                    {
                        PerformanceRoleResponse role = getAllMasters.PerformanceRoles.FirstOrDefault(x => x.PerformanceRoleName.Trim().Equals(action.Trim(), StringComparison.OrdinalIgnoreCase));
                        if (role == null)
                            error += ", " + Constants.Bulk_RoleInvalid;
                    }

                }
            }

            if (string.IsNullOrWhiteSpace(request.ObjectiveName))
                error += ", " + Constants.OKRNameRequired;


            if (string.IsNullOrWhiteSpace(request.ObjectiveStartDate))
                error += ", " + Constants.ObjectiveStartRequired;
            else
            {
                DateTime objectiveStartDate;

                if (!IsDateFormatValid(request.ObjectiveStartDate, new string[] { "M/d/yyyy", "MM/dd/yyyy", "M/d/yyyy hh:mm:ss tt", "MM/d/yyyy hh:mm:ss tt" }, out objectiveStartDate))
                {
                    error += ", " + Constants.ObjectiveStartInvalid;
                }
                else
                {
                    if (isValidCycle)
                    {
                        if (!(CycleStartDate <= objectiveStartDate && objectiveStartDate <= CycleEndDate))
                        {
                            error += ", " + Constants.ObjectiveStartDateInValid;
                        }
                    }
                }
            }
            if (string.IsNullOrWhiteSpace(request.ObjectiveEndDate))
                error += ", " + Constants.ObjectiveEndDateRequired;
            else
            {
                DateTime objectiveEndDate;
                if (!IsDateFormatValid(request.ObjectiveEndDate, new string[] { "M/d/yyyy", "MM/dd/yyyy", "M/d/yyyy hh:mm:ss tt", "MM/d/yyyy hh:mm:ss tt" }, out objectiveEndDate))
                {
                    error += ", " + Constants.ObjectiveEndInvalid;
                }
                else
                {
                    if (isValidCycle)
                    {
                        if (!(CycleStartDate <= objectiveEndDate && objectiveEndDate <= CycleEndDate))
                        {
                            error += ", " + Constants.ObjectiveEndDateInValid;
                        }
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(request.KrName))
                error += ", " + Constants.KRNameRequired;

            if (string.IsNullOrWhiteSpace(request.KrStartDate))
                error += ", " + Constants.KRStartRequired;
            else
            {
                DateTime krStartDate;
                if (!IsDateFormatValid(request.KrStartDate, new string[] { "M/d/yyyy", "MM/dd/yyyy", "M/d/yyyy hh:mm:ss tt", "MM/d/yyyy hh:mm:ss tt" }, out krStartDate))
                {
                    error += ", " + Constants.KRStartInvalid;
                }
                else
                {
                    if (isValidCycle)
                    {
                        if (!(CycleStartDate <= krStartDate && krStartDate <= CycleEndDate))
                        {
                            error += ", " + Constants.KrStartDateInValid;
                        }
                    }
                }
            }
            if (string.IsNullOrWhiteSpace(request.KrEndDate))
                error += ", " + Constants.KrEndDateRequired;
            else
            {
                DateTime krEndDate;
                if (!IsDateFormatValid(request.KrEndDate, new string[] { "M/d/yyyy", "MM/dd/yyyy", "M/d/yyyy hh:mm:ss tt", "MM/d/yyyy hh:mm:ss tt" }, out krEndDate))
                {
                    error += ", " + Constants.KrEndInvalid;
                }
                else
                {
                    if (isValidCycle)
                    {
                        if (!(CycleStartDate <= krEndDate && krEndDate <= CycleEndDate))
                        {
                            error += ", " + Constants.KrStartDateInValid;
                        }
                    }
                }
            }


            if (!string.IsNullOrWhiteSpace(request.KrWeigthage))
            {
                bool isInt = int.TryParse(request.KrWeigthage, out int number);
                if (!isInt || number > 5)
                {
                    error += ", " + Constants.OKRWeightShouldInt;
                }
            }

            bool isCurrency = false;
            if (string.IsNullOrWhiteSpace(request.MetricName))
                error += ", " + Constants.OKRMetricRequired;
            else if (!string.IsNullOrWhiteSpace(request.MetricName))
            {
                MetricResponse meric = getAllMasters.Metrics.FirstOrDefault(x => x.Name.Equals(request.MetricName.Trim(), StringComparison.OrdinalIgnoreCase));
                if (meric == null)
                    error += ", " + Constants.OKRMericNameInvalid;
                else if (meric.Name.Contains(Metrics.Currency.ToString()))
                    isCurrency = true;

            }

            if (isCurrency)
            {
                if (string.IsNullOrWhiteSpace(request.CurrenyName))
                    error += ", " + Constants.OKRCurrenrcyRequired;
                else if (!string.IsNullOrWhiteSpace(request.CurrenyName))
                {
                    bool exists = Enum.IsDefined(typeof(MetricsCurrency), request.CurrenyName);
                    if (!exists)
                        error += ", " + Constants.OKRCurrenrcyRequired;

                }
            }

            if (string.IsNullOrWhiteSpace(request.StartValue))
                error += ", " + Constants.OKRStartValueRequired;
            else if (!string.IsNullOrWhiteSpace(request.StartValue))
            {
                bool isNumeric = decimal.TryParse(request.StartValue, out decimal n);
                if (!isNumeric)
                    error += ", " + Constants.OKRStartValueNumericRequired;

            }

            if (string.IsNullOrWhiteSpace(request.TargetValue))
                error += ", " + Constants.OKRTragetValueRequired;
            else if (!string.IsNullOrWhiteSpace(request.TargetValue))
            {
                bool isNumeric = decimal.TryParse(request.TargetValue, out decimal n);
                if (!isNumeric)
                    error += ", " + Constants.OKRTragetValueNumericRequired;

            }


            return error;
        }
        static bool IsDateFormatValid(string input, string[] formats, out DateTime parsedDate)
        {
            try
            {
                foreach (string format in formats)
                {
                    if (DateTime.TryParseExact(input, format, null, DateTimeStyles.None, out parsedDate))
                    {
                        return true;
                    }
                }
            }
            catch (FormatException)
            {
                parsedDate = DateTime.MinValue;
                return false;
            }

            parsedDate = DateTime.MinValue;
            return false;
        }

        public Tuple<string, List<BulkDefultOkrRequest>> ValidateExcelColumn(List<BulkDefultOkrRequest> xcelColumnList, int actionType)
        {
            string error = string.Empty;

            BulkDefultOkrRequest xcelColumns = xcelColumnList.FirstOrDefault();
            if (xcelColumns != null && (string.IsNullOrEmpty(xcelColumns.CycleName) || xcelColumns.CycleName != Constants.BulkExcelColumn_Cycle))
                error += ", " + Constants.BulkExcelColumn_Cycle + " " + Constants.ColumnNameRequired;
            if (actionType == (int)EnumDefaultOkrAssignType.Designation)
            {
                if (xcelColumns != null && (string.IsNullOrEmpty(xcelColumns.ActionName) || xcelColumns.ActionName != Constants.BulkExcelColumn_Designations))
                    error += ", " + Constants.BulkExcelColumn_Designations + " " + Constants.ColumnNameRequired;
            }
            if (actionType == (int)EnumDefaultOkrAssignType.JobLevel)
            {
                if (xcelColumns != null && (string.IsNullOrEmpty(xcelColumns.ActionName) || xcelColumns.ActionName != Constants.BulkExcelColumn_Roles))
                    error += ", " + Constants.BulkExcelColumn_Roles + " " + Constants.ColumnNameRequired;
            }
            if (actionType == (int)EnumDefaultOkrAssignType.Users)
            {
                if (xcelColumns != null && (string.IsNullOrEmpty(xcelColumns.ActionName) || xcelColumns.ActionName != Constants.BulkExcelColumn_Employees))
                    error += ", " + Constants.BulkExcelColumn_Employees + " " + Constants.ColumnNameRequired;
            }
            if (xcelColumns != null && (string.IsNullOrEmpty(xcelColumns.ObjectiveName) || xcelColumns.ObjectiveName != Constants.BulkExcelColumn_Objective))
                error += ", " + Constants.BulkExcelColumn_Objective + " " + Constants.ColumnNameRequired;
            if (xcelColumns != null && (string.IsNullOrEmpty(xcelColumns.ObjectiveStartDate) || xcelColumns.ObjectiveStartDate != Constants.BulkExcelColumn_ObjectiveStartDate))
                error += ", " + Constants.BulkExcelColumn_ObjectiveStartDate + " " + Constants.ColumnNameRequired;
            if (xcelColumns != null && (string.IsNullOrEmpty(xcelColumns.ObjectiveEndDate) || xcelColumns.ObjectiveEndDate != Constants.BulkExcelColumn_ObjectiveEndDate))
                error += ", " + Constants.BulkExcelColumn_ObjectiveEndDate + " " + Constants.ColumnNameRequired;

            if (xcelColumns != null && (string.IsNullOrEmpty(xcelColumns.KrName) || xcelColumns.KrName != Constants.BulkExcelColumn_KRName))
                error += ", " + Constants.BulkExcelColumn_KRName + " " + Constants.ColumnNameRequired;
            if (xcelColumns != null && (string.IsNullOrEmpty(xcelColumns.KrStartDate) || xcelColumns.KrStartDate != Constants.BulkExcelColumn_KRStartDate))
                error += ", " + Constants.BulkExcelColumn_KRStartDate + " " + Constants.ColumnNameRequired;
            if (xcelColumns != null && (string.IsNullOrEmpty(xcelColumns.KrEndDate) || xcelColumns.KrEndDate != Constants.BulkExcelColumn_KREndDate))
                error += ", " + Constants.BulkExcelColumn_ObjectiveEndDate + " " + Constants.ColumnNameRequired;

            if (xcelColumns != null && (string.IsNullOrEmpty(xcelColumns.KrWeigthage) || xcelColumns.KrWeigthage != Constants.BulkExcelColumn_KRWeight))
                error += ", " + Constants.BulkExcelColumn_KRWeight + " " + Constants.ColumnNameRequired;

            if (xcelColumns != null && (string.IsNullOrEmpty(xcelColumns.MetricName) || xcelColumns.MetricName != Constants.BulkExcelColumn_KRMetric))
                error += ", " + Constants.BulkExcelColumn_KRMetric + " " + Constants.ColumnNameRequired;

            if (xcelColumns != null && (string.IsNullOrEmpty(xcelColumns.CurrenyName) || xcelColumns.CurrenyName != Constants.BulkExcelColumn_KRIfCurrency))
                error += ", " + Constants.BulkExcelColumn_KRIfCurrency + " " + Constants.ColumnNameRequired;

            if (xcelColumns != null && (string.IsNullOrEmpty(xcelColumns.StartValue.ToString()) || xcelColumns.StartValue.ToString() != Constants.BulkExcelColumn_KRStartValue))
                error += ", " + Constants.BulkExcelColumn_KRStartValue + " " + Constants.ColumnNameRequired;

            if (xcelColumns != null && (string.IsNullOrEmpty(xcelColumns.TargetValue.ToString()) ||
                xcelColumns.TargetValue.ToString() != Constants.BulkExcelColumn_KRTargetValue))
                error += ", " + Constants.BulkExcelColumn_KRTargetValue + " " + Constants.ColumnNameRequired;
            //remove empty list
            List<BulkDefultOkrRequest> emptyList = xcelColumnList.Where(x => string.IsNullOrWhiteSpace(x.CycleName)
             && string.IsNullOrWhiteSpace(x.ActionName) && string.IsNullOrWhiteSpace(x.ObjectiveName)
             && string.IsNullOrWhiteSpace(x.ObjectiveStartDate) && string.IsNullOrWhiteSpace(x.ObjectiveEndDate)
             && string.IsNullOrWhiteSpace(x.KrName)
             && string.IsNullOrWhiteSpace(x.KrStartDate) && string.IsNullOrWhiteSpace(x.KrEndDate)
             && string.IsNullOrWhiteSpace(x.KrWeigthage)
             && string.IsNullOrWhiteSpace(x.MetricName)
             && string.IsNullOrWhiteSpace(x.StartValue)
             && string.IsNullOrWhiteSpace(x.TargetValue)

             ).ToList();

            xcelColumnList = xcelColumnList.Except(emptyList).ToList();

            //lower case all emails


            return System.Tuple.Create(error, xcelColumnList);
        }

        public async Task<PayloadCustom<bool>> UploadBulk1(BulkDefultOkrUploadValidateRequest request)
        {
            PayloadCustom<bool> result = new PayloadCustom<bool>();
            List<BulkDefultOkrRequest> _distinctRecord = new List<BulkDefultOkrRequest>();
            try
            {

                if (request.FormFile != null && request.FormFile.Length > 0)
                {
                    string fileName = request.FormFile.FileName;
                    await using MemoryStream stream = new MemoryStream();
                    await request.FormFile.CopyToAsync(stream);
                    string fileExt = Path.GetExtension(fileName);
                    if (fileExt == ".csv")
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


                        // csv.Context.TypeConverterCache.AddConverter<DateTime>(new CustomDateTimeConverter()); // Register custom DateTime converter
                        List<BulkDefultOkrRequest> bulkList = csv.GetRecords<BulkDefultOkrRequest>().ToList();
                        if (bulkList.Count < 1)
                            return GetPayloadStatus(result, "message", Constants.RecordNotFound);
                        // Send error if record is greater then 500
                        if (bulkList.Count > 501)
                            return GetPayloadStatus(result, "message", Constants.RecordsMoreThan500);

                        if (_distinctRecord.Count == 0)
                            _distinctRecord = bulkList.Skip(1).ToList();
                        int actionType = GetAssignType(bulkList.FirstOrDefault());

                        PayloadCustom<bool> payload = _dapperService.UploadBulk(_distinctRecord, request.UserIdentity.EmployeeId, actionType);

                        return payload;

                    }
                    else
                        return GetPayloadStatus(result, "message", Constants.FileSouldCsvOnly);



                    //if (errors.Any())
                    //    return GetPayloadStatus(result, "message", Constants.FileUploadedWithError);
                    //else
                    //    return GetPayloadStatus(result, "message", Constants.FileValidatedSuccessfully);
                }
            }
            catch (Exception)
            {
                return GetPayloadStatus(result, "message", Constants.WrongFileFormat);
            }
            return result;
        }

      

        public async Task<PayloadCustom<bool>> UploadBulk(BulkDefultOkrUploadValidateRequest request)
        {
            PayloadCustom<bool> result = new PayloadCustom<bool>();
            List<BulkDefultOkrRequest> _distinctRecord = new List<BulkDefultOkrRequest>();
            try
            {

                if (request.FormFile != null && request.FormFile.Length > 0)
                {
                    string fileName = request.FormFile.FileName;
                    await using MemoryStream stream = new MemoryStream();
                    await request.FormFile.CopyToAsync(stream);
                    string fileExt = Path.GetExtension(fileName);
                    if (fileExt.ToLower() == ".xlsx" || fileExt.ToLower() == ".xls")
                    {
                        stream.Position = 0;
                        Encoding encoding = Encoding.GetEncoding("ISO-8859-1");
                        Dictionary<string, List<BulkDefultOkrRequest>> excelSheets = new Dictionary<string, List<BulkDefultOkrRequest>>();
                        using (XLWorkbook workbook = new XLWorkbook(stream))
                        {
                            foreach (IXLWorksheet worksheet in workbook.Worksheets)
                            {
                                string keyName = worksheet.Name;
                                List<BulkDefultOkrRequest> sheetData = new List<BulkDefultOkrRequest>();
                                int cellIndex = 0;
                                foreach (IXLRow row in worksheet.RowsUsed()) // Skip header row
                                {
                                    BulkDefultOkrRequest bulk = new BulkDefultOkrRequest
                                    {
                                        CycleName = row.Cell(cellIndex + 1).Value.ToString(),
                                        ActionName = row.Cell(cellIndex + 2).Value.ToString(),
                                        ObjectiveName = row.Cell(cellIndex + 3).Value.ToString(),
                                        ObjectiveStartDate = row.Cell(cellIndex + 4).Value.ToString(),
                                        ObjectiveEndDate = row.Cell(cellIndex + 5).Value.ToString(),
                                        KrName = row.Cell(cellIndex + 6).Value.ToString(),
                                        KrStartDate = row.Cell(cellIndex + 7).Value.ToString(),
                                        KrEndDate = row.Cell(cellIndex + 8).Value.ToString(),
                                        KrWeigthage = row.Cell(cellIndex + 9).Value.ToString(),
                                        MetricName = row.Cell(cellIndex + 10).Value.ToString(),
                                        CurrenyName = row.Cell(cellIndex + 11).Value.ToString(),
                                        StartValue = row.Cell(cellIndex + 12).Value.ToString(),
                                        TargetValue = row.Cell(cellIndex + 13).Value.ToString(),

                                    };
                                    sheetData.Add(bulk);
                                }
                                excelSheets.Add(keyName, sheetData);
                            }
                            if (excelSheets.Any())
                            {

                                PayloadCustom<bool> payload = _dapperService.UploadBulk(excelSheets, request.UserIdentity.EmployeeId);

                                return payload;
                            }

                        }




                    }
                    else
                        return GetPayloadStatus(result, "message", Constants.FileSouldCsvOnly);



                    //if (errors.Any())
                    //    return GetPayloadStatus(result, "message", Constants.FileUploadedWithError);
                    //else
                    //    return GetPayloadStatus(result, "message", Constants.FileValidatedSuccessfully);
                }
            }
            catch (Exception)
            {
                return GetPayloadStatus(result, "message", Constants.WrongFileFormat);
            }
            return result;
        }



        private int GetAssignType(BulkDefultOkrRequest xcelColumns)
        {
            if (xcelColumns != null && (string.IsNullOrEmpty(xcelColumns.ActionName) || xcelColumns.ActionName == Constants.BulkExcelColumn_Designations))
                return (int)EnumDefaultOkrAssignType.Designation;
            if (xcelColumns != null && (string.IsNullOrEmpty(xcelColumns.ActionName) || xcelColumns.ActionName == Constants.BulkExcelColumn_Roles))
                return (int)EnumDefaultOkrAssignType.JobLevel;
            if (xcelColumns != null && (string.IsNullOrEmpty(xcelColumns.ActionName) || xcelColumns.ActionName == Constants.BulkExcelColumn_Employees))
                return (int)EnumDefaultOkrAssignType.Users;
            if (xcelColumns != null && (string.IsNullOrEmpty(xcelColumns.ActionName) || xcelColumns.ActionName == Constants.BulkExcelColumn_AllUsers))
                return (int)EnumDefaultOkrAssignType.AllEmployees;
            return (int)EnumDefaultOkrAssignType.Designation;
        }
        #endregion

        #region "CloneDefaultOKR"
        public async Task<PayloadCustom<bool>> CloneDefaultOkr(CloneDefaultOkrRequest request, UserIdentity loginUser)
        {
            PayloadCustom<bool> payload = new PayloadCustom<bool>();
            bool isDefault = !request.IsTarget && !request.IsWeight && !request.IsAssigned;
            CreateDefaultOkrRequest createDefaultOkr = GetDefaultGoalObjectiveById(request.DefaultGoalObjectiveId);
            TeamCycleDetails teamCycles = await _teamCycleDetailsRepo.GetQueryable().FirstOrDefaultAsync(x => x.TeamCycleDetailId == createDefaultOkr.TeamCycleDetailId);
            DefaultGoalObjective defaultGoalObjective = new DefaultGoalObjective()
            {
                TeamCycleDetailId = createDefaultOkr.TeamCycleDetailId,
                Name = createDefaultOkr.Name,
                StartDate = teamCycles != null ? teamCycles.CycleStartDate : null,
                EndDate = teamCycles != null ? teamCycles.CycleEndDate : null,
                AssignType = isDefault ? 0 : createDefaultOkr.AssignType, //EnumDefaultOkrAssignType
                NatureTypeId = createDefaultOkr.NatureTypeId,
                Status = (int)EnumDefaultOkrStatus.Draft,
                CreatedOn = DateTime.UtcNow,
                CreatedBy = loginUser.EmployeeId,
                IsActive = true
            };
            DefaultGoalObjective entity = await InsertDefaultGoalObjective(defaultGoalObjective);
            defaultGoalObjective.DefaultGoalObjectiveId = entity.DefaultGoalObjectiveId;
            List<DefaultGoalObjectiveAssignMapping> defaultGoalObjectiveAssignMappings = new List<DefaultGoalObjectiveAssignMapping>(); ;
            //Roles
            if (!isDefault || request.IsAssigned || request.IsTarget || request.IsWeight)
            {
                foreach (DefaultGoalObjectiveAssignMappingRequest mapping in createDefaultOkr.AssignIds)
                {
                    defaultGoalObjectiveAssignMappings.Add(new DefaultGoalObjectiveAssignMapping
                    {
                        DefaultGoalObjectiveAssignMappingId = 0,
                        AssignId = mapping.AssignId,
                        CreatedOn = DateTime.UtcNow,
                        CreatedBy = loginUser.EmployeeId,
                        IsActive = true,
                        DefaultGoalObjectiveId = entity.DefaultGoalObjectiveId

                    });
                }
                defaultGoalObjectiveAssignMappings = await InsertDefaultGoalObjectiveAssignMappings(defaultGoalObjectiveAssignMappings);
            }
            //DefaultGoalKey

            List<DefaultGoalKeyAssignMapping> defaultGoalKeyAssignMappings = new List<DefaultGoalKeyAssignMapping>();
            if (isDefault || request.IsTarget || request.IsWeight)
            {
                foreach (DefaultGoalKeyRequest defaultGoalKey in createDefaultOkr.DefaultGoalKeys)
                {

                    int weightKrValue = isDefault ? 1 : request.IsTarget && request.IsWeight ? defaultGoalKey.Weight : request.IsTarget ? 1 : defaultGoalKey.Weight;
                    decimal startKrValue = isDefault ? 0 : request.IsTarget && request.IsWeight ? defaultGoalKey.StartValue : request.IsWeight ? 0 : defaultGoalKey.StartValue;
                    decimal targetKrValue = isDefault ? 0 : request.IsTarget && request.IsWeight ? defaultGoalKey.TargetValue : request.IsWeight ? 0 : defaultGoalKey.TargetValue;
                    DefaultGoalKey dbDefaultGoalKey = (new DefaultGoalKey
                    {
                        DefaultGoalKeyId = 0,
                        DefaultGoalObjectiveId = defaultGoalObjective.DefaultGoalObjectiveId,
                        Name = defaultGoalKey.Name,
                        StartDate = teamCycles != null ? teamCycles.CycleStartDate : null,
                        EndDate = teamCycles != null ? teamCycles.CycleEndDate : null,
                        MetricType = isDefault ? 0 : defaultGoalKey.MetricType,
                        CurrencyId = isDefault ? 0 : defaultGoalKey.CurrencyId,
                        IsAddContributorAllow = isDefault ? false : defaultGoalKey.IsAddContributorAllow,
                        Weight = weightKrValue,
                        StartValue = startKrValue,
                        TargetValue = targetKrValue,
                        IsWeightSame = isDefault ? true : defaultGoalKey.IsWeightSame,
                        IsTargetSame = isDefault ? true : defaultGoalKey.IsTargetSame,
                        Status = (int)EnumDefaultOkrStatus.Draft,
                        CreatedOn = DateTime.UtcNow,
                        CreatedBy = loginUser.EmployeeId,
                        IsActive = true
                    });
                    dbDefaultGoalKey = await InsertDefaultGoalKey(dbDefaultGoalKey);
                    foreach (DefaultGoalKeyAssignMappingRequest defaultGoalKeyAssignMapping in defaultGoalKey.DefaultGoalKeyAssignMappings)
                    {

                        int weightKrEachValue = isDefault ? 1 : request.IsTarget && request.IsWeight ? defaultGoalKeyAssignMapping.Weight : request.IsTarget ? 1 : defaultGoalKeyAssignMapping.Weight;
                        decimal startKrEachValue = isDefault ? 0 : request.IsTarget && request.IsWeight ? defaultGoalKeyAssignMapping.StartValue : request.IsWeight ? 0 : defaultGoalKeyAssignMapping.StartValue;
                        decimal targetEachKrValue = isDefault ? 0 : request.IsTarget && request.IsWeight ? defaultGoalKeyAssignMapping.TargetValue : request.IsWeight ? 0 : defaultGoalKeyAssignMapping.TargetValue;
                        defaultGoalKeyAssignMappings.Add(new DefaultGoalKeyAssignMapping
                        {
                            DefaultGoalKeyAssignMappingId = 0,

                            DefaultGoalObjectiveAssignMappingId =
                            defaultGoalObjectiveAssignMappings.FirstOrDefault(x => x.AssignId == defaultGoalKeyAssignMapping.AssignId) == null ? 0 :
                                  defaultGoalObjectiveAssignMappings.FirstOrDefault(x => x.AssignId == defaultGoalKeyAssignMapping.AssignId).DefaultGoalObjectiveAssignMappingId,
                            DefaultGoalKeyId = dbDefaultGoalKey.DefaultGoalKeyId,
                            Weight = weightKrEachValue,
                            StartValue = startKrEachValue,
                            TargetValue = targetEachKrValue,
                            CreatedOn = DateTime.UtcNow,
                            CreatedBy = loginUser.EmployeeId,
                            IsActive = true
                        });
                    }


                }

                if (request.IsTarget || request.IsWeight)
                {
                    await InsertDefaultGoalKeyAssignMapping(defaultGoalKeyAssignMappings);
                }
            }


            payload.Entity = true;
            return payload;
        }

        public CreateDefaultOkrRequest GetDefaultGoalObjectiveById(long defaultGoalObjectiveId)
        {
            CreateDefaultOkrRequest createDefaultOkrRequest = new CreateDefaultOkrRequest();

            createDefaultOkrRequest = _dapperService.GetCloneOKR(defaultGoalObjectiveId);
            return createDefaultOkrRequest;

        }
        #endregion

        #region "RePublishDefaultOkrs"
        public async Task<PayloadCustom<bool>> RePublishDefaultOkrs(RepublishRequest republishRequest, UserIdentity loginUser)
        {
            PayloadCustom<bool> payload = new PayloadCustom<bool>();
            List<DefaultGoalObjective> getallObjectiveToRepublish = new List<DefaultGoalObjective>();
            ///Call the SP to delete all other cycle OKR
            republishRequest.LoginUserId = loginUser.EmployeeId;
            _commonService.RepublishOkrs(republishRequest);

            ///// Logic to update all unpublished objective 
            ///
            if (republishRequest.DefaultGoalObjectiveId > 0)
                getallObjectiveToRepublish = _defaultGoalObjectiveRepo.GetQueryable().AsNoTracking().Where(x => x.IsActive &&
               x.TeamCycleDetailId == republishRequest.TeamCycleDetailId
               && x.Status == (int)EnumDefaultOkrStatus.UpdatedNotPublish && x.DefaultGoalObjectiveId == republishRequest.DefaultGoalObjectiveId).ToList();

            else
                getallObjectiveToRepublish = _defaultGoalObjectiveRepo.GetQueryable().AsNoTracking().Where(x => x.IsActive &&
           x.TeamCycleDetailId == republishRequest.TeamCycleDetailId
           && x.Status == (int)EnumDefaultOkrStatus.UpdatedNotPublish).ToList();


            await _dapperService.UpdateStatusAfterRepublish(republishRequest.DefaultGoalObjectiveId, loginUser.EmployeeId, republishRequest.TeamCycleDetailId);


            foreach (DefaultGoalObjective item in getallObjectiveToRepublish)
            {

                if (item.AssignType == (int)EnumDefaultOkrAssignType.Users)
                {
                    RepublishDefaultOkrRequest request = new RepublishDefaultOkrRequest
                    {
                        DefaultGoalObjectiveId = item.DefaultGoalObjectiveId,
                        LoginUserId = loginUser.EmployeeId,
                        AssignType = item.AssignType,
                        TeamCycleDetailId = item.TeamCycleDetailId,
                        IsAssignTypeChanged = item.IsAssignTypeChanged
                    };
                    _commonService.RepublishGoalsForUserType(request);
                }
                if (item.AssignType == (int)EnumDefaultOkrAssignType.AllEmployees)
                {
                    RepublishDefaultOkrRequest request = new RepublishDefaultOkrRequest
                    {
                        DefaultGoalObjectiveId = item.DefaultGoalObjectiveId,
                        LoginUserId = loginUser.EmployeeId,
                        AssignType = item.AssignType,
                        TeamCycleDetailId = item.TeamCycleDetailId,
                        IsAssignTypeChanged = item.IsAssignTypeChanged
                    };
                    _commonService.RepublishGoalsForAllEmployees(request);
                }
                if (item.AssignType == (int)EnumDefaultOkrAssignType.JobLevel)
                {
                    RepublishDefaultOkrRequest request = new RepublishDefaultOkrRequest
                    {
                        DefaultGoalObjectiveId = item.DefaultGoalObjectiveId,
                        LoginUserId = loginUser.EmployeeId,
                        AssignType = item.AssignType,
                        TeamCycleDetailId = item.TeamCycleDetailId,
                        IsAssignTypeChanged = item.IsAssignTypeChanged
                    };
                    _commonService.RepublishGoalsForJobLevel(request);
                }
                if (item.AssignType == (int)EnumDefaultOkrAssignType.Designation)
                {
                    RepublishDefaultOkrRequest request = new RepublishDefaultOkrRequest
                    {
                        DefaultGoalObjectiveId = item.DefaultGoalObjectiveId,
                        LoginUserId = loginUser.EmployeeId,
                        AssignType = item.AssignType,
                        TeamCycleDetailId = item.TeamCycleDetailId,
                        IsAssignTypeChanged = item.IsAssignTypeChanged
                    };
                    _commonService.RepublishGoalsForDesignation(request);
                }
            }

            payload.Entity = true;
            return payload;

        }

        #endregion

        public async Task<PayloadCustom<bool>> PublishDefaultOkrs(PublishOkrRequest request, UserIdentity loginUser)
        {
            PayloadCustom<bool> payload = new PayloadCustom<bool>();
            request.LoginUserId = loginUser.EmployeeId;
            await _dapperService.PublishDefaultOkrs(request);
            payload.Entity = true;
            return payload;
        }

        public async Task<PageResults<DefaultCopyResponse>> GetDefaultCopyOkr(DefaultCopyOkrRequest request)
        {
            PageResults<DefaultCopyResponse> response = new PageResults<DefaultCopyResponse>();
            List<DefaultGoalObjective> objectives;
            List<DefaultCopyGoalObjectiveResponse> defaultOkrResponse = new List<DefaultCopyGoalObjectiveResponse>();
            List<TeamCycleDetails> teamCycles = await _teamCycleDetailsRepo.GetQueryable().ToListAsync();
            List<Employees> employees = await _employeesRepo.GetQueryable().Where(x => x.IsActive).ToListAsync();
            List<Teams> teams = await _teamsRepo.GetQueryable().Where(x => x.IsActive).ToListAsync();
            List<CycleSymbols> cycleSymbols = await _cycleSymbolsRepo.GetQueryable().ToListAsync();
            List<DefaultGoalObjectiveAssignMapping> defaultGoalMapping = await _defaultGoalObjectiveAssignMappingRepo.GetQueryable().Where(x => x.IsActive).ToListAsync();
            if (!string.IsNullOrEmpty(request.Search))
                objectives = await (from go in _defaultGoalObjectiveRepo.GetQueryable()
                                    join tc in _teamCycleDetailsRepo.GetQueryable() on go.TeamCycleDetailId equals tc.TeamCycleDetailId
                                    where go.IsActive && go.Name.ToLower().Contains(request.Search.ToLower())
                                    select new DefaultGoalObjective
                                    {
                                        Name = go.Name,
                                        NatureTypeId = go.NatureTypeId,
                                        DefaultGoalObjectiveId = go.DefaultGoalObjectiveId,
                                        TeamCycleDetailId = go.TeamCycleDetailId,
                                        Status = go.Status,
                                        EndDate = go.EndDate,
                                        StartDate = go.StartDate,
                                        CreatedOn = go.CreatedOn,
                                        AssignType = go.AssignType
                                    }).OrderByDescending(x => x.CreatedOn).ToListAsync();
            else
                objectives = await _defaultGoalObjectiveRepo.GetQueryable()
                    .Where(x => x.IsActive && request.CycleId.Contains(x.TeamCycleDetailId))
                    .OrderByDescending(x => x.CreatedOn).ToListAsync();

            IEnumerable<long> objectivesId = objectives.Select(x => x.DefaultGoalObjectiveId);
            List<DefaultGoalKey> allkeyResults = await _defaultGoalKeyRepo.GetQueryable().Where(x => objectivesId.Contains(x.DefaultGoalObjectiveId) && x.IsActive).ToListAsync();

            foreach (DefaultGoalObjective obj in objectives)
            {
                List<DefaultCopyGoalKeyResponse> defaultKeyResponse = new List<DefaultCopyGoalKeyResponse>();
                List<DefaultGoalKey> keyResults = allkeyResults.Where(x => x.DefaultGoalObjectiveId == obj.DefaultGoalObjectiveId).ToList();
                foreach (DefaultGoalKey key in keyResults)
                {
                    defaultKeyResponse.Add(new DefaultCopyGoalKeyResponse
                    {
                        DefaultGoalKeyId = key.DefaultGoalKeyId,
                        Name = key.Name,
                        StartDate = key.StartDate,
                        EndDate = key.EndDate,
                        Status = key.Status,
                        DefaultGoalObjectiveId = key.DefaultGoalObjectiveId,
                    });
                }

                defaultOkrResponse.Add(new DefaultCopyGoalObjectiveResponse
                {
                    Name = obj.Name,
                    DefaultGoalObjectiveId = obj.DefaultGoalObjectiveId,
                    EndDate = obj.EndDate,
                    StartDate = obj.StartDate,
                    AssignType = obj.AssignType,
                    NatureTypeId = obj.NatureTypeId,
                    Status = obj.Status,
                    DefaultCopyGoalKeyResponses = defaultKeyResponse,
                    DueCycle = GetDueCycle(teamCycles, cycleSymbols, obj),
                    IsDraft = obj.Status == (int)EnumDefaultOkrStatus.Draft,
                    CycleOrdering = GetCycleOrdering(teamCycles, obj),
                    AssignCount = GetAssignCount(obj, defaultGoalMapping, employees),
                    TeamCycleDetailId = obj.TeamCycleDetailId

                });
            }
            if (!string.IsNullOrEmpty(request.Search))
            {
                request.PageIndex = request.PageIndex <= 0 ? 1 : request.PageIndex;
                int skipAmount = request.PageSize * (request.PageIndex - 1);
                int totalRecords = defaultOkrResponse.Count;
                int totalPages = totalRecords / request.PageSize;
                if (totalRecords % request.PageSize > 0)
                    totalPages++;
                List<DefaultCopyGoalObjectiveResponse> currentOkrsList = defaultOkrResponse.Where(x => x.CycleOrdering == 1).ToList();
                List<DefaultCopyGoalObjectiveResponse> pastOkrsList = defaultOkrResponse.Where(x => x.CycleOrdering == 2).OrderByDescending(x => x.TeamCycleDetailId).ToList();
                List<DefaultCopyGoalObjectiveResponse> futureOkrsList = defaultOkrResponse.Where(x => x.CycleOrdering == 3).OrderBy(x => x.TeamCycleDetailId).ToList();
                List<DefaultCopyGoalObjectiveResponse> filteredList = new List<DefaultCopyGoalObjectiveResponse>();
                filteredList.AddRange(currentOkrsList);
                filteredList.AddRange(pastOkrsList);
                filteredList.AddRange(futureOkrsList);
                filteredList = filteredList.Skip(skipAmount).Take(request.PageSize).ToList();
                response.PageIndex = request.PageIndex;
                response.PageSize = request.PageSize;
                response.TotalRecords = totalRecords;
                response.TotalPages = totalPages;
                response.Records = GetGroupByList(filteredList);
            }
            else
            {
                response.Records = GetGroupByList(defaultOkrResponse);
            }
            return response;

        }

        public async Task<List<DefaultCopyObjectiveRequest>> CreateCopyDefaultOkr(List<DefaultCopyObjectiveRequest> request, UserIdentity userIdentity)
        {
            List<DefaultCopyObjectiveRequest> defaultOkr = new List<DefaultCopyObjectiveRequest>();
            List<long> objectiveIdList = new List<long>();
            List<long> cycleId = request.Select(x => x.TeamCycleDetailId).ToList();
            List<TeamCycleDetails> cycleDetails = _teamCycleDetailsRepo.GetQueryable().Where(x => cycleId.Contains(x.TeamCycleDetailId)).ToList();
            foreach (DefaultCopyObjectiveRequest obj in request)
            {
                TeamCycleDetails cycle = cycleDetails.FirstOrDefault(x => x.TeamCycleDetailId == obj.TeamCycleDetailId);
                bool isCurrentCycle = cycle.CycleStartDate.Date <= DateTime.UtcNow.Date && cycle.CycleEndDate.Date >= DateTime.UtcNow.Date;
                DefaultGoalObjective defaultObjective = new DefaultGoalObjective
                {
                    Name = obj.Name,
                    NatureTypeId = obj.GoalNatureId,
                    AssignType = 0,
                    StartDate = isCurrentCycle ? DateTime.UtcNow.Date : cycle.CycleStartDate.Date,
                    EndDate = cycle.CycleEndDate.Date,
                    Status = (int)EnumDefaultOkrStatus.Draft,
                    IsActive = true,
                    CreatedBy = userIdentity.EmployeeId,
                    CreatedOn = DateTime.UtcNow,
                    TeamCycleDetailId = obj.TeamCycleDetailId
                };
                _defaultGoalObjectiveRepo.Add(defaultObjective);
                await UnitOfWorkAsync.SaveChangesAsync();

                foreach (DefaultCopyKeyResultsRequest key in obj.DefaultCopyKeyResults)
                {
                    DefaultGoalKey defaultKeyResult = new DefaultGoalKey
                    {
                        Name = key.Name,
                        DefaultGoalObjectiveId = defaultObjective.DefaultGoalObjectiveId,
                        StartDate = defaultObjective.StartDate,
                        EndDate = defaultObjective.EndDate,
                        MetricType = 0,
                        CurrencyId = 0,
                        IsAddContributorAllow = false,
                        Weight = Constants.DefaultWeightId,
                        StartValue = 0,
                        TargetValue = 0,
                        IsWeightSame = true,
                        IsActive = true,
                        IsTargetSame = true,
                        Status = (int)EnumDefaultOkrStatus.Draft,
                        CreatedBy = userIdentity.EmployeeId,
                        CreatedOn = DateTime.UtcNow,
                        ActionInUserSide = 0
                    };
                    _defaultGoalKeyRepo.Add(defaultKeyResult);
                }
                await UnitOfWorkAsync.SaveChangesAsync();
                defaultOkr.Add(obj);
                objectiveIdList.Add(defaultObjective.DefaultGoalObjectiveId);
            }
            return defaultOkr;
        }

        private string GetDueCycle(List<TeamCycleDetails> cycleDetails, List<CycleSymbols> cycleSymbols, DefaultGoalObjective obj)
        {
            TeamCycleDetails details = cycleDetails.FirstOrDefault(x => x.TeamCycleDetailId == obj.TeamCycleDetailId);
            string symbols = cycleSymbols.FirstOrDefault(x => x.CycleSymbolId == details.CycleSymbolId).SymbolName;
            return symbols + ", " + details.CycleYear;
        }

        private int GetCycleOrdering(List<TeamCycleDetails> cycleDetails, DefaultGoalObjective importOkr)
        {
            int result = 0;
            TeamCycleDetails details = cycleDetails.FirstOrDefault(x => x.TeamCycleDetailId == importOkr.TeamCycleDetailId);
            if (details.CycleStartDate.Date <= DateTime.UtcNow.Date && details.CycleEndDate.Date >= DateTime.UtcNow.Date)
                return 1;
            else if (details.CycleEndDate.Date > DateTime.UtcNow.Date)
                return 3;
            else if (details.CycleStartDate.Date < DateTime.UtcNow.Date)
                return 2;
            else return result;
        }

        private int GetAssignCount(DefaultGoalObjective obj, List<DefaultGoalObjectiveAssignMapping> defAssign, List<Employees> emp)
        {
            int assignCount = 0;
            if (obj.AssignType == (int)EnumDefaultOkrAssignType.AllEmployees)
                assignCount = emp.Count;
            else
                assignCount = defAssign.Count(x => x.DefaultGoalObjectiveId == obj.DefaultGoalObjectiveId);

            return assignCount;
        }

        private List<DefaultCopyResponse> GetGroupByList(List<DefaultCopyGoalObjectiveResponse> importOkrList)
        {
            List<DefaultCopyResponse> resp = new List<DefaultCopyResponse>();
            List<DefaultCopyGoalObjectiveResponse> distinctRecords = importOkrList.GroupBy(x => x.DueCycle).Select(x => x.FirstOrDefault()).ToList();
            foreach (DefaultCopyGoalObjectiveResponse item in distinctRecords)
            {
                DefaultCopyResponse import = new DefaultCopyResponse()
                {
                    DueCycle = item.DueCycle,
                    DefaultCopyGoalObjectiveResponses = importOkrList.Where(x => x.TeamCycleDetailId == item.TeamCycleDetailId).ToList()
                };
                resp.Add(import);
            }

            return resp;
        }

    }
}
