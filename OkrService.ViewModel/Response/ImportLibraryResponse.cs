using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class ImportLibraryResponse
    {
        public List<ImportLibraryCategoryResponse> ImportLibraryCategoryResponse { get; set; } = new List<ImportLibraryCategoryResponse>();
    }
}
