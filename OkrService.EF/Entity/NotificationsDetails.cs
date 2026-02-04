using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OKRService.EF
{

    public partial class NotificationsDetails
    {
        [Key]
        public long NotificationsDetailsId { get; set; }
        public long? NotificationsBy { get; set; }
        public long? NotificationsTo { get; set; }
        [Column(TypeName = "text")]
        public string NotificationsMessage { get; set; }
        public int? ApplicationMasterId { get; set; }
        public bool? IsRead { get; set; } = false;
        public bool? IsDeleted { get; set; } = false;
        public long? NotificationTypeId { get; set; }
        public long? MessageTypeId { get; set; }
        [Column(TypeName = "text")]
        public string Url { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; } = DateTime.UtcNow;
        [Column(TypeName = "datetime")]
        public DateTime? UpdatedOn { get; set; }
        public int? NotificationOnTypeId { get; set; }
        public long? NotificationOnId { get; set; }
        public bool Actionable { get; set; }
    }
}
