using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public  class CFDI_Manual: CommonTableTrackingWithId
    {
        public int Folio { get; set; }
       public string UUID_New { get; set; }
        public string UUID_OLD { get; set; }
        public int? CFDI_InvoiceId_FK { get; set; }
        public int InvoiceStatusId_FK { get; set; }
        public int Sys_TypeDocumentId_FK { get; set; }
        public int Cat_TypeInvoiceId_FK { get; set; }
        public decimal? Total { get; set; }
        public decimal? Subtotal { get; set; }
        public decimal? TotalVAT { get; set; }
        public decimal? VAT_Percentaje { get; set; }
        public int CompanyId_FK { get; set; }
        public string RFC_Customer { get; set; }
        public string Customer { get; set; }
        public string Currency { get; set; }

        public bool IsCancellation { get; set; }
        public bool Email { get; set; }


        public virtual User CreatedUser { get; set; }
        public virtual SAT_TypeDocument SAT_TypeDocument { get; set; }
        public virtual Company  Company { get; set; }
        public virtual TypeInvoice TypeInvoice { get; set; }
        public virtual PPInvoiceStatus InvoiceStatus { get; set; }
        public virtual CFDI_Invoice CFDI_Invoice { get; set; }

    }
}
