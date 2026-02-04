namespace OKRService.ViewModel.Response
{
    public class DirectReportsTeamResponse
    {
        public long TeamId { get; set; }
        public string TeamName { get; set; }
        public decimal TeamScore { get; set; }
        public int TeamProgress { get; set; }
        public string ProgressCode { get; set; }
        public string ColorCode { get; set; }
        public string BackGroundColorCode { get; set; }
    }
}
