using System;

namespace OKRService.ViewModel.Response
{
    public class GoalObjectiveDirectReport
    {
        public long GoalObjectiveId { get; set; }
        public long EmployeeId { get; set; }
        public string ObjectiveName { get; set; }
        public long ImportedId { get; set; }
        public DateTime EndDate { get; set; }
        public int Progress { get; set; }
        public decimal Score { get; set; }

    }
}
