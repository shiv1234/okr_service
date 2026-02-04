using System;
using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class ArchiveDashboardResponse
    {
        public DateTime GoalSubmitDate { get; set; }
        public List<ArchiveDashboardOkrKRResponse> MyGoalOkrResponses { get; set; } = new List<ArchiveDashboardOkrKRResponse>();
    }
}
