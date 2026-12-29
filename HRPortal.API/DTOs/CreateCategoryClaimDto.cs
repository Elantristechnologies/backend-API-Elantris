namespace HRPortal.API.DTOs
{
    public class CreateCategoryClaimDto
    {
        public int? EmployeeId { get; set; }
        public int? DepartmentId { get; set; }
        public DateTime ClaimMonth { get; set; }

        public List<CreateCategoryClaimEntryDto> ClaimEntries { get; set; } = new();
    }
}