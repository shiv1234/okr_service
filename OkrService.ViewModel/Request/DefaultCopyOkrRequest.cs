using System.Collections.Generic;

namespace OKRService.ViewModel.Request
{
    public class DefaultCopyOkrRequest
    {
        public List<long> CycleId { get; set; }
        public string Search { get; set; }
        public int PageSize { get; set; }
        public int PageIndex { get; set; }
    }
}
