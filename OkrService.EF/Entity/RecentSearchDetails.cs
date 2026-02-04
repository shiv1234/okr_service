using System;
using System.ComponentModel.DataAnnotations;


namespace OKRService.EF
{
    public partial class RecentSearchDetails
    {
        [Key]
        public long RecentSearchDetailsId { get; set; }
        public string SearchText { get; set; }
        public int SearchType { get; set; }
        public long SearchId { get; set; }
        public int ModuleId { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsActive { get; set; }
    }
}
