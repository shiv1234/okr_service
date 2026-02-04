using System;
using System.ComponentModel.DataAnnotations;


namespace OKRService.EF
{
    public partial class RecognitionAudit
    {
        [Key]
        public long RecognitionAuditId { get; set; }
        public long GoalKeyId { get; set; }
        public long OriginalGoalKeyId { get; set; }
        public long SourceId { get; set; }
        public long EmployeeId { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsActive { get; set; }
    }
}
