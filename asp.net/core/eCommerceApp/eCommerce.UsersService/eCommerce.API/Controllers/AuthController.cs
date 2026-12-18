using eCommerce.Application.DTO;
using eCommerce.Application.ServiceContracts;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace eCommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(IUsersService service, IValidator<RegisterRequest> registerValidator) : ControllerBase
{
    private const string ExternalUserIdClaim = "http://schemas.microsoft.com/identity/claims/objectidentifier";
    private const string EmailClaim = "preferred_username";

    /// <summary>
    /// Registers an Entra user profile in our eCommerce application.
    /// </summary>
    /// <param name="register"></param>
    /// <returns></returns>
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest register)
    {
        if (register is null) return BadRequest("Invalid registration data");

        var validationResult = await registerValidator.ValidateAsync(register);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
        }

        var externalUserId = User.FindFirstValue(ExternalUserIdClaim);
        var email = User.FindFirstValue(EmailClaim);

        if (string.IsNullOrEmpty(externalUserId) || string.IsNullOrEmpty(email))
            return Unauthorized("Required identity claims are missing");

        var userResponse = await service.Register(register, externalUserId, email);

        if (userResponse is null)
            return BadRequest(register);

        return Ok(userResponse);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login()
    {
        return Ok("Authentication is now handled by Microsoft Entra External ID. Please log in there.");
    }
}
