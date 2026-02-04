using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OKRService.EF
{

    public partial class ApplicationMaster
    {
        [Key]
        public int ApplicationMasterId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? CreatedBy { get; set; }
        [StringLength(250)]
        public string AppName { get; set; }
        public bool? IsEnabled { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
