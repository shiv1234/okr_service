
namespace OKRService.ViewModel.Response
{
    public class CheckInKeyResultResponse
    {
        public long GoalKeyId { get; set; }
        public string KeyDescription { get; set; }
        public string TeamName { get; set; }
        public string ColorCode { get; set; }
        public string BackGroundColorCode { get; set; }
        public string TeamLogo { get; set; }
        public string DueCycle { get; set; }
        public ParentTeamDetails ParentTeamDetail { get; set; }

    }
}
