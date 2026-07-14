using Microsoft.AspNetCore.Authorization;
using MovieManagement.Ifrastrstructure.Common.Constants;

namespace MovieManagement.Ifrastrstructure.Authorization;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public class HasPermissionAttribute : AuthorizeAttribute
{
    public HasPermissionAttribute(string action, string resource)
    {
        Policy = AppPermission.NameFor(action, resource);
    }
}