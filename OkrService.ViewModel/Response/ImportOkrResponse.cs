using System;
using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class ImportOkrResponse
    {
        public long GoalObjectiveId { get; set; }
        public long EmployeeId { get; set; }
        public int ObjectiveCycleId { get; set; }
        public string ObjectiveName { get; set; }
        public int GoalNatureId { get; set; }
        public int Year { get; set; }
        public decimal Score { get; set; }
        public long TeamId { get; set; }
        public string TeamName { get; set; }
        public string ColorCode { get; set; }
        public string BackGroundColorCode { get; set; }
        public string TeamLogo { get; set; }
        public ParentTeamDetails ParentTeamDetail { get; set; }
        public string DueCycle { get; set; }
        public bool IsDraft { get; set; }
        public DateTime DueDate { get; set; }
        public int CycleOrdering { get; set; }
        public List<ImportKrResponse> ImportKrResponses { get; set; }

    }

}
