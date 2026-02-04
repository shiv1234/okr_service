using System;
using System.ComponentModel.DataAnnotations;

namespace OKRService.EF
{
    public partial class DefaultGoalObjectiveAssignMapping
    {
        [Key]
        public long DefaultGoalObjectiveAssignMappingId { get; set; }
        public long DefaultGoalObjectiveId { get; set; }
        public long? AssignId { get; set; }
        public bool IsActive { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}
