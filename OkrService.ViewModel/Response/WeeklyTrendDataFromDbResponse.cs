using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class WeeklyTrendDataFromDbResponse
    {
        public List<WeeklyTrendContributorsResponse> WeeklyTrendContributorsResponses { get; set; }
        public WeeklyTrendDate WeeklyTrendDate { get; set; }
        public List<WeeklyTrendConfidenceAuditResponse> WeeklyTrendConfidenceAuditResponses { get; set; }
        public List<WeeklyTrendProgressAuditResponse> WeeklyTrendProgressAuditResponses { get; set; }
    }
}
