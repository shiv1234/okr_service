namespace OKRService.ViewModel.Response
{
    public class TeamWithLeaderDetailsResponse
    {

        public long TeamId { get; set; }
        public string TeamName { get; set; }
        public long TeamHead { get; set; }
        public string Colorcode { get; set; }
        public string BackGroundColorCode { get; set; }
        public string LogoImagePath { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ImagePath { get; set; }
        public long? EmployeeId { get; set; }
        public int MembersCount { get; set; }

    }
}
