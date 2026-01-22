using DDD.Application.Commands;
using DDD.Infrastructure.Projections;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DDD.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IAccountReadRepository _readRepository;

    public AccountsController(IMediator mediator, IAccountReadRepository readRepository)
    {
        _mediator = mediator;
        _readRepository = readRepository;
    }

    [HttpPost]
    public async Task<IActionResult> OpenAccount([FromBody] OpenAccountCommand command)
    {
        try
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetAccount), new { id }, new { id });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{id:guid}/deposit")]
    public async Task<IActionResult> Deposit(Guid id, [FromBody] decimal amount)
    {
        try
        {
            await _mediator.Send(new DepositFundsCommand(id, amount));
            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{id:guid}/withdraw")]
    public async Task<IActionResult> Withdraw(Guid id, [FromBody] decimal amount)
    {
        try
        {
            await _mediator.Send(new WithdrawFundsCommand(id, amount));
            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetAccount(Guid id)
    {
        var account = await _readRepository.GetByIdAsync(id);
        if (account == null) return NotFound();
        return Ok(account);
    }
}
