using System.ComponentModel.DataAnnotations;

namespace EnterpriseDataHub.Models
{
    public class Supplier
    {
        public int SupplierID { get; set; }

        [Required]
        [MaxLength(100)]
        public string SupplierName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string SupplierCode { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public ICollection<SupplierTransaction> Transactions { get; set; }
            = new List<SupplierTransaction>();
    }
}