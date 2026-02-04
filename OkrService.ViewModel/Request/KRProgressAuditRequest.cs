namespace OKRService.ViewModel.Request
{
    public class KRProgressAuditRequest
    {
        public long GoalKeyId { get; set; }
        public long ImportedId { get; set; } = 0;
        public long EmployeeId { get; set; }
        public decimal Score { get; set; }
        public decimal CurrentValue { get; set; }
        public decimal ContributorValue { get; set; }
        public decimal MyScore { get; set; }
        public int CycleId { get; set; }
    }
}
