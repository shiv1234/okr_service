
using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class DirectReportData
    {
        public CycleDirectReportResponse CycleResponse { get; set; }
        public List<DirectReportsDetails> DirectReportedUser { get; set; }
        public List<GoalObjectiveDirectReport> GoalObjectivesResponse { get; set; }
        public List<GoalKeyDirectReport> GoalKeyResponse { get; set; }
        public List<TeamDirectReport> TeamResponse { get; set; }
        public List<OkrStatusMasterDirectReport> OkrStatusResponse { get; set; }
        public ConstantResponse Constant { get; set; }
        public List<DeltaGoalKeyHistory> Histories { get; set; }


    }
}
