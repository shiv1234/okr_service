using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class EmployeeTeamResponse
    {
        public List<TeamFilterDb> TeamDetails = new List<TeamFilterDb>();
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }
    }
}
