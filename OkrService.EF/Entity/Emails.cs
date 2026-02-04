using System.ComponentModel.DataAnnotations;

namespace OKRService.EF
{

    public partial class Emails
    {
        [Key]
        public long Id { get; set; }
        [Required]
        [StringLength(60)]
        public string EmailAddress { get; set; }
        [StringLength(100)]
        public string FullName { get; set; }
    }
}
