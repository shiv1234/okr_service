using System.ComponentModel.DataAnnotations;

namespace OKRService.EF
{

    public partial class CycleSymbols
    {
        [Key]
        public int CycleSymbolId { get; set; }
        public long CycleId { get; set; }
        [Required]
        [StringLength(20)]
        public string SymbolName { get; set; }
        [StringLength(50)]
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }
}
