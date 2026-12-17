using AutoMapper;
using eCommerce.Application.DTO;
using eCommerce.Application.RepositoryContracts;
using eCommerce.Application.ServiceContracts;
using eCommerce.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace eCommerce.Application.Services;

public class UsersService : IUsersService
{
    private readonly IUsersRepository _usersRepository;
    private readonly IMapper _mapper;

    private readonly PasswordHasher<ApplicationUser> _passwordHasher = new();

    public UsersService(IUsersRepository usersRepository, IMapper mapper)
    {
        _usersRepository = usersRepository;
        _mapper = mapper;
    }

    public async Task<UserDto?> GetUser(Guid userId)
    {
        ApplicationUser? fromRepo = await _usersRepository.GetUserByUserId(userId);

        // mapping from ApplicationUser to UserDto (automapper)
        return _mapper.Map<UserDto>(fromRepo); 
    }

    public async Task<AuthenticationResponse?> Login(LoginRequest loginRequest)
    {
        ApplicationUser? fromRepo = await _usersRepository.GetUserByEmail(
            loginRequest.Email
        );
        if (fromRepo is null) return null;

        var result = _passwordHasher.VerifyHashedPassword(fromRepo, fromRepo.PasswordHash, loginRequest.Password);

        if (result == PasswordVerificationResult.Failed) return null;

        // mapping from ApplicationUser to AuthenticationResponse (automapper)
        return _mapper.Map<AuthenticationResponse>( fromRepo ) with
        {
            Token = "token", Success = true,
        };
    }

    public async Task<AuthenticationResponse?> Register(RegisterRequest registerRequest)
    {
        // mapping from RegisterRequest to ApplicationUser (automapper)
        ApplicationUser user = _mapper.Map<ApplicationUser>(registerRequest);
        user.PasswordHash = _passwordHasher.HashPassword(user, registerRequest.Password);
        ApplicationUser? fromRepo = await _usersRepository.AddUser(user);
        if (fromRepo is null) return null;

        // mapping from ApplicationUser to AuthenticationResponse (automapper)
        return _mapper.Map<AuthenticationResponse>(fromRepo) with
        {
            Token = "token",
            Success = true,
        };
    }
}
