using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieManagement.Ifrastrstructure.Identity;

public class AppUserRole : IdentityUserRole<Guid>
{
    public AppUser User { get; set; } = default!;

    public AppRole Role { get; set; } = default!;
}
