using Microsoft.AspNetCore.Mvc;
using AvalphaTechnologies.CommissionCalculator.Models;
using AvalphaTechnologies.CommissionCalculator.Services;

namespace AvalphaTechnologies.CommissionCalculator.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CommissionController : ControllerBase
    {
        private readonly ICommissionService _commissionService;

        public CommissionController(ICommissionService commissionService)
        {
            _commissionService = commissionService;
        }


        [ProducesResponseType(typeof(CommissionCalculationResponse), 200)]
        [HttpPost]
        public IActionResult Calculate(CommissionCalculationRequest calculationRequest)
        {
            try
            {
                var result = _commissionService.CalculateCommission(calculationRequest);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }

    // public class CommissionCalculationRequest
    // {
    //     public int LocalSalesCount { get; set; }
    //     public int ForeignSalesCount { get; set; }
    //     public decimal AverageSaleAmount { get; set; }
    // }

    // public class CommissionCalculationResponse
    // {
    //     public decimal AvalphaTechnologiesCommissionAmount { get; set; }

    //     public decimal CompetitorCommissionAmount { get; set; }
    // }
}
