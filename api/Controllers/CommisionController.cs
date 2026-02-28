using AvalphaTechnologies.CommissionCalculator.DTOs.RequestDTOs;
using AvalphaTechnologies.CommissionCalculator.DTOs.ResponseDTOs;
using AvalphaTechnologies.CommissionCalculator.Helpers.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AvalphaTechnologies.CommissionCalculator.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CommisionController : ControllerBase
    {
        private readonly ICommissionHelper _commissionHelper;
        public CommisionController(ICommissionHelper helper)
        {
            _commissionHelper = helper;
        }
        [ProducesResponseType(typeof(CommissionRequestDTO), 200)]
        [HttpPost]
        public IActionResult Calculate(CommissionRequestDTO calculationRequest)
        {
            var aCommission = _commissionHelper.CalculateAvalphaTechnologiesCommission(calculationRequest);
            var cCommission = _commissionHelper.CalculateCompetitorCommission(calculationRequest);


            return Ok(new CommissionReponseDTO() { 
                AvalphaTechnologiesCommissionAmount = aCommission,
                CompetitorCommissionAmount = cCommission
            });
        }
    }


    
}
