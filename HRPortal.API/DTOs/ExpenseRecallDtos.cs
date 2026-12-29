using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace HRPortal.API.DTOs
{
    // 1. Create Recall
    public class CreateExpenseRecallDto
    {
        [Required]
        public int SpentAmountId { get; set; }

        [Required]
        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;
    }

    // 2. Employee Resubmit Recall
    public class ResubmitExpenseRecallDto
    {
        [Required]
        [StringLength(1000)]
        public string EmployeeRemarks { get; set; } = string.Empty;

        public decimal? ResubmittedAmount { get; set; }

        public IFormFile? EmployeeDocument { get; set; }
    }

    // 3. Approve Recall
    public class ApproveExpenseRecallDto
    {
        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal FinalApprovedAmount { get; set; }

        [StringLength(1000)]
        public string? FinalRemarks { get; set; }
    }

    // 4. Reject Recall
    public class RejectExpenseRecallDto
    {
        [Required]
        [StringLength(1000)]
        public string FinalRemarks { get; set; } = string.Empty;
    }
}