using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class TeamOkrProgressCardResponse
    {
        public long TeamId { get; set; }
        public string TeamName { get; set; }
        public string TeamLogo { get; set; }
        public long? LeaderEmployeeId { get; set; }
        public string LeaderName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ImagePath { get; set; }
        public decimal TeamAvgScore { get; set; }
        public int TeamProgress { get; set; }
        public string ProgressCode { get; set; }
        public int OkrCount { get; set; }
        public int KeyCount { get; set; }
        public long TeamEmployeeCount { get; set; }
        public List<ProgressDetail> NotStarted { get; set; } = new List<ProgressDetail>();
        public List<ProgressDetail> AtRisk { get; set; } = new List<ProgressDetail>();
        public List<ProgressDetail> Lagging { get; set; } = new List<ProgressDetail>();
        public List<ProgressDetail> OnTrack { get; set; } = new List<ProgressDetail>();
        public string ColorCode { get; set; }
        public string BackGroundColorCode { get; set; }
        public decimal LastSevenDaysProgress { get; set; }
        public decimal DeltaProgress { get; set; } = 0;
        public bool IsDeltaVisible { get; set; } = false;
    }
    public class TeamProgressGoalScore
    {
        public decimal Score { get; set; }
    }
}
