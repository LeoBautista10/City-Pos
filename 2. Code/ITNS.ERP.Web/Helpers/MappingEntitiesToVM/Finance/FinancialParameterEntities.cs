using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Finance;
using ITNS.ERP.Web.ViewModels.Finance.CreditNotes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Finance
{
    public static class FinancialParameterEntities
    {
        public static void SetData(this FinancialParameter m, FinancialParameterVM vm, int UserId, int Company, bool New)
        {

            m.Cat_CompanyId_FK = Company;
            m.Param1 = vm.Param1;
            m.Param2 = vm.Param2;
            m.Param3 = vm.Param3;
            m.Param4 = vm.Param4;
            m.Param5 = vm.Param5;
            m.Param6 = vm.Param6;
            m.Modified_Date = DateTime.Now;
            m.Modified_User = UserId;
            if (New)
            {
                m.Created_Date = DateTime.Now;
                m.Created_User = UserId;
            }
        }
    }
}