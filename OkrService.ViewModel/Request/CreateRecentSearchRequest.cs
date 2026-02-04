namespace OKRService.ViewModel.Request
{
    public class CreateRecentSearchRequest
    {
        public string SearchText { get; set; }
        public int SearchType { get; set; }
        public long SearchId { get; set; }
        public int ModuleId { get; set; }
    }
}
