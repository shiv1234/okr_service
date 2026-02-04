using System.ComponentModel.DataAnnotations;

namespace OKRService.EF
{

    public partial class ConfidenceMaster
    {
        [Key]
        public int ConfidenceId { get; set; }
        public int? ConfidenceValue { get; set; }
        [StringLength(50)]
        public string ConfidenceName { get; set; }
        public string Description { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsDefault { get; set; }
    }
}
