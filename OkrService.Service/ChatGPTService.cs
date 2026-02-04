using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using OKRService.EF;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace OKRService.Service
{

    public class ChatGPTService : BaseService, IChatGPTService
    {
        private readonly IServicesAggregator _IServicesAggregator;
        private readonly ISystemService _ISystemService;
        private readonly IRepositoryAsync<GptLibrary> _gptLibraryRepo;

        public ChatGPTService(IServicesAggregator servicesAggregateService, ILogger<ChatGPTService> _logger, ISystemService systemService) : base(servicesAggregateService, _logger)
        {
            _IServicesAggregator = servicesAggregateService;
            _ISystemService = systemService;
            _gptLibraryRepo = UnitOfWorkAsync.RepositoryAsync<GptLibrary>();
        }

        public async Task<List<ChatGPTUserResponse>> GetGptResponse(ChatGPTRequestModel chatGPTRequestModel, long libraryIndex, bool isNewRequest)
        {
            ChatGPTResponse chatGPTResponse = new ChatGPTResponse();
            List<ChatGPTUserResponse> chatGPTUserResponse = new List<ChatGPTUserResponse>();

            try
            {
                GptLibrary gptLibrary = await _gptLibraryRepo.FirstOrDefaultAsync(x => x.GptQuery == chatGPTRequestModel.prompt[0] && x.LibraryId > libraryIndex);
                if (gptLibrary != null && !isNewRequest)
                {
                    List<string> generatedResult = JsonConvert.DeserializeObject<List<string>>(gptLibrary.GptResponse);
                    chatGPTUserResponse.Add(new ChatGPTUserResponse { Text = generatedResult, Usage = new ChatGPTUsageResponse(), LibraryId = gptLibrary.LibraryId });
                }
                else
                {
                    HttpClient httpClient = _ISystemService.SystemHttpClient();
                    httpClient.BaseAddress = _ISystemService.SystemUri(_IServicesAggregator.Configuration.GetValue<string>("ChatGPT:API"));
                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + _IServicesAggregator.Configuration.GetValue<string>("ChatGPT:APIKey"));
                    if (chatGPTRequestModel.max_tokens <= 0)
                    {
                        chatGPTRequestModel.max_tokens = Convert.ToInt32(_IServicesAggregator.Configuration.GetValue<string>("ChatGPT:Max_Token"));
                    }
                    if (string.IsNullOrEmpty(chatGPTRequestModel.model))
                    {
                        chatGPTRequestModel.model = _IServicesAggregator.Configuration.GetValue<string>("ChatGPT:Model");
                    }
                    if (chatGPTRequestModel.temperature <= 0)
                    {
                        chatGPTRequestModel.temperature = Convert.ToDecimal(_IServicesAggregator.Configuration.GetValue<string>("ChatGPT:Temperature"));
                    }
                    HttpResponseMessage httpResponse = await httpClient.PostAsJsonAsync("v1/completions", chatGPTRequestModel);
                    if (httpResponse.IsSuccessStatusCode)
                    {
                        chatGPTResponse = JsonConvert.DeserializeObject<ChatGPTResponse>(await httpResponse.Content.ReadAsStringAsync());
                        if (chatGPTResponse.Choices?.Count > 0)
                        {
                            foreach (ChatGPTChoicesResponse choice in chatGPTResponse.Choices)
                            {
                                string[] response = choice.Text.Split("\n");
                                if (response.Count() > 0)
                                {

                                    List<string> textResult = response.Where(x => x.Length > 0).ToList();
                                    long libraryId = await CreateGptLibrary(chatGPTRequestModel.prompt[0], textResult);
                                    chatGPTUserResponse.Add(new ChatGPTUserResponse { Text = textResult, Usage = chatGPTResponse.Usage, LibraryId = libraryId });

                                }
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return chatGPTUserResponse;
        }

        private async Task<long> CreateGptLibrary(string gptQuery, List<string> gptResponse)
        {
            GptLibrary gptLibrary = new GptLibrary
            {
                GptQuery = gptQuery,
                GptResponse = JsonConvert.SerializeObject(gptResponse),
                CreatedOn = DateTime.UtcNow,
                IsActive = true
            };
            _gptLibraryRepo.Add(gptLibrary);
            await UnitOfWorkAsync.SaveChangesAsync();
            long libraryId = gptLibrary.LibraryId;
            return libraryId;
        }

    }
}

