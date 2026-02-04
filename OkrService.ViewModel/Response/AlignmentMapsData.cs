
using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class AlignmentMapsData
    {
        public CycleDashboardResponse CycleMapResponse { get; set; }
        public List<FeedbackResponse> FeedbackMapResponse { get; set; }
        public List<TeamMapResponse> TeamMapResponse { get; set; }
        public List<GoalKeyAuditMapResponse> AuditMapResponse { get; set; }
        public List<GoalKeyHistoryMapResponse> HistoryMapResponse { get; set; }
        public List<NotificationOkrResponse> NotificationResponse { get; set; }
        public List<UserMapResponse> UserResponse { get; set; }
        public List<UnLockLogResponse> UnLockLogResponse { get; set; }
    }
}
