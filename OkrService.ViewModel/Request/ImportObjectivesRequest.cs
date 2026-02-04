using System.Collections.Generic;

namespace OKRService.ViewModel.Request
{
    public class ImportObjectivesRequest
    {
        public long EmployeeId { get; set; }
        public int Year { get; set; }
        public string ObjectiveName { get; set; }
        public long ObjectiveCycleId { get; set; }
        public int GoalNatureId { get; set; }
        public List<ImportKeyResults> ImportKeyResults { get; set; }
    }
}
