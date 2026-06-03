using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Invoice.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.Reports
{
    public class CommitionItemVM
    {
        public CommitionItemVM() { }

        public string Invoice { get; set; }
        public int ArtId { get; set; }
        public string ArticleCode { get; set; }
        public string ArticleName { get; set; }
        public string Group { get; set; }
        public string SubGroup { get; set; }

        public DateTime? InvoiceDueDate { get; set; }

        public string CurrencyCode { get; set; }
        public string CustumerName { get; set; }
        public string City { get; set; }
        public string State { get; set; }

        public string pusherName { get; set; }
        public string PurchaseOrder { get; set; }
        public string PurchaseOrderList { get; set; }
        public string Status { get; set; }
        public int StatusID { get; set; }
        public int Lote { get; set; }
        public decimal Qty { get; set; }
        public decimal UnitCost { get; set; }
        public decimal Total { get; set; }
        public decimal TotalMXN { get; set; }
        public decimal SpecificCost { get; set; }
        public decimal Utility { get; set; }
        public decimal UtilityPercentage { get; set; }
        public decimal CostReal { get; set; }
        public decimal CostFinal { get; set; }
        public decimal Cost_Total { get; set; }
        public decimal Utility_Neta { get; set; }
        public decimal Commition { get; set; }
        public decimal Commition_CXC { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal Expense { get; set; }  
        public DateTime? BankDate { get; set; }
        public DateTime? SaleDate { get; set; } 
        public bool Direct { get; set; }
        public bool TransProp { get; set; }
        public string CustomerRFC { get; set; }
        public CommitionItemVM(CFDI_InvoiceItem item, PickingListItemLot pick, DateTime? EndDate, decimal Expense, bool fromDashBoardLmx=false)
        { 
            this.CustomerRFC = item.Invoice.Customer.RFC;
            this.Invoice = string.Format("{0}{1}", item.Invoice.Company.CompanyStartFolio.PrefixInvoice, item.Invoice.Folio);
            if (item.Invoice.SAT_TypeDocument.Code == "E")
                this.Invoice = string.Format("{0}{1}", item.Invoice.Company.CompanyStartFolio.PrefixCreditNote, item.Invoice.Folio);
            this.ArtId = item.Article.Id;
            this.ArticleCode = item.Article.Code;
            this.ArticleName = item.Article.Name;

            this.SubGroup = string.Format("{0} || {1}", item.Article.SubGroup.Code, item.Article.SubGroup.Name);
            this.Group = string.Format("{0} || {1}", item.Article.SubGroup.Group.Code, item.Article.SubGroup.Group.Name);

            this.Qty = pick.Quantity;
            if (item.Invoice.SAT_TypeDocument.Code == "E")
            {
                this.Qty = item.Quantity;
                this.Qty *= -1; 
            }
            this.UnitCost = item.UnitPrice;
            this.Total = this.Qty * item.UnitPrice;
            this.TotalMXN = this.Total * item.Invoice.ExchangeRate;

            if(item.Invoice.Company.CompanySystemAlteration.StartDateCanBeModifiedForCreditDays && item.Invoice.Cat_TypeInvoiceId_FK==1 && item.Invoice.StartDateForCreditDays != null)
                this.SaleDate = item.Invoice.StartDateForCreditDays.Value;
            else
                this.SaleDate = item.Invoice.Created_Date;
            
            if(item.Invoice.SAT_TypeDocument.Code=="I")
                this.InvoiceDueDate = this.SaleDate.Value.AddDays(item.PickingListItem.SaleItem.Sale.PaymentTerms.Days);
                    
            

            this.pusherName = item.SaleItem == null ? item.Invoice.Customer.User.FullName : item.SaleItem.Sale.User_Seller==null?"": item.SaleItem.Sale.User_Seller.FullName;
            this.CustumerName = item.Invoice.Customer.Name;
            this.City = item.Invoice.Customer.City.Name;
            this.State = item.Invoice.Customer.City.State.Name;

            this.Status = item.Invoice.InvoiceStatus.Name;
            this.ExchangeRate = item.Invoice.ExchangeRate;
            this.StatusID = item.Invoice.InvoiceStatusId_FK;
            if (item.Invoice.TransactionInvoice.Count != 0)
            {
                this.BankDate = item.Invoice.TransactionInvoice.OrderByDescending(o => o.BankTransaction.Date_Bank).Select(s => s.BankTransaction.Date_Bank).FirstOrDefault();
            }
            PurchaseOrder = "";
            PurchaseOrderList =  "";
            this.SpecificCost = pick.Warehouse_LotItem.Warehouse_Lot.UnitCost;
            this.Lote = pick.Warehouse_LotItem.Warehouse_Lot.Lot;
            Warehouse_LotItem LotItemParent = new Warehouse_LotItem();

            LotItemParent = Helpers.Utilities.GetLotItemParent(pick.Warehouse_LotItem);
            if (LotItemParent.ReceptionItem.Count != 0)
            {
               
                string folio = string.Format("{0}{1}", item.Invoice.Company.CompanyStartFolio.PrefixPurchaseOrder,
                    LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Folio);
                if (!PurchaseOrder.Contains(folio))
                {
                    PurchaseOrderList= folio;
                    this.PurchaseOrder += " " + folio;
                }
            }

            if (fromDashBoardLmx)
            {
                this.Expense = Expense;
            }
            else
            {
                if (LotItemParent.ReceptionItem.Count > 0)
                    this.Expense += LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.PPInvoiceOC.Sum(s => s.Expense_Amount);
                else
                    this.Expense = Expense;
            }



                this.CostFinal = (this.Qty * (this.SpecificCost + this.Expense));
            this.Utility = this.TotalMXN - this.CostFinal;
            this.UtilityPercentage = (this.Utility / this.TotalMXN) * 100; 
            if (this.UtilityPercentage > (decimal)3)
            {
                this.Commition = (this.Qty / 1000) * 100;
            }

            if (item.Invoice.InvoiceStatusId_FK == 5)
                this.Commition_CXC = this.Commition;
            if(item.PickingListItem!=null)
                if(item.PickingListItem.PickingListItemLot!=null)
                    if (item.PickingListItem.PickingListItemLot.Count() == 1)
                        this.Direct = true;

            if(item.SaleItem !=null)
                if (item.SaleItem.Sale != null)
                    if (item.SaleItem.Sale.Incoterm != null)
                        this.TransProp = item.SaleItem.Sale.Incoterm.Code == "TP" ? true : false;
        }

        public CommitionItemVM(CFDI_InvoiceItem item, DateTime? EndDate, decimal Expense)
        {
            PurchaseOrderList = "";
            this.Invoice = string.Format("{0}{1}", item.Invoice.Company.CompanyStartFolio.PrefixInvoice, item.Invoice.Folio);
            if (item.Invoice.SAT_TypeDocument.Code == "E")
                this.Invoice = string.Format("{0}{1}", item.Invoice.Company.CompanyStartFolio.PrefixCreditNote, item.Invoice.Folio);
            this.ArtId = item.Article.Id;
            this.ArticleCode = item.Article.Code;
            this.ArticleName = item.Article.Name;
            this.CurrencyCode = item.Invoice.Currency.Code;
            this.Qty = item.Quantity;
            if (item.Invoice.SAT_TypeDocument.Code == "E")
            {
                this.Qty = this.Qty * -1;
            }
            this.UnitCost = item.UnitPrice;
            this.Total = this.Qty * item.UnitPrice;
            this.TotalMXN = this.Total * item.Invoice.ExchangeRate;
            
            if (item.Invoice.Company.CompanySystemAlteration.StartDateCanBeModifiedForCreditDays && item.Invoice.Cat_TypeInvoiceId_FK == 1 && item.Invoice.StartDateForCreditDays != null)
            {
                this.SaleDate = item.Invoice.StartDateForCreditDays.Value;
            }
            else
            {
                this.SaleDate = item.Invoice.Created_Date;
            }


            this.pusherName = item.SaleItem == null ? item.Invoice.Customer.User?.FullName : item.SaleItem.Sale.User_Seller ==null?"": item.SaleItem.Sale.User_Seller.FullName;
            this.CustumerName = item.Invoice.Customer.Name;
            this.Status = item.Invoice.InvoiceStatus.Name;
            this.ExchangeRate = item.Invoice.ExchangeRate;
            this.StatusID = item.Invoice.InvoiceStatusId_FK;
            if (item.Invoice.TransactionInvoice.Count != 0)
            {
                this.BankDate = item.Invoice.TransactionInvoice.OrderByDescending(o => o.BankTransaction.Date_Bank).Select(s => s.BankTransaction.Date_Bank).FirstOrDefault();
            }
            this.SpecificCost = 0;
            this.Expense = Expense;
            this.CostFinal = (this.Qty * (this.SpecificCost + this.Expense));
            this.Utility = this.TotalMXN - this.CostFinal;
            this.UtilityPercentage = (this.Utility / this.TotalMXN) * 100;
             
            if (this.UtilityPercentage > (decimal)3)
            {
                this.Commition = (this.Qty / 1000) * 100;
            }

            if (item.Invoice.InvoiceStatusId_FK == 5)
                this.Commition_CXC = this.Commition;
        }

       
    }

    public class CommitionVM
    {
        public CommitionVM() { }

        public List<CommitionItemVM> Sale { get; set; }
        public List<CommitionItemVM> Paid { get; set; }
        public List<CommitionItemVM> Pending { get; set; }
         
        public int? SellerCode { get; set; }
        public string SellerName { get; set; }

        public decimal SaleQty { get; set; }
        public decimal PaidQty { get; set; }
        public decimal PendinQty { get; set; }
        public decimal InvPendingQty { get; set; }
        public decimal Expense { get; set; }


        public DateTime StartS { get; set; }
        public DateTime EndS { get; set; }
        public string StartMName { get; set; }
        public string EndMName { get; set; }
    }
}