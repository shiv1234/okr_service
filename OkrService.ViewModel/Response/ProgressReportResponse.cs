
namespace OKRService.ViewModel.Response
{
    public class ProgressReportResponse
    {
        public string EmployeeID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmailId { get; set; }
        public int ObjectiveCount { get; set; }
        public int KrCount { get; set; }
        public decimal ProgressScore { get; set; }
    }

}
