public class CreateExpenseReportDto
{
    public string ReportType { get; set; } = string.Empty;

    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }
}