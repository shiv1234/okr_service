using System.Collections.Generic;

namespace OKRService.ViewModel.Request
{
    public class SignalrRequestModel
    {
        public List<long> BroadcastValue { get; set; }
        public string BroadcastTopic { get; set; }
        public long? EmployeeId { get; set; }
    }
}
