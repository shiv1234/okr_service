using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class AllOkrProgressResponse
    {

        public int OkrCount { get; set; }
        public int KeyCount { get; set; }
        public decimal AvgScore { get; set; }
        public decimal DeltaProgress { get; set; } = 0;
        public string ProgressCode { get; set; }
        public List<AllOkrDashboardProgressDetail> NotStarted { get; set; } = new List<AllOkrDashboardProgressDetail>();
        public List<AllOkrDashboardProgressDetail> AtRisk { get; set; } = new List<AllOkrDashboardProgressDetail>();
        public List<AllOkrDashboardProgressDetail> Lagging { get; set; } = new List<AllOkrDashboardProgressDetail>();
        public List<AllOkrDashboardProgressDetail> OnTrack { get; set; } = new List<AllOkrDashboardProgressDetail>();
        public int ContributorsCount { get; set; }
        public bool IsDeltaVisible { get; set; } = false;


    }
}
