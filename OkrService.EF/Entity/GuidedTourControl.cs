using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace OKRService.EF
{

    public partial class GuidedTourControl
    {
        public int Id { get; set; }
        [Column("employeeId")]
        public long? EmployeeId { get; set; }
        public int? Count { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? UpdatedBy { get; set; }
        [Column("updatedOn", TypeName = "datetime")]
        public DateTime? UpdatedOn { get; set; }
        [Column("isActive")]
        public bool? IsActive { get; set; }
    }
}
