namespace OKRService.ViewModel.Response
{
    public class UserDashboardResponse
    {
        public long EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public long OrganisationID { get; set; }
        public string ImagePath { get; set; }
        public string Designation { get; set; }
        public long ReportingTo { get; set; }
        public bool IsSystemUser { get; set; }
        public string EmailId { get; set; }
        public bool IsActive { get; set; }
    }
}
