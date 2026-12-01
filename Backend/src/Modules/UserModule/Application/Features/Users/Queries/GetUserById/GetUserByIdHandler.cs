using UserModule.Application.Common.Mappings;
using UserModule.Application.DTOs.UserDTOs.Queries;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Domain.Entities;
namespace UserModule.Application.Features.Users.Queries.GetUserById;

public class GetUserByIdHandler(IUserRepository Repository)
{
    public async Task<UserDetailsDto?> Handle(
        GetUserByIdQuery query, CancellationToken cancellationToken)
    {
        User? user = await Repository.GetByIdAsync(query.Id, cancellationToken);

        if (user == null)
            return null;

        return UserMapper.ToDetailsDto(user);
    }
}
