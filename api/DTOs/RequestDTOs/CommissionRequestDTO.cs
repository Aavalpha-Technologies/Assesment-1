namespace AvalphaTechnologies.CommissionCalculator.DTOs.RequestDTOs
{
    public class CommissionRequestDTO
    {
        public int LocalSalesCount { get; set; }
        public int ForeignSalesCount { get; set; }
        public decimal AverageSaleAmount { get; set; }
    }
}
