namespace CommissionCalculator.Models;

public class CommissionResponse
{
    public CommissionBreakdown AvalphaCommission { get; set; } = new();
    public CommissionBreakdown CompetitorCommission { get; set; } = new();
    public decimal Savings { get; set; }
    public decimal SavingsPercentage { get; set; }
}

public class CommissionBreakdown
{
    public decimal Local { get; set; }
    public decimal Foreign { get; set; }
    public decimal Total { get; set; }
}