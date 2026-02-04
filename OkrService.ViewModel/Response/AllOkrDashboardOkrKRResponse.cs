using OKRService.ViewModel.Request;
using System;
using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class AllOkrDashboardOkrKRResponse
    {
        public long GoalObjectiveId { get; set; }
        public long EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ImagePath { get; set; }
        public int Year { get; set; }
        public string ObjectiveName { get; set; }
        public string ObjectiveDescription { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime StartDate { get; set; }
        public string DueCycle { get; set; }
        public int Progress { get; set; }
        public DateTime GoalProgressTime { get; set; }
        public decimal Score { get; set; }
        public int ImportedType { get; set; }
        public long ImportedId { get; set; }
        public long Source { get; set; }
        public bool IsAnyFeedback { get; set; } = false;
        public int GoalTypeId { get; set; }
        public int GoalStatusId { get; set; }
        public int Sequence { get; set; }
        public int AssignmentTypeId { get; set; }
        public int KrStatusId { get; set; }
        public List<ContributorsResponse> Contributors { get; set; }
        public bool IsLastStatusDraft { get; set; }
        public long TeamId { get; set; }
        public string TeamName { get; set; }
        public string ColorCode { get; set; }
        public string BackGroundColorCode { get; set; }
        public long Owner { get; set; }
        public string OwnerDesignation { get; set; }
        public string OwnerFirstName { get; set; }
        public string OwnerImagePath { get; set; }
        public string OwnerLastName { get; set; }
        public List<AllOkrDashboardKeyResponse> MyGoalsDetails { get; set; }
        public List<TeamOkrRequest> TeamOkrRequests { get; set; }
        public bool IsAssigned { get; set; }
        public bool IsAligned { get; set; }
        public bool IsCoach { get; set; }
        public bool IsVirtualAlignment { get; set; }
        public int VirtualAlignmentCount { get; set; }
        public ParentTeamDetails ParentTeamDetail { get; set; }
        public DateTime? ParentStartDate { get; set; } = null;
        public DateTime? ParentDueDate { get; set; } = null;
        public int GoalNatureId { get; set; }
        public long CreatedBy { get; set; }
        public DateTime EndDate { get; set; }
        public LinkedObjectiveResponse LinkedObjective { get; set; }
        public long TeamMembersCount { get; set; }
        public string TeamLogo { get; set; }
        public bool IsCoachCreated { get; set; }
        public bool IsUnreadConversation { get; set; }
        public bool IsMyTeamOkr { get; set; }
        public bool IsMyDraftTeamOkr { get; set; }
        public bool IsOkrPending { get; set; }
        public int ObjectiveCycleId { get; set; }
        public bool IsAnyNonPendingOkr { get; set; }
        public bool IsLinkedSo { get; set; }
        public bool IsDefaultGoalObjective { get; set; }
        public long DefaultGoalObjectiveId { get; set; }
    }
}
