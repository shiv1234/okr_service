using System.Collections.Generic;

namespace OKRService.ViewModel.Request
{
    public class DefaultCopyObjectiveRequest
    {
        public string Name { get; set; }
        public long TeamCycleDetailId { get; set; }
        public int GoalNatureId { get; set; }
        public List<DefaultCopyKeyResultsRequest> DefaultCopyKeyResults { get; set; } = new List<DefaultCopyKeyResultsRequest>();
    }
}
