using System;
using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class AllOkrDashboardResponse
    {
        public string WelcomeMessage { get; set; }
        public bool IsLocked { get; set; }
        public bool IsScoreLocked { get; set; }
        public List<AllOkrDashboardOkrKRResponse> MyGoalOkrResponses { get; set; } = new List<AllOkrDashboardOkrKRResponse>();
        public bool IsDeltaVisible { get; set; }
        public bool IsFirstTimeUser { get; set; } = false;
        public DateTime GoalSubmitDate { get; set; }
        public bool IsTeamLeader { get; set; } = false;
        public bool IsSoCreation { get; set; } = false;


    }
}
