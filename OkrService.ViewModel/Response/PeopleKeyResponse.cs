using System;
using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class PeopleKeyResponse
    {
        public long GoalKeyId { get; set; }
        public string KeyDescription { get; set; }
        public DateTime DueDate { get; set; }
        public decimal Score { get; set; }
        public int ImportedType { get; set; }
        public long ImportedId { get; set; }
        public int Progress { get; set; }
        public long Source { get; set; }
        public DateTime StartDate { get; set; }
        public int MetricId { get; set; }
        public int AssignmentTypeId { get; set; }
        public int CurrencyId { get; set; }
        public decimal CurrentValue { get; set; }
        public decimal TargetValue { get; set; }
        public int KrStatusId { get; set; }
        public string CurrencyCode { get; set; }
        public int GoalStatusId { get; set; }
        public decimal ContributorValue { get; set; }
        public decimal StartValue { get; set; }
        public DateTime KeyProgressTime { get; set; }
        public long TeamId { get; set; }
        public string TeamName { get; set; }
        public string ColorCode { get; set; }
        public string BackGroundColorCode { get; set; }
        public bool IsContributor { get; set; }
        public List<ContributorsResponse> Contributors { get; set; }
        public ParentTeamDetails ParentTeamDetail { get; set; }
        public int ConfidenceId { get; set; }
        public int WeightId { get; set; }
        public bool IsGroupTarget { get; set; }
        public decimal ActualValue { get; set; }
        public bool IsGroupTargetOn { get; set; }
        public string ProgressColorCode { get; set; }
        public decimal OwnStartValue { get; set; }
        public decimal OwnTargetValue { get; set; }
        public decimal MyScore { get; set; }
        public decimal OverallScore { get; set; }
        public decimal OverallScorePercentage { get; set; }
        public bool IsDefaultGoalKey { get; set; }
        public long DefaultGoalKeyId { get; set; }

    }
}
