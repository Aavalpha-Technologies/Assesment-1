using Microsoft.AspNetCore.Mvc;

namespace AvalphaTechnologies.CommissionCalculator.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CommisionController : ControllerBase
    {
        [ProducesResponseType(typeof(CommissionCalculationResponse), 200)]
        [ProducesResponseType(400)]
        [HttpPost]
        public IActionResult Calculate(CommissionCalculationRequest calculationRequest)
        {
            // Input validation and Edge case handling
            if (calculationRequest == null)
                return BadRequest(new { error = "Request body is required" });

            if (calculationRequest.LocalSalesCount < 0 || calculationRequest.ForeignSalesCount < 0)
                return BadRequest(new { error = "Sales counts must be non-negative" });

            if (calculationRequest.AverageSaleAmount < 0)
                return BadRequest(new { error = "Average sale amount must be non-negative" });

            if (calculationRequest.AverageSaleAmount > 1000000)
                return BadRequest(new { error = "Average sale amount exceeds maximum allowed value (£1,000,000)" });

            if (calculationRequest.LocalSalesCount > 1000000 || calculationRequest.ForeignSalesCount > 1000000)
                return BadRequest(new { error = "Sales count exceeds maximum allowed value (1,000,000)" });

            // Avalpha Technologies commission
            decimal avalphaTechnologiesCommission = 
                (calculationRequest.LocalSalesCount * calculationRequest.AverageSaleAmount * 0.20m) +
                (calculationRequest.ForeignSalesCount * calculationRequest.AverageSaleAmount * 0.35m);

            // Competitor commission
            decimal competitorCommission =
                (calculationRequest.LocalSalesCount * calculationRequest.AverageSaleAmount * 0.02m) +
                (calculationRequest.ForeignSalesCount * calculationRequest.AverageSaleAmount * 0.0755m);

            return Ok(new CommissionCalculationResponse()
            {
                AvalphaTechnologiesCommissionAmount = Math.Round(avalphaTechnologiesCommission, 2),
                CompetitorCommissionAmount = Math.Round(competitorCommission, 2)
            });
        }
    }

    public class CommissionCalculationRequest
    {
        public int LocalSalesCount { get; set; }
        public int ForeignSalesCount { get; set; }
        public decimal AverageSaleAmount { get; set; }
    }

    public class CommissionCalculationResponse
    {
        public decimal AvalphaTechnologiesCommissionAmount { get; set; }

        public decimal CompetitorCommissionAmount { get; set; }
    }
}
