using System.ComponentModel.DataAnnotations;

namespace EnterpriseDataHub.DTOs
{
    public class CreateWorkflowDefinitionRequest
    {
        [Required]
        [MaxLength(100)]
        public string WorkflowName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string EntityType { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}
