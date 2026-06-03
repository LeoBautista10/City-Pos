using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class SA_POS : CommonTableTrackingWithId
    {
        public SA_POS()
        {
            this.SA_POSItems = new HashSet<SA_POSItems>();
            this.SA_POSPaymentsMethod = new HashSet<SA_POSPaymentsMethod>();
            this.SA_POSAuditFiles = new HashSet<SA_POSAuditFiles>();
            this.Return_SA_POSPaymentsMethod = new HashSet<SA_POSPaymentsMethod>();
            this.RetailCustomerTags = new HashSet<RetailCustomerTags>();
            this.BoxCutPOS = new HashSet<BoxCutPOS>();
            this.SA_POSPayJoyBalanceItems = new HashSet<SA_POSPayJoyBalanceItems>();
            this.SA_POSPayJoyAudit = new HashSet<SA_POSPayJoyAudit>();
            this.Coupons = new HashSet<Coupons>();
            this.Credito = new HashSet<CreCredito>();
            this.SA_POS_Log = new HashSet<SA_POS_Log>();
            this.SA_POSHitBalanceItems = new HashSet<SA_POSHitBalanceItems>();
            this.SA_POSLessPagoBalanceItems = new HashSet<SA_POSLessPagoBalanceItems>();

        }
        public int Cat_CompanyId_FK { get; set; }
        public string Folio { get; set; }
        public Model.System.enums.Retail.POSStatus Status { get; set; }
        public System.enums.Retail.POSReturn? ReturnStatus { get; set; }
        public int? RetailTypeSaleId_FK { get; set; }
        public int Cat_BranchOfficeId_FK { get; set; }
        public int Cat_CustomerId_FK { get; set; }
        public bool RequireInvoice { get; set; } = false;
        public bool Invoiced { get; set; }

        public decimal Subtotal { get; set; }
        public decimal? WithheldTax { get; set; }//Impuesto retenido
        public decimal? TransferTax { get; set; }//Impuesto trasladado
        public decimal? Discount { get; set; }
        public decimal Total { get; set; }
        public decimal? TotalReturned { get; set; }//MXN
        public string CommentsReturned { get; set; }

        public int? Cat_ProspectId_FK { get; set; }
        public string CommentsCancelation { get; set; }
        public int? ReasonCancelationId_FK { get; set; }

        public int? SwapOriginPOSId_FK { get; set; }
        public DateTime? PayBefore { get; set; }//solo aplica cuando son apartados
        public decimal? PendingPayment { get; set; }//solo aplica cuando son apartados
        public bool RequireInsurance { get; set; } = false;
        public string Comments { get; set; }

        public bool? ErrorInvoiced { get; set; }
        public string ErrorInvoiceDescription { get; set; }
        public bool Review { get; set; }

        public int? CKT_ProspectadorId_Fk { get; set; }

        public string ReferenceId { get; set; }//se usa para Ecommerce, id e la venta en ecommerce, evita duplicidad

        public virtual Company Company { get; set; }
        public virtual RetailTypeSale RetailTypeSale { get; set; }
        public virtual Warehouse Warehouse { get; set; }
        public virtual Customer Customer { get; set; }
        public virtual Customer Prospect { get; set; }
        public virtual SA_POS POS_Origin { get; set; }
        public virtual ICollection<SA_POS> POS_Children { get; set; }
        public virtual ICollection<SA_POSItems> SA_POSItems { get; set; }
        public virtual ICollection<SA_POSPaymentsMethod> SA_POSPaymentsMethod { get; set; }
        public virtual ICollection<SA_POSPaymentsMethod> Return_SA_POSPaymentsMethod { get; set; }
        public virtual SA_POSCreditPayJoy SA_POSCreditPayJoy { get; set; }
        public virtual SA_POSMonthlyPayment SA_POSMonthlyPayment { get; set; }
        public virtual SA_POSSwap SA_POSSwap { get; set; }
        public virtual User UserCreated { get; set; }
        public virtual User CKT_Prospectador { get; set; }
        public virtual ICollection<SA_POSAuditFiles> SA_POSAuditFiles { get; set; }

        public virtual RetailReasonForCancellation RetailReasonForCancellation { get; set; }
        public virtual ICollection<RetailCustomerTags> RetailCustomerTags { get; set; }
        public virtual ICollection<BoxCutPOS> BoxCutPOS { get; set; }
        public virtual SA_POSInvoice SA_POSInvoice { get; set; }
        public virtual ICollection<SA_POSPayJoyBalanceItems> SA_POSPayJoyBalanceItems { get; set; }
        public virtual SA_POSLocation SA_POSLocation { get; set; }
        public virtual ICollection<CreSA_POS_Credito> CreSA_POS_Credito { get; set; }
        public virtual ICollection<SA_POSPayJoyAudit> SA_POSPayJoyAudit { get; set; }
        public virtual ICollection<Coupons> Coupons { get; set; }
        public virtual ICollection<SA_POS_Log> SA_POS_Log { get; set; }
        public virtual ICollection<SA_POSHitBalanceItems> SA_POSHitBalanceItems { get; set; }
        public ICollection<SA_POSLessPagoBalanceItems> SA_POSLessPagoBalanceItems { get; set; }
        #region Credito
        public virtual ICollection<CreCredito> Credito { get; set; }

        #endregion
    }

}
