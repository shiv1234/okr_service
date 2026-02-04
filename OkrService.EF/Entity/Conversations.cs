using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OKRService.EF
{

    public partial class Conversations
    {
        [Key]
        public long ConversationId { get; set; }
        [Required]
        public string Description { get; set; }
        public int Type { get; set; }
        public int GoalTypeId { get; set; }
        public long GoalId { get; set; }
        public long GoalSourceId { get; set; }
        public bool IsActive { get; set; }
        public long CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime CreatedOn { get; set; }
        public long? UpdatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? UpdatedOn { get; set; }
    }
}
