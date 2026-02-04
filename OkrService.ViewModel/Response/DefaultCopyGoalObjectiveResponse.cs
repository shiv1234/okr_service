using System;
using System.Collections.Generic;

namespace OKRService.ViewModel.Response
{
    public class DefaultCopyGoalObjectiveResponse
    {
        public long DefaultGoalObjectiveId { get; set; }
        public long TeamCycleDetailId { get; set; }
        public string Name { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int AssignType { get; set; }
        public int AssignCount { get; set; }
        public int NatureTypeId { get; set; }
        public int Status { get; set; }
        public string DueCycle { get; set; }
        public bool IsDraft { get; set; }
        public int CycleOrdering { get; set; }
        public List<DefaultCopyGoalKeyResponse> DefaultCopyGoalKeyResponses { get; set; } = new List<DefaultCopyGoalKeyResponse>();

    }

    public class DefaultCopyGoalKeyResponse
    {
        public long DefaultGoalObjectiveId { get; set; }
        public long DefaultGoalKeyId { get; set; }
        public string Name { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int Status { get; set; }
        public long TeamCycleDetailId { get; set; }


    }
}
