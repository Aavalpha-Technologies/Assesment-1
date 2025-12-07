namespace AvalphaTechnologies.CommissionCalculator.Models
{
    public class CommissionBreakdown
    {
        public decimal Local { get; set; }
        public decimal Foreign { get; set; }
        public decimal Total => Local + Foreign;
    }
}