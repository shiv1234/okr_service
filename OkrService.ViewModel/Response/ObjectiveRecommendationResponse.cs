using OKRService.ViewModel.Request;
using System;
using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class ObjectiveRecommendationResponse
    {
        public List<SectionData> SectionDatas { get; set; }
        public long RecommendationId { get; set; }

    }

    public class SectionData
    {
        public Guid SectionId { get; set; }
        public string SectionName { get; set; }
        public string GptQuery { get; set; }
        public List<ObjectiveData> Objectives { get; set; } = new List<ObjectiveData>();
        public bool IsActive { get; set; } = true;
        public bool IsDefaultSection { get; set; } = false;
        public int ShowCount { get; set; }
        public long LibraryIndex { get; set; }
        public OkrRecommendationRequest OkrRecommendationRequest { get; set; }
    }

    public class ObjectiveData
    {
        public Guid ObjectiveId { get; set; }
        public string Objective { get; set; }
        public List<KeyResultData> KeyResults { get; set; } = new List<KeyResultData>();
        public bool IsActive { get; set; } = true;
    }
    public class KeyResultData
    {
        public Guid KrId { get; set; }
        public string KeyResult { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
