
namespace OKRService.ViewModel.Response
{
    public class PeopleViewTeamData
    {
        public long TeamId { get; set; }
        public long TeamHead { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public string ColorCode { get; set; } = string.Empty;
        public string BackgroundColorcode { get; set; } = string.Empty;

    }
}