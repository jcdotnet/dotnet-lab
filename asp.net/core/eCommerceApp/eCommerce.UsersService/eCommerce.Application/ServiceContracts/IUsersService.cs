using eCommerce.Application.DTO;

namespace eCommerce.Application.ServiceContracts
{
    public interface IUsersService
    {
        Task<UserResponse?> GetUser(Guid userId);

        Task<UserResponse?> GetUserByExternalUserId(string externalUserId);

        // Login is now handled by Microsoft Entra External ID
        //Task<UserResponse?> Login(LoginRequest loginRequest);

        Task<UserResponse?> Register(RegisterRequest registerRequest, string externalUserId, string email);
    }
}
