using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRPortal.API.Models
{
    [Table("ExpenseReportDetails")]
    public class ExpenseReportDetail
    {
        [Key]
        public int Id { get; set; }

        public int ReportId { get; set; }

        public int SpentAmountId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? CorrectedAmount { get; set; }

        [MaxLength(500)]
        public string? CorrectedBillFile { get; set; }

        [MaxLength(500)]
        public string? CorrectedRemarks { get; set; }

        [MaxLength(30)]
        public string Status { get; set; } = "Pending";

        [MaxLength(500)]
        public string? ApproverRemarks { get; set; }
    }
}