using ITNS.ERP.Model;
using System;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class HistoricalCurrencyVM
    {
        public int? Id { get; set; }
        public int CurrencyId { get; set; }
        public string CurrencyCode { get; set; }
        public decimal ExchangeRate { get; set; }
        public DateTime CurrencyDate { get; set; }
        public string nameUser { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public HistoricalCurrencyVM(ExchangeRateHistoric erh)
        {
            this.Id = erh.Id;
            this.CurrencyId = erh.CurrencyId_FK;
            this.CurrencyCode = erh.Currency.Code;
            this.ExchangeRate = erh.ExchangeRate;
            this.CurrencyDate = erh.Created_Date;
            this.ModifiedDate = erh.Modified_Date==null? erh.Created_Date : erh.Modified_Date;
        }

        public HistoricalCurrencyVM() { }
    }
}