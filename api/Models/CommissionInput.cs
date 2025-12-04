namespace AvalphaTechnologies.CommissionCalculator.Models
{
    public class CommissionInput
    {
        public int LocalSalesCount { get; set; }
        public int ForeignSalesCount { get; set; }
        public decimal AverageSaleAmount { get; set; }
    }
}
