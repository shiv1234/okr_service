using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OKRService.EF
{
    public partial class SoSettings
    {
        [Key]
        public long SoSettingId { get; set; }
        public long SoCreatorEmployeeId { get; set; }
        public int ProgressVisibilityTypeId { get; set; }
        public int NotesVisibilityTypeId { get; set; }
        public int SoVisibilityTypeId { get; set; }
        public int CalculationTechnique { get; set; }
        public bool IsSoFeatureAvailable { get; set; }
        public bool IsActive { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime CreatedOn { get; set; }
        public long CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? UpdatedOn { get; set; }
        public long? UpdatedBy { get; set; }

    }
}
