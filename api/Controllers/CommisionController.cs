using Microsoft.AspNetCore.Mvc;
using AvalphaTechnologies.Services;

namespace AvalphaTechnologies.Controllers
{
[ApiController]
[Route("[controller]")]
public class CommisionController : ControllerBase
{
    private readonly ICommissionCalculator _calculator;

    public CommisionController(ICommissionCalculator calculator)
    {
        _calculator = calculator;
    }

    [ProducesResponseType(typeof(CommissionCalculationResponse), 200)]
    [HttpPost]
    public IActionResult Calculate([FromBody] CommissionCalculationRequest request)
    {
        if (request == null) return BadRequest();

        var result = _calculator.Calculate(request);
        return Ok(result);
    }
}
}
