using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OKRService.ViewModel.Request
{
    public class TeamAndDrEmployeeRequest
    {
        public long CycleId { get; set; }
        public long EmployeeId { get; set; }      
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int SortingType { get; set; } = 2;        
        public List<string> Finder { get; set; }
        public List<long> TeamToFilter { get; set; }
    }
}
