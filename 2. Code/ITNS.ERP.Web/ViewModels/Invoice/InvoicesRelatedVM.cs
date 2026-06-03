using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Invoice
{
    public class InvoicesRelatedVM
    {
        public int? InvoiceRelatedId {get; set;}
        public string InvoiceRelatedFolio { get; set; }
        public string InvoiceReltedUUID { get; set; }
        public int? SAT_TypeRelationId { get; set; }
        public string TypeRelation { get; set; }


        public InvoicesRelatedVM(Model.CFDI_InvoiceInvoicesRelated Invoice) {
            this.InvoiceRelatedId = Invoice.InvoiceId_AP_FK;
            this.InvoiceRelatedFolio =string.Format("{0}{1}",Invoice.Invoice_OR?.Company.CompanyStartFolio.PrefixInvoice, Invoice.Invoice_OR?.Folio);
            this.InvoiceReltedUUID = Invoice.Invoice_OR?.UUID;
            this.SAT_TypeRelationId = Invoice.Sys_SAT_TypeRelationId_FK;
            this.TypeRelation = string.Format("{0}-{1}", Invoice.SAT_TypeRelation?.Code, Invoice.SAT_TypeRelation?.Name);
        }

     
        public InvoicesRelatedVM(Model.CFDI_Invoice Invoice)
        {
            this.InvoiceRelatedId = Invoice.Id;
            this.InvoiceRelatedFolio = string.Format("{0}{1}", Invoice.Company.CompanyStartFolio.PrefixInvoice, Invoice.Folio);
            this.InvoiceReltedUUID = Invoice.UUID;
            
        }
        public InvoicesRelatedVM() { }
    }
}