using System;
using System.Collections.Generic;

namespace OKRService.ViewModel.Request
{
    public class CreateDefaultOkrRequest
    {
        public long DefaultGoalObjectiveId { get; set; }
        public long TeamCycleDetailId { get; set; }
        public string Name { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int AssignType { get; set; }
        public int NatureTypeId { get; set; }
        public int Status { get; set; }
        public bool IsUpdatedNotPublished { get; set; } = true;
        public List<DefaultGoalObjectiveAssignMappingRequest> AssignIds { get; set; } = new List<DefaultGoalObjectiveAssignMappingRequest>();
        public List<DefaultGoalKeyRequest> DefaultGoalKeys { get; set; } = new List<DefaultGoalKeyRequest>();

    }

    public class DefaultGoalObjectiveAssignMappingRequest
    {
        public long DefaultGoalObjectiveAssignMappingId { get; set; }
        public long DefaultGoalObjectiveId { get; set; }
        public long AssignId { get; set; }

    }


    public class DefaultGoalKeyRequest
    {

        public long DefaultGoalKeyId { get; set; }
        public long DefaultGoalObjectiveId { get; set; }
        public string Name { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int MetricType { get; set; }
        public int CurrencyId { get; set; }
        public bool IsAddContributorAllow { get; set; }
        public int Weight { get; set; }
        public decimal StartValue { get; set; }
        public decimal TargetValue { get; set; }
        public bool IsWeightSame { get; set; }
        public bool IsTargetSame { get; set; }
        public int Status { get; set; }
        public List<DefaultGoalKeyAssignMappingRequest> DefaultGoalKeyAssignMappings { get; set; } = new List<DefaultGoalKeyAssignMappingRequest>();

    }

    public class DefaultGoalKeyAssignMappingRequest
    {
        public long DefaultGoalKeyAssignMappingId { get; set; }
        public long AssignId { get; set; }
        public long DefaultGoalKeyId { get; set; }
        public long DefaultGoalObjectiveAssignMappingId { get; set; }
        public int Weight { get; set; }
        public decimal StartValue { get; set; }
        public decimal TargetValue { get; set; }

    }



}
