using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OKRService.EF
{

    public partial class StatusMaster
    {
        public StatusMaster()
        {
            FeedbackRequest = new HashSet<FeedbackRequest>();
        }

        [Key]
        public int StatusId { get; set; }
        [Required]
        [StringLength(50)]
        public string Name { get; set; }
        [Required]
        public bool? IsActive { get; set; }

        [InverseProperty("StatusNavigation")]
        public virtual ICollection<FeedbackRequest> FeedbackRequest { get; set; }
    }
}
