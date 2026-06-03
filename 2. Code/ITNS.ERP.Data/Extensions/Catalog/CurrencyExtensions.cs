using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class CurrencyExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Currency> _CurrencyRepository, string Code, int? CurrencyId)
        {
            bool _codeExists = false;

            _codeExists = _CurrencyRepository.GetAll()
                .Any(a => a.Code == Code && (CurrencyId == null || a.Id != CurrencyId));

            return _codeExists;
        }

        public static decimal GetExchangeRateOfCurrency(this IEntityBaseRepository<Currency> _CurrencyRepository, int CurrencyId)
        {
            return _CurrencyRepository.GetSingle(a => a.Id == CurrencyId).ExchangeRate;
        }

        public static List<Currency> GetExchangeRateOfCurrency(this IEntityBaseRepository<Currency> _CurrencyRepository)
        {
            var currency = _CurrencyRepository.GetAll();
            List<Currency> values = new List<Currency>();
            if (currency != null)
            {
                foreach (var item in currency)
                    values.Add(item);
            }
            return values;
        }
        public static List<string> GetCurrencyValues(this IEntityBaseRepository<Currency> _CurrencyRepository, int idCurrency)
        {

            List<string> ListDataCurrency = new List<string>();
            var DataCurrency = _CurrencyRepository.GetSingle(a => a.Id == idCurrency);

            if (DataCurrency != null)
            {
                if (DataCurrency.Modified_Date != null)
                {
                    ListDataCurrency.Add(string.Format("{0:yyyy-MM-dd}", DataCurrency.Modified_Date));
                }
                else
                {
                    ListDataCurrency.Add(string.Format("{0:yyyy-MM-dd}", DataCurrency.Created_Date));
                }
                ListDataCurrency.Add(DataCurrency.ExchangeRate.ToString());
            }
            return ListDataCurrency;

        }

    }
}
