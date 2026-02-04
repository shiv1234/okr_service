using System;


namespace OKRService.ViewModel.Request
{
    public class AddObjRequest
    {
        public string ObjectiveName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int ObjectiveCycleId { get; set; }
        public int Year { get; set; }

    }
}
