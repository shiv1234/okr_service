using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OKRService.EF
{

    public partial class MessageType
    {
        [Key]
        public long MessageTypeId { get; set; }
        [StringLength(250)]
        public string Message { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        [Column("isdeleted")]
        public int? Isdeleted { get; set; }
    }
}
