using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OKRService.EF
{

    public partial class ColorCodes
    {
        [Key]
        public int ColorCodeId { get; set; }
        [StringLength(100)]
        public string ColorCode { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? CreatedBy { get; set; }
        [Column("isActive")]
        public bool? IsActive { get; set; }
        [StringLength(100)]
        public string BackGroundColorCode { get; set; }
    }
}
