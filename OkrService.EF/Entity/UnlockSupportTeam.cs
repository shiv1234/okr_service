using System.ComponentModel.DataAnnotations;

namespace OKRService.EF
{

    public partial class UnlockSupportTeam
    {
        [Key]
        public long Id { get; set; }
        [Required]
        [StringLength(80)]
        public string EmailId { get; set; }
        [Required]
        [StringLength(100)]
        public string FullName { get; set; }
    }
}
