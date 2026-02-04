using System.ComponentModel.DataAnnotations;

namespace OKRService.EF
{

    public partial class GuidedTour
    {
        public long Id { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
    }
}
