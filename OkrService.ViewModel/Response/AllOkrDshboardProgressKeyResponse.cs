namespace OKRService.ViewModel.Response
{
    public class AllOkrDshboardProgressKeyResponse
    {
        public long GoalKeyId { get; set; }
        public int Progress { get; set; }
        public decimal Score { get; set; }
        public int KrStatusId { get; set; }
        public int GoalStatusId { get; set; }
    }
}
