using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.UserDTOs.Queries;

namespace UserModule.Application.Features.Users.Queries.GetAllUsers;

public record GetAllUsersQuery() : IRequest<Result<IReadOnlyList<UserResponseDto>>>;
