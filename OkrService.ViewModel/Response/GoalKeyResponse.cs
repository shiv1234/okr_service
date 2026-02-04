namespace OKRService.ViewModel.Response
{
    public class GoalKeyResponse
    {
        public long GoalKeyId { get; set; }
        public long GoalObjectiveId { get; set; }
        public long Source { get; set; }
        public long? EmployeeId { get; set; } = null;
        public int? ImportedType { get; set; } = 2;
        public int? KrStatusId { get; set; } = 2;
    }
}
