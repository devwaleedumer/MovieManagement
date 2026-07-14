using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MovieManagement.Application.Common;
using MovieManagement.Application.Exceptions;
using MovieManagement.Ifrastrstructure.Common.Constants;
using MovieManagement.Ifrastrstructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieManagement.Ifrastrstructure.Identity;

public class PermissionsService
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly ApplicationDbContext _context;

    public PermissionsService(UserManager<IdentityUser> userManager, ApplicationDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    public async Task<bool> HasPermission(string userId, string permission, CancellationToken ct) =>
        (await GetAllPermissionsAsync(userId, ct)).Contains(permission);

    public async Task<List<string>> GetAllPermissionsAsync(string userId, CancellationToken ct)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new UnauthorizedException();

        var userRoles = await _userManager.GetRolesAsync(user);

        if (userRoles.Count == 0)
        {
            return [];
        }

        var roleIds = await _context.Roles
            .Where(role => userRoles.Contains(role.Name!))
            .Select(role => role.Id)
            .Distinct()
            .ToListAsync(ct);

        var permissions = await _context.RoleClaims
            .Where(rc => roleIds.Contains(rc.RoleId) && rc.ClaimType == ClaimsConstants.Permission)
            .Select(p => p.ClaimValue!)
            .Distinct()
            .ToListAsync(ct);

        return permissions;
    }
}
