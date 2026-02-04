using System.ComponentModel.DataAnnotations;

namespace OKRService.EF
{

    public partial class WeightMaster
    {
        [Key]
        public int WeightId { get; set; }
        [StringLength(50)]
        public string WeightValue { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsDefault { get; set; }
    }
}
