
using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class PeopleViewData
    {
        public List<PeopleViewObjectiveData> Objectives { get; set; }
        public List<PeopleViewKeyResultData> KeyResults { get; set; }
        public CycleDashboardResponse Cycle { get; set; }
        public List<UserPeopleView> Users { get; set; }
        public List<PeopleViewTeamData> Teams { get; set; }
        public List<GoalKeyAuditMapResponse> Audits { get; set; }

    }
}
