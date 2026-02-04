using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class ImportLibraryOkrResponse
    {
        public long ImportLibraryOkrId { get; set; }
        public string OkrName { get; set; }
        public int Sequence { get; set; }
        public List<ImportLibrarykrResponse> ImportLibrarykrResponse { get; set; } = new List<ImportLibrarykrResponse>();
    }
}
