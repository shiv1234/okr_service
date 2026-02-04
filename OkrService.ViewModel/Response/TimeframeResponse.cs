using System;

namespace OKRService.ViewModel.Response
{
    public class TimeframeResponse
    {
        public int SoTimeframeId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Status { get; set; }
        public bool IsSelectedTimeFrame { get; set; }
    }
    public class SoTimeframeResponse : TimeframeResponse
    {
        public DateTime SoCreatedOn { get; set; }

    }
}
