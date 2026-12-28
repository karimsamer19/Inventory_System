using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.RoleDTOs.Queries;

namespace UserModule.Application.Features.Roles.Queries.GetRoleById;

public record GetRoleByIdQuery(Guid Id) : IRequest<Result<GetDetailsRoleDto>>;
