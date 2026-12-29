using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRPortal.API.Models
{
    [Table("ExpenseReportApproval")]
    public class ExpenseReportApproval
    {
        [Key]
        public int ApprovalId { get; set; }

        public int ReportId { get; set; }

        public int ApprovalLevel { get; set; }

        public int? ApproverEmployeeId { get; set; }

        public int? ApproverUserId { get; set; }

        public string Status { get; set; } = "Pending";

        public string? Remarks { get; set; }

        public DateTime? ActionDate { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}