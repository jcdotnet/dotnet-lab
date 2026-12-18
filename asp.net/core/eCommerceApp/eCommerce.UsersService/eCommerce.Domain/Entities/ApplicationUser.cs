namespace eCommerce.Domain.Entities;

public class ApplicationUser
{
    public Guid UserId { get; set; }

    // Microsoft Entra External ID identity
    public required string ExternalUserId { get; set; }

    public string? Email { get; set; }

    public string? UserName { get; set; }

    public string? Gender { get; set; }
}
