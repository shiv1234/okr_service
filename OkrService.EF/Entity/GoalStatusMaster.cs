using System.ComponentModel.DataAnnotations;

namespace OKRService.EF
{

    public partial class GoalStatusMaster
    {
        [Key]
        public int GoalStatusId { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        [StringLength(200)]
        public string Description { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsDefault { get; set; }
    }
}
