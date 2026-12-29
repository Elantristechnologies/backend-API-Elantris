namespace HRPortal.API.DTOs
{
    public class BranchCreditDebitDto
    {
        public int BranchId { get; set; }

        public decimal Amount { get; set; }

        public DateTime? TransactionDate { get; set; }

        public string? Remarks { get; set; }
    }

    public class BranchTransferDto
    {
        public int FromBranchId { get; set; }

        public int ToBranchId { get; set; }

        public decimal Amount { get; set; }

        public int ReceivedByEmployeeId { get; set; }

        public DateTime? TransactionDate { get; set; }

        public string? Remarks { get; set; }
    }
}