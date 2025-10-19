using System.ComponentModel.DataAnnotations;

namespace AvalphaTechnologies.CommissionCalculator.Models
{
    public class CommissionCalculationRequest
    {
        [Range(0, 1000000)]
        public int LocalSalesCount { get; set; }

        [Range(0, 1000000)]
        public int ForeignSalesCount { get; set; }

        [Range(0, 10000000)]
        public decimal AverageSaleAmount { get; set; }
    }
}
