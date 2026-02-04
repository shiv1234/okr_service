using System;
namespace OKRService.EF
{
    public class ImportLibrarySubCategory
    {
        public long ImportLibrarySubCategoryId { get; set; }
        public long ImportLibraryCategoryId { get; set; }
        public string Name { get; set; }
        public int Sequence { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedOn { get; set; }
        public long CreatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public long UpdatedBy { get; set; }
    }
}
