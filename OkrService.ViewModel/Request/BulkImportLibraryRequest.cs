using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OKRService.ViewModel.Request
{
    public class BulkImportLibraryRequest
    {
        public string Category { get; set; }
        public string SubCategory { get; set; }
        public string Okr { get; set; }
        public string Kr { get; set; }
    }
}
