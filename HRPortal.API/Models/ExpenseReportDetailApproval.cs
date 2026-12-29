using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ExpenseReportDetailApproval")]
public class ExpenseReportDetailApproval
{
    [Key]
    public int Id { get; set; }

    public int DetailId { get; set; }

    public int ApprovalLevel { get; set; }

    public int? ApproverEmployeeId { get; set; }

    public int? ApproverUserId { get; set; }

    [MaxLength(30)]
    public string Status { get; set; } = "Pending";

    [MaxLength(500)]
    public string? Remarks { get; set; }

    public DateTime? ActionDate { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.Now;
}