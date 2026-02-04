using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OKRService.EF
{

    public partial class CriteriaTypeMaster
    {
        public CriteriaTypeMaster()
        {
            CriteriaMaster = new HashSet<CriteriaMaster>();
        }

        [Key]
        public int CriteriaTypeId { get; set; }
        [StringLength(50)]
        public string CriteriaTypeName { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? UpdatedOn { get; set; }
        public long? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }

        [InverseProperty("CriteriaType")]
        public virtual ICollection<CriteriaMaster> CriteriaMaster { get; set; }
    }
}
