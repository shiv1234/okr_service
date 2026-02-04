using OKRService.ViewModel.Request;
using System;
using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class KRRecommendationResponse
    {
        public List<KRSectionData> SectionDatas { get; set; }
        public long RecommendationId { get; set; }
    }

    public class KRSectionData
    {
        public Guid SectionId { get; set; }
        public string SectionName { get; set; }
        public string GptQuery { get; set; }
        public List<KeyResultData> KeyResults { get; set; } = new List<KeyResultData>();
        public bool IsActive { get; set; } = true;
        public bool IsDefaultSection { get; set; } = false;
        public int ShowCount { get; set; }
        public long LibraryIndex { get; set; }
        public OkrRecommendationRequest OkrRecommendationRequest { get; set; }
    }

}
