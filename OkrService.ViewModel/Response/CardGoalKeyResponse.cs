using System;

namespace OKRService.ViewModel.Response
{
    public class CardGoalKeyResponse
    {
        public long GoalObjectiveId { get; set; }
        public long GoalKeyId { get; set; }
        public int GoalStatusId { get; set; }
        public int KrStatusId { get; set; }
        public decimal Score { get; set; }
        public long ImportedId { get; set; }
        public DateTime DueDate { get; set; }
    }
}
