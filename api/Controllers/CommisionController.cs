using Microsoft.AspNetCore.Mvc;
using AvalphaTechnologies.CommissionCalculator.Services;

namespace AvalphaTechnologies.CommissionCalculator.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CommisionController : ControllerBase
    {
        private readonly ICommissionCalculatorService _calculatorService;

        public CommisionController(ICommissionCalculatorService calculatorService)
        {
            _calculatorService = calculatorService;
        }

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

            // Calculate commissions using service
            var (avalphaTechnologies, competitor) = _calculatorService.CalculateCommissions(
                calculationRequest.LocalSalesCount,
                calculationRequest.ForeignSalesCount,
                calculationRequest.AverageSaleAmount);

            return Ok(new CommissionCalculationResponse()
            {
                AvalphaTechnologiesCommissionAmount = avalphaTechnologies,
                CompetitorCommissionAmount = competitor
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
