using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class StatusReportResponse
    {
        public long EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmailId { get; set; }
        public string Status { get; set; }
        public string Test { get; set; } = "test welcome";
    }

    public class EngagementReportExcelResponse
    {
        public List<ExcelStaticColumns> ExcelStaticColumns { get; set; }
        public List<EngagementReportResponse> EngagementReportResponses { get; set; }
    }
    public class ExcelStaticColumns
    {
        public string Key { get; set; }
        public string Value { get; set; }
        public bool IsBeforeDynamicColomns { get; set; }
    }
}
