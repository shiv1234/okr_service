using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OKRService.EF
{
    public partial class PerspectiveTag
    {
        [Key]
        public long PerspectiveTagId { get; set; }
        public string PerspectiveNameTag { get; set; }
        public bool IsActive { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime CreatedOn { get; set; }
        public long CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? UpdatedOn { get; set; }
        public long? UpdatedBy { get; set; }
        public bool IsDefault { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
