using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin;
using System.Data.Entity;
using System.Security.Claims;
using System.Security.Principal;

namespace ITNS.ERP.Web.Api.Identity
{
    
        #region Application User
        public class ApplicationUser : IdentityUser<int, CustomUserLogin, CustomUserRole, CustomUserClaim>
        {
            public string Name { get; set; }
            public string LastName { get; set; }
            public string CellPhone { get; set; }
            public string UserImagenPath { get; set; }
            public int Admin_User_TypeId_FK { get; set; }
            public int? WHS_WarehouseId_FK { get; set; }
            public int Created_User { get; set; }
            public DateTime Created_Date { get; set; }
            public int? Modified_User { get; set; }
            public DateTime? Modified_Date { get; set; }
        }
        #endregion

        #region Custom Identity

        public class CustomUserRole : IdentityUserRole<int> { }
        public class CustomUserClaim : IdentityUserClaim<int> { }
        public class CustomUserLogin : IdentityUserLogin<int> { }
    
        public class CustomRole : IdentityRole<int, CustomUserRole>
        {
            public CustomRole() { }
            public CustomRole(string name) { Name = name; }
        }

        public class CustomUserStore : UserStore<ApplicationUser, CustomRole, int,
            CustomUserLogin, CustomUserRole, CustomUserClaim>
        {
            public CustomUserStore(ApplicationDbContext context)
                : base(context)
            {
            }
        }

        public class CustomRoleStore : RoleStore<CustomRole, int, CustomUserRole>
        {
            public CustomRoleStore(ApplicationDbContext context)
                : base(context)
            {
            }
        }

        #endregion

        #region DbContext
        public class ApplicationDbContext : IdentityDbContext<ApplicationUser, CustomRole, int, CustomUserLogin, CustomUserRole, CustomUserClaim>
        {
            public ApplicationDbContext()
                : base("ERPConnection")
            {
            }

            protected override void OnModelCreating(DbModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                modelBuilder.Entity<ApplicationUser>()
                    .ToTable("Tb_Admin_User");
                modelBuilder.Entity<ApplicationUser>()
                    .Property(a => a.UserName).IsRequired().HasMaxLength(120);
                modelBuilder.Entity<ApplicationUser>()
                    .Property(a => a.Name).IsRequired().HasMaxLength(120);
                modelBuilder.Entity<ApplicationUser>()
                    .Property(a => a.LastName).IsRequired().HasMaxLength(120);
                modelBuilder.Entity<ApplicationUser>()
                    .Property(a => a.Email).IsRequired().HasMaxLength(120);
                modelBuilder.Entity<ApplicationUser>()
                    .Property(a => a.PhoneNumber).HasMaxLength(300);
                modelBuilder.Entity<ApplicationUser>()
                    .Property(a => a.CellPhone).HasMaxLength(120);
                modelBuilder.Entity<ApplicationUser>()
                    .Property(a => a.LockoutEnabled).HasColumnName("Locked");
                modelBuilder.Entity<ApplicationUser>()
                    .Property(a => a.Id).HasColumnName("Id");
                modelBuilder.Entity<ApplicationUser>()
                    .Property(a => a.Id);


                modelBuilder.Entity<CustomRole>()
                    .ToTable("Tb_Admin_Role");
                modelBuilder.Entity<CustomRole>()
                    .Property(a => a.Id).HasColumnName("Id");

                modelBuilder.Entity<CustomUserRole>()
                    .ToTable("Tb_Admin_UserRole");
                modelBuilder.Entity<CustomUserRole>()
                    .Property(a => a.UserId).HasColumnName("Admin_UserId_FK");
                modelBuilder.Entity<CustomUserRole>()
                    .Property(a => a.RoleId).HasColumnName("Admin_RoleId_FK");

                modelBuilder.Entity<CustomUserClaim>()
                    .ToTable("Tb_Admin_UserClaim");
                modelBuilder.Entity<CustomUserClaim>()
                    .Property(a => a.Id).HasColumnName("Id");
                modelBuilder.Entity<CustomUserClaim>()
                    .Property(a => a.UserId).HasColumnName("Admin_UserId_FK");

                modelBuilder.Entity<CustomUserLogin>()
                    .ToTable("Tb_Admin_UserLogin");
                modelBuilder.Entity<CustomUserLogin>()
                    .Property(a => a.UserId).HasColumnName("Admin_UserId_FK");
            }
        }
        #endregion

        #region IdentityConfig

        public class ApplicationUserManager : UserManager<ApplicationUser, int>
        {
            public ApplicationUserManager(IUserStore<ApplicationUser, int> store)
                : base(store)
            {
            }

            public static ApplicationUserManager Create(IdentityFactoryOptions<ApplicationUserManager> options, IOwinContext context)
            {
                var manager = new ApplicationUserManager(new CustomUserStore(context.Get<ApplicationDbContext>()));

                // Configure validation logic for usernames 
                manager.UserValidator = new UserValidator<ApplicationUser, int>(manager)
                {
                    AllowOnlyAlphanumericUserNames = true
                    ,
                    RequireUniqueEmail = false
                };

                // Configure validation logic for passwords 
                manager.PasswordValidator = new PasswordValidator
                {
                    RequiredLength = 6
                    ,
                    RequireNonLetterOrDigit = false
                    ,
                    RequireDigit = false
                    ,
                    RequireLowercase = false
                    ,
                    RequireUppercase = false
                };

                return manager;
            }
        }

        #endregion


     
    
    #region IdentityExtensions
    public static class IdentityExtensions
    {
        public static string GetFullName(this IIdentity identity)
        {
            var claim = ((ClaimsIdentity)identity).FindFirst("FullName");
            return (claim != null) ? claim.Value : string.Empty;
        }
        public static string GetUserWareHouseId(this IIdentity identity)
        {
            var claim = ((ClaimsIdentity)identity).FindFirst("UserWarehouseId");
            return (claim != null) ? claim.Value : string.Empty;
        }
        public static string GetUserId(this IIdentity identity)
        {
            var claim = ((ClaimsIdentity)identity).FindFirst("UserId");
            return (claim != null) ? claim.Value : string.Empty;
        }
        public static string GetCompanyId(this IIdentity identity)
        {
            var claim = ((ClaimsIdentity)identity).FindFirst("CompanyId");
            return (claim != null) ? claim.Value : string.Empty;
        }
        public static ClaimsIdentity SetCompany(this IIdentity Identity, int CompanyId)
        {
            var identity = new ClaimsIdentity(Identity);

            // update claim value
            identity.RemoveClaim(identity.FindFirst("CompanyId"));
            identity.AddClaim(new Claim("CompanyId", CompanyId.ToString()));

            return identity;
        }
        public static string GetPathFiles(this IIdentity identity)
        {
            var claim = ((ClaimsIdentity)identity).FindFirst("DefaultPhysicalPathFiles");
            return (claim != null) ? claim.Value : string.Empty;
        }
    }
    #endregion
}