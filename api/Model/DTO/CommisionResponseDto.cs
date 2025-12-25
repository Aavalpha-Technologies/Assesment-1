namespace AvalphaTechnologies.CommissionCalculator.Model.DTO
{
    public class CommissionBreakdownDto
    {
        public decimal Local { get; set; }
        public decimal Foreign { get; set; }
        public decimal Total { get; set; }
    }

    public class CommissionResponseDto
    {
        public CommissionBreakdownDto Avalpha { get; set; }
        public CommissionBreakdownDto Competitor { get; set; }
    }
}
