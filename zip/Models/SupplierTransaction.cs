using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnterpriseDataHub.Models
{
    public class SupplierTransaction
    {
        public int SupplierTransactionID { get; set; }

        public int SupplierID { get; set; }

        [Required]
        [MaxLength(50)]
        public string TransactionReference { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public DateTime TransactionDate { get; set; }

        [Required]
        [MaxLength(20)]
        public string ProcessingStatus { get; set; } = "Pending";

        [MaxLength(500)]
        public string? ErrorMessage { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public Supplier Supplier { get; set; } = null!;
    }
}