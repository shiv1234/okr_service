using System.Collections.Generic;


namespace OKRService.ViewModel.Response
{
    public class AllOkrProgressOkrKRResponse
    {
        public long GoalObjectiveId { get; set; }

        public int Progress { get; set; }
        public decimal Score { get; set; }
        public int GoalStatusId { get; set; }

        public int KrStatusId { get; set; }
        public List<AllOkrDshboardProgressKeyResponse> MyGoalsDetails { get; set; }

    }
}
