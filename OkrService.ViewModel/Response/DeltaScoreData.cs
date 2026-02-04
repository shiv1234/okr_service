
using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class DeltaScoreData
    {
        public List<DeltaObjectives> Objectives { get; set; }
        public List<DeltaKeyResults> KeyResults { get; set; }
        public CycleDashboardResponse Cycle { get; set; }
        public List<UserCommonResponse> Users { get; set; }
        public ConstantResponse Constant { get; set; }
        public List<DeltaGoalKeyHistory> Histories { get; set; }

    }
}
