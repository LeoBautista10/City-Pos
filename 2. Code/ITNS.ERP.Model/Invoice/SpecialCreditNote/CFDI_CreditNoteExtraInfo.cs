using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CFDI_CreditNoteExtraInfo /// esto se usa para la NC de LFI
    {
        
        public int CFDI_InvoiceItemId_FK { get; set; }
        public int TotalCases { get; set; }
        public decimal AvgWeight { get; set; }//UM from Picking
        public int? WarehouseLotItemId_FK { get; set; }

        public virtual CFDI_InvoiceItem CFDI_InvoiceItem { get; set; }
        public virtual Warehouse_LotItem Warehouse_LotItem { get; set; }

    }
}
