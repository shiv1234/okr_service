namespace OKRService.ViewModel.Request
{
    public class PublishOkrRequest
    {
        public long TeamCycleDetailId { get; set; }
        public long ObjectiveId { get; set; }
        public long LoginUserId { get; set; } = 0;
    }
}
