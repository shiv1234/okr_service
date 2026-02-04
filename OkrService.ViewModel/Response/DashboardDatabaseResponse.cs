using OKRService.EF;
using System.Collections.Generic;


namespace OKRService.ViewModel.Response
{
    public class DashboardDatabaseResponse
    {
        public CycleDashboardResponse CycleDashboardResponse { get; set; }
        public List<TeamDashboardResponse> TeamDashboardResponses { get; set; }
        public List<GoalKeyAuditDashboardResponse> goalKeyAuditDashboardResponses { get; set; }
        public List<GoalKeyHistoryDashboardResponse> goalKeyHistoryDashboardResponses { get; set; }
        public List<UserDashboardResponse> UserDashboardResponses { get; set; }
        public List<TaskDashboardResponse> TaskDashboardResponses { get; set; }
        public List<NoteDashboardResponse> NoteDashboardResponses { get; set; }
        public List<UnLockLogResponse> UnLockLogResponse { get; set; }
        public List<GoalSequenceResponse> GoalSequenceResponses { get; set; }
        public List<MessageMasterResponse> MessageMasterResponses { get; set; }
        public ConstantResponse ConstantResponse { get; set; }
        public ConstantResponse ConfidenceAlertDaysResponse { get; set; }
        public List<KrStatusMessageResponse> KrStatusMessageResponse { get; set; }
        public List<ConversationDashboardResponse> ConversationDashboardResponse { get; set; }
        public List<ConfidenceAuditResponse> ConfidenceAuditResponse { get; set; }
        public List<GoalKeyResponse> GoalKeys { get; set; }
        public List<GoalObjective> LinkObjectives { get; set; }
        public List<GoalObjective> GoalObjectives { get; set; }
        public List<SoGoalMappingResponse> SoGoalMappings { get; set; }

    }
}
