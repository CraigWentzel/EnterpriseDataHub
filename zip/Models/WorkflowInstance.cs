using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnterpriseDataHub.Models
{
    public class WorkflowInstance
    {
        [Key]
        public int WorkflowInstanceID { get; set; }

        public int WorkflowDefinitionID { get; set; }

        [Required]
        [MaxLength(50)]
        public string ReferenceNumber { get; set; } = string.Empty; // e.g. "PO-2026-085"

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        [MaxLength(100)]
        public string SubmittedBy { get; set; } = string.Empty;

        public int? CurrentStageID { get; set; }

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected, Escalated

        public DateTime SubmittedDate { get; set; } = DateTime.UtcNow;

        public DateTime LastUpdatedDate { get; set; } = DateTime.UtcNow;

        public WorkflowDefinition WorkflowDefinition { get; set; } = null!;
        public WorkflowStage? CurrentStage { get; set; }
        public ICollection<WorkflowActionLog> ActionLogs { get; set; } = new List<WorkflowActionLog>();
    }
}
