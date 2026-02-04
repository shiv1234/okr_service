using System;
using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class GoalObjectiveResponse
    {
        public long GoalObjectiveId { get; set; }
        public long EmployeeId { get; set; }
        public string ObjectiveName { get; set; }
        public string ObjectiveDescription { get; set; }
        public int ImportedType { get; set; }
        public long ImportedId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public long Source { get; set; }
        public int Sequence { get; set; }
        public int GoalStatusId { get; set; }
        public int GoalTypeId { get; set; }
        public DateTime DueDate { get; set; }
        public int AssignmentTypeId { get; set; }
        public int KrStatusId { get; set; }
        public long TeamId { get; set; }
        public string TeamName { get; set; }
        public string ColorCode { get; set; }
        public string BackGroundColorCode { get; set; }
        public long Owner { get; set; }
        public string OwnerDesignation { get; set; }
        public string OwnerEmailId { get; set; }
        public string OwnerEmployeeCode { get; set; }
        public string OwnerFirstName { get; set; }
        public string OwnerImagePath { get; set; }
        public string OwnerLastName { get; set; }
        public long CreatedBy { get; set; }
        public LinkedObjectiveResponse LinkedObjective { get; set; } = new LinkedObjectiveResponse();
        public List<GoalKeyResponse> GoalKeyResponses { get; set; } = new List<GoalKeyResponse>();
        public bool IsCoach { get; set; }
        public long TeamMembersCount { get; set; }
        public string TeamLogo { get; set; }
        public int GoalNatureId { get; set; }
        public bool IsCoachCreated { get; set; }
        public int Year { get; set; }
        public decimal Score { get; set; }
        public int ObjectiveCycleId { get; set; }
        public int Progress { get; set; }

    }
}
