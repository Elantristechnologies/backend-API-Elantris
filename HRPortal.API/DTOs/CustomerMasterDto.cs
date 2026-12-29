namespace HRPortal.API.DTOs
{
    public class CustomerMasterDto
    {
        public int BranchId { get; set; }

        public string CompanyName { get; set; }

        public string ContactName { get; set; }

        public string MobileNo { get; set; }

        public string? Email { get; set; }

        public string? Address { get; set; }
    }
}