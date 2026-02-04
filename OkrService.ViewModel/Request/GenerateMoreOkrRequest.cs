using System;

namespace OKRService.ViewModel.Request
{
    public class GenerateMoreOkrRequest
    {
        public Guid SectionId { get; set; }
        public long RecommendationId { get; set; }
        public long ObjectiveId { get; set; }
    }
}
