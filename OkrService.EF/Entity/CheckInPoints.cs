using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OKRService.EF
{
    public partial class CheckInPoints
    {
        [Key]
        public int CheckInPointsId { get; set; }
        [Required]
        [Column("CheckInPoints")]
        public string CheckInPoints1 { get; set; }
        public long CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime CreatedOn { get; set; }
        public long? UpdatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? UpdatedOn { get; set; }
        public bool IsActive { get; set; }
    }
}
