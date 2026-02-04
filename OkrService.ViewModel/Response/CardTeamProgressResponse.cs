using System;

namespace OKRService.ViewModel.Response
{
    public class CardTeamProgressResponse
    {
        public long TeamId { get; set; }
        public DateTime CreatedOn { get; set; }
        public decimal Score { get; set; }
    }
}
