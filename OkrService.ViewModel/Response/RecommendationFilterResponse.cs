using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class RecommendationFilterResponse
    {
        public string Designation { get; set; }
        public string Department { get; set; }
        public string Industry { get; set; }
        public bool IsSoVisible { get; set; }
        public List<SoDetailsRecommendation> soDetails { get; set; }
    }

    public class SoDetailsRecommendation
    {
        public long SoDetailsId { get; set; }
        public string SoName { get; set; }
        public bool isSelected { get; set; } = false;
    }
}
