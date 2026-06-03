using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance.Report
{
    public class WLHistoryVM
    {
        public WLHistoryVM()
        {
            WLHistoryItemVM = new List<Report.WLHistoryItemVM>();
        }

        public int Id { get; set; } 
        public DateTime DateEnd { get; set; }
        public DateTime Created_Date { get; set; }
         
        public string Currency { get; set; }
        public decimal Win_Customer { get; set; }
        public decimal Win_Provider { get; set; }
        public decimal Lost_Customer { get; set; }
        public decimal Lost_Provider { get; set; }
        public decimal ExchangeRate { get; set; }
        public List<WLHistoryItemVM> WLHistoryItemVM { get; set; }

        public WLHistoryVM(Model.WinLostHistory Pin)
        {
            this.DateEnd = Pin.DateEnd;
            this.Id = Pin.Id;
            this.Created_Date = Pin.Created_Date;
            this.Win_Customer = Pin.Win_Customer;
            this.Win_Provider = Pin.Win_Provider;
            this.Lost_Customer = Pin.Lost_Customer;
            this.Lost_Provider = Pin.Lost_Provider;
            this.ExchangeRate = Pin.ExchangeRate;
            this.Currency = Pin.Currency.Code;
            WLHistoryItemVM = new List<Report.WLHistoryItemVM>();
        }
    }
}