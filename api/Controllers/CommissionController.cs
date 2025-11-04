using Microsoft.AspNetCore.Mvc;

namespace AvalphaTechnologies.CommissionCalculator.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CommissionController : ControllerBase
    {
        [ProducesResponseType(typeof(CommissionCalculationResponse), 200)]
        [ProducesResponseType(400)]
        [HttpPost("calculate")]
        public IActionResult Calculate([FromBody] CommissionCalculationRequest request)
        {
            //Input validation
            if (request.LocalSalesCount < 0 || request.ForeignSalesCount < 0 || request.AverageSaleAmount < 0)
            {
                return BadRequest("All input values must be non-negative numbers.");
            }

            if (request.LocalSalesCount > 10000 || request.ForeignSalesCount > 10000)
            {
                return BadRequest("Sales counts are too high. Please check your input.");
            }

            //Commission rates (Avalpha vs Competitor)
            const decimal AvalphaLocalRate = 0.20m;
            const decimal AvalphaForeignRate = 0.35m;
            const decimal CompetitorLocalRate = 0.02m;
            const decimal CompetitorForeignRate = 0.0755m;

            
            var avalphaLocal = AvalphaLocalRate * request.LocalSalesCount * request.AverageSaleAmount;
            var avalphaForeign = AvalphaForeignRate * request.ForeignSalesCount * request.AverageSaleAmount;
            var avalphaTotal = avalphaLocal + avalphaForeign;

            //Competitor calculations
            var competitorLocal = CompetitorLocalRate * request.LocalSalesCount * request.AverageSaleAmount;
            var competitorForeign = CompetitorForeignRate * request.ForeignSalesCount * request.AverageSaleAmount;
            var competitorTotal = competitorLocal + competitorForeign;

            var response = new CommissionCalculationResponse
            {
                AvalphaTechnologiesCommissionAmount = decimal.Round(avalphaTotal, 2),
                CompetitorCommissionAmount = decimal.Round(competitorTotal, 2),
                Details = new CommissionDetails
                {
                    AvalphaLocal = decimal.Round(avalphaLocal, 2),
                    AvalphaForeign = decimal.Round(avalphaForeign, 2),
                    CompetitorLocal = decimal.Round(competitorLocal, 2),
                    CompetitorForeign = decimal.Round(competitorForeign, 2)
                }
            };

            return Ok(response);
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
        public CommissionDetails Details { get; set; }
    }

    public class CommissionDetails
    {
        public decimal AvalphaLocal { get; set; }
        public decimal AvalphaForeign { get; set; }
        public decimal CompetitorLocal { get; set; }
        public decimal CompetitorForeign { get; set; }
    }
}
