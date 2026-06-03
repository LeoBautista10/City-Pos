using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels.Finance
{
    public class CXPFilterVM
    {
        public CXPFilterVM()
        {
            CXPVM = new List<Finance.CXPVM>();
            CXPDiotVM = new List<Finance.CXPDiotVM>();
            Slot1 = 15;
            Slot2 = 30;
            Slot3 = 60;
            StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            EndDate = StartDate.AddMonths(1).AddDays(-1);
            ProgramDate = DateTime.Now;
            BKT = new Bank.BankTransactionVM();
            DateWeek = new List<DateWeek>();
        }

        public int Id { get; set; }
        public bool Warranty { get; set; }
        public int? cmbCurrencyId { get; set; }
        public int? cmbProviderId { get; set; }
        public int Slot1 { get; set; }
        public int Slot2 { get; set; }
        public int Slot3 { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime ProgramDate { get; set; }
        public int? StatusInvoiceCP { get; set; }
        public bool ReceptionDate { get; set; }
        public int? ProviderID { get; set; }
        public string InvoiceList { get; set; }
        public bool Tax { get; set; }
        public int PolicyProcess { get; set; }
        public Bank.BankTransactionVM BKT { get; set; }

        public string week1 { get; set; }
        public string week2 { get; set; }
        public string week3 { get; set; }
        public string week4 { get; set; }

        public int Product { get; set; }
        public int Received { get; set; }
        public int Saled { get; set; }
        public int ATD { get; set; }
        public int Invoice { get; set; }
        public bool NoLimitCXP { get; set; }
        public int? CreatedById { get; set; }

        public List<DateWeek> DateWeek { get; set; }
        public List<CXPVM> CXPVM { get; set; }
        public List<CXPDiotVM> CXPDiotVM { get; set; } 

    }
}