using System.ComponentModel.DataAnnotations;

namespace EnterpriseDataHub.Models
{
    public class WorkflowDefinition
    {
        [Key]
        public int WorkflowDefinitionID { get; set; }

        [Required]
        [MaxLength(100)]
        public string WorkflowName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string EntityType { get; set; } = string.Empty; // e.g. "PurchaseOrder"

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public ICollection<WorkflowStage> Stages { get; set; } = new List<WorkflowStage>();
        public ICollection<WorkflowInstance> Instances { get; set; } = new List<WorkflowInstance>();
    }
}
