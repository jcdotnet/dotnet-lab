using AutoMapper;
using eCommerce.Application.DTO;
using eCommerce.Application.RepositoryContracts;
using eCommerce.Domain.Entities;
using FluentAssertions;
using Moq;

using UsersServiceClass = eCommerce.Application.Services.UsersService;

namespace UsersService.Test;

public class UsersServiceTest
{
    private readonly Mock<IUsersRepository> _usersRepositoryMock;
    private readonly Mock<IMapper> _mapperMock;

    private readonly UsersServiceClass _service;

    public UsersServiceTest()
    {
        _usersRepositoryMock = new Mock<IUsersRepository>();
        _mapperMock = new Mock<IMapper>();

        _service = new UsersServiceClass(_usersRepositoryMock.Object, _mapperMock.Object);
    }

    #region GetUser

    [Fact]
    public async Task GetUser_ShouldReturnUser_WhenUserExists()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var applicationUser = new ApplicationUser { UserId = userId, ExternalUserId = "test" };
        var userResponse = new UserResponse(userId, "john@example.com", "John", "Male");

        _usersRepositoryMock.Setup(r => r.GetUserByUserId(userId)).ReturnsAsync(applicationUser);
        _mapperMock.Setup(m => m.Map<UserResponse>(applicationUser)).Returns(userResponse);

        // Act
        var user = await _service.GetUser(userId);

        // Assert
        user.Should().Be(userResponse);
    }

    [Fact]
    public async Task GetUser_ShouldReturnNull_WhenUserDoesNotExists()
    {
        // Arrange
        var userId = Guid.NewGuid();
        ApplicationUser? applicationUser = null;

        _usersRepositoryMock.Setup(r => r.GetUserByUserId(userId)).ReturnsAsync(applicationUser);

        // Act
        var user = await _service.GetUser(userId);

        // Assert
        user.Should().BeNull();
    }

    #endregion

    #region Register

    [Fact]
    public async Task Register_ShouldReturnUserResponse_WhenSuccessful()
    {
        // Arrange
        var registerRequest = new RegisterRequest("John", GenderOptions.Male);
        var applicationUser = new ApplicationUser
        {
            UserId = Guid.NewGuid(),
            ExternalUserId = "entra-user-id", 
            UserName = registerRequest.UserName,
            Gender = registerRequest.Gender.ToString(),
        };

        var userResponse = new UserResponse(
            applicationUser.UserId,
            applicationUser.Email,
            applicationUser.UserName,
            applicationUser.Gender
        );

        _mapperMock.Setup(m => m.Map<ApplicationUser>(registerRequest)).Returns(applicationUser);
        _usersRepositoryMock.Setup(r => r.AddUser(applicationUser)).ReturnsAsync(applicationUser);
        _mapperMock.Setup(m => m.Map<UserResponse>(applicationUser)).Returns(userResponse);

        // Act
        var result = await _service.Register(registerRequest, "entra-user-id", "john@example.com");

        // Assert
        result.Should().Be(userResponse);
    }

    [Fact]
    public async Task Register_ShouldReturnNull_WhenUserNotRegistered()
    {
        // Arrange
        var registerRequest = new RegisterRequest("John", GenderOptions.Male);
        var applicationUser = new ApplicationUser
        {
            UserId = Guid.NewGuid(),
            ExternalUserId = "entra-user-id",
            UserName = registerRequest.UserName,
            Gender = registerRequest.Gender.ToString(),
        };

        _mapperMock.Setup(m => m.Map<ApplicationUser>(registerRequest)).Returns(applicationUser);
        _usersRepositoryMock.Setup(r => r.AddUser(applicationUser)).ReturnsAsync((ApplicationUser?)null);

        // Act
        var result = await _service.Register(registerRequest, "entra-user-id", "john@example.com");

        // Assert
        result.Should().BeNull();
    }

    #endregion
}
