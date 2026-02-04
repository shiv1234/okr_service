using System;
using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class CoachDashboardResponse
    {
        public List<AllOkrDashboardOkrKRResponse> MyGoalOkrResponses { get; set; } = new List<AllOkrDashboardOkrKRResponse>();
        public DateTime GoalSubmitDate { get; set; }
    }
}
