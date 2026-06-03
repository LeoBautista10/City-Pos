using ITNS.ERP.Model;
using ITNS.ERP.Model.Catalog;
using ITNS.ERP.Services;
using ITNS.ERP.Web.ViewModels.Bank;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Catalog.CartaPorte;
using ITNS.ERP.Web.ViewModels.Catalog.Taxes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM
{
    public static class ExchangeRateHistoricEntities
    {
        public static void UpdateExchangeRateHistoric(this ExchangeRateHistoric e, HistoricalCurrencyVM vm, int CompanyId, int UserID, bool Create)
        {
            e.CurrencyId_FK = vm.CurrencyId;
            e.ExchangeRate = vm.ExchangeRate;

            if (Create)
            {
                e.Created_User = UserID;
                e.Created_Date = vm.CurrencyDate;
            }
           
        }
    }
}