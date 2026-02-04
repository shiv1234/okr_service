using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OKRService.ViewModel.Request
{
    public class BulkUploadImportRequest
    {
        public IFormFile FormFile { get; set; }

        public long loginUserId { get; set; }
    }
}
