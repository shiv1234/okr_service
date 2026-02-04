
using System;
using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class TeamAndDrEmployee
    {
        public long EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Name { get; set; }
        public string EmailId { get; set; }
        public string ImagePath { get; set; }
        public string LastProgressDate { get; set; }
        public int OkrCount { get; set; }
        public int KrCount { get; set; }
        public decimal Score { get; set; }
        public int Progress { get; set; }
        public bool IsLastProgressDateType { get; set; } = false;
        public List<EmployeeTeam> employeeTeams { get; set; }
    }
    public class EmployeeTeam
    {
        public long TeamId { get; set; }
        public string TeamName { get; set; }
        public string ImagePath { get; set; }
        public string Colorcode { get; set; }
        public string BackGroundColorCode { get; set; }
        public long EmployeeId { get; set; }
    }

    public class TeamAndDrEmployeeDbRequest
    {
        public long EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string EmailId { get; set; }
        public string ImagePath { get; set; }
        public DateTime? LastProgressDate { get; set; }
        public int OkrCount { get; set; }
        public int KrCount { get; set; }
        public decimal Score { get; set; }

    }

    public class EmployeeTeamDbRequest
    {
        public long TeamId { get; set; }
        public string TeamName { get; set; }
        public string LogoImagePath { get; set; }
        public string Colorcode { get; set; }
        public string BackGroundColorCode { get; set; }
        public long EmployeeId { get; set; }
    }

    public class TeamAndDrEmployeeDb
    {
        public List<EmployeeTeam> EmployeeTeamDbRequests { get; set; }
        public List<TeamAndDrEmployeeDbRequest> TeamAndDrEmployeeDbRequests { get; set; }
        public CycleDetailsDb cycleDetailsDb { get; set; }

    }

    public class TeamAndDrEmployeeResponse
    {
        public List<TeamAndDrEmployee> teamAndDrEmployees { get; set; } = new List<TeamAndDrEmployee>();
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }
    }

    public class CycleDetailsDb
    {
        public DateTime CycleStartDate { get; set; }
        public DateTime CycleEndDate { get; set;}
    }


    public class TeamFilterDb
    {
        public long TeamId { get; set; }
        public string TeamName { get; set; }
        public string ParentTeamName { get; set; }
        public int EmployeeCount { get; set; }
        public decimal Score { get; set; }
    }
}
