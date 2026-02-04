using System;

namespace OKRService.ViewModel.Response
{
    public class CardGoalObjectiveResponse
    {
        public long GoalObjectiveId { get; set; }
        public int GoalStatusId { get; set; }
        public decimal Score { get; set; }
        public int Progress { get; set; }
        public long ImportedId { get; set; }
        public DateTime EndDate { get; set; }
    }
}
