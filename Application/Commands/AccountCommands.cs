using MediatR;

namespace DDD.Application.Commands;

public record OpenAccountCommand(string Owner, string Currency, decimal InitialBalance) : IRequest<Guid>;
public record DepositFundsCommand(Guid AccountId, decimal Amount) : IRequest;
public record WithdrawFundsCommand(Guid AccountId, decimal Amount) : IRequest;
