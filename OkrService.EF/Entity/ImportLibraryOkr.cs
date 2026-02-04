using System;

namespace OKRService.EF
{
    public class ImportLibraryOkr
    {
        public long ImportLibraryOkrId { get; set; }
        public long ImportLibrarySubCategoryId { get; set; }
        public string OkrName { get; set; }
        public int Sequence { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedOn { get; set; }
        public long CreatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public long UpdatedBy { get; set; }
    }
}
