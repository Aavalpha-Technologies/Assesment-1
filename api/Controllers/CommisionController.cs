
using Microsoft.AspNetCore.Mvc;

namespace AvalphaTechnologies.CommissionCalculator.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommissionController : ControllerBase
    {
        private const decimal AvalphaLocalRate = 0.20m;
        private const decimal AvalphaForeignRate = 0.35m;

        private const decimal CompetitorLocalRate = 0.02m;
        private const decimal CompetitorForeignRate = 0.0755m;

        private const int MaxSalesCount = 1_000_000;
        private const decimal MaxAvgAmount = 10_000_000m;

        [HttpPost("calculate")]
        [ProducesResponseType(typeof(CommissionCalculationResponse), 200)]
        public IActionResult Calculate([FromBody] CommissionCalculationRequest request)
        {
            if (request == null)
                return BadRequest("Request body cannot be null.");

            if (request.LocalSalesCount < 0 || request.ForeignSalesCount < 0)
                return BadRequest("LocalSalesCount and ForeignSalesCount must be >= 0.");

            if (request.LocalSalesCount > MaxSalesCount || request.ForeignSalesCount > MaxSalesCount)
                return BadRequest($"Sales counts must be <= {MaxSalesCount}.");

            if (request.AverageSaleAmount <= 0)
                return BadRequest("AverageSaleAmount must be > 0.");

            if (request.AverageSaleAmount > MaxAvgAmount)
                return BadRequest($"AverageSaleAmount must be <= {MaxAvgAmount}.");

            var local = request.LocalSalesCount;
            var foreign = request.ForeignSalesCount;
            var avg = request.AverageSaleAmount;

            var avalphaLocal = Math.Round(AvalphaLocalRate * local * avg, 2);
            var avalphaForeign = Math.Round(AvalphaForeignRate * foreign * avg, 2);

            var competitorLocal = Math.Round(CompetitorLocalRate * local * avg, 2);
            var competitorForeign = Math.Round(CompetitorForeignRate * foreign * avg, 2);

            return Ok(new CommissionCalculationResponse
            {
                AvalphaLocal = avalphaLocal,
                AvalphaForeign = avalphaForeign,
                CompetitorLocal = competitorLocal,
                CompetitorForeign = competitorForeign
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
        public decimal AvalphaLocal { get; set; }
        public decimal AvalphaForeign { get; set; }
        public decimal AvalphaTechnologiesCommissionAmount => AvalphaLocal + AvalphaForeign;

        public decimal CompetitorLocal { get; set; }
        public decimal CompetitorForeign { get; set; }
        public decimal CompetitorCommissionAmount => CompetitorLocal + CompetitorForeign;
    }
}
