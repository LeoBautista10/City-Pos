using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.ProviderP
{
    public class PPInvoceWarVM
    {
        public PPInvoceWarVM() { }
        public int Id { get; set; }
        public int PP_CN_InvoiceId_FK { get; set; }
        public decimal InvoiceSubTotal { get; set; } 
        public int PO_PurchaseOrderId_FK { get; set; }
        public string POFolio { get; set; }
        public int CaT_ArticleId_FK { get; set; }
        public string Article { get; set; }
        public decimal KG_Day { get; set; }
        public decimal Expense_Amount { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime Date { get; set; }
        public int Day { get; set; }
        public decimal Total { get; set; }


      
    }

    public class PPInvoceWarReportVM
    {
        public PPInvoceWarReportVM() { PPInvoceWarVM = new List<PPInvoceWarVM>(); }
        
        public string Warhouse { get; set; }
        public decimal Expenses { get; set; }
        public List<PPInvoceWarVM> PPInvoceWarVM { get; set; }
    }


    public class  WarReportVM
    {
        public WarReportVM() { PPInvoceWarReportVM = new List<PPInvoceWarReportVM>(); }

        public DateTime DateStart { get; set; }
        public DateTime DateEnd { get; set; }
        public List<WarReportDateVM> DateRange { get; set; }
        public List<PPInvoceWarReportVM> PPInvoceWarReportVM { get; set; }
    }
    public class WarReportDateVM
    { 
        public DateTime DateStart { get; set; }
        public bool ExistInventory { get; set; } 
    }
}