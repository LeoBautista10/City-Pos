using ITNS.ERP.Services.Stamped.Utilities;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Invoice.Projects
{
    public class ProjectInvoicePDF
    {
        public CompanyVM _Company { get; set; }
        public CustomerVM _Customer { get; set; }
        public DateTime DateOfIssue { get; set; }
        public string CertificationDate { get; set; }
        public string Folio { get; set; }
        public string PurchaseOrder { get; set; }
        public string UUID { get; set; }
        public string IssuerCertificate { get; set; }
        public string SATcertificate { get; set; }
        public string WayToPay { get; set; }
        public string PaymentMethod { get; set; }
        public string UseCFDI { get; set; }
        public string TaxRegime { get; set; }
        public string Currency { get; set; }
        public string Comments { get; set; }
        public decimal UnitPrice { get; set; }
        public string  Concept_Description { get; set; }
        public decimal Iva { get; set; }
        public decimal Import { get; set; }

        public bool Retention { get; set; }
        public decimal? RetentionRate { get; set; }
        public decimal? RetentionAmount { get; set; }

        public List<Sales.SaleItemVM> SaleItems { get; set; }
        public ProjectInvoicePDF(Model.PickingList P, decimal IVA)
        {
            this.Folio = P.Folio.ToString();
            this._Company=new CompanyVM( P.Sale.Company);
            this._Customer = new CustomerVM(P.Sale.Customer);
            this.DateOfIssue = DateTime.Now;
            this.WayToPay = string.Format("{0} - {1}",P.Sale.Customer.SAT_WayToPay.Code, P.Sale.Customer.SAT_WayToPay.Name);
            this.PaymentMethod= string.Format("{0} - {1}", P.Sale.Customer.SAT_PaymentMethod.Code, P.Sale.Customer.SAT_PaymentMethod.Name);
            this.Currency= string.Format("{0} - {1}", P.Sale.Customer.Currency.Code, P.Sale.Customer.Currency.Name);
            this.UseCFDI = string.Format("{0} - {1}", P.Sale.Customer.SAT_UseCFDI.Code, P.Sale.Customer.SAT_UseCFDI.Description);
            this.TaxRegime = string.Format("{0} - {1}", "601", "General de Ley Personas Morales");
            this.Concept_Description = P.PickingListItem.FirstOrDefault().InvoiceText;    
            this.Import=Tofixed._Tofixed(P.PickingListItem_ProjectGroupItem.Sum(a => a.Quantity * a.Sale_ProjectGroupItem.UnitPrice),2);
            this.UnitPrice = this.Import;

            if (!P.Sale.Customer.Foreign && P.Sale.CustomerShipTo.TypeOperationId != 1)
            {
                this.Iva = (Import * IVA) / 100;

                this.Retention = P.Cat_ValueTaxesId_FK == null ? false : true;
                this.RetentionAmount = P.RetentionAmount;
                this.RetentionRate = P.RetentionRate;
                

            }

            List<Sales.SaleItemVM> it = new List<Sales.SaleItemVM>();


           foreach(var item in P.PickingListItem)
                it.Add(new Sales.SaleItemVM(item.SaleItem, item.SaleItem.Sale.Company.CompanySystemAlteration.DecimalPrecision));
            this.SaleItems = it;
        }


        
        

        public ProjectInvoicePDF() { }

    }
}