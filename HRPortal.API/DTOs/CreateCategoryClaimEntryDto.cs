namespace HRPortal.API.DTOs
{
    public class CreateCategoryClaimEntryDto
    {
        public string Category { get; set; } = string.Empty;
        public DateTime ExpenseDate { get; set; }

        // Travel
        public int? VehicleTypeId { get; set; }
        public int? FuelTypeId { get; set; }
        public int? VehicleDetailId { get; set; }
        public string? VehicleNumber { get; set; }
        public string? Purpose { get; set; }
        public string? Remarks { get; set; }
        public string? FromLocation { get; set; }
        public string? ToLocation { get; set; }
        public int? KmRun { get; set; }
        public decimal TravelAmount { get; set; }

        // Food
        public int? FoodTypeId { get; set; }
        public decimal FoodAmount { get; set; }

        // Others
        public List<ClaimExpenseDto>? Expenses { get; set; }

        public DateTime? TravelDate { get; set; }
        public int? TravelId { get; set; }
        public int? FoodId { get; set; }
    }


}