using System.Collections.Generic;

namespace OKRService.ViewModel.Request
{
    public class NotificationKrRequest
    {
        public long EmployeeId { get; set; }
        public List<long> KrIds { get; set; }
    }
}
