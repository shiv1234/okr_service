using System;

namespace OKRService.ViewModel.Response
{
    public class DeltaGoalKeyHistory
    {
        public long HistoryId { get; set; }
        public long GoalKeyId { get; set; }
        public DateTime CreatedOn { get; set; }
        public decimal Score { get; set; }
        public long CreatedBy { get; set; }
    }
}
