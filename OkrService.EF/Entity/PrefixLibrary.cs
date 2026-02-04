using System.ComponentModel.DataAnnotations;
namespace OKRService.EF
{

    public partial class PrefixLibrary
    {
        [Key]
        public int PrefixId { get; set; }
        public int PrefixType { get; set; }
        public string Prefix { get; set; }
        public bool IsActive { get; set; }
    }
}
