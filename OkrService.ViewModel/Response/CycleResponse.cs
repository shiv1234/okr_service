using System;

namespace OKRService.ViewModel.Response
{
    public class CycleResponse
    {
        public long TeamCycleDetailId { get; set; }
        public DateTime CycleStartDate { get; set; }
        public DateTime CycleEndDate { get; set; }

        public long CycleId { get; set; }
        public string CycleName { get; set; }
        public string CycleType { get; set; }

    }
}
