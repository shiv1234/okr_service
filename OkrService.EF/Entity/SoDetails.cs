using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OKRService.EF
{
    public partial class SoDetails
    {

        public SoDetails()
        {
            SoPerspectiveMapping = new HashSet<SoPerspectiveMapping>();
            SoGoalMapping = new HashSet<SoGoalMapping>();
        }
        [Key]
        public long SoDetailsId { get; set; }
        public int SoTimeframeId { get; set; }
        public string SoName { get; set; }
        public decimal Score { get; set; }
        public int Status { get; set; }
        public bool IsActive { get; set; }
        public long CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime CreatedOn { get; set; }
        public long? UpdatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? UpdatedOn { get; set; }
        public virtual ICollection<SoPerspectiveMapping> SoPerspectiveMapping { get; set; }
        public virtual ICollection<SoGoalMapping> SoGoalMapping { get; set; }


    }
}
