using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OKRService.EF
{

    public partial class TeamSettings
    {
        [Key]
        public long TeamSettingId { get; set; }
        public long TeamId { get; set; }
        public int CadenceDays { get; set; }
        public bool IsActive { get; set; }
        public long CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime CreatedOn { get; set; }
        public long? UpdatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? UpdatedOn { get; set; }
        public int? EmailPlanningPeriod { get; set; }
        public bool? IsEmailPlanningPeriod { get; set; }
        public int? EmailExecutionPeriod { get; set; }
        public bool? IsEmailExecutionPeriod { get; set; }
    }
}
