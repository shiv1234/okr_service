using System;
using System.ComponentModel.DataAnnotations;

namespace OKRService.EF
{
    public partial class DefaultGoalObjective
    {
        [Key]
        public long DefaultGoalObjectiveId { get; set; }
        public long TeamCycleDetailId { get; set; }
        public string Name { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int AssignType { get; set; }
        public int NatureTypeId { get; set; }
        public int Status { get; set; }
        public int ActionInUserSide { get; set; }
        public bool IsActive { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public long? PublishedBy { get; set; }
        public DateTime? PublishedOn { get; set; }
        public bool IsAssignTypeChanged { get; set; }
    }
}
