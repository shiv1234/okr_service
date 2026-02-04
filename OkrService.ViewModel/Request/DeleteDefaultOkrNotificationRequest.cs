

namespace OKRService.ViewModel.Request
{
    public class DeleteDefaultOkrNotificationRequest
    {
        public bool IsGoalObjective { get; set; }
        public long Id { get; set; }
        public long LoginUserId { get; set; }
    }
}
