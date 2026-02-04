using System;

namespace OKRService.ViewModel.Response
{
    public class DashboardContributorsResponse
    {
        public long? GoalId { get; set; }
        public long? EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ImagePath { get; set; }
        public string Designation { get; set; }
        public decimal CurrentValue { get; set; }
        public decimal TargetValue { get; set; }
        public int KrStatusId { get; set; }
        public int GoalStatusId { get; set; }
        public decimal StartValue { get; set; }
        public decimal ContributorsContribution { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsSource { get; set; }
        public decimal LastLoginScore { get; set; }
        public int MetricId { get; set; }
        public int CurrencyId { get; set; }
        public string KrStatusName { get; set; }
        public DateTime DueDate { get; set; }
        public bool? IsActive { get; set; }
        public decimal MyScore { get; set; }
    }
}
