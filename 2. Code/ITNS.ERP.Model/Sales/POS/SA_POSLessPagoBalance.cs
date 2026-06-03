using ITNS.ERP.Model.System.enums.Sales.POS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class SA_POSLessPagoBalance: CommonTableTrackingWithId
    {
        public SA_POSLessPagoBalance()
        {
            this.SA_POSLessPagoBalanceItems = new HashSet<SA_POSLessPagoBalanceItems>();
        }
        public int Cat_CompanyId_FK { get; set; }
        public int Folio { get; set; }
        public DateTime TrasanccionDate { get; set; }
        public PayJoyBalanceStatus Status { get; set; }

        public int QuantityDevices { get; set; }
        public int? CFDI_InvoiceId_FK { get; set; }
       public LessPagoMetodoFinanciamiento MetodoFinanciamiento { get; set; }
        public DateTime? LastSync { get; set; }
        public decimal TotalTickets { get; set; }
        public decimal TotalFactura { get; set; }

        public ICollection<SA_POSLessPagoBalanceItems> SA_POSLessPagoBalanceItems { get; set; }
        public Company Company { get; set; }
        public CFDI_Invoice CFDI_Invoice { get; set; }
    }
}
