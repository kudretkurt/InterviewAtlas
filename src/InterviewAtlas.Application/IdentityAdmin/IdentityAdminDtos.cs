namespace InterviewAtlas.Application.IdentityAdmin;

public sealed record IdentityRoleDto(string Id, string Name);

public sealed record IdentityUserDto(string Id, string Email, string UserName);

public sealed record UserRoleAssignmentDto(string UserId, string Email, IReadOnlyList<string> Roles);

public sealed record RoleClaimDto(int Id, string ClaimType, string ClaimValue);

public sealed record CreateRoleRequest(string Name);

public sealed record UpdateUserRolesRequest(IReadOnlyList<string> Roles);

public sealed record CreateRoleClaimRequest(string ClaimType, string ClaimValue);
