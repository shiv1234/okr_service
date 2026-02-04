using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class DefaultOKRMastersResponse
    {
        public List<CycleResponse> Cycles { get; set; } = new List<CycleResponse>();
        public List<DesignationResponse> Designations { get; set; } = new List<DesignationResponse>();
        public List<PerformanceRoleResponse> PerformanceRoles { get; set; } = new List<PerformanceRoleResponse>();
        public List<EmployeeResponse> Employees { get; set; } = new List<EmployeeResponse>();
        public List<MetricResponse> Metrics { get; set; } = new List<MetricResponse>();
    }


}
