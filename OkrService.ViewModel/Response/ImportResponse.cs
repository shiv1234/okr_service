using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class ImportResponse
    {
        public string DueCycle { get; set; }
        public List<ImportOkrResponse> ImportOkrResponses { get; set; }
    }
}
