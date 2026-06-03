using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin;
using Microsoft.Owin.Security;
using System;
using System.Data.Entity;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading.Tasks;

namespace ITNS.ERP.Web.Identity
{
    #region Application User
    public class ApplicationUser : IdentityUser<int, CustomUserLogin, CustomUserRole, CustomUserClaim>
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public string CellPhone { get; set; }
        public string UserImagenPath { get; set; }
        public string CURP { get; set; }
        public int Admin_User_TypeId_FK { get; set; }
        public int? WHS_WarehouseId_FK { get; set; }
        public int? Cat_PlazaId_FK { get; set; }
        public int? Cat_ZoneId_FK { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }
        public int? Modified_User { get; set; }
        public DateTime? Modified_Date { get; set; }
        public string SalesClerkId { get; set; }
        public bool LockedCellPhone { get; set; }
        public string NoEmployee { get; set; }
        public bool UserBranch { get; set; }
        public bool PasswordChangeRequired { get; set; }
        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser, int> manager, ClaimsIdentity CurrentIdentity)
        {
            // Note the authenticationType must match the one defined in CookieAuthenticationOptions.AuthenticationType
            var userIdentity = await manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);

            // Re validate existing Claims here
            if (CurrentIdentity != null)
            {
                var customClaims = CurrentIdentity.FindAll(i => i.Type.StartsWith("CustomClaim."));
                foreach (var Claim in customClaims)
                {
                    var NewClaim = new Claim(Claim.Type, Claim.Value);

                    userIdentity.TryRemoveClaim(NewClaim);
                    userIdentity.AddClaim(NewClaim);
                }

            }

            if (CurrentIdentity == null)
            {

                var customClaims = userIdentity.Claims.ToList().FindAll(i => i.Type.StartsWith("CustomClaim."));
                foreach (var Claim in customClaims)
                    userIdentity.TryRemoveClaim(Claim);


            }

            return userIdentity;
        }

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
            modelBuilder.Entity<ApplicationUser>()
                .Property(a => a.LockedCellPhone).HasColumnName("LockedCellPhone");
            modelBuilder.Entity<ApplicationUser>()
                .Property(a => a.NoEmployee);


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

            modelBuilder.Entity<ApplicationUser>()
                .Property(a => a.UserBranch).HasColumnName("UserBranch");
        }
    }
    #endregion

    #region IdentityConfig

    //public class ApplicationUserManager : UserManager<ApplicationUser, int>
    //{
    //    public ApplicationUserManager(IUserStore<ApplicationUser, int> store)
    //        : base(store)
    //    {
    //    }

    //    public static ApplicationUserManager Create(IdentityFactoryOptions<ApplicationUserManager> options, IOwinContext context)
    //    {
    //        var manager = new ApplicationUserManager(new CustomUserStore(context.Get<ApplicationDbContext>()));

    //        // Configure validation logic for usernames 
    //        manager.UserValidator = new UserValidator<ApplicationUser, int>(manager)
    //        {
    //            AllowOnlyAlphanumericUserNames = true
    //            ,RequireUniqueEmail = false
    //        };

    //        // Configure validation logic for passwords 
    //        manager.PasswordValidator = new PasswordValidator
    //        {
    //            RequiredLength = 6
    //            ,RequireNonLetterOrDigit = false
    //            ,RequireDigit = false
    //            ,RequireLowercase = false
    //            ,RequireUppercase = false
    //        };

    //        return manager;
    //    }
    //}
     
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
                RequiredLength = 6,
                RequireNonLetterOrDigit = false,
                RequireDigit = false,
                RequireLowercase = false,
                RequireUppercase = false,

            };



            manager.UserLockoutEnabledByDefault = true;
            manager.DefaultAccountLockoutTimeSpan = TimeSpan.FromMinutes(5);
            manager.MaxFailedAccessAttemptsBeforeLockout = 5;



            //manager.RegisterTwoFactorProvider("Phone Code", new PhoneNumberTokenProvider<ApplicationUser, int>
            //{
            //    MessageFormat = "Your security code is {0}"
            //});
            //manager.RegisterTwoFactorProvider("Email Code", new EmailTokenProvider<ApplicationUser, int>
            //{
            //    Subject = "Security Code",
            //    BodyFormat = "Your security code is {0}"
            //});
            //manager.EmailService = new EmailService();
            //manager.SmsService = new SmsService();
            var dataProtectionProvider = options.DataProtectionProvider;
            if (dataProtectionProvider != null)
            {
                manager.UserTokenProvider =
                    new DataProtectorTokenProvider<ApplicationUser, int>(dataProtectionProvider.Create("ASP.NET Identity"));
            }

           

            return manager;
        }
    }
     
    public class ApplicationSignInManager : SignInManager<ApplicationUser, int>
    {
        public ApplicationSignInManager(ApplicationUserManager userManager, IAuthenticationManager authenticationManager)
            : base(userManager, authenticationManager)
        {
        }

        public override Task<ClaimsIdentity> CreateUserIdentityAsync(ApplicationUser user)
        {
            return user.GenerateUserIdentityAsync((ApplicationUserManager)UserManager, null);
        }

        public static ApplicationSignInManager Create(IdentityFactoryOptions<ApplicationSignInManager> options, IOwinContext context)
        {
            return new ApplicationSignInManager(context.GetUserManager<ApplicationUserManager>(), context.Authentication);
        }
    }
    #endregion

    #region IdentityExtensions
    public static class IdentityExtensions
    {
        public static string GetFullName(this IIdentity identity)
        {
            var claim = ((ClaimsIdentity)identity).FindFirst("CustomClaim.FullName");
            return (claim != null) ? claim.Value : string.Empty;
        }
        public static string GetUserWareHouseId(this IIdentity identity)
        {
            var claim = ((ClaimsIdentity)identity).FindFirst("CustomClaim.UserWarehouseId");
            return (claim != null) ? claim.Value : string.Empty;
        }
        public static string GetUserId(this IIdentity identity)
        {
            var claim = ((ClaimsIdentity)identity).FindFirst("CustomClaim.UserId");
            //var claim = ((ClaimsIdentity)identity).FindFirst("UserId");
            return (claim != null) ? claim.Value : string.Empty;
        }

 
        public static bool GetZeroRateId(this IIdentity identity)
        {
            var claim = ((ClaimsIdentity)identity).FindFirst("CustomClaim.CurrentZeroRate");
            return (claim != null) ? Convert.ToBoolean( claim.Value) : false;
        }
        public static string GetCompanyId(this IIdentity identity)
        {
            var claim = ((ClaimsIdentity)identity).FindFirst("CustomClaim.CompanyId");
            return (claim != null) ? claim.Value : string.Empty;
        }

        public static ClaimsIdentity SetCompany(this IIdentity Identity, int CompanyId)
        {
            var identity = (ClaimsIdentity)Identity;

            // update claim value
            identity.TryRemoveClaim(identity.FindFirst("CustomClaim.CompanyId"));
            identity.AddClaim(new Claim("CustomClaim.CompanyId", CompanyId.ToString()));

            return identity;
        }
        public static string GetPathFiles(this IIdentity identity)
        {
            var claim = ((ClaimsIdentity)identity).FindFirst("CustomClaim.DefaultPhysicalPathFiles");
            return (claim != null) ? claim.Value : string.Empty;
        }

        public static string GetCfdiVersion(this IIdentity identity)
        {
            var claim = ((ClaimsIdentity)identity).FindFirst("CustomClaim.CurrentCfdiVersion");
            return (claim != null) ? claim.Value : string.Empty;
        }

        public static ClaimsIdentity SetCfdiVersion(this IIdentity Identity, Model.System.enums.CfdiVersion cfdiVersion, int CompanyId, bool ZeroRate, string DateFormat)
        {
            //var identity = new ClaimsIdentity(Identity);
            var identity = (ClaimsIdentity)Identity;

            // update claim value
            identity.TryRemoveClaim(identity.FindFirst("CustomClaim.CurrentCfdiVersion"));
            identity.AddClaim(new Claim("CustomClaim.CurrentCfdiVersion", cfdiVersion.ToString()));

            identity.TryRemoveClaim(identity.FindFirst("CustomClaim.CompanyId"));
            identity.AddClaim(new Claim("CustomClaim.CompanyId", CompanyId.ToString()));


            identity.TryRemoveClaim(identity.FindFirst("CustomClaim.CurrentZeroRate"));
            identity.AddClaim(new Claim("CustomClaim.CurrentZeroRate", ZeroRate.ToString()));


            identity.TryRemoveClaim(identity.FindFirst("CustomClaim.DateFormat"));
            identity.AddClaim(new Claim("CustomClaim.DateFormat", DateFormat));


            return identity;
        }

        public static string  GetUserShowCost(this IIdentity identity)
        {
            var claim = ((ClaimsIdentity)identity).FindFirst("CustomClaim.ShowTheCost");

            return (claim != null) ? claim.Value : string.Empty;
        }

        public static string GetPlazaId(this IIdentity identity)
        {
            var claim = ((ClaimsIdentity)identity).FindFirst("CustomClaim.PlazaId");

            return (claim != null) ? claim.Value : string.Empty;
        }

        public static string GetZoneId(this IIdentity identity)
        {
            var claim = ((ClaimsIdentity)identity).FindFirst("CustomClaim.ZoneId");

            return (claim != null) ? claim.Value : string.Empty;
        }

        public static string GetFormatDate(this IIdentity identity)
        {
            var claim = ((ClaimsIdentity)identity).FindFirst("CustomClaim.DateFormat");
            return (claim != null) ? claim.Value : string.Empty;
        }

        public static ClaimsIdentity SetFormatDate(this IIdentity Identity, string DateFormat)
        {
            var identity = (ClaimsIdentity)Identity;

            // update claim value
            identity.TryRemoveClaim(identity.FindFirst("CustomClaim.DateFormat"));
            identity.AddClaim(new Claim("CustomClaim.DateFormat", DateFormat));

            return identity;
        }


        public static bool GetRequireChangePassword(this IIdentity identity)
        {
            var claim = ((ClaimsIdentity)identity).FindFirst("CustomClaim.RequireChangePassword");
            bool ChangePassword = false;
            if(claim!=null)
                bool.TryParse(claim.Value, out ChangePassword);

            return ChangePassword;
        }

        public static ClaimsIdentity SetRequireChangePassword(this IIdentity Identity, bool RequireChangePassword)
        {
            var identity = (ClaimsIdentity)Identity;

            // update claim value
            identity.TryRemoveClaim(identity.FindFirst("CustomClaim.RequireChangePassword"));
            identity.AddClaim(new Claim("CustomClaim.RequireChangePassword", RequireChangePassword.ToString()));

            return identity;
        }
    }
    #endregion
}