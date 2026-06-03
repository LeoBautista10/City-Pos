using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ReportsServices.Entities.ledger
{
    public class DT_OnlyOtherExpenses
    {
        public string PrefixFolio { get; set; }
        public string Article { get; set; }
        public string PurchaseOrder { get; set; }
        public string FolioOperation { get; set; }
        public string TypeInvoice { get; set; }
        public string Provider { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string Currency { get; set; }
        public decimal UnitValue { get; set; }
        public decimal Subtotal { get; set; }
        public decimal TotalIVA { get; set; }
        public decimal Total { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal SubtotalMXN { get; set; }
        public decimal TotalIVA_MXN { get; set; }
        public decimal TotalMXN { get; set; }
    }
}
