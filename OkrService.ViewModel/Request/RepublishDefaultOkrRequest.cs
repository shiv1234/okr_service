namespace OKRService.ViewModel.Request
{
    public class RepublishDefaultOkrRequest
    {
        public long DefaultGoalObjectiveId { get; set; }
        public long LoginUserId { get; set; }
        public int AssignType { get; set; }
        public long TeamCycleDetailId { get; set; }
        public bool IsAssignTypeChanged { get; set; }
    }
}
