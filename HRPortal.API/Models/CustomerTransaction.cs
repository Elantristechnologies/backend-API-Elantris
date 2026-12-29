using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRPortal.API.Models
{
    [Table("Customer_Transactions")]
    public class CustomerTransaction
    {
        [Key]
        public long CustomerTransactionId { get; set; }

        public int org_id { get; set; }

        public int CustomerId { get; set; }

        public int BranchId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [StringLength(50)]
        public string? PaymentMode { get; set; }

        public int ReceivedByEmployeeId { get; set; }

        public DateTime PaymentDate { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }

        public DateTime CreatedDate { get; set; }

        [Column("IsActive")]
        public bool IsActive { get; set; } = true;
    }
}