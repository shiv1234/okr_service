using System;

namespace OKRService.ViewModel.Response
{
    public class CycleDashboardResponse
    {
        public long TeamCycleDetailId { get; set; }
        public long CycleId { get; set; }
        public string SymbolName { get; set; }
        public DateTime CycleStartDate { get; set; }
        public DateTime CycleEndDate { get; set; }
        public int Cycleyear { get; set; }
        public int GracePeriod { get; set; }
        public int PlanningPeriod { get; set; }
    }
}
