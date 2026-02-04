using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class DefaultGoalObjectiveData
    {
        public string UnpublishedMessage { get; set; }
        public List<DefaultGoalObjectiveResponse> DefaultGoalObjectiveResponse { get; set; } = new List<DefaultGoalObjectiveResponse>();
        public List<DefaultGoalObjectiveAssignDetails> DefaultGoalObjectiveAssignDetails { get; set; } = new List<DefaultGoalObjectiveAssignDetails>();
        public List<DefaultGoalKeyResponse> DefaultGoalKeyResponse { get; set; } = new List<DefaultGoalKeyResponse>();
        public List<DefaultGoalKeyDetailResponse> DefaultGoalKeyDetailResponse { get; set; } = new List<DefaultGoalKeyDetailResponse>();
        public List<DefaultGoalKeyAssignDetails> DefaultGoalKeyAssignDetails { get; set; } = new List<DefaultGoalKeyAssignDetails>();
    }
}
