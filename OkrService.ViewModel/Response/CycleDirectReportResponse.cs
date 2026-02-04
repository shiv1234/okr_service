using System;

namespace OKRService.ViewModel.Response
{
    public class CycleDirectReportResponse
    {
        public long TeamCycleDetailId { get; set; }
        public int CycleId { get; set; }
        public DateTime CycleStartDate { get; set; }
        public DateTime CycleEndDate { get; set; }
    }
}
