namespace AvalphaTechnologies.CommissionCalculator.Models
{
    public class CommissionCalculationResponse
    {
        public int LocalSalesCount { get; set; }
        public int ForeignSalesCount { get; set; }
        public decimal AverageSaleAmount { get; set; }

        public CommissionBreakdown AvalphaCommission { get; set; }
        public CommissionBreakdown CompetitorCommission { get; set; }
    }
}
