using System.Security.Claims;
using InterviewAtlas.Application.IdentityAdmin;
using InterviewAtlas.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace InterviewAtlas.Infrastructure.Services;

internal sealed class IdentityAdminService : IIdentityAdminService
{
    private readonly AppDbContext _db;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public IdentityAdminService(AppDbContext db, RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _roleManager = roleManager;
        _userManager = userManager;
    }

    public async Task<IReadOnlyList<IdentityRoleDto>> GetRolesAsync(CancellationToken ct = default)
    {
        return await _roleManager.Roles
            .AsNoTracking()
            .OrderBy(r => r.Name)
            .Select(r => new IdentityRoleDto(r.Id, r.Name ?? string.Empty))
            .ToListAsync(ct);
    }

    public async Task<IdentityRoleDto> CreateRoleAsync(CreateRoleRequest request, CancellationToken ct = default)
    {
        var roleName = request.Name?.Trim();
        if (string.IsNullOrWhiteSpace(roleName))
            throw new InvalidOperationException("Role name is required.");

        var existing = await _roleManager.FindByNameAsync(roleName);
        if (existing is not null)
            throw new InvalidOperationException("Role already exists.");

        var role = new IdentityRole(roleName);
        var result = await _roleManager.CreateAsync(role);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));

        return new IdentityRoleDto(role.Id, role.Name ?? roleName);
    }

    public async Task<IReadOnlyList<IdentityUserDto>> GetUsersAsync(CancellationToken ct = default)
    {
        return await _db.Users
            .AsNoTracking()
            .OrderBy(u => u.Email)
            .ThenBy(u => u.UserName)
            .Select(u => new IdentityUserDto(
                u.Id,
                u.Email ?? string.Empty,
                u.UserName ?? string.Empty))
            .ToListAsync(ct);
    }

    public async Task<UserRoleAssignmentDto?> GetUserRoleAssignmentAsync(string userId, CancellationToken ct = default)
    {
        var user = await _db.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new { u.Id, u.Email })
            .SingleOrDefaultAsync(ct);

        if (user is null)
            return null;

        var userEntity = await _userManager.FindByIdAsync(userId);
        if (userEntity is null)
            return null;

        var roles = await _userManager.GetRolesAsync(userEntity);
        return new UserRoleAssignmentDto(user.Id, user.Email ?? string.Empty, roles.OrderBy(x => x).ToList());
    }

    public async Task<bool> UpdateUserRolesAsync(string userId, UpdateUserRolesRequest request, CancellationToken ct = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return false;

        var requestedRoles = (request.Roles ?? Array.Empty<string>())
            .Where(r => !string.IsNullOrWhiteSpace(r))
            .Select(r => r.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var knownRoles = await _roleManager.Roles
            .AsNoTracking()
            .Select(r => r.Name)
            .Where(n => n != null)
            .Select(n => n!)
            .ToListAsync(ct);

        var unknown = requestedRoles
            .Where(r => !knownRoles.Contains(r, StringComparer.OrdinalIgnoreCase))
            .ToArray();

        if (unknown.Length > 0)
            throw new InvalidOperationException($"Unknown roles: {string.Join(", ", unknown)}");

        var currentRoles = await _userManager.GetRolesAsync(user);

        var toAdd = requestedRoles
            .Where(r => !currentRoles.Contains(r, StringComparer.OrdinalIgnoreCase))
            .ToArray();

        var toRemove = currentRoles
            .Where(r => !requestedRoles.Contains(r, StringComparer.OrdinalIgnoreCase))
            .ToArray();

        if (toAdd.Length > 0)
        {
            var add = await _userManager.AddToRolesAsync(user, toAdd);
            if (!add.Succeeded)
                throw new InvalidOperationException(string.Join("; ", add.Errors.Select(e => e.Description)));
        }

        if (toRemove.Length > 0)
        {
            var remove = await _userManager.RemoveFromRolesAsync(user, toRemove);
            if (!remove.Succeeded)
                throw new InvalidOperationException(string.Join("; ", remove.Errors.Select(e => e.Description)));
        }

        return true;
    }

    public async Task<IReadOnlyList<RoleClaimDto>?> GetRoleClaimsAsync(string roleId, CancellationToken ct = default)
    {
        var role = await _roleManager.FindByIdAsync(roleId);
        if (role is null)
            return null;

        return await _db.RoleClaims
            .AsNoTracking()
            .Where(c => c.RoleId == roleId)
            .OrderBy(c => c.Id)
            .Select(c => new RoleClaimDto(
                c.Id,
                c.ClaimType ?? string.Empty,
                c.ClaimValue ?? string.Empty))
            .ToListAsync(ct);
    }

    public async Task<RoleClaimDto?> AddRoleClaimAsync(string roleId, CreateRoleClaimRequest request,
        CancellationToken ct = default)
    {
        var role = await _roleManager.FindByIdAsync(roleId);
        if (role is null)
            return null;

        var claimType = request.ClaimType?.Trim();
        var claimValue = request.ClaimValue?.Trim();

        if (string.IsNullOrWhiteSpace(claimType) || string.IsNullOrWhiteSpace(claimValue))
            throw new InvalidOperationException("Claim type and claim value are required.");

        var exists = await _db.RoleClaims
            .AsNoTracking()
            .AnyAsync(c => c.RoleId == roleId && c.ClaimType == claimType && c.ClaimValue == claimValue, ct);

        if (exists)
            throw new InvalidOperationException("Role claim already exists.");

        var add = await _roleManager.AddClaimAsync(role, new Claim(claimType, claimValue));
        if (!add.Succeeded)
            throw new InvalidOperationException(string.Join("; ", add.Errors.Select(e => e.Description)));

        var created = await _db.RoleClaims
            .AsNoTracking()
            .Where(c => c.RoleId == roleId && c.ClaimType == claimType && c.ClaimValue == claimValue)
            .OrderByDescending(c => c.Id)
            .Select(c => new RoleClaimDto(c.Id, c.ClaimType ?? string.Empty, c.ClaimValue ?? string.Empty))
            .FirstOrDefaultAsync(ct);

        return created;
    }

    public async Task<bool> RemoveRoleClaimAsync(string roleId, int claimId, CancellationToken ct = default)
    {
        var claim = await _db.RoleClaims
            .SingleOrDefaultAsync(c => c.RoleId == roleId && c.Id == claimId, ct);

        if (claim is null)
            return false;

        _db.RoleClaims.Remove(claim);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
