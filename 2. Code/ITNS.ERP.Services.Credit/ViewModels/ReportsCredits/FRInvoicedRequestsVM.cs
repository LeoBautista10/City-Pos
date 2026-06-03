using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ReportsCredits
{
    public class FRInvoicedRequestsVM
    {
        public DateTime DateRequest { get; set; }
        public string Folio { get; set; }
        public string UUID { get; set; }
        public int TypeDocumentId { get; set; }
        public int? CargaId { get; set; }
        public string Observations { get; set; }
        public decimal SubTotal { get; set; }
        public decimal IVA { get; set; }
        public decimal Total { get; set; }
        public FRInvoicedRequestsVM(CreFacturacionSolicitud InvoiceRequest)
        {
            this.DateRequest = InvoiceRequest.Created_Date;
            this.Folio = InvoiceRequest.Folio;
            this.UUID = InvoiceRequest.UUID;
            this.TypeDocumentId = InvoiceRequest.SAT_TypeDocumentId_FK;
            this.CargaId = InvoiceRequest.CargaId_FK;
            this.Observations = InvoiceRequest.Observaciones;
            this.SubTotal = InvoiceRequest.Subtotal;
            this.IVA = InvoiceRequest.IVA;
            this.Total = InvoiceRequest.Total;
        }

    }
}
