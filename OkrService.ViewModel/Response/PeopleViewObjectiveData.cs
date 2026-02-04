
using System;

namespace OKRService.ViewModel.Response
{
    public class PeopleViewObjectiveData
    {
        public long GoalObjectiveId { get; set; }
        public long EmployeeId { get; set; }
        public string ObjectiveName { get; set; }
        public DateTime EndDate { get; set; }
        public long ImportedId { get; set; }
        public decimal Score { get; set; }
        public DateTime CreatedOn { get; set; }
        public int Progress { get; set; }
        public long Source { get; set; }
        public int GoalStatusId { get; set; }
        public int GoalTypeId { get; set; }
        public long TeamId { get; set; }
        public long Owner { get; set; }
    }
}
