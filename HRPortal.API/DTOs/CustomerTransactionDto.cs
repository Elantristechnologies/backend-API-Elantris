namespace HRPortal.API.DTOs
{
    public class CustomerTransactionDto
    {
        public int CustomerId { get; set; }

        public decimal Amount { get; set; }

        public string? PaymentMode { get; set; }

        public DateTime? PaymentDate { get; set; }

        public string? Remarks { get; set; }

        public int ReceivedByEmployeeId { get; set; }
    }
}