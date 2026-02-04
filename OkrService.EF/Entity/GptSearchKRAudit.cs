using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace OKRService.EF
{
    [ExcludeFromCodeCoverage]
    public partial class GptSearchKRAudit
    {
        [Key]
        public long AuditId { get; set; }
        public string ObjectiveName { get; set; }
        public long ObjectiveId { get; set; }
        public string SectionName { get; set; }
        public string UserInput { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public string Industry { get; set; }
        public string SO { get; set; }
        public string GptQuery { get; set; }
        public int? PromptTokens { get; set; }
        public int? CompletionTokens { get; set; }
        public DateTime CreatedOn { get; set; }
        public long CreatedBy { get; set; }
        public bool IsActive { get; set; }
    }
}
