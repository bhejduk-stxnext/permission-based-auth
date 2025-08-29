using Microsoft.AspNetCore.Authorization;

namespace PermissionAuth.Auth;

/// <summary>
///     <see cref="IAuthorizationRequirement" /> for checking is claim bearer has required permission.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
internal sealed class HasPermissionAttribute : AuthorizeAttribute, IAuthorizationRequirement, IAuthorizationRequirementData
{
    public const string HasPermissionPolicyName = "HasPermission";

    public HasPermissionAttribute(string permission)
    {
        Permissions = [permission];
    }

    public HasPermissionAttribute(params IReadOnlyList<string> permissions)
    {
        Permissions = permissions;
    }

    public IReadOnlyList<string> Permissions { get; set; }

    public IEnumerable<IAuthorizationRequirement> GetRequirements()
    {
        yield return this;
    }
}