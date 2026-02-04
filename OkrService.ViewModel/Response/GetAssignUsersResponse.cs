namespace OKRService.ViewModel.Response
{
    public class GetAssignUsersResponse
    {
        public long EmployeeId { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string ImagePath { get; set; }
        public string EmailId { get; set; }
        public string Designation { get; set; }
    }
}
