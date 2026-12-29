using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRPortal.API.Models
{
    [Table("Customer_Master")]
    public class CustomerMaster
    {
        [Key]
        public int CustomerId { get; set; }

        [Required]
        public int org_id { get; set; }

        [Required]
        public int BranchId { get; set; }

        [Required]
        [StringLength(200)]
        public string CompanyName { get; set; }

        [Required]
        [StringLength(150)]
        public string ContactName { get; set; }

        [Required]
        [StringLength(20)]
        public string MobileNo { get; set; }

        [StringLength(150)]
        public string? Email { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? UpdatedDate { get; set; }
    }
}