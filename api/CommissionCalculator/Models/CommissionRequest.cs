using System.ComponentModel.DataAnnotations;

namespace CommissionCalculator.Models;

public class CommissionRequest
{
    [Required]
    [Range(0, 1000000, ErrorMessage = "Local sales count must be between 0 and 1,000,000")]
    public int LocalSalesCount { get; set; }

    [Required]
    [Range(0, 1000000, ErrorMessage = "Foreign sales count must be between 0 and 1,000,000")]
    public int ForeignSalesCount { get; set; }

    [Required]
    [Range(0.01, 1000000, ErrorMessage = "Average sale amount must be between 0.01 and 1,000,000")]
    public decimal AverageSaleAmount { get; set; }
}