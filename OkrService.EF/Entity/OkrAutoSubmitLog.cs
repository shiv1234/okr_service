using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace OKRService.EF
{

    [Table("okrAutoSubmitLog")]
    public partial class OkrAutoSubmitLog
    {
        public long Id { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime LastTransaction { get; set; }
    }
}
