using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRPortal.API.Models
{
    [Table("ExpenseRecall")]
    public class ExpenseRecall
    {
        [Key]
        public int Id { get; set; }

        public int OrganizationId { get; set; }

        public int SpentAmountId { get; set; }

        public int EmployeeId { get; set; }

        public decimal OriginalAmount { get; set; }


        public string Reason { get; set; }

        public int RequestedByUserId { get; set; }

        public string RequestedByRole { get; set; }

        public DateTime RequestedDate { get; set; }

        public string? EmployeeRemarks { get; set; }

        public decimal? ResubmittedAmount { get; set; }

        public string? EmployeeDocumentPath { get; set; }

        public DateTime? EmployeeResponseDate { get; set; }

        public decimal? FinalApprovedAmount { get; set; }

        public string? FinalRemarks { get; set; }

        public int? ResolvedByUserId { get; set; }

        public DateTime? ResolvedDate { get; set; }

        public string Status { get; set; }
    }
}