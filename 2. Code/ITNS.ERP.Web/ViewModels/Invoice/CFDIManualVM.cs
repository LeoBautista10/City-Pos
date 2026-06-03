using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Invoice
{
    public class CFDIManualVM:CommonTableTrackingWithId
    {
        public int? Folio { get; set; }
        public int? Folio_CFDI_Old { get; set; }
        public string UUID_OLD { get; set; }
        public string UUID_New { get; set; }
        public int TypeDocumentId { get; set; }
        public int TypeInvoiceId { get; set; }
        public string TypeInvoice { get; set; }
        public decimal? Total { get; set; }
        public decimal? Subtotal { get; set; }
        public decimal? TotalVAT { get; set; }
        public decimal? VAT_Percentaje { get; set; }
        public string CreatedUser { get; set; }
        public string Customer { get; set; }
        public string RFC_Customer { get; set; }
        public string Currency { get; set; }
        public string File { get; set; }
        public int Index { get; set; }
        public bool Error { get; set; }
        public string MsjError { get; set; }
        public string Status { get; set; }
        public bool IsCancelled { get; set; }
        public bool ItsCancelled { get; set; }
        public bool Email { get; set; }
        public int? CompanyId { get; set; }
        public string SAT_TypeDocumentCode { get; set; }
        public int? CFDI_InvoiceId_FK { get; set; }
        public string FindUUIDandReemplace { get; set; }
        public CFDIManualVM( CFDI_Manual cfdi)
        {
            this.Id = cfdi.Id;
            this.Folio = cfdi.Folio;
            this.UUID_OLD = cfdi.UUID_OLD;
            this.UUID_New = cfdi.UUID_New;
            this.TypeDocumentId = cfdi.Sys_TypeDocumentId_FK;
            this.TypeInvoice = cfdi.SAT_TypeDocument.Name;
            this.Total = cfdi.Total;
            this.Subtotal = cfdi.Subtotal;
            this.TotalVAT = cfdi.TotalVAT;
            this.VAT_Percentaje = cfdi.VAT_Percentaje;
            this.CreatedUser = cfdi.CreatedUser.FullName;
            this.Created_Date = cfdi.Created_Date;
            this.Customer = cfdi.Customer;
            this.RFC_Customer = cfdi.RFC_Customer;
            this.Currency = cfdi.Currency;
            this.IsCancelled = cfdi.IsCancellation;
            this.Status = cfdi.InvoiceStatus.Name;
            this.Folio_CFDI_Old = cfdi.CFDI_Invoice?.Folio;
            this.CFDI_InvoiceId_FK = cfdi.CFDI_InvoiceId_FK;
            this.TypeInvoiceId = cfdi.Cat_TypeInvoiceId_FK;
            this.Email = cfdi.Email;

        }
 
        public CFDIManualVM (CFDI_Invoice i)
        {
            this.Folio_CFDI_Old = i.Folio;
            this.Id = i.Id;
            this.Folio = i.Folio;
            this.UUID_OLD = i.UUID;
            this.Customer = i.Customer.Name;
            this.RFC_Customer = i.Customer.RFC;
            this.Currency = i.Currency.Code;
            this.Subtotal = i.SubTotal;
            this.Total = i.Total;
            this.CompanyId = i.Cat_CompanyId_FK;
            this.TypeDocumentId = i.Cat_SAT_TypeDocumentId_FK;
            this.SAT_TypeDocumentCode = i.SAT_TypeDocument.Code;
            this.TypeInvoiceId = i.Cat_TypeInvoiceId_FK.Value;
            this.CFDI_InvoiceId_FK = i.Id;
        }

        public CFDIManualVM() { }
    }
}