namespace OKRService.ViewModel.Response
{
    public class AllOkrProgressLandingResponse
    {
        public int OkrCount { get; set; }
        public int KeyCount { get; set; }
        public decimal AvgScore { get; set; }
        public int NotStarted { get; set; }
        public int AtRisk { get; set; }
        public int Lagging { get; set; }
        public int OnTrack { get; set; }
        public string ProgressCode { get; set; }
        public int NotSet { get; set; }
        public int Low { get; set; }
        public int Medium { get; set; }
        public int High { get; set; }

    }
}
