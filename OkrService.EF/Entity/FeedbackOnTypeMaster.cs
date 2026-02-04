using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OKRService.EF
{

    public partial class FeedbackOnTypeMaster
    {
        public FeedbackOnTypeMaster()
        {
            FeedbackDetail = new HashSet<FeedbackDetail>();
            FeedbackRequest = new HashSet<FeedbackRequest>();
        }

        [Key]
        public int FeedbackOnTypeId { get; set; }
        [Required]
        [StringLength(50)]
        public string Name { get; set; }
        [Required]
        public bool? IsActive { get; set; }

        [InverseProperty("FeedbackOnType")]
        public virtual ICollection<FeedbackDetail> FeedbackDetail { get; set; }
        [InverseProperty("FeedbackOnType")]
        public virtual ICollection<FeedbackRequest> FeedbackRequest { get; set; }
    }
}
