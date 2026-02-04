namespace OKRService.ViewModel.Response
{
    public class UnderAssignOverAssignValueResponse
    {
        public string AssignMessage { get; set; }
        public decimal DeviationValue { get; set; }
        public bool IsReverseProgress { get; set; }
    }
}
