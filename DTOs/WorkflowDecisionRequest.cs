using System.ComponentModel.DataAnnotations;

namespace EnterpriseDataHub.DTOs
{
    public class WorkflowDecisionRequest
    {
        [Required]
        [MaxLength(100)]
        public string ActionBy { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Comments { get; set; }
    }
}
