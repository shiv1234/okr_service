using System;
using System.ComponentModel.DataAnnotations;

namespace OKRService.EF
{
    public partial class DefaultGoalKeyAssignMapping
    {
        [Key]
        public long DefaultGoalKeyAssignMappingId { get; set; }
        public long DefaultGoalKeyId { get; set; }
        public long DefaultGoalObjectiveAssignMappingId { get; set; }
        public int Weight { get; set; }
        public decimal StartValue { get; set; }
        public decimal TargetValue { get; set; }
        public bool IsActive { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}
