using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class TeamViewResponse
    {
        public decimal TeamAvgScore { get; set; }
        public int OkrCount { get; set; }
        public long TeamId { get; set; }
        public string TeamName { get; set; }
        public string TeamLogo { get; set; }
        public long? LeaderEmployeeId { get; set; }
        public string LeaderName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ImagePath { get; set; }
        public int TeamProgress { get; set; }
        public string ProgressCode { get; set; }
        public int KeyCount { get; set; }
        public long TeamEmployeeCount { get; set; }
        public string ColorCode { get; set; }
        public string BackGroundColorCode { get; set; }
        public List<TeamViewOkrKRResponse> MyGoalOkrResponses { get; set; } = new List<TeamViewOkrKRResponse>();
        public int AtRisk { get; set; }
        public int OnTrack { get; set; }
        public int Lagging { get; set; }
        public int NotStarted { get; set; }

    }
}
