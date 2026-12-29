using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRPortal.API.Models
{
    [Table("Branch_Transactions")]
    public class BranchTransaction
    {
        [Key]
        public long TransactionId { get; set; }

        public int org_id { get; set; }

        public int BranchId { get; set; }

        [Required]
        [StringLength(30)]
        public string TransactionType { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public int? FromBranchId { get; set; }

        public int? ToBranchId { get; set; }

        public Guid? TransferId { get; set; }

        // Receiving employee
        public int? ReceivedByEmployeeId { get; set; }

        public DateTime TransactionDate { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }

        public DateTime CreatedDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}