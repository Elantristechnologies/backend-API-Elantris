namespace HRPortal.API.DTOs
{
    public class LocalTravelDashboardDto
    {
        public decimal TotalExpense { get; set; }

        public decimal MonthlyExpense { get; set; }

        public decimal PreviousMonthExpense { get; set; }

        public List<MonthlyExpenseDto> MonthlyExpenses { get; set; } = new();

        public List<CategoryExpenseDto> CategoryExpenses { get; set; } = new();

        public List<RecentExpenseDto> RecentExpenses { get; set; } = new();
    }

    public class MonthlyExpenseDto
    {
        public int MonthNumber { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public decimal TotalExpense { get; set; }
    }

    public class CategoryExpenseDto
    {
        public string Category { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
    }

    public class RecentExpenseDto
    {
        public DateTime ExpenseDate { get; set; }
        public string? ClaimNo { get; set; }
        public string? ClaimStatus { get; set; }
        public string? Category { get; set; }
        public string? Purpose { get; set; }
        public decimal Amount { get; set; }
    }
}