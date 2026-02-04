using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OKRService.EF
{

    public partial class CriteriaMaster
    {
        public CriteriaMaster()
        {
            CriteriaFeedbackMapping = new HashSet<CriteriaFeedbackMapping>();
        }

        [Key]
        public long CriteriaMasterId { get; set; }
        public int? CriteriaTypeId { get; set; }
        [StringLength(30)]
        public string CriteriaName { get; set; }
        public long? OrganisationId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? UpdatedOn { get; set; }
        public long? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }

        [ForeignKey(nameof(CriteriaTypeId))]
        [InverseProperty(nameof(CriteriaTypeMaster.CriteriaMaster))]
        public virtual CriteriaTypeMaster CriteriaType { get; set; }
        [InverseProperty("CriteriaMaster")]
        public virtual ICollection<CriteriaFeedbackMapping> CriteriaFeedbackMapping { get; set; }
    }
}
