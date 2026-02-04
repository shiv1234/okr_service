using System.ComponentModel.DataAnnotations;

namespace OKRService.EF
{

    public partial class MetricDataMaster
    {
        public int DataId { get; set; }
        public int MetricId { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        [StringLength(200)]
        public string Description { get; set; }
        public bool IsActive { get; set; }
        [StringLength(1)]
        public string Symbol { get; set; }
        public bool? IsDefault { get; set; }
    }
}
