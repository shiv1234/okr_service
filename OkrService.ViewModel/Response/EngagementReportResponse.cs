using System;
using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class EngagementReportResponse
    {
        public string EmailId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public long? EmployeeId { get; set; }
        public int? Objectives { get; set; }
        public int? KRs { get; set; }
        public int? OverallProgressScore { get; set; }
        public int? ObjectivesWithNoProgress { get; set; }
        public int? KrsWithNoProgress { get; set; }
        public int? ObjectivesAtRisks { get; set; }
        public int? ObjectivesLagging { get; set; }
        public int? ObjectivesOnTrack { get; set; }
        public int? KrsAtRisk { get; set; }
        public int? KrsLagging { get; set; }
        public int? EngagementScore { get; set; }
        public int? KrsOnTrack { get; set; }
        public int? ObjectivesVirtuallyLinked { get; set; }
        public int? ObjectivesNotLinked { get; set; }
        public DateTime? LastActivityDate { get; set; }
        public long? KRsProgressedInLast7Days { get; set; }
        public long? CheckInsSubmittedThisCycle { get; set; }
        public int? CheckInsSubmissionRate { get; set; }
        public int? FeedbackGivenThisCycle { get; set; }
        public int? FeedbackReceivedThisCycle { get; set; }
        public int? FeedbackRequestedThisCycle { get; set; }
        public int? RequestedThisCycle1On1s { get; set; }
        public int? ReceivedThisCycle1On1s { get; set; }
    }



    public class EngagementReport
    {
        public EngagementReport()
        {
            EngagementReports = new List<EngagementReportResponse>();
            Columns = new Dictionary<string, Tuple<string, bool>>();
        }

        public List<EngagementReportResponse> EngagementReports { get; set; }
        public Dictionary<string, Tuple<string, bool>> Columns { get; set; }
    }
}


