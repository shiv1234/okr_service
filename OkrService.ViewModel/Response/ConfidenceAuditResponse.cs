using System;

namespace OKRService.ViewModel.Response
{
    public class ConfidenceAuditResponse
    {
        public long ConfidenceAuditId { get; set; }
        public long GoalKeyId { get; set; }
        public long ImportedId { get; set; }
        public long EmployeeId { get; set; }
        public int ConfidenceId { get; set; }
        public int ContributorAverage { get; set; }
        public DateTime UpdatedOn { get; set; }
        public long UpdatedBy { get; set; }
        public int CycleId { get; set; }
    }
}
