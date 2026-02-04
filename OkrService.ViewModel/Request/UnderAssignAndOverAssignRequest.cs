using System.Collections.Generic;

namespace OKRService.ViewModel.Request
{
    public class UnderAssignAndOverAssignRequest
    {
        public decimal KrStartValue { get; set; }
        public decimal KrTargetValue { get; set; }
        public List<UnderAssignAndOverAssignContributors> UnderAssignAndOverAssign { get; set; }
    }
}
