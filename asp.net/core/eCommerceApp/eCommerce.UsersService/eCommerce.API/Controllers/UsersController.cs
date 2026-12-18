using eCommerce.Application.ServiceContracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace eCommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController(IUsersService service) : ControllerBase
{
    private const string ExternalUserIdClaim = "http://schemas.microsoft.com/identity/claims/objectidentifier";

    [HttpGet("me")]
    [Authorize(Policy = "ApiAccess")]
    public async Task<IActionResult> GetMe()
    {
        var externalUserId = User.FindFirstValue(ExternalUserIdClaim);

        if (string.IsNullOrEmpty(externalUserId))
            return Unauthorized("User identity not found");

        var userResponse = await service.GetUserByExternalUserId(externalUserId);

        if (userResponse is null) return NotFound(userResponse);

        return Ok(userResponse);
    }

    [HttpGet("{userId:guid}")]
    [Authorize(Policy = "ApiAccess")]
    public async Task<IActionResult> GetUser(Guid userId)
    {
        if (userId  == Guid.Empty) return BadRequest("Invalid user");
        var user = await service.GetUser(userId);
        if (user == null) return NotFound(user);
        return Ok(user);
    }

    [HttpGet("claims")]
    [Authorize]
    public IActionResult GetClaims()
    {
        return Ok(User.Claims.Select(c => new
        {
            c.Type,
            c.Value
        }));
    }

}
