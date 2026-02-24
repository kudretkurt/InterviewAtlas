namespace InterviewAtlas.Application.IdentityAdmin;

public interface IIdentityAdminService
{
    Task<IReadOnlyList<IdentityRoleDto>> GetRolesAsync(CancellationToken ct = default);
    Task<IdentityRoleDto> CreateRoleAsync(CreateRoleRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<IdentityUserDto>> GetUsersAsync(CancellationToken ct = default);
    Task<UserRoleAssignmentDto?> GetUserRoleAssignmentAsync(string userId, CancellationToken ct = default);
    Task<bool> UpdateUserRolesAsync(string userId, UpdateUserRolesRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<RoleClaimDto>?> GetRoleClaimsAsync(string roleId, CancellationToken ct = default);
    Task<RoleClaimDto?> AddRoleClaimAsync(string roleId, CreateRoleClaimRequest request, CancellationToken ct = default);
    Task<bool> RemoveRoleClaimAsync(string roleId, int claimId, CancellationToken ct = default);
}
