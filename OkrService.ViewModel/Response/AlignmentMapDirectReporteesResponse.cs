

using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class AlignmentMapDirectReporteesResponse
    {
        public List<DirectReportResponse> RecentSearch { get; set; }
        public List<DirectReportResponse> ALignmentDirectResponse { get; set; }

    }

    public class DirectReportResponse
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Name { get; set; }
        public long EmployeeId { get; set; }
        public string ImagePath { get; set; }
        public bool IsRecentSearch { get; set; }
        public string EmailId { get; set; }
        public string Designation { get; set; }

    }
}
