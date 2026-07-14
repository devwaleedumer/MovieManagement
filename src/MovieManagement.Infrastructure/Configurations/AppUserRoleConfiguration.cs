using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieManagement.Ifrastrstructure.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieManagement.Ifrastrstructure.Configurations;

internal class AppUserRoleConfiguration : IEntityTypeConfiguration<AppUserRole>
{
    public void Configure(EntityTypeBuilder<AppUserRole> builder)
    {
        builder.ToTable("UserRoles");

        builder.HasKey(e => new { e.UserId, e.RoleId });

        builder.HasOne(ur => ur.User)
               .WithMany(u => u.UserRoles)
               .HasForeignKey(ur => ur.UserId)
               .IsRequired();

        builder.HasOne(ur => ur.Role)
               .WithMany(u => u.UserRoles)
               .HasForeignKey(ur => ur.RoleId)
               .IsRequired();

    }
}
