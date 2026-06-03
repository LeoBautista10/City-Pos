using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using ITNS.ERP.Data.Repositories;

namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class ExchangeRateHistoricExtensions
    {
        public static bool ExchangeRateHistoricExists(this IEntityBaseRepository<Model.ExchangeRateHistoric> ExchangeRateHistoric, int CurrencyId, DateTime date)
        {
            bool _codeExists = false;

            _codeExists = ExchangeRateHistoric.FindBy(a => a.CurrencyId_FK == CurrencyId && a.Created_Date == date.Date).Any();

            return _codeExists;
        }
    }
}
