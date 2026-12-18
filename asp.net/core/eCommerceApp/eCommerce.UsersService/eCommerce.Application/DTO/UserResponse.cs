namespace eCommerce.Application.DTO;

public record UserResponse(Guid UserId, string? Email, string? UserName, string Gender)
{
}
