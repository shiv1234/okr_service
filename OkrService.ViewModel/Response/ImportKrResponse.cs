

using System;

namespace OKRService.ViewModel.Response
{
    public class ImportKrResponse
    {
        public long GoalkeyId { get; set; }
        public long EmployeeId { get; set; }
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
    }
}
