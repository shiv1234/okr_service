using OKRService.ViewModel.Request;
using System;
using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class ArchiveDashboardOkrKRResponse
    {
        public long GoalObjectiveId { get; set; }
        public long EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ImagePath { get; set; }
        public int Year { get; set; }
        public string ObjectiveName { get; set; }
        public string ObjectiveDescription { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime DueDate { get; set; }
        public string DueCycle { get; set; }
        public int Progress { get; set; }
        public int ImportedType { get; set; }
        public long ImportedId { get; set; }
        public int GoalTypeId { get; set; }
        public int GoalStatusId { get; set; }
        public int AssignmentTypeId { get; set; }
        public int KrStatusId { get; set; }
        public List<ContributorsResponse> Contributors { get; set; }
        public bool IsLastStatusDraft { get; set; }
        public long TeamId { get; set; }
        public string TeamName { get; set; }
        public string ColorCode { get; set; }
        public string BackGroundColorCode { get; set; }
        public List<ArchiveDashboardKeyResponse> MyGoalsDetails { get; set; }
        public List<TeamOkrRequest> TeamOkrRequests { get; set; }
        public ParentTeamDetails ParentTeamDetail { get; set; }
        public int GoalNatureId { get; set; }
    }
}
