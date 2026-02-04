using System;
using System.Collections.Generic;


namespace OKRService.ViewModel.Request
{
    public class SoUpdateRequest
    {
        public long SoDetailsId { get; set; }
        public int SoTimeframeId { get; set; }
        public string SoName { get; set; }
        public int Status { get; set; }
        public decimal Score { get; set; }
        public DateTime TimeFrameStartDate { get; set; }
        public DateTime TimeFrameEndDate { get; set; }
        public List<SoGoalMappingRequest> SoGoalMappingRequests { get; set; }
        public List<SoPerspectiveMappingRequest> SoPerspectiveMappingRequests { get; set; }

    }

}
