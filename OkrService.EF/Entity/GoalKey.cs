using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OKRService.EF
{

    public partial class GoalKey
    {
        [Key]
        public long GoalKeyId { get; set; }
        public long GoalObjectiveId { get; set; }
        [Required]
        public string KeyDescription { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Score { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime DueDate { get; set; }
        public int? ImportedType { get; set; } = 2;
        public long? ImportedId { get; set; } = 0;
        public long CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public long? UpdatedBy { get; set; } = null;
        [Column(TypeName = "datetime")]
        public DateTime? UpdatedOn { get; set; } = null;

        [Required] public bool? IsActive { get; set; } = true;
        public int? Progress { get; set; }
        public long Source { get; set; }
        public long? EmployeeId { get; set; } = null;
        [Column(TypeName = "datetime")]
        public DateTime? StartDate { get; set; }
        public int? MetricId { get; set; }
        public int? AssignmentTypeId { get; set; }
        public int? CurrencyId { get; set; }
        [Column(TypeName = "decimal(38, 2)")]
        public decimal? CurrentValue { get; set; }
        [Column(TypeName = "decimal(38, 2)")]
        public decimal? TargetValue { get; set; }
        public int? KrStatusId { get; set; } = 2;
        public int? CycleId { get; set; }
        [StringLength(10)]
        public string CurrencyCode { get; set; }
        public int? GoalStatusId { get; set; } = 2;
        [Column(TypeName = "decimal(38, 2)")]
        public decimal? ContributorValue { get; set; } = 0;
        [Column(TypeName = "decimal(38, 2)")]
        public decimal? StartValue { get; set; }
        [Column(TypeName = "text")]
        public string KeyNotes { get; set; } = "";
        public long? TeamId { get; set; } = 0;
        public long? Owner { get; set; } = 0;
        public int ConfidenceId { get; set; } = 0;
        public int WeightId { get; set; } = 1;
        public decimal MyScore { get; set; }
        public bool IsScored { get; set; }
        public decimal OwnStartValue { get; set; }
        public decimal OwnTargetValue { get; set; }
        public bool IsGroupTarget { get; set; }
        public bool IsDefaultGoalKey { get; set; }
        public long DefaultGoalKeyId { get; set; }
    }
}
