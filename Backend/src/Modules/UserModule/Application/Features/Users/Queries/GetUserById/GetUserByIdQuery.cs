using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.UserDTOs.Queries;

namespace UserModule.Application.Features.Users.Queries.GetUserById;

public record class GetUserByIdQuery(string Id) : IRequest<Result<UserDetailsDto>>;
