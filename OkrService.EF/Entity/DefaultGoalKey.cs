using System;
using System.ComponentModel.DataAnnotations;

namespace OKRService.EF
{
    public partial class DefaultGoalKey
    {
        [Key]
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
        public bool IsActive { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public long? PublishedBy { get; set; }
        public DateTime? PublishedOn { get; set; }
        public int ActionInUserSide { get; set; }
    }
}
