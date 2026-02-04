using System;

namespace OKRService.ViewModel.Response
{
    public class CardEmployeeProgressResponse
    {
        public long EmployeeId { get; set; }
        public DateTime CreatedOn { get; set; }
        public decimal Score { get; set; }
    }
}
