using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OKRService.EF
{

    public partial class ErrorLog
    {
        [Key]
        public long LogId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime CreatedOn { get; set; }
        [Required]
        [StringLength(100)]
        public string PageName { get; set; }
        [Required]
        [StringLength(100)]
        public string FunctionName { get; set; }
        [Required]
        [StringLength(100)]
        public string ApplicationName { get; set; }
        [Required]
        public string ErrorDetail { get; set; }
    }
}
