using System;

namespace OKRService.ViewModel.Response
{
    public class AuditReportResponse
    {
        public DateTime Date { get; set; }
        public int MyProgress { get; set; }
        public int AverageProgress { get; set; }
        public int MyConfidenceId { get; set; }
        public int MyConfidence { get; set; }
        public int AverageConfidenceId { get; set; }
        public int AverageConfidence { get; set; }

    }
}
