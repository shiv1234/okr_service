using System;

namespace OKRService.ViewModel.Response
{
    public class DeltaObjectives
    {
        public long GoalObjectiveId { get; set; }
        public long EmployeeId { get; set; }
        public decimal Score { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}
