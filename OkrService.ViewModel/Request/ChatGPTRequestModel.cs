using System.Collections.Generic;

namespace OKRService.ViewModel.Request
{
    public class ChatGPTRequestModel
    {
        public List<string> prompt { get; set; } = new List<string>();
        public string model { get; set; }
        public decimal temperature { get; set; }
        public int max_tokens { get; set; }
        //[DefaultValue(1)]
        //public decimal top_p { get; set; }
        //[DefaultValue(null)]
        //public string stop { get; set; }

        //[DefaultValue(false)]
        //public bool echo { get; set; }

        //[DefaultValue(false)]
        //public string user { get; set; } = "";
    }
}
