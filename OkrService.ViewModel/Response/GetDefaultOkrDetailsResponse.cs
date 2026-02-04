using OKRService.Common;
using System;
using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class GetDefaultOkrDetailsResponse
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
        public List<DefaultGoalObjectiveAssignDetails> AssignIds { get; set; } = new List<DefaultGoalObjectiveAssignDetails>();
        public List<DefaultGoalKeyDetailResponse> DefaultGoalKeys { get; set; } = new List<DefaultGoalKeyDetailResponse>();
    }

    public class DefaultGoalKeyDetailResponse
    {
        public long DefaultGoalObjectiveId { get; set; }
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
        public string StatusName { get; set; }
        public DateTime? PublishedOn { get; set; }
        public List<DefaultGoalKeyAssignDetails> DefaultGoalKeyAssignMappings { get; set; } = new List<DefaultGoalKeyAssignDetails>();
    }

    public class DefaultGoalKeyAssignDetails
    {
        public long DefaultGoalKeyAssignMappingId { get; set; }
        public long DefaultGoalObjectiveAssignMappingId { get; set; }
        public long DefaultGoalKeyId { get; set; }
        public long AssignId { get; set; }
        public int Weight { get; set; }
        public decimal StartValue { get; set; }
        public decimal TargetValue { get; set; }
    }
}
