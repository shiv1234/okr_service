using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class ObjectiveDetailsResponse
    {
        public long GoalObjectiveId { get; set; }
        public string ObjectiveName { get; set; }
        public int Progress { get; set; }
        public decimal Score { get; set; }
        public List<KrDetailsResponse> KeyDetails { get; set; } = new List<KrDetailsResponse>();
    }

    public class KrDetailsResponse
    {
        public long GoalKeyId { get; set; }
        public string KeyDescription { get; set; }
        public int Progress { get; set; }
        public decimal Score { get; set; }
    }
}
