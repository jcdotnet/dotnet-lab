namespace eCommerce.Application.DTO;

public record RegisterRequest
(
    string? Email, string Password, string? UserName, GenderOptions Gender
);

