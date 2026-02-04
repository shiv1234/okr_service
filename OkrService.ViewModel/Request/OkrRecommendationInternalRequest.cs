using OKRService.ViewModel.Response;
using System.Collections.Generic;

namespace OKRService.ViewModel.Request
{
    public class OkrRecommendationInternalRequest
    {
        public string SectionName { get; set; }
        public string GptQuery { get; set; }
        public int ShowCount { get; set; }
        public long LibraryIndex { get; set; }
        public bool IsDefaultSection { get; set; }
        public int SectionIndex { get; set; }
        public int EmployeeId { get; set; }
        public List<ObjectiveData> ObjectiveDatas { get; set; }
        public List<KeyResultData> KeyResultDatas { get; set; }

    }
}
