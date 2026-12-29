using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRPortal.API.Models
{
    [Table("ExpenseReports")]
    public class ExpenseReport
    {
        [Key]
        public int ReportId { get; set; }

        public int OrganizationId { get; set; }
        public int EmployeeId { get; set; }

        public string ReportType { get; set; } = string.Empty;

        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        public decimal TotalSpent { get; set; }

        public DateTime SubmittedDate { get; set; }

        public string Status { get; set; } = "PendingApproval";

        public int CurrentApprovalLevel { get; set; } = 1;

        public DateTime? ReviewedDate { get; set; }

        public string? ReviewRemarks { get; set; }
    }
}