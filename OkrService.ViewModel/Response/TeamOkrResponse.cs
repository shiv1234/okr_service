
using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class TeamOkrResponse
    {

        public decimal TeamAvgScore { get; set; }
        public int OkrCount { get; set; }
        public List<ProgressDetail> AtRisk { get; set; } = new List<ProgressDetail>();
        public List<ProgressDetail> Lagging { get; set; } = new List<ProgressDetail>();
        public List<ProgressDetail> OnTrack { get; set; } = new List<ProgressDetail>();
        public List<DashboardOkrKRResponse> MyGoalOkrResponses { get; set; } = new List<DashboardOkrKRResponse>();
        public decimal LastSevenDaysProgress { get; set; }
        public List<ContributorsLastSevenDaysProgressResponse> ContributorsLastSevenDaysProgress { get; set; } = new List<ContributorsLastSevenDaysProgressResponse>();
        public bool IsDeltaVisible { get; set; }
        public bool IsSoCreation { get; set; } = false;
    }
}
