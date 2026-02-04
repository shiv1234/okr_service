namespace OKRService.ViewModel.Response
{
    public class UserCommonResponse
    {
        public long EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ImagePath { get; set; } = string.Empty;
        public string Designation { get; set; }
        public long TeamId { get; set; }
    }
}
