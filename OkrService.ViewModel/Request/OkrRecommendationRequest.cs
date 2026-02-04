namespace OKRService.ViewModel.Request
{
    public class OkrRecommendationRequest
    {
        public string SectionName { get; set; }
        public string UserInput { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }
        public string Industry { get; set; }
        public string SO { get; set; }
        public string Objective { get; set; }
        public long ObjectiveId { get; set; }
        public int RecommendationType { get; set; }
        public bool IsUserGeneration { get; set; }
        public long RecommendationId { get; set; }


    }
}
