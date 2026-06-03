using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class CFDI_InvoiceTransferInformation_GoodsIdentificationGuides:CommonTableTrackingWithId
    {
        public CFDI_InvoiceTransferInformation_GoodsIdentificationGuides() { }

        public int CFDI_InvoiceTransferInformation_GoodsId_FK { get; set; }
        public string Number { get; set; }
        public string Description { get; set; }
        public decimal Weight { get; set; }

        

        public virtual CFDI_InvoiceTransferInformation_Goods CFDI_InvoiceTransferInformation_Goods { get; set; }
    }
}
