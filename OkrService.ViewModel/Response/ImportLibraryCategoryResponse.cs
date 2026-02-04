using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class ImportLibraryCategoryResponse
    {
        public long ImportLibraryCategoryId { get; set; }
        public string Name { get; set; }
        public int Sequence { get; set; }
        public List<ImportLibrarySubcategoryResponse> ImportLibrarySubcategoryResponse { get; set; } = new List<ImportLibrarySubcategoryResponse>();
    }
}
