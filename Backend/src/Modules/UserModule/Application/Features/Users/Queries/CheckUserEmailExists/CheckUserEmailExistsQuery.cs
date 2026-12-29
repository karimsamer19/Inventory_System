using Ardalis.Result;
using Mediator;

namespace UserModule.Application.Features.Users.Queries.CheckUserEmailExists;

public record class CheckUserEmailExistsQuery(string Email) : IRequest<Result<bool>>;
