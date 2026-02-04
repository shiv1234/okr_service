namespace OKRService.ViewModel.Response
{
    public class WeeklyTrendContributorsResponse
    {
        public long EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string ImagePath { get; set; }
        public decimal Progress { get; set; }
        public int ConfidenceId { get; set; }
        public int IsOwner { get; set; }
    }
}
