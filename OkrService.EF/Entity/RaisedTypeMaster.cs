using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OKRService.EF
{

    public partial class RaisedTypeMaster
    {
        public RaisedTypeMaster()
        {
            FeedbackRequest = new HashSet<FeedbackRequest>();
        }

        [Key]
        public int RaisedTypeId { get; set; }
        [Required]
        [StringLength(50)]
        public string Name { get; set; }
        [Required]
        public bool? IsActive { get; set; }

        [InverseProperty("RaisedType")]
        public virtual ICollection<FeedbackRequest> FeedbackRequest { get; set; }
    }
}
