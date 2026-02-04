namespace OKRService.ViewModel.Response
{
    public class TeamResponse
    {
        public long TeamId { get; set; }
        public string TeamName { get; set; }
        public string Description { get; set; }
        public long? TeamHeadId { get; set; }
        public string TeamHeadName { get; set; }
        public long? ParentId { get; set; }
        public string LogoName { get; set; }
        public string LogoImagePath { get; set; }
        public string Colorcode { get; set; }
        public string BackGroundColorCode { get; set; }
        public int EmployeeCount { get; set; }
    }
}
