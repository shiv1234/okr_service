using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OKRService.EF
{
    public partial class SoGoalMapping
    {

        [Key]
        public long SoGoalMappingId { get; set; }
        public long SoDetailsId { get; set; }
        public long GoalId { get; set; }
        public int GoalTypeId { get; set; }
        public bool IsActive { get; set; }
        public long CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime CreatedOn { get; set; }
        public long? UpdatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? UpdatedOn { get; set; }
        public long EmployeeId { get; set; }

    }
}
