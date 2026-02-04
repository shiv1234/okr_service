namespace OKRService.ViewModel.Request
{
    public class UpdateNotificationUrlRequest
    {
        public long NotificationsDetailsId { get; set; }
        public string Url { get; set; }
    }
}
