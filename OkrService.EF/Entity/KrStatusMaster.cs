using System.ComponentModel.DataAnnotations;

namespace OKRService.EF
{

    public partial class KrStatusMaster
    {
        [Key]
        public int KrStatusId { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        [StringLength(200)]
        public string Description { get; set; }
        public bool? IsActive { get; set; } = true;
        public bool? IsDefault { get; set; }
    }
}
