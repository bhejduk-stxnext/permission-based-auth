using Microsoft.AspNetCore.Authorization;

namespace PermissionAuth.Auth;

/// <summary>
///     <see cref="HasPermissionAttribute" /> handler, containing actual logic for checking permission requirement.
/// </summary>
internal class HasPermissionAuthorizationHandler : AuthorizationHandler<HasPermissionAttribute>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, HasPermissionAttribute requirement)
    {
        var userPermissions = context
            .User.Claims.Where(c => c.Type == KnownClaims.Permissions)
            .Select(c => c.Value)
            .ToList();

        var notIncludedPermissions = requirement
            .Permissions.Except(userPermissions)
            .ToList();

        if (notIncludedPermissions.Count == 0)
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}