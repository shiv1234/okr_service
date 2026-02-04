using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class AllOkrDashboardCardDataResponse
    {
        public CycleDashboardResponse CycleDashboardResponse { get; set; }
        public List<ProgressRecordResponse> ProgressRecordResponse { get; set; }
        public List<CardGoalObjectiveResponse> CardGoalObjectiveResponse { get; set; }
        public List<CardGoalKeyResponse> CardGoalKeyResponse { get; set; }
        public ConstantResponse ConstantResponse { get; set; }
        public List<CardEmployeeProgressResponse> CardEmployeeProgressResponse { get; set; }

    }
}
