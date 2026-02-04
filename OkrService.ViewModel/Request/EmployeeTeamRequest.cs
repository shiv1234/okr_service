using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OKRService.ViewModel.Request
{
    public class EmployeeTeamRequest
    {   
        public long EmployeeId { get; set; }
        public long CycleId { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SortingText { get; set; } = Common.Constants.DefaultUserListSorting;
        public string Order { get; set; } = "asc";
        public List<string> finder { get; set; }
    }
}
