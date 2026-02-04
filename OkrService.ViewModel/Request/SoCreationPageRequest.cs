using System;
using System.Collections.Generic;

namespace OKRService.ViewModel.Request
{
    public class SoCreationPageRequest
    {
        public long SoDetailsId { get; set; }
        public int SoTimeframeId { get; set; }
        public DateTime TimeFrameStartDate { get; set; }
        public DateTime TimeFrameEndDate { get; set; }
        public string SoName { get; set; }
        public int Status { get; set; }
        public List<SoPerspectiveMappingRequest> SoPerspectiveMappingRequests { get; set; }
        public List<SoGoalMappingRequest> SoGoalMappingRequests { get; set; }

    }
    public class SoGoalMappingRequest
    {

        public int GoalTypeId { get; set; }
        public long GoalId { get; set; }
        public long EmployeeId { get; set; }
        public bool IsNewlyAdded { get; set; }
    }

    public class SoPerspectiveMappingRequest
    {
        public long PerspectiveTagId { get; set; }

    }
}
