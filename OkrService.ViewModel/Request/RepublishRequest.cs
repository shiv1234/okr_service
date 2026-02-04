namespace OKRService.ViewModel.Request
{
    public class RepublishRequest
    {
        public long TeamCycleDetailId { get; set; }
        public long LoginUserId { get; set; } = 0;
        public long DefaultGoalObjectiveId { get; set; } = 0;
    }
}
