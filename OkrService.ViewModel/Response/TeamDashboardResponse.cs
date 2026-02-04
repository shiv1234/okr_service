namespace OKRService.ViewModel.Response
{
    public class TeamDashboardResponse
    {
        public long TeamId { get; set; }
        public string TeamName { get; set; }
        public long TeamHead { get; set; }
        public string LogoImagePath { get; set; }
        public string Colorcode { get; set; }
        public string BackGroundColorCode { get; set; }
        public int EmployeeCount { get; set; }
    }
}
