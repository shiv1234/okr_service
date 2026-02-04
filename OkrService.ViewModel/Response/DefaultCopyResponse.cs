using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class DefaultCopyResponse
    {
        public string DueCycle { get; set; }
        public List<DefaultCopyGoalObjectiveResponse> DefaultCopyGoalObjectiveResponses { get; set; } = new List<DefaultCopyGoalObjectiveResponse>();
    }
}
