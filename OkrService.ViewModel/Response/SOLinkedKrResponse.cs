using System;


namespace OKRService.ViewModel.Response
{
    public class SOLinkedKrResponse
    {
        public long GoalkeyId { get; set; }
        public long EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ImagePath { get; set; }
        public string EmailId { get; set; }
        public string Name { get; set; }
        public int ObjectiveCycleId { get; set; }
        public string KeyDescription { get; set; }
        public int MetricId { get; set; }
        public int CurrencyId { get; set; }
        public string CurrencyCode { get; set; }
        public decimal Score { get; set; }
        public long TeamId { get; set; }
        public string TeamName { get; set; }
        public string ColorCode { get; set; }
        public string BackGroundColorCode { get; set; }
        public string TeamLogo { get; set; }
        public int KrWeight { get; set; }
        public DateTime DueDate { get; set; }
        public decimal StartValue { get; set; }
        public decimal CurrentValue { get; set; }
        public decimal TargetValue { get; set; }
        public ParentTeamDetails ParentTeamDetail { get; set; }
        public int Progress { get; set; }
        public bool IsKrLinked { get; set; }
        public string DueCycle { get; set; }
        public int GoalStatusId { get; set; }
    }
}
