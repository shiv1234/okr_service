using System.Collections.Generic;

namespace OKRService.ViewModel.Request
{
    public class AllTeamsWithUserRequest
    {
        public List<long> TeamIds { get; set; }
        public List<long> UserIds { get; set; }
    }
}
