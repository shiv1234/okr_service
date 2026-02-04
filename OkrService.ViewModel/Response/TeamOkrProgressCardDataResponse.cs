using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class TeamOkrProgressCardDataResponse
    {

        public CycleDashboardResponse CycleDashboardResponse { get; set; }
        public TeamWithLeaderDetailsResponse TeamWithLeaderDetailsResponse { get; set; }
        public List<OkrStatusDetails> OkrStatusDetails { get; set; } = new List<OkrStatusDetails>();
        public ConstantResponse ConstantResponse { get; set; }
        public List<CardTeamProgressResponse> CardTeamProgressResponses { get; set; } = new List<CardTeamProgressResponse>();
        public List<CardGoalObjectiveResponse> CardGoalObjectiveResponse { get; set; } = new List<CardGoalObjectiveResponse>();
        public List<CardGoalKeyResponse> CardGoalKeyResponse { get; set; } = new List<CardGoalKeyResponse>();
    }
}
