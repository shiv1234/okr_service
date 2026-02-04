using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OKRService.EF
{

    public partial class GoalKeyHistory
    {
        [Key]
        public long HistoryId { get; set; }
        public long GoalKeyId { get; set; }
        [Column(TypeName = "decimal(38, 2)")]
        public decimal? CurrentValue { get; set; }
        [Column(TypeName = "decimal(38, 2)")]
        public decimal? ContributorValue { get; set; } = 0;
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Score { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime CreatedOn { get; set; }
        public long CreatedBy { get; set; }
        public int? Progress { get; set; }
    }
}
