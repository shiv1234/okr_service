using System.Collections.Generic;

namespace OKRService.ViewModel.Request
{
    public class DefaultOkrListRequest
    {
        public long CycleId { get; set; }
        public string SearchText { get; set; }
        public List<int> Status { get; set; } = new List<int>();
        public List<int> DesignationAssignId { get; set; } = new List<int>();
        public List<int> JobLevelAssignId { get; set; } = new List<int>();
    }
}
