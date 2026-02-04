using System.Collections.Generic;


namespace OKRService.ViewModel.Response
{

    public class GetSoPermission
    {
        public int CalculationTechnique { get; set; }
        public bool IsCreatorRights { get; set; }
        public bool IsSoProgressVisibilityRights { get; set; }
        public bool IsSoVisibilityRights { get; set; }
        public List<GetSoResponse> SoResponses { get; set; } = new List<GetSoResponse>();
    }
    public class GetSoResponse
    {
        public long SoDetailsId { get; set; }
        public int SoTimeframeId { get; set; }
        public string SoName { get; set; }
        public int Status { get; set; }
        public decimal Score { get; set; }
        public int Progress { get; set; }
        public string ProgressCode { get; set; }
        public List<PerspectiveTagsResponse> PerspectiveTags { get; set; }

    }

    public class PerspectiveTagsResponse
    {
        public long SoPerspectiveMappingId { get; set; }
        public long SoDetailsId { get; set; }
        public long PerspectiveTagId { get; set; }
        public string PerspectiveNameTag { get; set; }
        public bool IsDeleted { get; set; }
    }

}
