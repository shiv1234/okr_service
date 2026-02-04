using System;
namespace OKRService.EF
{
    public class ImportLibraryKr
    {
        public long ImportLibraryKrId { get; set; }
        public long ImportLibraryOkrId { get; set; }
        public string krName { get; set; }
        public int Sequence { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedOn { get; set; }
        public long CreatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public long UpdatedBy { get; set; }
    }
}
