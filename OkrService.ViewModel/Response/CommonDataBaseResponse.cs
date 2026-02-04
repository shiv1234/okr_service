using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class CommonDataBaseResponse
    {
        public CycleDashboardResponse CycleDashboardResponse { get; set; }
        //public List<TeamDashboardResponse> TeamDashboardResponses { get; set; }        
        public List<UserDashboardResponse> UserDashboardResponses { get; set; }
        public List<UnLockLogResponse> UnLockLogResponse { get; set; }

    }
}
