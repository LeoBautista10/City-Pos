using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class CFDI_InvoiceTransferInformation_GoodsQuantityTransported:CommonTableTrackingWithId
    {
        public CFDI_InvoiceTransferInformation_GoodsQuantityTransported()
        {
            
        }

        public int CFDI_InvoiceTransferInformation_GoodsId_FK { get; set; }
        public decimal Quantity { get; set; }
        public string IDOrigen { get; set; }
        public string IDDestino { get; set; }
        public int? CvesTransporteId_FK { get; set; }

        public virtual SAT_CPorte_CveTransporte SAT_CPorte_CveTransporte { get; set; }
        public virtual CFDI_InvoiceTransferInformation_Goods CFDI_InvoiceTransferInformation_Goods { get; set; }
    }
}
