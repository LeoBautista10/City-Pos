using ITNS.ERP.Model.System.enums.Sales.POS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class SA_POSPayJoyBalance : CommonTableTrackingWithId
    {
        public SA_POSPayJoyBalance()
        {
            this.SA_POSPayJoyBalanceItems = new HashSet<SA_POSPayJoyBalanceItems>();

        }
        public int Cat_CompanyId_FK { get; set; }
        public int Folio { get; set; }
        public DateTime TrasanccionDate { get; set; }
        public PayJoyBalanceStatus Status { get; set; }


        public decimal PurchaseCommission { get; set; }
        public decimal PurchaseOutOfPocket { get; set; }
        public decimal PaymentAmount { get; set; }
        public decimal PurchaseAmount { get; set; }
        public decimal PaymentCommission { get; set; }


        public decimal PurchaseAmountRefund { get; set; }
        public decimal PurchaseOutOfPocketRefund { get; set; }
        public decimal PurchaseCommissionRefund { get; set; }
        public decimal PaymentAmountRefund { get; set; }
        public decimal PaymentCommissionRefund { get; set; }



        public int QuantityDevices { get; set; }
        public int? CFDI_InvoiceId_FK { get; set; }
        public int? CFDI_InvoicePOCommisionId_FK { get; set; }//PurchaseComssion
        public int? CFDI_InvoicePACComissionId_FK { get; set; }//PayMentCommssion
        public DateTime? LastSync { get; set; }
        public virtual Company Company { get; set; }
        public virtual ICollection<SA_POSPayJoyBalanceItems> SA_POSPayJoyBalanceItems { get; set; }
        public virtual CFDI_Invoice CFDI_Invoice { get; set; }
        public virtual CFDI_Invoice CFDI_InvoicePOCommision { get; set; }
        public virtual CFDI_Invoice CFDI_InvoicePACommission { get; set; }
    }
}
