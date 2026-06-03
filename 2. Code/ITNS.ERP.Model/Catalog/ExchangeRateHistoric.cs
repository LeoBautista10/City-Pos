using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ExchangeRateHistoric
    {
        public ExchangeRateHistoric()
        { }

        public int Id { get; set; }
        public int CurrencyId_FK { get; set; }
        public decimal ExchangeRate { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }
        public int? Modified_User { get; set; }
        public DateTime? Modified_Date { get; set; }
        public virtual Currency Currency { get; set; }
    }
}
