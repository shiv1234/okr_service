using Microsoft.Extensions.Logging;
using MoreLinq;
using Newtonsoft.Json;
using OKRService.Common;
using OKRService.EF;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace OKRService.Service
{
    public class RecommendationService : BaseService, IRecommendationService
    {
        protected ILogger<RecommendationService> logger { get; private set; }
        private ICommonService _commonService { get; set; }
        private IChatGPTService _chatGptService { get; set; }
        private readonly IRepositoryAsync<GptSearchAudit> _gptSearchAuditRepo;
        private readonly IRepositoryAsync<RecommendationObjectives> _recommendationObjectivesRepo;
        private readonly IRepositoryAsync<GptSearchKRAudit> _gptSearchKRAuditRepo;
        private readonly IRepositoryAsync<RecommendationKeyResult> _recommendationReyResultRepo;
        private readonly IRepositoryAsync<PrefixLibrary> _prefixLibraryRepo;

        public RecommendationService(IServicesAggregator servicesAggregateService, ILogger<RecommendationService> _logger
            , ICommonService commonService, IChatGPTService chatGPTService) : base(servicesAggregateService, _logger)
        {
            logger = _logger;
            _commonService = commonService;
            _chatGptService = chatGPTService;
            _gptSearchAuditRepo = UnitOfWorkAsync.RepositoryAsync<GptSearchAudit>();
            _recommendationObjectivesRepo = UnitOfWorkAsync.RepositoryAsync<RecommendationObjectives>();
            _gptSearchKRAuditRepo = UnitOfWorkAsync.RepositoryAsync<GptSearchKRAudit>();
            _recommendationReyResultRepo = UnitOfWorkAsync.RepositoryAsync<RecommendationKeyResult>();
            _prefixLibraryRepo = UnitOfWorkAsync.RepositoryAsync<PrefixLibrary>();
        }

        #region Public

        #region ObjectiveRecommandation
        public async Task<PayloadCustom<ObjectiveRecommendationResponse>> UserRecommandationObjective(OkrRecommendationRequest okrRecommendationRequest)
        {
            PayloadCustom<ObjectiveRecommendationResponse> objectiveRecommendationResponses = new PayloadCustom<ObjectiveRecommendationResponse>
            {
                Entity = new ObjectiveRecommendationResponse()
            };
            try
            {
                List<SectionData> sectionDatas = new List<SectionData>();
                ChatGPTRequestModel chatGPTRequestModel = new ChatGPTRequestModel();
                UserIdentity userIdentity = await _commonService.GetUserIdentity();
                string prompt = GeneratePrompt(okrRecommendationRequest);
                chatGPTRequestModel.prompt.Add(prompt);

                if (okrRecommendationRequest.RecommendationId != 0)
                {
                    RecommendationObjectives recommendationObjective = await _recommendationObjectivesRepo.FirstOrDefaultAsync(x => x.CreatedBy == userIdentity.EmployeeId && x.IsActive && x.RecommendationId == okrRecommendationRequest.RecommendationId);

                    sectionDatas = JsonConvert.DeserializeObject<List<SectionData>>(recommendationObjective.UserSection);
                    SectionData sectionData = sectionDatas.FirstOrDefault(x => x.GptQuery == prompt);
                    if (sectionData != null && !okrRecommendationRequest.IsUserGeneration)
                    {
                        int sectionIndex = sectionDatas.IndexOf(sectionData);

                        if (sectionData.ShowCount < 1)
                        {
                            OkrRecommendationInternalRequest okrRecommendationInternalRequest = new OkrRecommendationInternalRequest
                            {
                                SectionName = okrRecommendationRequest.SectionName,
                                ShowCount = sectionData.ShowCount + 1,
                                SectionIndex = sectionIndex,
                                LibraryIndex = sectionData.LibraryIndex
                            };
                            if (okrRecommendationRequest.IsUserGeneration)
                            {
                                ChatGPTUserResponse chatGPTUserResponse = new ChatGPTUserResponse { Usage = new ChatGPTUsageResponse() };
                                await CreateGptSerachAudit(okrRecommendationRequest, userIdentity, chatGPTUserResponse, prompt);
                            }
                            sectionDatas = await GenerateSectionDataList(okrRecommendationRequest, okrRecommendationInternalRequest, sectionDatas, sectionData, false);
                            await CreateUpdateRecommendationObjective(sectionDatas, userIdentity, false, recommendationObjective, okrRecommendationRequest);

                        }
                        else
                        {
                            List<ChatGPTUserResponse> chatGptResponse = await _chatGptService.GetGptResponse(chatGPTRequestModel, sectionData.LibraryIndex, false);
                            List<ObjectiveData> objectiveResponse = await GenerateObjectiveResponse(chatGptResponse[0]);
                            await CreateGptSerachAudit(okrRecommendationRequest, userIdentity, chatGptResponse[0], prompt);
                            OkrRecommendationInternalRequest okrRecommendationInternalRequest = new OkrRecommendationInternalRequest
                            {
                                SectionName = okrRecommendationRequest.SectionName,
                                GptQuery = prompt,
                                ShowCount = 1,
                                LibraryIndex = chatGptResponse[0].LibraryId,
                                ObjectiveDatas = objectiveResponse,
                                SectionIndex = sectionIndex,
                                IsDefaultSection = false
                            };
                            sectionDatas = await GenerateSectionDataList(okrRecommendationRequest, okrRecommendationInternalRequest, sectionDatas, sectionData, false);
                            await CreateUpdateRecommendationObjective(sectionDatas, userIdentity, false, recommendationObjective, okrRecommendationRequest);

                        }

                    }
                    else
                    {
                        List<ChatGPTUserResponse> chatGptResponse = await _chatGptService.GetGptResponse(chatGPTRequestModel, 0, true);
                        List<ObjectiveData> objectiveResponse = await GenerateObjectiveResponse(chatGptResponse[0]);
                        await CreateGptSerachAudit(okrRecommendationRequest, userIdentity, chatGptResponse[0], prompt);
                        OkrRecommendationInternalRequest okrRecommendationInternalRequest = new OkrRecommendationInternalRequest
                        {
                            SectionName = okrRecommendationRequest.SectionName,
                            GptQuery = prompt,
                            ShowCount = 1,
                            LibraryIndex = chatGptResponse[0].LibraryId,
                            ObjectiveDatas = objectiveResponse,
                            IsDefaultSection = false
                        };
                        sectionDatas = await GenerateSectionDataList(okrRecommendationRequest, okrRecommendationInternalRequest, sectionDatas, null, true);
                        await CreateUpdateRecommendationObjective(sectionDatas, userIdentity, false, recommendationObjective, okrRecommendationRequest);
                    }

                }
                else
                {
                    List<ChatGPTUserResponse> chatGptResponse = await _chatGptService.GetGptResponse(chatGPTRequestModel, 0, true);
                    List<ObjectiveData> objectiveResponse = await GenerateObjectiveResponse(chatGptResponse[0]);
                    await CreateGptSerachAudit(okrRecommendationRequest, userIdentity, chatGptResponse[0], prompt);
                    OkrRecommendationInternalRequest okrRecommendationInternalRequest = new OkrRecommendationInternalRequest
                    {
                        SectionName = okrRecommendationRequest.SectionName,
                        GptQuery = prompt,
                        ShowCount = 1,
                        LibraryIndex = chatGptResponse[0].LibraryId,
                        ObjectiveDatas = objectiveResponse,
                        IsDefaultSection = true
                    };
                    sectionDatas = await GenerateSectionDataList(okrRecommendationRequest, okrRecommendationInternalRequest, new List<SectionData>(), null, true);
                    await CreateUpdateRecommendationObjective(sectionDatas, userIdentity, true, null, okrRecommendationRequest);

                }
                if (sectionDatas != null && sectionDatas.Count > 0)
                {
                    objectiveRecommendationResponses.Entity.SectionDatas = sectionDatas;
                    objectiveRecommendationResponses.Entity.RecommendationId = okrRecommendationRequest.RecommendationId;
                    objectiveRecommendationResponses.IsSuccess = true;
                    objectiveRecommendationResponses.Status = (int)HttpStatusCode.OK;
                    objectiveRecommendationResponses.MessageList.Add("RecommendedObj", Constants.RecommendedObjMsg);
                }
                else
                {
                    objectiveRecommendationResponses.Entity.SectionDatas = sectionDatas;
                    objectiveRecommendationResponses.IsSuccess = false;
                    objectiveRecommendationResponses.Status = (int)HttpStatusCode.NoContent;
                    objectiveRecommendationResponses.MessageList.Add("RecommendedObj", Constants.RecommendedNoContent);
                }

            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
            }
            return objectiveRecommendationResponses;
        }

        public async Task<PayloadCustom<SectionData>> GenerateMoreOkr(GenerateMoreOkrRequest generateMoreOkrRequest)
        {
            PayloadCustom<SectionData> objectiveRecommendationResponses = new PayloadCustom<SectionData>
            {
                Entity = new SectionData()
            };
            try
            {
                ChatGPTRequestModel chatGPTRequestModel = new ChatGPTRequestModel();
                UserIdentity userIdentity = await _commonService.GetUserIdentity();

                RecommendationObjectives recommendationObjective = await _recommendationObjectivesRepo.FirstOrDefaultAsync(x => x.CreatedBy == userIdentity.EmployeeId && x.IsActive && x.RecommendationId == generateMoreOkrRequest.RecommendationId);
                List<SectionData> sectionDatas = JsonConvert.DeserializeObject<List<SectionData>>(recommendationObjective.UserSection);
                SectionData sectionData = sectionDatas.FirstOrDefault(x => x.SectionId == generateMoreOkrRequest.SectionId);

                chatGPTRequestModel.prompt.Add(sectionData.GptQuery);
                int sectionIndex = sectionDatas.IndexOf(sectionData);

                List<ChatGPTUserResponse> chatGptResponse = await _chatGptService.GetGptResponse(chatGPTRequestModel, sectionData.LibraryIndex, false);
                List<ObjectiveData> objectiveResponse = await GenerateObjectiveResponse(chatGptResponse[0]);

                GptSearchAudit gptSearchAudit = await _gptSearchAuditRepo.FirstOrDefaultAsync(x => x.IsActive && x.GptQuery == sectionData.GptQuery && x.CreatedBy == userIdentity.EmployeeId);
                OkrRecommendationRequest okrRecommendationRequest = new OkrRecommendationRequest
                {
                    SectionName = gptSearchAudit.SectionName,
                    Industry = gptSearchAudit.Industry,
                    Department = gptSearchAudit.Department,
                    Designation = gptSearchAudit.Designation,
                    UserInput = gptSearchAudit.UserInput,
                    SO = gptSearchAudit.SO
                };
                await CreateGptSerachAudit(okrRecommendationRequest, userIdentity, chatGptResponse[0], sectionData.GptQuery);

                sectionData.ShowCount = 1;
                sectionData.LibraryIndex = chatGptResponse[0].LibraryId;
                sectionData.Objectives.InsertRange(0, objectiveResponse);

                sectionDatas[sectionIndex] = sectionData;
                await CreateUpdateRecommendationObjective(sectionDatas, userIdentity, false, recommendationObjective, okrRecommendationRequest);

                if (sectionData != null)
                {
                    objectiveRecommendationResponses.Entity = sectionData;
                    objectiveRecommendationResponses.IsSuccess = true;
                    objectiveRecommendationResponses.Status = (int)HttpStatusCode.OK;
                    objectiveRecommendationResponses.MessageList.Add("GenerateMore", Constants.GenerateMoreMsg);

                }
                else
                {
                    objectiveRecommendationResponses.Entity = sectionData;
                    objectiveRecommendationResponses.IsSuccess = false;
                    objectiveRecommendationResponses.Status = (int)HttpStatusCode.NoContent;
                    objectiveRecommendationResponses.MessageList.Add("GenerateMore", Constants.RecommendedNoContent);

                }


            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
            }
            return objectiveRecommendationResponses;
        }

        #endregion

        #region KRRecommandation
        public async Task<PayloadCustom<KRRecommendationResponse>> UserRecommandationKeyResult(OkrRecommendationRequest okrRecommendationRequest)
        {
            PayloadCustom<KRRecommendationResponse> krRecommendationResponses = new PayloadCustom<KRRecommendationResponse>
            {
                Entity = new KRRecommendationResponse()
            };
            try
            {
                List<KRSectionData> sectionDatas = new List<KRSectionData>();
                ChatGPTRequestModel chatGPTRequestModel = new ChatGPTRequestModel();
                UserIdentity userIdentity = await _commonService.GetUserIdentity();
                string prompt = GenerateKrPrompt(okrRecommendationRequest);
                chatGPTRequestModel.prompt.Add(prompt);


                if (okrRecommendationRequest.RecommendationId != 0)
                {
                    RecommendationKeyResult recommendationKeyResult = await _recommendationReyResultRepo.FirstOrDefaultAsync(x => x.CreatedBy == userIdentity.EmployeeId && x.IsActive && x.RecommendationId == okrRecommendationRequest.RecommendationId);

                    sectionDatas = JsonConvert.DeserializeObject<List<KRSectionData>>(recommendationKeyResult.UserSection);
                    KRSectionData sectionData = sectionDatas.FirstOrDefault(x => x.GptQuery == prompt);
                    if (sectionData != null && !okrRecommendationRequest.IsUserGeneration)
                    {
                        int sectionIndex = sectionDatas.IndexOf(sectionData);

                        if (sectionData.ShowCount < 1)
                        {
                            OkrRecommendationInternalRequest okrRecommendationInternalRequest = new OkrRecommendationInternalRequest
                            {
                                SectionName = okrRecommendationRequest.SectionName,
                                ShowCount = sectionData.ShowCount + 1,
                                SectionIndex = sectionIndex,
                                LibraryIndex = sectionData.LibraryIndex
                            };
                            if (okrRecommendationRequest.IsUserGeneration)
                            {
                                ChatGPTUserResponse chatGPTUserResponse = new ChatGPTUserResponse { Usage = new ChatGPTUsageResponse() };
                                await CreateGptSerachKRAudit(okrRecommendationRequest, userIdentity, chatGPTUserResponse, prompt);
                            }
                            sectionDatas = await GenerateKRSectionDataList(okrRecommendationRequest, okrRecommendationInternalRequest, sectionDatas, sectionData, false);
                            await CreateUpdateRecommendationKeyResult(sectionDatas, userIdentity, false, recommendationKeyResult, okrRecommendationRequest);

                        }
                        else
                        {
                            List<ChatGPTUserResponse> chatGptResponse = await _chatGptService.GetGptResponse(chatGPTRequestModel, sectionData.LibraryIndex, false);
                            List<KeyResultData> krResponse = await GenerateKRResponse(chatGptResponse[0]);
                            await CreateGptSerachKRAudit(okrRecommendationRequest, userIdentity, chatGptResponse[0], prompt);
                            OkrRecommendationInternalRequest okrRecommendationInternalRequest = new OkrRecommendationInternalRequest
                            {
                                SectionName = okrRecommendationRequest.SectionName,
                                GptQuery = prompt,
                                ShowCount = 1,
                                LibraryIndex = chatGptResponse[0].LibraryId,
                                KeyResultDatas = krResponse,
                                SectionIndex = sectionIndex,
                                IsDefaultSection = false
                            };
                            sectionDatas = await GenerateKRSectionDataList(okrRecommendationRequest, okrRecommendationInternalRequest, sectionDatas, sectionData, false);
                            await CreateUpdateRecommendationKeyResult(sectionDatas, userIdentity, false, recommendationKeyResult, okrRecommendationRequest);

                        }

                    }
                    else
                    {
                        List<ChatGPTUserResponse> chatGptResponse = await _chatGptService.GetGptResponse(chatGPTRequestModel, 0, true);
                        List<KeyResultData> krResponse = await GenerateKRResponse(chatGptResponse[0]);
                        await CreateGptSerachKRAudit(okrRecommendationRequest, userIdentity, chatGptResponse[0], prompt);
                        OkrRecommendationInternalRequest okrRecommendationInternalRequest = new OkrRecommendationInternalRequest
                        {
                            SectionName = okrRecommendationRequest.SectionName,
                            GptQuery = prompt,
                            ShowCount = 1,
                            LibraryIndex = chatGptResponse[0].LibraryId,
                            KeyResultDatas = krResponse,
                            IsDefaultSection = false
                        };
                        sectionDatas = await GenerateKRSectionDataList(okrRecommendationRequest, okrRecommendationInternalRequest, sectionDatas, null, true);
                        await CreateUpdateRecommendationKeyResult(sectionDatas, userIdentity, false, recommendationKeyResult, okrRecommendationRequest);
                    }

                }
                else
                {
                    List<ChatGPTUserResponse> chatGptResponse = await _chatGptService.GetGptResponse(chatGPTRequestModel, 0, true);
                    List<KeyResultData> krResponse = await GenerateKRResponse(chatGptResponse[0]);
                    await CreateGptSerachKRAudit(okrRecommendationRequest, userIdentity, chatGptResponse[0], prompt);
                    OkrRecommendationInternalRequest okrRecommendationInternalRequest = new OkrRecommendationInternalRequest
                    {
                        SectionName = okrRecommendationRequest.SectionName,
                        GptQuery = prompt,
                        ShowCount = 1,
                        LibraryIndex = chatGptResponse[0].LibraryId,
                        KeyResultDatas = krResponse,
                        IsDefaultSection = true
                    };
                    sectionDatas = await GenerateKRSectionDataList(okrRecommendationRequest, okrRecommendationInternalRequest, new List<KRSectionData>(), null, true);
                    await CreateUpdateRecommendationKeyResult(sectionDatas, userIdentity, true, null, okrRecommendationRequest);

                }
                if (sectionDatas != null && sectionDatas.Count > 0)
                {
                    krRecommendationResponses.Entity.SectionDatas = sectionDatas;
                    krRecommendationResponses.Entity.RecommendationId = okrRecommendationRequest.RecommendationId;
                    krRecommendationResponses.IsSuccess = true;
                    krRecommendationResponses.Status = (int)HttpStatusCode.OK;
                    krRecommendationResponses.MessageList.Add("RecommendedKR", Constants.RecommendedKrMsg);

                }
                else
                {
                    krRecommendationResponses.Entity.SectionDatas = sectionDatas;
                    krRecommendationResponses.IsSuccess = false;
                    krRecommendationResponses.Status = (int)HttpStatusCode.NoContent;
                    krRecommendationResponses.MessageList.Add("RecommendedKR", Constants.RecommendedNoContent);

                }

            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
            }
            return krRecommendationResponses;
        }
        public async Task<PayloadCustom<KRSectionData>> GenerateMoreKr(GenerateMoreOkrRequest generateMoreOkrRequest)
        {
            PayloadCustom<KRSectionData> krSectionResponses = new PayloadCustom<KRSectionData>
            {
                Entity = new KRSectionData()
            };
            try
            {
                ChatGPTRequestModel chatGPTRequestModel = new ChatGPTRequestModel();
                UserIdentity userIdentity = await _commonService.GetUserIdentity();

                RecommendationKeyResult recommendationKeyResult = await _recommendationReyResultRepo.FirstOrDefaultAsync(x => x.CreatedBy == userIdentity.EmployeeId && x.IsActive && x.RecommendationId == generateMoreOkrRequest.RecommendationId);
                List<KRSectionData> sectionDatas = JsonConvert.DeserializeObject<List<KRSectionData>>(recommendationKeyResult.UserSection);
                KRSectionData sectionData = sectionDatas.FirstOrDefault(x => x.SectionId == generateMoreOkrRequest.SectionId);

                chatGPTRequestModel.prompt.Add(sectionData.GptQuery);
                int sectionIndex = sectionDatas.IndexOf(sectionData);

                List<ChatGPTUserResponse> chatGptResponse = await _chatGptService.GetGptResponse(chatGPTRequestModel, sectionData.LibraryIndex, false);
                List<KeyResultData> krResponse = await GenerateKRResponse(chatGptResponse[0]);

                GptSearchKRAudit gptSearchKRAudit = await _gptSearchKRAuditRepo.FirstOrDefaultAsync(x => x.IsActive && x.GptQuery == sectionData.GptQuery && x.CreatedBy == userIdentity.EmployeeId && x.ObjectiveId == generateMoreOkrRequest.ObjectiveId);
                OkrRecommendationRequest okrRecommendationRequest = new OkrRecommendationRequest
                {
                    SectionName = gptSearchKRAudit.SectionName,
                    Industry = gptSearchKRAudit.Industry,
                    Department = gptSearchKRAudit.Department,
                    Designation = gptSearchKRAudit.Designation,
                    UserInput = gptSearchKRAudit.UserInput,
                    Objective = gptSearchKRAudit.ObjectiveName,
                    ObjectiveId = gptSearchKRAudit.ObjectiveId,
                    SO = gptSearchKRAudit.SO
                };
                await CreateGptSerachKRAudit(okrRecommendationRequest, userIdentity, chatGptResponse[0], sectionData.GptQuery);

                sectionData.ShowCount = 1;
                sectionData.LibraryIndex = chatGptResponse[0].LibraryId;
                sectionData.KeyResults.InsertRange(0, krResponse);

                sectionDatas[sectionIndex] = sectionData;
                await CreateUpdateRecommendationKeyResult(sectionDatas, userIdentity, false, recommendationKeyResult, okrRecommendationRequest);

                if (sectionData != null)
                {
                    krSectionResponses.Entity = sectionData;
                    krSectionResponses.IsSuccess = true;
                    krSectionResponses.Status = (int)HttpStatusCode.OK;
                    krSectionResponses.MessageList.Add("GenerateMore", Constants.GenerateMoreMsg);

                }
                else
                {
                    krSectionResponses.Entity = sectionData;
                    krSectionResponses.IsSuccess = false;
                    krSectionResponses.Status = (int)HttpStatusCode.NoContent;
                    krSectionResponses.MessageList.Add("GenerateMore", Constants.RecommendedNoContent);

                }


            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
            }
            return krSectionResponses;
        }

        #endregion

        #endregion

        #region Private
        private Task<List<ObjectiveData>> GenerateObjectiveResponse(ChatGPTUserResponse chatGPTResponse)
        {
            List<ObjectiveData> objectiveResponses = new List<ObjectiveData>();
            List<string> objectivePrefixs = _prefixLibraryRepo.GetQueryable().Where(x => x.PrefixType == (int)PrefixType.Objective && x.IsActive).Select(y => y.Prefix).ToList();
            List<string> krPrefixs = _prefixLibraryRepo.GetQueryable().Where(x => x.PrefixType == (int)PrefixType.KR && x.IsActive).Select(y => y.Prefix).ToList();

            for (int i = 0; i < chatGPTResponse.Text.Count;)
            {
                string objPrefix = objectivePrefixs.FirstOrDefault(prefix => chatGPTResponse.Text[i].StartsWith(prefix));
                if (!string.IsNullOrEmpty(objPrefix))
                {
                    ObjectiveData objectiveResponse = new ObjectiveData
                    {
                        Objective = chatGPTResponse.Text[i].Replace(objPrefix, ""),
                        ObjectiveId = Guid.NewGuid()
                    };
                    i++;
                    for (int j = i; j < chatGPTResponse.Text.Count; j++)
                    {
                        i++;
                        objPrefix = objectivePrefixs.FirstOrDefault(prefix => chatGPTResponse.Text[j].StartsWith(prefix));
                        string krPrefix = krPrefixs.FirstOrDefault(prefix => chatGPTResponse.Text[j].StartsWith(prefix));
                        if (!string.IsNullOrEmpty(krPrefix) && !string.IsNullOrEmpty(chatGPTResponse.Text[j].Replace(krPrefix, "")))
                        {
                            KeyResultData krResponse = new KeyResultData
                            {
                                KeyResult = chatGPTResponse.Text[j].Replace(krPrefix, ""),
                                KrId = Guid.NewGuid()
                            };
                            objectiveResponse.KeyResults.Add(krResponse);
                        }
                        else if (!string.IsNullOrEmpty(objPrefix))
                        {
                            i--;
                            break;
                        }
                    }
                    objectiveResponses.Add(objectiveResponse);
                }

            }
            return Task.FromResult(objectiveResponses);
        }
        private Task<List<KeyResultData>> GenerateKRResponse(ChatGPTUserResponse chatGPTResponse)
        {
            List<KeyResultData> krResponses = new List<KeyResultData>();
            List<string> krPrefixs = _prefixLibraryRepo.GetQueryable().Where(x => x.PrefixType == (int)PrefixType.KR && x.IsActive).Select(y => y.Prefix).ToList();
            for (int i = 0; i < chatGPTResponse.Text.Count; i++)
            {
                string krPrefix = krPrefixs.FirstOrDefault(prefix => chatGPTResponse.Text[i].StartsWith(prefix));
                if (!string.IsNullOrEmpty(krPrefix))
                {
                    KeyResultData KRData = new KeyResultData
                    {
                        KeyResult = chatGPTResponse.Text[i].Replace(krPrefix, ""),
                        KrId = Guid.NewGuid()
                    };
                    krResponses.Add(KRData);
                }
                else
                {
                    KeyResultData KRData = new KeyResultData
                    {
                        KeyResult = chatGPTResponse.Text[i],
                        KrId = Guid.NewGuid()
                    };
                    krResponses.Add(KRData);
                }

            }
            return Task.FromResult(krResponses);
        }
        private async Task CreateGptSerachAudit(OkrRecommendationRequest okrRecommendationRequest, UserIdentity userIdentity, ChatGPTUserResponse chatGPTUserResponse, string prompt)
        {
            GptSearchAudit gptSearchAudit = new GptSearchAudit
            {
                SectionName = okrRecommendationRequest.SectionName,
                UserInput = okrRecommendationRequest.UserInput,
                Department = okrRecommendationRequest.Department,
                Designation = okrRecommendationRequest.Designation,
                Industry = okrRecommendationRequest.Industry,
                SO = okrRecommendationRequest.SO,
                CreatedBy = userIdentity.EmployeeId,
                CreatedOn = DateTime.UtcNow,
                IsActive = true,
                GptQuery = prompt,
                PromptTokens = Convert.ToInt32(chatGPTUserResponse.Usage.Prompt_Tokens),
                CompletionTokens = Convert.ToInt32(chatGPTUserResponse.Usage.Completion_Tokens)
            };
            _gptSearchAuditRepo.Add(gptSearchAudit);
            await UnitOfWorkAsync.SaveChangesAsync();
        }
        private async Task CreateGptSerachKRAudit(OkrRecommendationRequest okrRecommendationRequest, UserIdentity userIdentity, ChatGPTUserResponse chatGPTUserResponse, string prompt)
        {
            GptSearchKRAudit gptSearchKRAudit = new GptSearchKRAudit
            {
                SectionName = okrRecommendationRequest.SectionName,
                ObjectiveName = okrRecommendationRequest.Objective,
                ObjectiveId = okrRecommendationRequest.ObjectiveId,
                UserInput = okrRecommendationRequest.UserInput,
                Department = okrRecommendationRequest.Department,
                Designation = okrRecommendationRequest.Designation,
                Industry = okrRecommendationRequest.Industry,
                SO = okrRecommendationRequest.SO,
                CreatedBy = userIdentity.EmployeeId,
                CreatedOn = DateTime.UtcNow,
                IsActive = true,
                GptQuery = prompt,
                PromptTokens = Convert.ToInt32(chatGPTUserResponse.Usage.Prompt_Tokens),
                CompletionTokens = Convert.ToInt32(chatGPTUserResponse.Usage.Completion_Tokens)
            };
            _gptSearchKRAuditRepo.Add(gptSearchKRAudit);
            await UnitOfWorkAsync.SaveChangesAsync();
        }
        private string GeneratePrompt(OkrRecommendationRequest okrRecommendationRequest)
        {
            string prefix = Constants.ObjectivePrefix;
            string suffix = Constants.ObjectiveSuffix;

            if (okrRecommendationRequest.RecommendationType == 2)
            {
                prefix = Constants.KRPrefix;
                suffix = Constants.KRSuffix;
            }

            string userInput = string.Empty, industry = string.Empty, department = string.Empty, designation = string.Empty, so = string.Empty, objective = string.Empty;

            if (!string.IsNullOrEmpty(okrRecommendationRequest.UserInput))
            {
                userInput = " for keywords " + okrRecommendationRequest.UserInput;
            }
            if (!string.IsNullOrEmpty(okrRecommendationRequest.Industry))
            {
                industry = " in " + okrRecommendationRequest.Industry + " industry ";
            }
            if (!string.IsNullOrEmpty(okrRecommendationRequest.Designation))
            {
                designation = " for " + okrRecommendationRequest.Designation + " designation ";
            }
            if (!string.IsNullOrEmpty(okrRecommendationRequest.Department))
            {
                department = " from " + okrRecommendationRequest.Department + " department ";
            }
            if (!string.IsNullOrEmpty(okrRecommendationRequest.SO))
            {
                so = " , my future goal is " + okrRecommendationRequest.SO;
            }
            if (okrRecommendationRequest.RecommendationType == 2)
            {
                if (!string.IsNullOrEmpty(okrRecommendationRequest.Objective))
                {
                    objective = okrRecommendationRequest.Objective;
                }
            }

            static string f(string s)
            {
                return string.IsNullOrEmpty(s) ? string.Empty : string.Format("{0} ", s);
            }

            string gptQuery = string.Format("{0}{1}{2}{3}{4}{5}{6}{7}", f(prefix), f(objective), f(userInput), f(designation), f(department), f(industry), f(so), f(suffix)).Trim(',');

            return gptQuery;
        }
        private string GenerateKrPrompt(OkrRecommendationRequest okrRecommendationRequest)
        {
            string prefix = Constants.KRPrefix;
            string suffix = Constants.KRSuffix;

            string userInput = string.Empty, industry = string.Empty, department = string.Empty, designation = string.Empty, so = string.Empty, objective = string.Empty;

            if (!string.IsNullOrEmpty(okrRecommendationRequest.UserInput))
            {
                userInput = " my keywords  belongs to " + okrRecommendationRequest.UserInput;
            }
            if (!string.IsNullOrEmpty(okrRecommendationRequest.Industry))
            {
                industry = " in the " + okrRecommendationRequest.Industry + " industry ";
            }
            if (!string.IsNullOrEmpty(okrRecommendationRequest.Designation))
            {
                designation = " I am the " + okrRecommendationRequest.Designation;
            }
            if (!string.IsNullOrEmpty(okrRecommendationRequest.Department))
            {
                department = " from the " + okrRecommendationRequest.Department + " department ";
            }
            if (!string.IsNullOrEmpty(okrRecommendationRequest.SO))
            {
                so = " , and  my future goal is " + okrRecommendationRequest.SO;
            }
            if (!string.IsNullOrEmpty(okrRecommendationRequest.Objective))
            {
                objective = okrRecommendationRequest.Objective;
            }


            static string f(string s)
            {
                return string.IsNullOrEmpty(s) ? string.Empty : string.Format("{0} ", s);
            }

            string gptQuery = string.Format("{0}{1}{2}{3}{4}{5}{6}{7}", f(designation), f(department), f(industry), f(prefix), f(objective), f(userInput), f(so), f(suffix)).Trim(',');

            return gptQuery;
        }
        private async Task CreateUpdateRecommendationObjective(List<SectionData> sectionDatas, UserIdentity userIdentity, bool isCreate, RecommendationObjectives recommendationObjectives, OkrRecommendationRequest okrRecommendationRequest)
        {
            try
            {
                string userSection = JsonConvert.SerializeObject(sectionDatas);
                if (isCreate)
                {
                    recommendationObjectives = new RecommendationObjectives
                    {
                        UserSection = userSection,
                        CreatedBy = userIdentity.EmployeeId,
                        CreatedOn = DateTime.UtcNow,
                        IsActive = true
                    };
                    _recommendationObjectivesRepo.Add(recommendationObjectives);
                    await UnitOfWorkAsync.SaveChangesAsync();
                    okrRecommendationRequest.RecommendationId = recommendationObjectives.RecommendationId;

                }
                else
                {
                    recommendationObjectives.UserSection = userSection;
                    recommendationObjectives.UpdatedBy = userIdentity.EmployeeId;
                    recommendationObjectives.UpdatedOn = DateTime.UtcNow;
                    _recommendationObjectivesRepo.Update(recommendationObjectives);
                    await UnitOfWorkAsync.SaveChangesAsync();
                    okrRecommendationRequest.RecommendationId = recommendationObjectives.RecommendationId;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }
        private async Task CreateUpdateRecommendationKeyResult(List<KRSectionData> sectionDatas, UserIdentity userIdentity, bool isCreate, RecommendationKeyResult recommendationKeyResult, OkrRecommendationRequest okrRecommendationRequest)
        {
            try
            {
                string userSection = JsonConvert.SerializeObject(sectionDatas);
                if (isCreate)
                {
                    recommendationKeyResult = new RecommendationKeyResult
                    {
                        UserSection = userSection,
                        CreatedBy = userIdentity.EmployeeId,
                        CreatedOn = DateTime.UtcNow,
                        IsActive = true,
                        ObjectiveId = okrRecommendationRequest.ObjectiveId,
                        ObjectiveName = okrRecommendationRequest.Objective
                    };
                    _recommendationReyResultRepo.Add(recommendationKeyResult);
                    await UnitOfWorkAsync.SaveChangesAsync();
                    okrRecommendationRequest.RecommendationId = recommendationKeyResult.RecommendationId;
                }
                else
                {
                    recommendationKeyResult.UserSection = userSection;
                    recommendationKeyResult.UpdatedBy = userIdentity.EmployeeId;
                    recommendationKeyResult.UpdatedOn = DateTime.UtcNow;
                    _recommendationReyResultRepo.Update(recommendationKeyResult);
                    await UnitOfWorkAsync.SaveChangesAsync();
                    okrRecommendationRequest.RecommendationId = recommendationKeyResult.RecommendationId;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }
        private Task<List<SectionData>> GenerateSectionDataList(OkrRecommendationRequest okrRecommendationRequest, OkrRecommendationInternalRequest okrRecommendationInternalRequest, List<SectionData> sectionDatas, SectionData sectionData, bool isNewSection)
        {
            if (sectionData != null)
            {
                sectionData.ShowCount = okrRecommendationInternalRequest.ShowCount;
                sectionData.SectionName = okrRecommendationInternalRequest.SectionName;

                if (sectionData.LibraryIndex != okrRecommendationInternalRequest.LibraryIndex)
                {
                    sectionData.LibraryIndex = okrRecommendationInternalRequest.LibraryIndex;
                    sectionData.Objectives = okrRecommendationInternalRequest.ObjectiveDatas;
                    sectionData.OkrRecommendationRequest = okrRecommendationRequest;
                }
            }
            else
            {
                sectionData = new SectionData
                {
                    SectionId = Guid.NewGuid(),
                    SectionName = okrRecommendationInternalRequest.SectionName,
                    GptQuery = okrRecommendationInternalRequest.GptQuery,
                    Objectives = okrRecommendationInternalRequest.ObjectiveDatas,
                    IsActive = true,
                    ShowCount = okrRecommendationInternalRequest.ShowCount,
                    LibraryIndex = okrRecommendationInternalRequest.LibraryIndex,
                    IsDefaultSection = okrRecommendationInternalRequest.IsDefaultSection,
                    OkrRecommendationRequest = okrRecommendationRequest
                };
            }

            if (sectionDatas != null && sectionDatas.Count > 0)
            {
                if (!isNewSection)
                {
                    sectionDatas.RemoveAt(okrRecommendationInternalRequest.SectionIndex);
                }
                sectionDatas.Insert(0, sectionData);
            }
            else
            {
                sectionDatas.Add(sectionData);
            }
            return Task.FromResult(sectionDatas);
        }
        private Task<List<KRSectionData>> GenerateKRSectionDataList(OkrRecommendationRequest okrRecommendationRequest, OkrRecommendationInternalRequest okrRecommendationInternalRequest, List<KRSectionData> sectionDatas, KRSectionData sectionData, bool isNewSection)
        {
            if (sectionData != null)
            {
                sectionData.ShowCount = okrRecommendationInternalRequest.ShowCount;
                sectionData.SectionName = okrRecommendationInternalRequest.SectionName;

                if (sectionData.LibraryIndex != okrRecommendationInternalRequest.LibraryIndex)
                {
                    sectionData.LibraryIndex = okrRecommendationInternalRequest.LibraryIndex;
                    sectionData.KeyResults = okrRecommendationInternalRequest.KeyResultDatas;
                    sectionData.OkrRecommendationRequest = okrRecommendationRequest;
                }
            }
            else
            {
                sectionData = new KRSectionData
                {
                    SectionId = Guid.NewGuid(),
                    SectionName = okrRecommendationInternalRequest.SectionName,
                    GptQuery = okrRecommendationInternalRequest.GptQuery,
                    KeyResults = okrRecommendationInternalRequest.KeyResultDatas,
                    IsActive = true,
                    ShowCount = okrRecommendationInternalRequest.ShowCount,
                    LibraryIndex = okrRecommendationInternalRequest.LibraryIndex,
                    IsDefaultSection = okrRecommendationInternalRequest.IsDefaultSection,
                    OkrRecommendationRequest = okrRecommendationRequest
                };
            }

            if (sectionDatas != null && sectionDatas.Count > 0)
            {
                if (!isNewSection)
                {
                    sectionDatas.RemoveAt(okrRecommendationInternalRequest.SectionIndex);
                }
                sectionDatas.Insert(0, sectionData);
            }
            else
            {
                sectionDatas.Add(sectionData);
            }
            return Task.FromResult(sectionDatas);
        }


        #endregion

    }

}
