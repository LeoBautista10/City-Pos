using ITNS.ERP.Web.Api.Identity;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace ITNS.ERP.Web.Api.Helpers
{
    public class BasicAuthenticationHelper
    {
        public UserManager<ApplicationUser, int> UserManager { get; private set; }

        public BasicAuthenticationHelper() : this(new UserManager<ApplicationUser, int>(new UserStore<ApplicationUser, CustomRole, int,
                CustomUserLogin, CustomUserRole,  CustomUserClaim>(new ApplicationDbContext())))
        {

        }

        public BasicAuthenticationHelper(UserManager<ApplicationUser, int> userManager)
        {
            UserManager = userManager;
        }
        public async Task<ViewModels.Admin.UserVM> LoginAsync(string username, string password)
        {

            ViewModels.Admin.UserVM vm = new ViewModels.Admin.UserVM();
            try
            {

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                    goto _return;
                var userData = await UserManager.FindAsync(username, password);
                if (userData == null)
                    goto _return;

                if (userData.LockoutEnabled)
                    goto _return;


                using (ERP.Data.ERPContext contex = new Data.ERPContext()) {
                    vm.CompanyId= contex.UserCompanyStructure.Where(a => a.Admin_UserId_FK == userData.Id)
                        .Select(a => a.CompanyStructure.Cat_CompanyId_FK)
                        .FirstOrDefault();
                } ;
                

                    vm.Id = userData.Id;
                vm.Name = userData.Name;
                vm.LastName = userData.LastName;
                vm.CellPhone = userData.CellPhone;
                vm.Admin_User_TypeId_FK = userData.Admin_User_TypeId_FK;
                vm.WHS_WarehouseId_FK = userData.WHS_WarehouseId_FK;
                

            }
            catch
            {
            }
        _return:
            return vm;
            //return (username == "test" && password == "test");

        }
    }
}