using Microsoft.AspNetCore.Mvc;

namespace AvalphaTechnologies.CommissionCalculator.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CommisionController : ControllerBase
    {
        private const decimal AvalphaLocalRate = 0.20m;       // 20%
        private const decimal AvalphaForeignRate = 0.35m;     // 35%
        private const decimal CompetitorLocalRate = 0.02m;    // 2%
        private const decimal CompetitorForeignRate = 0.0755m; // 7.55%

        [ProducesResponseType(typeof(CommissionCalculationResponse), 200)]
        [HttpPost("calculate")]
        public IActionResult Calculate([FromBody] CommissionCalculationRequest calculationRequest)
        {
            // Validation
            var errors = Validate(calculationRequest);
            if (errors.Any())
            {
                return BadRequest(new { errors });
            }

            // Avalpha calculations
            decimal avalphaLocal = AvalphaLocalRate * calculationRequest.LocalSalesCount * calculationRequest.AverageSaleAmount;
            decimal avalphaForeign = AvalphaForeignRate * calculationRequest.ForeignSalesCount * calculationRequest.AverageSaleAmount;
            decimal avalphaTotal = avalphaLocal + avalphaForeign;

            // Competitor calculations
            decimal competitorLocal = CompetitorLocalRate * calculationRequest.LocalSalesCount * calculationRequest.AverageSaleAmount;
            decimal competitorForeign = CompetitorForeignRate * calculationRequest.ForeignSalesCount * calculationRequest.AverageSaleAmount;
            decimal competitorTotal = competitorLocal + competitorForeign;

            var response = new CommissionCalculationResponse
            {
                AvalphaTechnologiesCommissionAmount = decimal.Round(avalphaTotal, 2, MidpointRounding.AwayFromZero),
                CompetitorCommissionAmount = decimal.Round(competitorTotal, 2, MidpointRounding.AwayFromZero)
            };

            return Ok(response);
        }

        private List<string> Validate(CommissionCalculationRequest req)
        {
            var errors = new List<string>();

            if (req == null)
            {
                errors.Add("Request body is missing.");
                return errors;
            }

            if (req.LocalSalesCount < 0)
                errors.Add("LocalSalesCount must be ≥ 0.");
            if (req.ForeignSalesCount < 0)
                errors.Add("ForeignSalesCount must be ≥ 0.");
            if (req.AverageSaleAmount < 0)
                errors.Add("AverageSaleAmount must be ≥ 0.");

            const int MaxCount = 1000000;
            const decimal MaxAmount = 10000000m;
            if (req.LocalSalesCount > MaxCount)
                errors.Add($"LocalSalesCount must be ≤ {MaxCount}.");
            if (req.ForeignSalesCount > MaxCount)
                errors.Add($"ForeignSalesCount must be ≤ {MaxCount}.");
            if (req.AverageSaleAmount > MaxAmount)
                errors.Add($"AverageSaleAmount must be ≤ {MaxAmount}.");

            return errors;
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
