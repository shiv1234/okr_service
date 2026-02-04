using System;

namespace OKRService.ViewModel.Response
{
    public class GoalKeyDirectReport
    {
        public long GoalKeyId { get; set; }
        public long GoalObjectiveId { get; set; }
        public long EmployeeId { get; set; }
        public string KeyDescription { get; set; }
        public long ImportedId { get; set; }
        public DateTime DueDate { get; set; }
        public decimal Score { get; set; }
        public int Progress { get; set; }
        public long TeamId { get; set; }
        public DateTime CreatedOn { get; set; }

    }
}
