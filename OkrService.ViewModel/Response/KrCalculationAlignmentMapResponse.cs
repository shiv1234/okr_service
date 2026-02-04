using System;

namespace OKRService.ViewModel.Response
{
    public class KrCalculationAlignmentMapResponse
    {
        public long OkrId { get; set; }
        public long KrId { get; set; }
        public decimal KrScore { get; set; }
        public decimal OkrScore { get; set; }
        public decimal InValue { get; set; }
        public decimal OutValue { get; set; }
        public string CurrencyInValue { get; set; }
        public string CurrencyOutValue { get; set; }
        public decimal KrCurrentValue { get; set; }
        public DateTime? UpdatedOn { get; set; } = null;
        public int MetricId { get; set; }
        public int CurrencyId { get; set; }
        public decimal CurrentValue { get; set; }
        public bool IsContributor { get; set; } = false;
    }
}
