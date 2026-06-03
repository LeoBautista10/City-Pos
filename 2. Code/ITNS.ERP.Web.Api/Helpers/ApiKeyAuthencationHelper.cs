using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace ITNS.ERP.Web.Api.Helpers
{
    public class ApiKeyAuthencationHelper
    {
        public async Task<ViewModels.Admin.UserVM> LoginAsync(string apyKey)
        {
            ViewModels.Admin.UserVM vm = new ViewModels.Admin.UserVM();

            using (ERP.Data.ERPContext contex = new Data.ERPContext())
            {
                var APiData = contex.ApiKey.Where(a => a.Key == apyKey && a.Active)
                                           .AsNoTracking()
                                           .FirstOrDefault();

                if (APiData == null)
                    goto _return;

                vm.CompanyId = APiData.Cat_CompanyId_FK;
                vm.Id = APiData.Created_User;

                    
            };

        _return:
            return vm;
        }
    }
}