using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Invoice
{
    public class InvoiceFilters
    {
       public DateTime DateStart{get;set;}
        public DateTime DateEnd{get;set;}
        public int? CmbApplicant{get;set;}
        public int? CmbCustomer{get;set;}
        public int? CmbCurrency{get;set;}
        public int? CmbSeller { get; set; }
        public int? Presentation { get; set; } /// 2-POS, 1- mAYOREO , 0 - TODO
        public IEnumerable<int> CmbStatus{get;set;}
        public ICollection<InvoiceVM> LstInvoices { get; set; }
        public int? Folio { get; set; }
        public string UUID { get; set; }
        public int? WarehouseId { get; set; }
        public InvoiceFilters() { }
    }
}