using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.RoleDTOs.Queries;

namespace UserModule.Application.Features.Roles.Queries.GetAllRoles;

public record GetAllRolesQuery() : IRequest<Result<IReadOnlyList<GetRoleDto>>>;
