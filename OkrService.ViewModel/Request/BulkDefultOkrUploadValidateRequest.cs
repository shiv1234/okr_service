using Microsoft.AspNetCore.Http;

namespace OKRService.ViewModel.Request
{
    public class BulkDefultOkrUploadValidateRequest
    {
        public IFormFile FormFile { get; set; }

        public UserIdentity UserIdentity { get; set; }
    }
}
