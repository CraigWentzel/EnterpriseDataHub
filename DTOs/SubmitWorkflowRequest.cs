using System.ComponentModel.DataAnnotations;

namespace EnterpriseDataHub.DTOs
{
    public class SubmitWorkflowRequest
    {
        [Required]
        [MaxLength(50)]
        public string EntityType { get; set; } = "PurchaseOrder";

        [Required]
        [MaxLength(50)]
        public string ReferenceNumber { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        [Required]
        [MaxLength(100)]
        public string SubmittedBy { get; set; } = string.Empty;
    }
}
