namespace HRPortal.API.DTOs
{
    public class ClaimRejectDto
    {
        public int ClaimId { get; set; }

        public string Reason { get; set; } = string.Empty;
    }
}
