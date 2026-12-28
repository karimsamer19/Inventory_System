using Ardalis.Result;
using Mediator;

namespace UserModule.Application.Features.Roles.Queries.ExistsRoleByTitle;

public record ExistsRoleByTitleQuery(string Title) : IRequest<Result<bool>>;
