using UserModule.Application.DTOs.UserDTOs.Queries;
using UserModule.Application.Features.Common.Mapping;
using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Users.Queries.GetUserByEmail;

public class GetUserbyEmailHandler(IUserRepository Repository)
{
    public async Task<UserDetailsDto?> Handle(
        GetUserByEmailQuery query, CancellationToken cancellationToken)
    {
        var user = await Repository.GetByEmailAsync(query.Email, cancellationToken);
        
        if (user == null)
            return null;
        
        return UserMapper.ToDetailsDto(user);
    }
}
