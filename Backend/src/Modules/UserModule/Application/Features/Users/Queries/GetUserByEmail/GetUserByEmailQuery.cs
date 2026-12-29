using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.UserDTOs.Queries;

namespace UserModule.Application.Features.Users.Queries.GetUserByEmail;

public record GetUserByEmailQuery(string Email) : IRequest<Result<UserDetailsDto>>;
