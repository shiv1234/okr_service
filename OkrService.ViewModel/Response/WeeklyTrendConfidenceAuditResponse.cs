using System;

namespace OKRService.ViewModel.Response
{
    public class WeeklyTrendConfidenceAuditResponse
    {
        public DateTime UpdatedOn { get; set; }
        public int MyConfidenceId { get; set; }
        public string MyConfidence { get; set; }
        public int AverageConfidenceId { get; set; }
        public string AverageConfidence { get; set; }


    }
}
