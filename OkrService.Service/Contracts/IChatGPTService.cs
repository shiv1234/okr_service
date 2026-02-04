using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OKRService.Service.Contracts
{
    public interface IChatGPTService
    {
        Task<List<ChatGPTUserResponse>> GetGptResponse(ChatGPTRequestModel chatGPTRequestModel, long libraryIndex, bool isNewRequest);
    }
}
