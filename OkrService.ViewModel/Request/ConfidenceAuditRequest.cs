namespace OKRService.ViewModel.Request
{
    public class ConfidenceAuditRequest
    {
        public long GoalKeyId { get; set; }
        public long ImportedId { get; set; } = 0;
        public long EmployeeId { get; set; }
        public int ConfidenceId { get; set; }
        public int CycleId { get; set; }

    }
}
