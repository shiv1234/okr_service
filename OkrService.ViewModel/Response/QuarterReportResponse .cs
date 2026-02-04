using System;

namespace OKRService.ViewModel.Response
{
    public class QuarterReportResponse
    {
        public string EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmailId { get; set; }
        public string ReportingToFirstName { get; set; }
        public string ReportingToLastName { get; set; }
        public string ObjectiveName { get; set; }
        public decimal ObjectiveScore { get; set; }
        public string KeyDescription { get; set; }
        public DateTime? KeyStartDate { get; set; }
        public DateTime? KeyDueDate { get; set; }
        public decimal KeyScore { get; set; }
    }
}