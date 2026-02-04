using System.ComponentModel.DataAnnotations;

namespace OKRService.EF
{

    public partial class DirectReporteesFilter
    {
        public int Id { get; set; }
        [StringLength(50)]
        public string StatusName { get; set; }
        [StringLength(200)]
        public string Description { get; set; }
        [StringLength(50)]
        public string Code { get; set; }
        [StringLength(100)]
        public string Color { get; set; }
        public bool? IsActive { get; set; }
    }
}
