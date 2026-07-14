using Microsoft.AspNetCore.Authorization;
using MovieManagement.Ifrastrstructure.Identity;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace MovieManagement.Ifrastrstructure.Authorization;

public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    private readonly PermissionsService _permissionsService;

    public PermissionAuthorizationHandler(PermissionsService permissionsService)
    {
        _permissionsService = permissionsService;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? context.User.FindFirstValue("sub");

        if (string.IsNullOrEmpty(userId))
        {
            return;
        }

        if (await _permissionsService.HasPermission(userId, requirement.Permission, CancellationToken.None))
        {
            context.Succeed(requirement);
        }
    }
}