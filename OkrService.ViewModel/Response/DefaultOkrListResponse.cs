using OKRService.Common;
using System;
using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class DefaultOkrListResponse
    {
        public string UnpublishedMessage { get; set; }
        public List<DefaultGoalObjectiveResponse> DefaultGoalObjectiveResponse { get; set; } = new List<DefaultGoalObjectiveResponse>();
    }

    public class DefaultGoalObjectiveResponse
    {

        public long DefaultGoalObjectiveId { get; set; }
        public long TeamCycleDetailId { get; set; }
        public string Name { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public EnumDefaultOkrAssignType AssignType { get; set; }
        public string AssignTypeName { get; set; }
        public int NatureTypeId { get; set; }
        public EnumDefaultOkrStatus Status { get; set; }
        public string StatusName { get; set; }
        public DateTime? PublishedOn { get; set; }
        public List<DefaultGoalObjectiveAssignDetails> DefaultGoalObjectiveAssignDetails { get; set; } = new List<DefaultGoalObjectiveAssignDetails>();
        public List<DefaultGoalKeyResponse> DefaultGoalKeyResponse { get; set; } = new List<DefaultGoalKeyResponse>();
    }

    public class DefaultGoalObjectiveAssignDetails
    {
        public long DefaultGoalObjectiveAssignMappingId { get; set; }
        public long DefaultGoalObjectiveId { get; set; }
        public long AssignId { get; set; }
        public string Name { get; set; }
        public int UserCount { get; set; }
        public string ImagePath { get; set; }
        public string EmailId { get; set; }
        public bool IsActive { get; set; }
    }

    public class DefaultGoalKeyResponse
    {
        public long DefaultGoalObjectiveId { get; set; }
        public long DefaultGoalKeyId { get; set; }
        public string Name { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int Status { get; set; }
        public string StatusName { get; set; }
        public DateTime? PublishedOn { get; set; }
    }

}
