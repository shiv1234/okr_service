using System.ComponentModel.DataAnnotations;

namespace OKRService.EF
{

    public partial class MessageMaster
    {
        [Key]
        public int MessageMasterId { get; set; }
        [StringLength(1000)]
        public string MessageDesc { get; set; }
        public bool? IsActive { get; set; }
    }
}
