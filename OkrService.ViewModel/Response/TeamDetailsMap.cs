
using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class TeamDetailsMap
    {
        public long OrganisationId { get; set; }
        public string OrganisationName { get; set; }
        public long? OrganisationHead { get; set; }
        public string ImagePath { get; set; }
        public string ColorCode { get; set; }
        public string BackGroundColorCode { get; set; }

    }
    public class TeamDetailsWithAllUsersMap
    {
        public List<TeamDetailsMap> TeamDetailsMap { get; set; }
        public List<UserMapResponse> UserResponsesMap { get; set; }

    }
}
