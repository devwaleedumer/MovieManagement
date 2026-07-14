using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieManagement.Ifrastrstructure.Identity;

public class AppRoleClaim : IdentityRoleClaim<Guid>
{
    public AppRole Role { get; set; } = null!;
}
