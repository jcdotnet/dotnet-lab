using AutoMapper;
using eCommerce.Application.DTO;
using eCommerce.Application.RepositoryContracts;
using eCommerce.Application.ServiceContracts;
using eCommerce.Domain.Entities;

namespace eCommerce.Application.Services;

public class UsersService(IUsersRepository usersRepository, IMapper mapper) : IUsersService
{

    public async Task<UserResponse?> GetUser(Guid userId)
    {
        ApplicationUser? fromRepo = await usersRepository.GetUserByUserId(userId);

        return mapper.Map<UserResponse>(fromRepo); 
    }

    public async Task<UserResponse?> GetUserByExternalUserId(string externalUserId)
    {
        ApplicationUser? fromRepo = await usersRepository.GetUserByExternalUserId(externalUserId);

        return mapper.Map<UserResponse>(fromRepo);
    }

    public async Task<UserResponse?> Register(RegisterRequest registerRequest, 
        string externalUserId, string email)
    {
        // mapping from RegisterRequest to ApplicationUser (automapper)
        ApplicationUser user = mapper.Map<ApplicationUser>(registerRequest);
        user.ExternalUserId = externalUserId;
        user.Email = email;

        ApplicationUser? fromRepo = await usersRepository.AddUser(user);
        if (fromRepo is null) return null;

        // mapping from ApplicationUser to UserResponse (automapper)
        return mapper.Map<UserResponse>(fromRepo);
    }
}
