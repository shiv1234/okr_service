using System.ComponentModel.DataAnnotations;

namespace OKRService.EF
{

    public partial class AssignmentTypeMaster
    {
        [Key]
        public int AssignmentTypeId { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        [StringLength(200)]
        public string Description { get; set; }
        [Required]
        public bool? IsActive { get; set; }
        public bool? IsDefault { get; set; }
    }
}
