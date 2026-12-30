using System.ComponentModel.DataAnnotations;

namespace EnterpriseDataHub.Models
{
    public class WorkflowActionLog
    {
        [Key]
        public int WorkflowActionLogID { get; set; }

        public int WorkflowInstanceID { get; set; }

        public int? WorkflowStageID { get; set; }

        [Required]
        [MaxLength(100)]
        public string ActionBy { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string Action { get; set; } = string.Empty; // Submitted, Approved, Rejected, Escalated

        [MaxLength(500)]
        public string? Comments { get; set; }

        public DateTime ActionDate { get; set; } = DateTime.UtcNow;

        public WorkflowInstance WorkflowInstance { get; set; } = null!;
        public WorkflowStage? WorkflowStage { get; set; }
    }
}
