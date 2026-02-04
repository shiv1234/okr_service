using System;


namespace OKRService.ViewModel.Request
{
    public class EditTimeFrameRequest
    {
        public int SoTimeframeId { get; set; }
        public DateTime TimeFrameStartDate { get; set; }
        public DateTime TimeFrameEndDate { get; set; }
    }
}
