using System;
using System.Linq;
using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.Production.Report
{
    public class OrderTrackingVM
    {
        public int CustomerId { get; set; }
        public string Customer { get; set; }
        public int ArticleId { get; set; }
        public string Article { get; set; }
        public int SaleId { get; set; }
        public string SaleFolio { get; set; }
        public DateTime CreatedDate_Sale { get; set; }
        public decimal SaleQuantity { get; set; }
        public int? PlanningId { get; set; }
        public string PlanningFolio { get; set; }
        public DateTime? CreatedDate_Planning { get; set; }
        public decimal? PlanningQuantity { get; set; }
        public int? PickingId { get; set; }
        public string PickingListFolio { get; set; }
        public decimal? PickingQuantity { get; set; }
        public DateTime? CreatedDate_Picking { get; set; }
        public int? InvoiceId { get; set; }
        public string InvoiceFolio { get; set; }
        public DateTime? CreatedDate_Invoice { get; set; }
        public decimal? InvoiceTotal { get; set; }
        public decimal? InvoiceQuantity { get; set; }
        public decimal? InvoiceAmount { get; set; }
        public int CurrencyId { get; set; }
        public string Currency { get; set; }

        public OrderTrackingVM(SaleItem si)
        {
            this.CustomerId = si.Sale.Customer.Id;
            this.Customer = si.Sale.Customer.Name;
            this.ArticleId = si.Cat_ArticleId_FK;
            this.Article = string.Format("{0}|{1}", si.Article.Name, si.Article.UnitOfMeasure.Name);
            this.SaleId = si.SA_SaleId_FK;
            this.SaleFolio = string.Format("{0}{1}-{2}",si.Sale.Company.CompanyStartFolio.PrefixSale ,si.Sale.Folio, si.Index);
            this.CreatedDate_Sale = si.Created_Date;
            this.SaleQuantity = si.Quantity;

            if(si.PlanningHead != null)
            {
                foreach (var item in si.PlanningHead)
                {
                    this.PlanningId = item.SA_SaleItemId_FK;
                    this.PlanningFolio = string.Format("{0}{1}-{2}", item.Company.CompanyStartFolio.PrefixPlanning, item.Folio, si.Index);
                    this.CreatedDate_Planning = item.Created_Date;
                    this.PlanningQuantity = item.QtyPize;
                }
            }

            if (si.PickingListItem != null)
            {
                foreach (var item in si.PickingListItem)
                {
                    this.PickingId = item.Pil_PickingListId_FK;
                    this.PickingListFolio = string.Format("{0}{1}-{2}", item.SaleItem.Sale.Company.CompanyStartFolio.PrefixPickingList, item.PickingList.Folio, si.Index);
                    this.CreatedDate_Picking = item.Created_Date;
                    this.PickingQuantity = item.Quantity;
                }
            }

            if (si.CFDI_InvoiceItem != null)
            {
                foreach (var item in si.CFDI_InvoiceItem)
                {
                    this.InvoiceId = item.InvoiceId_FK;
                    this.InvoiceFolio = string.Format("{0}{1}-{2}", item.Invoice.Company.CompanyStartFolio.PrefixInvoice, item.Invoice.Folio, si.Index);
                    this.CreatedDate_Invoice = item.Created_Date;
                    this.InvoiceTotal = item.Invoice.Total;
                    this.InvoiceQuantity = item.Quantity;
                    this.InvoiceAmount = item.Amount;
                }
            }

            this.CurrencyId = si.Sale.Currency.Id;
            this.Currency = string.Format("{0}", si.Sale.Currency.Code);
        }

        public OrderTrackingVM() { }
    }
}