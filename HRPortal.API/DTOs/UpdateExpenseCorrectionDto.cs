using System.ComponentModel.DataAnnotations;

namespace HRPortal.API.DTOs
{
    public class UpdateExpenseCorrectionDto
    {
        public decimal? CorrectedAmount { get; set; }

        [MaxLength(500)]
        public string? CorrectedBillFile { get; set; }

        [MaxLength(500)]
        public string? CorrectedRemarks { get; set; }
    }
}