using Chains.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Chains.Controllers;

public record AdminUserResponse(string Id, string UserName, string Email, string? PlayerName, IList<string> Roles);

[ApiController]
[Route("api/admin")]
[Authorize(Roles = Roles.Admin)]
public class AdminController(UserManager<AppUser> userManager) : ControllerBase
{
    [HttpGet("users")]
    public async Task<IEnumerable<AdminUserResponse>> GetUsers()
    {
        var users = await userManager.Users.Include(u => u.Player).OrderBy(u => u.Email).ToListAsync();

        var result = new List<AdminUserResponse>();
        foreach (var user in users)
        {
            result.Add(new AdminUserResponse(
                user.Id, user.UserName!, user.Email!, user.Player?.Name, await userManager.GetRolesAsync(user)));
        }

        return result;
    }

    [HttpPut("users/{id}/admin")]
    public async Task<IActionResult> GrantAdmin(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        if (!await userManager.IsInRoleAsync(user, Roles.Admin))
        {
            await userManager.AddToRoleAsync(user, Roles.Admin);
            await userManager.UpdateSecurityStampAsync(user);
        }

        return NoContent();
    }

    [HttpDelete("users/{id}/admin")]
    public async Task<IActionResult> RevokeAdmin(string id)
    {
        if (id == userManager.GetUserId(User))
        {
            return BadRequest(new { message = "You cannot revoke your own admin role." });
        }

        var user = await userManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        if (await userManager.IsInRoleAsync(user, Roles.Admin))
        {
            await userManager.RemoveFromRoleAsync(user, Roles.Admin);
            await userManager.UpdateSecurityStampAsync(user);
        }

        return NoContent();
    }
}
