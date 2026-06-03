using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.PickingList
{
    public class PDFPickingListProduct
    {
        public string FolioPicking { get; set; }
        public string FolioSale { get; set; }
        public CompanyVM Company { get; set; }
        public string Customer { get; set; }
        public CustomerVM _Customer { get; set; }
        public string Incoterm { get; set; }
        public string ShipTo { get; set; }
        public string ObservationsCustomer { get; set; }
        public DateTime? DatePicking { get; set; }
        public List<PickingListItemVM> Lst_PickingListItem { get; set; }
        public string PurchasesOrderCustomer { get; set; }   
        public DateTime PO_Date { get; set; }
        public bool IsFromSellerCenter { get; set; }
        public CustomerShipToVM CustomerShipToVM { get; set; }
        public Sale_InvoiceToVM Sale_InvoiceToVM { get; set; }
        public string PaymentTerm { get; set; }
        public string InvoicedCXC { get; set; }
        public string PurchaseOrder { get; set; }
        public bool IsManual { get; set; } = true;
        public bool MyProperty { get; set; }
        public DateTime? CommitmentDate { get; set; }
        public PDFPickingListProduct(Model.PickingList p)
        {
            this.FolioPicking =string.Format("{0}{1}",p.Sale.Company.CompanyStartFolio.PrefixPickingList, p.Folio);
            this.FolioSale = string.Format("{0}{1}", p.Sale.Company.CompanyStartFolio.PrefixSale, p.Sale.Folio);
            this.Company =new CompanyVM( p.Sale.Company);
            this.Customer =string.Format("{0}-{1}",p.Sale.Customer.Code, p.Sale.Customer.Name);
            this._Customer = new CustomerVM(p.Sale.Customer);
            this.Incoterm = string.Format("{0}-{1}", p.Sale.Incoterm.Code, p.Sale.Incoterm.Name);
            this.ShipTo = p.Sale.CustomerShipTo.Name;
            this.PaymentTerm = p.Sale.PaymentTerms.Name;
            this.PurchaseOrder = p.Sale.PurchaseOrder;

            List<PickingListItemVM> Items = new List<PickingListItemVM>();

            if (p.PickingListItem != null)
            {
                

                if(p.Sale.Sys_TypeSaleId_FK== (int)Model.System.enums.Sales.EnumTypeSales.ManifiestoSalida)
                {
                    this.DatePicking = p.Created_Date;
                }
                else
                {
                    this.DatePicking = p.PickingListItem.Select(a => a.Modified_Date).FirstOrDefault();
                }

                foreach (var item in p.PickingListItem)
                    Items.Add(new PickingListItemVM(item));
                this.Lst_PickingListItem = Items;

            }

            this.PurchasesOrderCustomer = p.Sale.PurchaseOrder;
            this.PO_Date = p.Sale.Created_Date;
            this.IsFromSellerCenter = (p.Sale.CustomerShipTo.SellerCenterId_FK != null);

            this.ObservationsCustomer = p.Sale.ObservationsForCustomer;
         

            if (this.IsFromSellerCenter)
            {
                if (p.Sale.CustomerShipTo!= null)
                    this.CustomerShipToVM = new CustomerShipToVM(p.Sale.CustomerShipTo);

                if (p.Sale.Sale_InvoiceTo != null)
                    this.Sale_InvoiceToVM = new Sale_InvoiceToVM(p.Sale.Sale_InvoiceTo);
            }
            else
            {
                if (p.Sale.CustomerShipTo != null)
                    this.CustomerShipToVM = new CustomerShipToVM(p.Sale.CustomerShipTo);


                this.Sale_InvoiceToVM = new Sale_InvoiceToVM(p.Sale.Customer.CustomerBillTo);

            }

            if (p.Invoiced == true)
            {
                var status = p.PickingListItem.Select(a => a.CFDI_InvoiceItem.Select(b => b.Invoice.InvoiceStatusId_FK).FirstOrDefault()).FirstOrDefault(); 
                this.InvoicedCXC = status == 5 ? Resource.Yes : Resource.No;
                
            }
            if (p.PickingListItem.Any(x => x.PickingItem_DataLabel != null
                                && x.PickingItem_DataLabel.Any()))
            {
                this.IsManual = false;
            }
            this.CommitmentDate = p.Sale?.CommitmentDate;


        }

        public PDFPickingListProduct() { }
    }
}