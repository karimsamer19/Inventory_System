using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.Authentication.Queries.GetCurrentUser;

namespace UserModule.Application.Features.Authentication.Queries.GetCurrentUser;

public record GetCurrentUserQuery() : IRequest<Result<GetCurrentUserResponseDto>>;
