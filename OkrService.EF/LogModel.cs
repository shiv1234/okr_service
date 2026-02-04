using System;

namespace OKRService.EF
{
    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    public class LogModel
    {
        public string OkrDraftChange { get; set; }
        public string KrDraftChange { get; set; }
        public string UniqueId { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedEmailId { get; set; }
        public string PageName { get; set; }
        public string Team { get; set; }
        public string Department { get; set; }
        public string CustomMsg { get; set; }
        public int ObjStatus { get; set; }
        public int ObjCycle { get; set; }
        public long EmployeeId { get; set; }
        public string EmpCode { get; set; }
        public long SearchUserId { get; set; }
        public CommonLogModel CommonLogModel { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    public class CommonLogModel
    {
        public string TenantId { get; set; }
        public string Origin { get; set; }
        public string EmailId { get; set; }
        public string Service { get; set; }
        public string Controller { get; set; }
        public string Action { get; set; }

    }
}
