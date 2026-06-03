using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels.Finance
{
    public class CXCFilterVM
    {
        public CXCFilterVM()
        {
            CXCVM = new List<Finance.CXCVM>();
            CXCVMNC = new List<Finance.CXCVM>();
            CXCVMADV = new List<Finance.CXCVM>(); 
           DateWeek = new List<DateWeek>();
            Slot1 = 15;
            Slot2 = 30;
            Slot3 = 60;
            StartDate = new DateTime(DateTime.Now.Year,DateTime.Now.Month,1)  ;
            EndDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(1).AddDays(-1) ;
            ProgramDate = DateTime.Now;
            this.Customer = new List<string>();
        }

        public int? cmbCurrencyId { get; set; }
        public int Slot1 { get; set; }
        public int Slot2 { get; set; }
        public int Slot3 { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime ProgramDate { get; set; }
        public int? StatusInvoiceCC { get; set; }
        public bool ReceptionDate { get; set; }
        public int? cmbCustomerId { get; set; }
        public int? cmbProviderId { get; set; }
        public int? cmbProviderFacId { get; set; }
        public int? cmbSellerId { get; set; } 
        public int? cmbWarehouseId { get; set; }
        public string InvoiceList { get; set; }
         
        public string week1 { get; set; }
        public string week2 { get; set; }
        public string week3 { get; set; }
        public string week4 { get; set; }

        public List<string> Customer { get; set; }
        public List<CXCVM> CXCVM { get; set; }
        public List<CXCVM> CXCVMNC { get; set; }
        public List<CXCVM> CXCVMADV { get; set; }
        public List<DateWeek> DateWeek { get; set; }

        public int Intime { get; set; }
    }

    public class DateWeek
    {
        public DateWeek() { }

        public int position { get; set; }
        public string week { get; set; }
        public int weekNumber { get; set; }
        public DateTime Monday { get; set; }
        public DateTime Sunday { get; set; }
    }
}