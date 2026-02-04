using System.ComponentModel.DataAnnotations;

namespace OKRService.EF
{

    public partial class RequestMaster
    {
        [Key]
        public int RequestId { get; set; }
        [StringLength(250)]
        public string RequestName { get; set; }
        public bool? IsActive { get; set; }
    }
}
