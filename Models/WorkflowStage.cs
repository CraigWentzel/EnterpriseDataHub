using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnterpriseDataHub.Models
{
    public class WorkflowStage
    {
        [Key]
        public int WorkflowStageID { get; set; }

        public int WorkflowDefinitionID { get; set; }

        public int SequenceOrder { get; set; } // 1 = Dept Manager, 2 = Financial Manager, 3 = Director

        [Required]
        [MaxLength(100)]
        public string StageName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string ApproverRole { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal MinAmountThreshold { get; set; } // Triggered if request Amount >= MinAmountThreshold

        public int EscalationHours { get; set; } = 24;

        public WorkflowDefinition WorkflowDefinition { get; set; } = null!;
    }
}
