using System;
using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class OrganizationDetailsResponse
    {
        public OrganizationDetailsResponse()
        {
            AssignedUsers = new List<GetAssignUsersResponse>();
        }
        public long TeamId { get; set; }
        public string TeamName { get; set; }
        public string Description { get; set; }
        public long? TeamHeadId { get; set; }
        public string TeamHeadName { get; set; }
        public string TeamHeadImage { get; set; }
        public long? ParentId { get; set; }
        public string LogoName { get; set; }
        public string LogoImagePath { get; set; }
        public string Colorcode { get; set; }
        public string BackGroundColorCode { get; set; }
        public int EmployeeCount { get; set; }
        public long CycleId { get; set; }
        public int GracePeriod { get; set; }
        public int PlanningPeriod { get; set; }
        public DateTime CycleStartDate { get; set; }
        public long CadanceDays { get; set; }
        public List<GetAssignUsersResponse> AssignedUsers { get; set; }
    }
}
