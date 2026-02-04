using System.ComponentModel.DataAnnotations;

namespace OKRService.EF
{

    public partial class OkrNatureMaster
    {
        [Key]
        public int OkrNatureId { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        [StringLength(500)]
        public string Description { get; set; }
        public bool? IsActive { get; set; }
    }
}
