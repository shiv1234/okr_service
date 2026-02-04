using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class WeeklyTrendResponse
    {
        public List<AuditReportResponse> AuditReportDetails { get; set; }
        public List<WeeklyTrendContributorsResponse> WeeklyTrendContributors { get; set; }
    }
}
