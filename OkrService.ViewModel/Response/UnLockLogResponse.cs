using System;

namespace OKRService.ViewModel.Response
{
    public class UnLockLogResponse
    {
        public int Status { get; set; }
        public DateTime LockedOn { get; set; }
        public DateTime LockedTill { get; set; }
    }
}
