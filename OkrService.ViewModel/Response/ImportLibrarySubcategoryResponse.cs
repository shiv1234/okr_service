using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class ImportLibrarySubcategoryResponse
    {
        public long ImportLibrarySubCategoryId { get; set; }
        public string Name { get; set; }
        public int Sequence { get; set; }
        public List<ImportLibraryOkrResponse> ImportLibraryOkrResponse { get; set; } = new List<ImportLibraryOkrResponse>();
    }
}
