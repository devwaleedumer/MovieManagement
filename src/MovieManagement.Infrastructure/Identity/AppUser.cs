using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieManagement.Ifrastrstructure.Identity;

public class AppUser : IdentityUser<Guid>
{
    public AppUser()
    {
        UserRoles = [];
    }
    public ICollection<AppUserRole> UserRoles { get; set; }

}
