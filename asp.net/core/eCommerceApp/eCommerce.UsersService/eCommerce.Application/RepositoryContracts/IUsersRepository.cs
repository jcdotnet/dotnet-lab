using eCommerce.Domain.Entities;

namespace eCommerce.Application.RepositoryContracts;

public interface IUsersRepository
{
    Task<ApplicationUser?> AddUser(ApplicationUser user);

    Task<ApplicationUser?> GetUserByEmail(string? email);

    Task<ApplicationUser?> GetUserByUserId(Guid? userId);

    Task<ApplicationUser?> GetUserByExternalUserId(string externalUserId);
}