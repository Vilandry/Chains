using System.ComponentModel.DataAnnotations;
using Chains.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace Chains.Controllers;

#region Request and response models

public record RegisterRequest(
    [Required, StringLength(20, MinimumLength = 3), RegularExpression("^[A-Za-z0-9_-]+$",
        ErrorMessage = "Username may only contain letters, digits, '_' and '-'.")] string UserName,
    [Required, EmailAddress, StringLength(254)] string Email,
    [Required] string ConfirmEmail,
    [Required, StringLength(128)] string Password,
    [Required] string ConfirmPassword,
    bool AcceptTerms);

public record LoginRequest(
    [Required, StringLength(254)] string Identifier,
    [Required, StringLength(128)] string Password,
    bool RememberMe = false);

/// <summary>The signed-in account. <c>HasPlayer</c> tells the client whether to show character creation.</summary>
public record CurrentUserResponse(string UserName, string Email, bool HasPlayer, IList<string> Roles);

#endregion

/// <summary>
/// Accounts: register (step 1 of 2), log in, log out and "who am I".
/// Authentication uses ASP.NET Identity with an HttpOnly cookie; see Program.cs for the cookie settings.
/// </summary>
[ApiController]
[Route("api/auth")]
public class AuthController(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager) : ControllerBase
{
    private static readonly string[] ReservedUserNames =
        ["admin", "administrator", "root", "system", "moderator", "support"];

    #region Registration

    /// <summary>Creates the account and signs it in. The character is created afterwards via <c>POST /api/player</c>.</summary>
    [HttpPost("register")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        if (!string.Equals(request.Email, request.ConfirmEmail, StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(nameof(request.ConfirmEmail), "Email addresses do not match.");
        }

        if (request.Password != request.ConfirmPassword)
        {
            ModelState.AddModelError(nameof(request.ConfirmPassword), "Passwords do not match.");
        }

        if (!request.AcceptTerms)
        {
            ModelState.AddModelError(nameof(request.AcceptTerms), "You must accept the terms and conditions.");
        }

        if (ReservedUserNames.Contains(request.UserName, StringComparer.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(nameof(request.UserName), "This username is reserved.");
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var user = new AppUser
        {
            UserName = request.UserName,
            Email = request.Email,
            TermsAcceptedAtUtc = DateTime.UtcNow,
        };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(FieldFor(error.Code), error.Description);
            }

            return ValidationProblem(ModelState);
        }

        await userManager.AddToRoleAsync(user, Roles.Player);
        await signInManager.SignInAsync(user, isPersistent: false);
        return Ok(await BuildResponseAsync(user));
    }

    #endregion

    #region Login and logout

    /// <summary>Signs in with a username or an email address.</summary>
    /// <response code="401">Unknown account or wrong password (deliberately the same answer for both).</response>
    /// <response code="423">Too many failed attempts; the account is locked for a while.</response>
    [HttpPost("login")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var identifier = request.Identifier.Trim();
        var user = identifier.Contains('@')
            ? await userManager.FindByEmailAsync(identifier)
            : await userManager.FindByNameAsync(identifier);

        if (user is null)
        {
            // Hash anyway so unknown accounts take as long as wrong passwords.
            userManager.PasswordHasher.HashPassword(new AppUser(), request.Password);
            return InvalidCredentials();
        }

        var result = await signInManager.PasswordSignInAsync(
            user, request.Password, request.RememberMe, lockoutOnFailure: true);

        if (result.IsLockedOut)
        {
            return StatusCode(StatusCodes.Status423Locked, new { message = "Account temporarily locked." });
        }

        return result.Succeeded ? Ok(await BuildResponseAsync(user)) : InvalidCredentials();
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return NoContent();
    }

    #endregion

    #region Current user

    /// <summary>The signed-in account. The client calls this on startup to restore the session.</summary>
    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var userId = userManager.GetUserId(User);
        var user = await userManager.Users.FirstOrDefaultAsync(u => u.Id == userId);
        return user is null ? Unauthorized() : Ok(await BuildResponseAsync(user));
    }

    #endregion

    #region Helpers

    private IActionResult InvalidCredentials() =>
        Unauthorized(new { message = "Invalid credentials." });

    // Identity reports errors by code (e.g. "DuplicateEmail"); map them to the form field they belong to.
    private static string FieldFor(string identityErrorCode) => identityErrorCode switch
    {
        "DuplicateUserName" or "InvalidUserName" => nameof(RegisterRequest.UserName),
        "DuplicateEmail" or "InvalidEmail" => nameof(RegisterRequest.Email),
        _ when identityErrorCode.StartsWith("Password") => nameof(RegisterRequest.Password),
        _ => string.Empty,
    };

    private async Task<CurrentUserResponse> BuildResponseAsync(AppUser user)
    {
        var roles = await userManager.GetRolesAsync(user);
        var hasPlayer = await userManager.Users.AnyAsync(u => u.Id == user.Id && u.Player != null);
        return new CurrentUserResponse(user.UserName!, user.Email!, hasPlayer, roles);
    }

    #endregion
}
