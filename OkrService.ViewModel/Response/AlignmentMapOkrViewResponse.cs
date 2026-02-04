using System;
using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class AlignmentMapOkrViewResponse
    {
        public long EmployeeId { get; set; }
        public long GoalObjectiveId { get; set; }
        public string ObjectiveName { get; set; }
        public long TeamId { get; set; }
        public string TeamName { get; set; }
        public string ColorCode { get; set; }
        public string BackGroundColorCode { get; set; }
        public string TeamLogoImagePath { get; set; }
        public decimal Score { get; set; }
        public int Progress { get; set; }
        public long LinkedObjectiveId { get; set; }
        public bool IsVirtualLink { get; set; } = false;
        public DateTime DueDate { get; set; }
        public bool IsDefaultGoalObjective { get; set; }
        public long DefaultGoalObjectiveId { get; set; }
        public List<VirtualOKRs> VirtualOKRs { get; set; } = new List<VirtualOKRs>();
        public List<AlignmentMapKRViewResponse> OkrViewKeyResults { get; set; }
        public ParentTeamDetails ParentTeamDetails { get; set; }

    }

    public class AlignmentMapKRViewResponse
    {
        public long EmployeeId { get; set; }
        public string OwnerName { get; set; }
        public string OwnerImagePath { get; set; }
        public long GoalKeyId { get; set; }
        public string KeyDescription { get; set; }
        public decimal KrScore { get; set; }
        public decimal RealScore { get; set; }
        public int KrProgress { get; set; }
        public long ImportedId { get; set; }
        public int ConfidenceId { get; set; }
        public long TeamId { get; set; }
        public string TeamName { get; set; }
        public string ColorCode { get; set; }
        public string BackGroundColorCode { get; set; }
        public string TeamLogoImagePath { get; set; }
        public ParentAndChildContributors Child { get; set; } = new ParentAndChildContributors();
        public ParentAndChildContributors Parent { get; set; } = new ParentAndChildContributors();
        public ParentTeamDetails ParentTeamDetails { get; set; }
        public long CreatedBy { get; set; }
        public bool IsAligned { get; set; } = false;
        public DateTime DueDate { get; set; }
        public string FullName { get; set; }
        public string ImagePath { get; set; }
        public bool IsDefaultGoalKey { get; set; }
        public long DefaultGoalKeyId { get; set; }

    }
    public class ParentAndChildContributors
    {
        public int AssignedCount { get; set; }
        public int AlignedCount { get; set; }
        public List<AlignmentMapKRViewResponse> ParentChildContributors { get; set; }
    }

    public class VirtualOKRs
    {
        public long LinkedObjectiveId { get; set; }
        public long EmployeeId { get; set; }
        public string LinkedObjectiveName { get; set; }
        public decimal Score { get; set; }
        public int Progress { get; set; }
        public long TeamId { get; set; }
        public string TeamName { get; set; }
        public string ColorCode { get; set; }
        public string BackGroundColorCode { get; set; }
        public string TeamLogoImagePath { get; set; }
        public string VirtualOwnerName { get; set; }
        public string VirtualOwnerImagePath { get; set; }
        public DateTime DueDate { get; set; }
    }
    public class ContributorsAndParentKR
    {
        public long EmployeeId { get; set; }
        public string Name { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ImagePath { get; set; }
        public long GoalKeyId { get; set; }
        public decimal KrScore { get; set; }
        public decimal RealScore { get; set; }
        public int KrProgress { get; set; }
        public long ImportedId { get; set; }
        public int ConfidenceId { get; set; }
        public long TeamId { get; set; }
        public string TeamName { get; set; }
        public string ColorCode { get; set; }
        public string BackGroundColorCode { get; set; }
        public string TeamLogoImagePath { get; set; }
        public ParentTeamDetails ParentTeamDetails { get; set; }
        public List<long> ChildContributorsId { get; set; }
        public long ParentSourceId { get; set; }
        public ParentAndChildContributors Child { get; set; } = new ParentAndChildContributors();
        public ParentAndChildContributors Parent { get; set; } = new ParentAndChildContributors();
        public DateTime DueDate { get; set; }
        public bool IsDefaultGoalKey { get; set; }
        public long DefaultGoalKeyId { get; set; }

    }


}
