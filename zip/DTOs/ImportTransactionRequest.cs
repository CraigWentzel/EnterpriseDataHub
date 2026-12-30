using System.ComponentModel.DataAnnotations;

namespace EnterpriseDataHub.DTOs
{
    public class ImportTransactionRequest
    {
        [Required]
        public int SupplierID { get; set; }

        [Required]
        [MaxLength(50)]
        public string TransactionReference { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        [Required]
        public DateTime TransactionDate { get; set; }
    }
}