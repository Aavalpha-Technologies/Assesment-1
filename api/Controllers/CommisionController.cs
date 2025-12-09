using avalpha.models.Requests;
using avalpha.models.Responses;
using Microsoft.AspNetCore.Mvc;

namespace AvalphaTechnologies.CommissionCalculator.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CommisionController : ControllerBase
    {
        [ProducesResponseType(typeof(CommissionCalculationResponse), 200)]
        [HttpPost]
        public IActionResult Calculate(CommissionCalculationRequest calculationRequest)
        {
            return Ok(new CommissionCalculationResponse() {
                LocalSalesCount = calculationRequest.LocalSalesCount
,               ForeignSalesCount = calculationRequest.ForeignSalesCount,
                AverageSaleAmount = calculationRequest.AverageSaleAmount,
                AvalphaCommission = new avalpha.models.DTOs.CommissionBreakdown(),
                CompetitorCommission = new avalpha.models.DTOs.CommissionBreakdown()
            });
        }
    }
}
