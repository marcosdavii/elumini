using CdbInvestment.Api.Contracts;
using CdbInvestment.Domain;
using Microsoft.AspNetCore.Mvc;

namespace CdbInvestment.Api.Controllers;

[ApiController]
[Route("api/cdb")]
public sealed class CdbController : ControllerBase
{
    private readonly ICdbCalculator _calculator;

    public CdbController(ICdbCalculator calculator)
    {
        _calculator = calculator;
    }

    [HttpPost("calculate")]
    [ProducesResponseType(typeof(CalculateCdbResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<CalculateCdbResponse> Calculate([FromBody] CalculateCdbRequest request)
    {
        try
        {
            var result = _calculator.Calculate(request.InitialValue, request.Months);
            return Ok(new CalculateCdbResponse
            {
                GrossValue = result.GrossValue,
                NetValue = result.NetValue,
                TaxRate = result.TaxRate,
                TaxValue = result.TaxValue
            });
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { error = exception.Message });
        }
    }
}
