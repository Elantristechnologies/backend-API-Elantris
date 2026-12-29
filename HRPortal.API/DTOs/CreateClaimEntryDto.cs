namespace HRPortal.API.DTOs
{
    public class CreateClaimEntryDto
    {
        public string? Category { get; set; }
        public DateTime? ExpenseDate { get; set; }

        // Travel
        public int? TravelId { get; set; }
        public DateTime TravelDate { get; set; }
        public int? VehicleTypeId { get; set; }
        public int? FuelTypeId { get; set; }
        public int? VehicleDetailId { get; set; }
        public string? VehicleNumber { get; set; }
        public string Purpose { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
        public string FromLocation { get; set; } = string.Empty;
        public string ToLocation { get; set; } = string.Empty;
        public int? KmRun { get; set; }
        public decimal TravelAmount { get; set; }

        // Food
        public int? FoodId { get; set; }
        public int? FoodTypeId { get; set; }
        public decimal FoodAmount { get; set; }

        // Expenses
        public List<ClaimExpenseDto>? Expenses { get; set; }
    }
}