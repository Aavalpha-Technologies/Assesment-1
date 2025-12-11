using Microsoft.AspNetCore.Mvc;

namespace AvalphaTechnologies.CommissionCalculator.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CommisionController : ControllerBase
    {
        [HttpPost("calculate")]
        [ProducesResponseType(typeof(CommissionCalculationResponse), 200)]
        public IActionResult Calculate(CommissionCalculationRequest calculationRequest)
        {
            if (calculationRequest.LocalSalesCount < 0 ||
                calculationRequest.ForeignSalesCount < 0 ||
                calculationRequest.AverageSaleAmount < 0)  
            {
                return BadRequest("Inputs cannot be negative.");
            }

            if (calculationRequest.AverageSaleAmount > 1_000_000)
            {
                return BadRequest("Average sale amount is too large.");
            }

            const decimal AvalphaLocalRate = 0.20m;
            const decimal AvalphaForeignRate = 0.35m;

            const decimal CompetitorLocalRate = 0.02m;
            const decimal CompetitorForeignRate = 0.0755m;

            // Avalpha Calculations
            var avalphaLocal = calculationRequest.LocalSalesCount * calculationRequest.AverageSaleAmount * AvalphaLocalRate;
            var avalphaForeign = calculationRequest.ForeignSalesCount * calculationRequest.AverageSaleAmount * AvalphaForeignRate;
            var avalphaTotal = avalphaLocal + avalphaForeign;

            // Competitor Calculations
            var competitorLocal = calculationRequest.LocalSalesCount * calculationRequest.AverageSaleAmount * CompetitorLocalRate;
            var competitorForeign = calculationRequest.ForeignSalesCount * calculationRequest.AverageSaleAmount * CompetitorForeignRate;
            var competitorTotal = competitorLocal + competitorForeign;

            // Building Response
            var result = new CommissionCalculationResponse
            {
                AvalphaTechnologiesCommissionAmount = avalphaTotal,

                CompetitorCommissionAmount = competitorTotal
            };

            return Ok(result);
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
