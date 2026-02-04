using System;
using System.Collections.Generic;


namespace OKRService.ViewModel.Response
{
    public class SOLinkedOkrResponse
    {
        public long GoalObjectiveId { get; set; }
        public long EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ImagePath { get; set; }
        public string EmailId { get; set; }
        public string Name { get; set; }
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
        public DateTime DueDate { get; set; }
        public int Progress { get; set; }
        public List<SOLinkedKrResponse> LinkedKrResponses { get; set; }
        public bool IsOkrLinked { get; set; }
        public string DueCycle { get; set; }
        public int GoalStatusId { get; set; }

    }
}
