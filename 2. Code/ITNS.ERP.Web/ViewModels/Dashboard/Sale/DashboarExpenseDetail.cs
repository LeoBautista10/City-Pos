using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Finance;
using ITNS.ERP.Web.ViewModels.Invoice.Reports;
using ITNS.ERP.Web.ViewModels.ProviderP;
using ITNS.ERP.Web.ViewModels.Sales.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Script.Serialization;

namespace ITNS.ERP.Web.ViewModels.Dashboard.Sale
{
    public class DashboarExpenseDetail
    {
        public DashboarExpenseDetail()
        {
            this.DashPOMAtriz = new List<DashPOMAtriz>();
            this.InvoiceSPO = new List<PPInvoiceVM>();
            this.Account = new List<DashPOAccountMAtriz>();

        }
        public DashboarExpenseDetail(Model.Kpi_Expense kE)
        {
            this.DashPOMAtriz = new List<DashPOMAtriz>();
            this.InvoiceSPO = new List<PPInvoiceVM>();

            this.TotalEX = kE.ExpenseAmount;
            this.TotalNA = kE.TotalNotApply;
            this.TotalSale = kE.SaleAmount;
            this.TotalInv = kE.InventoryAmount;
            this.TotalTran = kE.TransitAmount;
            this.TotalSPO = kE.TotalSinPO;
            this.TotalOtherPol = kE.TotalOtherPol;

            foreach (var o in kE.Kpi_ExpensePO)
            {
                this.DashPOMAtriz.Add(new Sale.DashPOMAtriz(o));
            }
        }

        public List<DashPOMAtriz> DashPOMAtriz { get; set; }
        public List<DashPOAccountMAtriz> Account { get; set; }
        public List<PPInvoiceVM> InvoiceSPO { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
         
        public decimal TotalEX { get; set; }
        public decimal TotalNA { get; set; }
        public decimal TotalSale { get; set; }
        public decimal TotalInv { get; set; }
        public decimal TotalTran { get; set; }
        public decimal TotalSPO { get; set; }
        public decimal TotalOtherPol { get; set; }
        public bool Save { get; set; } = false;
    }

    public class DashPOMAtriz
    {
        public DashPOMAtriz() { this.POAccount = new List<DashPOAccountMAtriz>(); }

        public DashPOMAtriz(Model.Kpi_ExpensePO o)
        {
            this.POArt = new List<DashPOArtMAtriz>();
            this.POAccount = new List<DashPOAccountMAtriz>();
            this.POId = o.PurchaseOrderId_FK;
            this.POFolio = string.Format("{0}{1}", o.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder, o.PurchaseOrder.Folio);
            this.TotalEX = o.TotalExpense;
            this.TotalKG = o.TotalKG;
            this.TotalEXxKG = o.ExpenseKG;

            foreach (var a in o.Kpi_ExpenseArt)
            {
                POArt.Add(new DashPOArtMAtriz(a));
                this.TotalEXInv = a.TotalEXInv;
            }


            foreach (var a in o.Kpi_ExpenseAcount)
            {
                POAccount.Add(new DashPOAccountMAtriz(a));
            }
        }

        public int POId { get; set; }
        public string POFolio { get; set; }
        public decimal TotalEX { get; set; }
        public decimal TotalEXxKG { get; set; }
        public decimal TotalKG { get; set; }
        public decimal TotalEXInv { get; set; }
        public decimal TotalSale { get; set; }
        public decimal TotalInv { get; set; }
        public decimal TotalTran { get; set; }
        public List<DashPOArtMAtriz> POArt { get; set; }
        public List<DashPOAccountMAtriz> POAccount { get; set; }

    }
    public class DashPOArtMAtriz
    {
        public DashPOArtMAtriz() { }

        public DashPOArtMAtriz(Model.Kpi_ExpenseArt a)
        {
            this.ArtCode = a.Article.Code;
            this.ArtId = a.Article.Id;
            this.ArtName = a.Article.Name;
            this.TotalKG = a.TotalKG;
            this.TotalEXxKG = a.Kpi_ExpensePO.ExpenseKG;
            this.UnitCost = a.UnitCost;
            this.TotalEXInv = a.TotalEXInv;

            this.Type = a.Type;
            switch (a.Type)
            {
                case 0:
                    this.TotalSale = a.TotalKG * this.TotalEXxKG;
                    break;
                case 1:
                    this.TotalInv = a.TotalKG * this.TotalEXxKG;
                    break;
                case 2:
                    this.TotalTran = a.TotalKG * this.TotalEXxKG;
                    break;
            }
        }

        public decimal TotalEXInv { get; set; }
        public int ArtId { get; set; }
        public string ArtCode { get; set; }
        public string ArtName { get; set; }
        public decimal TotalKG { get; set; }
        public decimal UnitCost { get; set; }
        public decimal Expense { get; set; }
        public decimal TotalSale { get; set; }
        public decimal TotalInv { get; set; }
        public decimal TotalTran { get; set; }
        public decimal TotalEXxKG { get; set; }

        /// <summary>
        /// 0- Sale, 1- INV, 2- INV TRAN.
        /// </summary>
        public int Type { get; set; }
    }


    public class DashPOAccountMAtriz
    {

        public DashPOAccountMAtriz() { }
        public DashPOAccountMAtriz(Model.Kpi_ExpenseAcount a)
        {
            this.Total = a.Total;
            this.AccountId = a.AccountId_FK;
            this.Account = a.AccountCode;
        }
        public decimal Total { get; set; }
        public decimal TotalInv { get; set; }
        public string Account { get; set; }
        public int AccountId { get; set; }
    }
}