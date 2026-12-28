using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.RoleDTOs.Queries;

namespace UserModule.Application.Features.Roles.Queries.GetRoleByTitle;

public record GetRoleByTitleQuery(string Title) : IRequest<Result<GetRoleDto>>;
