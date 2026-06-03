using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance.QuotesPrices
{
    public class GenericQuotesVM
    {
        public GenericQuotesVM() { }
        public int Id { get; set; } 
        public string Name { get; set; } 
        public decimal Payment { get; set; }
        public int DayPayment { get; set; }

        public string Modified_Date { get; set; }
        public string Created_Date { get; set; }


        public GenericQuotesVM(Model.Class m)
        {
            this.Id = m.Id;
            this.Name = m.Name;
            this.Payment = m.Payment;
            this.DayPayment=  m.DayPayment;
            this.Modified_Date = m.Modified_Date != null ? m.Modified_Date.Value.ToShortDateString() : "";
            this.Created_Date = m.Created_Date != null ? m.Created_Date.ToShortDateString() : ""; 
        }

        public GenericQuotesVM(Model.Warehouse m)
        {
            this.Id = m.Id;
            this.Name = m.Name;
            this.Payment = m.Payment;
            this.Modified_Date = m.Modified_Date != null ? m.Modified_Date.Value.ToShortDateString() : "";
            this.Created_Date = m.Created_Date != null ? m.Created_Date.ToShortDateString() : "";

        }
    }
}