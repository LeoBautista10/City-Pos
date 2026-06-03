using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Finance.ExchangeCoverage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Finance
{
    public static class ExchangeCoverageEntities
    {
        public static void NewExchangeCoverage(this ExchangeCoverage C, ExchangeCoverageVM vm, int UserId, bool Create)
        {  
            C.CurrencyId_FK = vm.CurrencyId.Value;
            C.ExchangeRate = vm.ExchangeRate.Value;
            C.Contract = vm.Contract;
            C.DateContract = vm.DateContract.Value;
            C.DueDate = vm.DueDate.Value;
            C.Observation = vm.Observation;
            C.Active = vm.Active;

            if (Create)
            {
                C.Folio = vm.Folio.Value;
                C.CompanyId_FK = vm.CompanyId.Value;
                C.Created_User = UserId;
                C.Created_Date = DateTime.Now;
            }
            else
            {
                C.Modified_User = UserId;
                C.Modified_Date = DateTime.Now;
            } 
        }
    }
}