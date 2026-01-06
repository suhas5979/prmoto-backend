using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PaynowAPI.Objects.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.DataAccess
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, long>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            //builder.Entity<ApplicationUser>(entity =>
            //{
            //    entity.ToTable("AspNetUsers");
            //});
            //builder.Entity<IdentityRole>(entity =>
            //{
            //    entity.ToTable("AspNetRole");
            //});
            //builder.Entity<IdentityUserRole<string>>(entity =>
            //{
            //    entity.ToTable("AspNetUserRoles");
            //});
            //builder.Entity<IdentityUserClaim<string>>(entity =>
            //{
            //    entity.ToTable("AspNetUserClaims");
            //});
            //builder.Entity<ApplicationUserLogin>(entity =>
            //{
            //    entity.ToTable("AspNetUserLogins");
            //});
            //builder.Entity<IdentityRoleClaim<string>>(entity =>
            //{
            //    entity.ToTable("AspNetRoleClaims");
            //});
            //builder.Entity<IdentityUserToken<string>>(entity =>
            //{
            //    entity.ToTable("AspNetUsersToken");
            //});

            //builder.Entity<ApplicationUser>(entity => entity.Property(m => m.UserId).HasMaxLength(20));
            builder.Entity<ApplicationUser>(entity => entity.Property(m => m.NormalizedEmail).HasMaxLength(85));
            builder.Entity<ApplicationUser>(entity => entity.Property(m => m.NormalizedUserName).HasMaxLength(85));

           // builder.Entity<ApplicationRole>(entity => entity.Property(m => m.RoleId).HasMaxLength(10));
            builder.Entity<ApplicationRole>(entity => entity.Property(m => m.NormalizedName).HasMaxLength(85));


            builder.Entity<ApplicationUserLogin>(entity => entity.Property(m => m.LoginProvider).HasMaxLength(85));
            builder.Entity<ApplicationUserLogin>(entity => entity.Property(m => m.ProviderKey).HasMaxLength(85));


            builder.Entity<ApplicationUserLogin>(entity => entity.Property(m => m.UserId).HasMaxLength(85));

            builder.Entity<ApplicationUserRole>(entity => entity.Property(m => m.RoleId).HasMaxLength(20));



            builder.Entity<ApplicationUserToken>(entity => entity.Property(m => m.UserId).HasMaxLength(85));
            builder.Entity<ApplicationUserToken>(entity => entity.Property(m => m.LoginProvider).HasMaxLength(85));
            builder.Entity<ApplicationUserToken>(entity => entity.Property(m => m.Name).HasMaxLength(85));

            //builder.Entity<IdentityUserClaim<string>>(entity => entity.Property(m => m.Id).HasMaxLength(85));
            //builder.Entity<IdentityUserClaim<string>>(entity => entity.Property(m => m.UserId).HasMaxLength(85));
            //builder.Entity<IdentityRoleClaim<string>>(entity => entity.Property(m => m.Id).HasMaxLength(85));
            //builder.Entity<IdentityRoleClaim<string>>(entity => entity.Property(m => m.RoleId).HasMaxLength(85));


        }
    }
}
