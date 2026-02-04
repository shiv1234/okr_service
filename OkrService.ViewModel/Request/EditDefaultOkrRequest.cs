using System;
using System.Collections.Generic;

namespace OKRService.ViewModel.Request
{

    public class EditDefaultOkrRequest
    {
        public bool IsEdit { get; set; }
        public long DefaultGoalObjectiveId { get; set; }
        public long TeamCycleDetailId { get; set; }
        public string Name { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int AssignType { get; set; }
        public int NatureTypeId { get; set; }
        public int Status { get; set; }
        public List<EditDefaultGoalObjectiveAssignMappingRequest> AssignIds { get; set; } = new List<EditDefaultGoalObjectiveAssignMappingRequest>();
        public List<EditDefaultGoalKeyRequest> DefaultGoalKeys { get; set; } = new List<EditDefaultGoalKeyRequest>();

    }

    public class EditDefaultGoalObjectiveAssignMappingRequest
    {
        public long DefaultGoalObjectiveAssignMappingId { get; set; }
        public long AssignId { get; set; }
        public bool IsEdit { get; set; }

    }


    public class EditDefaultGoalKeyRequest
    {
        public bool IsEdit { get; set; }
        public long DefaultGoalKeyId { get; set; }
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
        public List<EditDefaultGoalKeyAssignMappingRequest> DefaultGoalKeyAssignMappings { get; set; } = new List<EditDefaultGoalKeyAssignMappingRequest>();

    }

    public class EditDefaultGoalKeyAssignMappingRequest
    {
        public bool IsEdit { get; set; }
        public long DefaultGoalKeyAssignMappingId { get; set; }
        public long AssignId { get; set; }
        public long DefaultGoalKeyId { get; set; }
        public long DefaultGoalObjectiveAssignMappingId { get; set; }
        public int Weight { get; set; }
        public decimal StartValue { get; set; }
        public decimal TargetValue { get; set; }

    }
}
