namespace OKRService.ViewModel.Request
{
    public class CloneDefaultOkrRequest
    {
        public long DefaultGoalObjectiveId { get; set; }
        public bool IsAssigned { get; set; }
        public bool IsWeight { get; set; }
        public bool IsTarget { get; set; }
    }
}
