
using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class DirectReportsResponse
    {
        public long EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Designation { get; set; }
        public string ImagePath { get; set; }
        public int Contributions { get; set; }
        public int ObjectivesCount { get; set; }
        public int KeyResultCount { get; set; }
        public decimal Score { get; set; }
        public int Progress { get; set; }
        public string DirectReportColorCode { get; set; }
        public int ContributorsCount { get; set; }
        public List<DirectReportsObjectives> DirectReportsObjectives { get; set; } = new List<DirectReportsObjectives>();
        public List<ContributorsLastSevenDaysProgressResponse> ContributorsLastSevenDaysProgress { get; set; } = new List<ContributorsLastSevenDaysProgressResponse>();
        public decimal LastSevenDaysProgress { get; set; }
        public List<DirectReportsContributorsResponse> DirectReportsContributors { get; set; } = new List<DirectReportsContributorsResponse>();
        public bool IsDeltaVisible { get; set; } = false;
        public List<DirectReportsTeamResponse> DirectReportsTeamResponse { get; set; } = new List<DirectReportsTeamResponse>();

    }
}
