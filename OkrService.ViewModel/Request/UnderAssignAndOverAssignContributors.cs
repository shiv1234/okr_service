namespace OKRService.ViewModel.Request
{
    public class UnderAssignAndOverAssignContributors
    {
        public long EmployeeId { get; set; }
        public bool IsOwner { get; set; }
        public decimal StartValue { get; set; }
        public decimal TargetValue { get; set; }

    }
}
