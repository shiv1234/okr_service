using System;

namespace OKRService.ViewModel.Request
{
    public class SoLinkedRequest
    {
        public long EmployeeId { get; set; }
        public DateTime SoStartDate { get; set; }
        public DateTime SoEndDate { get; set; }
        public int CycleId { get; set; }
    }
}
