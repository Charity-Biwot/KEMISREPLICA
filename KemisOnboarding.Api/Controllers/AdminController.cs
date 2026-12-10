
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KemisOnboarding.Api.Data;
using KemisOnboarding.Api.Dto;
using KemisOnboarding.Api.Models;

namespace KemisOnboarding.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = AppRoles.Admin)]
public class AdminController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly IPasswordHasher<AppUser> _hasher;

    public AdminController(
        ApplicationDbContext db,
        IPasswordHasher<AppUser> hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    // GET: api/admin/approved-institutions
    [HttpGet("approved-institutions")]
    public async Task<ActionResult<List<ApprovedInstitutionForHoiDto>>>
        GetApprovedInstitutions(CancellationToken ct)
    {
        var institutions = await _db.Institutions
            .AsNoTracking()
            .Where(i => i.Status == OnboardingStatus.Approved)
            .Where(i => !_db.Users.Any(u =>
                u.InstitutionId == i.Id &&
                u.Role == AppRoles.HOI &&
                u.IsActive))
            .OrderBy(i => i.Name)
            .Select(i => new ApprovedInstitutionForHoiDto(
                i.Id,
                i.Name,
                i.Uic,
                i.County,
                i.SubCounty))
            .ToListAsync(ct);

        return Ok(institutions);
    }

    // POST: api/admin/hoi-accounts
    [HttpPost("hoi-accounts")]
    public async Task<ActionResult<HoiAccountResponse>> CreateHoiAccount(
        [FromBody] CreateHoiAccountRequest request,
        CancellationToken ct)
    {
        var fullName = (request.FullName ?? "").Trim();
        var email = (request.Email ?? "").Trim().ToLowerInvariant();
        var password = request.Password ?? "";

        if (request.InstitutionId <= 0)
            return BadRequest(new { message = "Please select a valid institution." });

        if (string.IsNullOrWhiteSpace(fullName))
            return BadRequest(new { message = "Full name is required." });

        if (string.IsNullOrWhiteSpace(email))
            return BadRequest(new { message = "Email is required." });

        if (password.Length < 8)
            return BadRequest(new { message = "Password must contain at least 8 characters." });

        var institution = await _db.Institutions
            .FirstOrDefaultAsync(i => i.Id == request.InstitutionId, ct);

        if (institution == null)
            return NotFound(new { message = "Institution not found." });

        if (institution.Status != OnboardingStatus.Approved)
            return BadRequest(new
            {
                message = "An HOI account can only be created for an approved institution."
            });

        var emailExists = await _db.Users
            .AnyAsync(u => u.Email == email, ct);

        if (emailExists)
            return Conflict(new { message = "An account with this email already exists." });

        var hoiExists = await _db.Users
            .AnyAsync(u =>
                u.InstitutionId == institution.Id &&
                u.Role == AppRoles.HOI &&
                u.IsActive,
                ct);

        if (hoiExists)
            return Conflict(new
            {
                message = "This institution already has an active HOI account."
            });

        var user = new AppUser
        {
            FullName = fullName,
            Email = email,
            Role = AppRoles.HOI,
            InstitutionId = institution.Id,
            County = institution.County,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        user.PasswordHash = _hasher.HashPassword(user, password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);

        var response = new HoiAccountResponse(
            user.Id,
            institution.Id,
            institution.Name,
            user.FullName,
            user.Email,
            user.Role,
            user.CreatedAt
        );

        return Created(
            $"/api/admin/hoi-accounts/{user.Id}",
            response);
    }

    // PUT: api/admin/hoi-accounts/reset-password
    [HttpPut("hoi-accounts/reset-password")]
    public async Task<IActionResult> ResetHoiPassword(
        [FromBody] ResetHoiPasswordRequest request,
        CancellationToken ct)
    {
        var email = (request.Email ?? "").Trim().ToLowerInvariant();
        var newPassword = request.NewPassword ?? "";

        if (string.IsNullOrWhiteSpace(email))
            return BadRequest(new { message = "Email is required." });

        if (newPassword.Length < 8)
            return BadRequest(new
            {
                message = "Password must contain at least 8 characters."
            });

        var user = await _db.Users.FirstOrDefaultAsync(
            u => u.Email == email &&
                 u.Role == AppRoles.HOI &&
                 u.IsActive,
            ct);

        if (user == null)
            return NotFound(new
            {
                message = "Active HOI account not found."
            });

        user.PasswordHash = _hasher.HashPassword(user, newPassword);

        await _db.SaveChangesAsync(ct);

        return Ok(new
        {
            message = "HOI password reset successfully.",
            email = user.Email
        });
    }
}

public record ResetHoiPasswordRequest(
    string Email,
    string NewPassword
);
