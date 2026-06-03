using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class CFDI_InvoiceTransferInformation_GoodsPedimentos:CommonTableTrackingWithId
    {
        public int CFDI_InvoiceTransferInformation_GoodsId_FK { get; set; }
        public string Pedimento { get; set; }
        public int? Sys_SAT_CPorte_TipoDocId_FK { get; set; }
        public string IdentDocAduanero { get; set; }
        
        public virtual CFDI_InvoiceTransferInformation_Goods CFDI_InvoiceTransferInformation_Goods { get; set; }
        public virtual SAT_CPorte_DocAduaneros SAT_CPorte_DocAduaneros { get; set; }
    }
}
