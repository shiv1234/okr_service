namespace OKRService.ViewModel.Response
{
    public class TeamDirectReport
    {
        public long GoalObjectiveId { get; set; }
        public long EmployeeId { get; set; }
        public long TeamId { get; set; }
        public long Owner { get; set; }
        public decimal Score { get; set; }

    }
}