
namespace OKRService.ViewModel.Response
{
    public class UserMapResponse
    {
        public long EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ImagePath { get; set; }
        public string Designation { get; set; }
        public bool? IsActive { get; set; }
    }
}
