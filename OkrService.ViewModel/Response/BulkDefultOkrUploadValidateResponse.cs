using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class BulkDefultOkrUploadValidateResponse : BulkDefultOkrUploadResponse
    {
        public string SheetName { get; set; }
        public List<KeyValuePair<string, string>> BulkErrors { get; set; }
    }


}
