using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class ChatGPTResponse
    {
        public string Id { get; set; }
        public string Object { get; set; }
        public string Created { get; set; }
        public string Model { get; set; }
        public List<ChatGPTChoicesResponse> Choices { get; set; }
        public ChatGPTUsageResponse Usage { get; set; }
    }

    public class ChatGPTChoicesResponse
    {
        public string Text { get; set; }
        public int Index { get; set; }
        //public string Logprobs { get; set; }
        //public string Finish_Reason { get; set; }
    }

    public class ChatGPTUsageResponse
    {
        public string Prompt_Tokens { get; set; }
        public string Completion_Tokens { get; set; }
        public string Total_Tokens { get; set; }
    }

    public class ChatGPTUserResponse
    {
        public List<string> Text { get; set; }
        public ChatGPTUsageResponse Usage { get; set; }
        public long LibraryId { get; set; }
    }
}
