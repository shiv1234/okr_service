using System;

namespace OKRService.ViewModel.Response
{
    public class WeeklyTrendProgressAuditResponse
    {
        public DateTime UpdatedOn { get; set; }
        public string Score { get; set; }
        public string ContributorAverage { get; set; }
    }
}
