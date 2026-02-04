using System;

namespace OKRService.ViewModel.Request
{
    public class AddKrRequest
    {
        public string ObjectiveName { get; set; }
        public string KrName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime DueDate { get; set; }
        public long ObjectiveId { get; set; }
        public int CycleId { get; set; }
        public int Year { get; set; }
    }
}
