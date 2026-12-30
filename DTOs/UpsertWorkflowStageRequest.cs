using System.ComponentModel.DataAnnotations;

namespace EnterpriseDataHub.DTOs
{
    public class UpsertWorkflowStageRequest
    {
        [Required]
        public int WorkflowDefinitionID { get; set; }

        [Range(1, 50)]
        public int SequenceOrder { get; set; }

        [Required]
        [MaxLength(100)]
        public string StageName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string ApproverRole { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        public decimal MinAmountThreshold { get; set; }

        [Range(1, 720)]
        public int EscalationHours { get; set; } = 24;
    }
}
