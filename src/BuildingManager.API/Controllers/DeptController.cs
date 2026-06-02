[Route("api/[controller]")]
[ApiController]
public class DebtsController : ControllerBase
{
    private readonly IMediator _mediator;
    
    [HttpGet("unit/{unitId}")]
    public async Task<IActionResult> GetUnitDebts(int unitId)
    {
        var debts = await _mediator.Send(new GetUnitDebtsQuery { UnitId = unitId });
        return Ok(debts);
    }

    [HttpPost("{debtId}/pay")]
    public async Task<IActionResult> PayDebt(int debtId, [FromBody] PayDebtCommand command)
    {
        command.DebtId = debtId;
        var result = await _mediator.Send(command);
        return Ok(result);
    }
}