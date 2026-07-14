using Microsoft.AspNetCore.Identity;

namespace MovieManagement.Ifrastrstructure.Identity;

public class AppRole : IdentityRole<Guid>
{
    public AppRole()
    {
        UserRoles = [];
        RoleClaims = [];
    }
    public ICollection<AppUserRole> UserRoles { get; set; }
    public ICollection<AppRoleClaim> RoleClaims { get; set; }

}
