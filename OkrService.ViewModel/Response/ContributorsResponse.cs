using System;
using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class ContributorsResponse
    {
        public int GoalType { get; set; }
        public long? GoalId { get; set; }
        public long? EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ImagePath { get; set; }
        public string Designation { get; set; }
        public int AssignmentTypeId { get; set; }
        public string KeyResult { get; set; }
        public string ObjectiveName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal CurrentValue { get; set; }
        public decimal TargetValue { get; set; }
        public int KrStatusId { get; set; }
        public int GoalStatusId { get; set; }
        public decimal StartValue { get; set; }
        public decimal ContributorsContribution { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsSource { get; set; }
        public decimal LastLoginScore { get; set; }
        public long TeamId { get; set; }
        public string TeamName { get; set; }
        public bool IsSelfCreation { get; set; }
        public bool IsExternal { get; set; }
        public string ColorCode { get; set; }
        public string BackGroundColorCode { get; set; }
        public int MetricId { get; set; }
        public int CurrencyId { get; set; }
        public string KrStatusName { get; set; }
        public bool IsAlreadyAligned { get; set; }
        public int PraiseType { get; set; } = 0;
        public decimal OwnStartValue { get; set; }
        public decimal OwnTargetValue { get; set; }
        public decimal ValueToBeAcheived { get; set; }
        public bool IsKrOwner { get; set; }
        public string EmailId { get; set; }
        public bool? IsActive { get; set; }
        public decimal MyScore { get; set; }
        public bool IsGroupTarget { get; set; }
        public string ProgressColorCode { get; set; }
        public decimal ActualContribution { get; set; }
        public bool IsAssigned { get; set; }
        public bool IsAligned { get; set; }
        public decimal RealScore { get; set; }
        public decimal OverallScore { get; set; }
        public decimal OverallScorePercentage { get; set; }
        public int ConfidenceId { get; set; }

    }

    public class ReportContributorsWithScore
    {
        public long? EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ImagePath { get; set; }
        public string Designation { get; set; }
        public decimal Score { get; set; }
        public DateTime EndDate { get; set; }
        public List<ReportContributorsWithScore> SecondLevelContributors { get; set; }
    }
}
