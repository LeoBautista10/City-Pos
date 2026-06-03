using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class SAT_CPorte_CveTransporte:CommonTableTrackingWithId
    {
        public SAT_CPorte_CveTransporte()
        {
            this.SAT_CPorte_TipoPermisoClaveTransporte = new HashSet<SAT_CPorte_TipoPermisoClaveTransporte>();
            this.CFDI_InvoiceTransferInformation = new HashSet<CFDI_InvoiceTransferInformation>();
            this.CFDI_InvoiceTransferInformation_GoodsQuantityTransported = new HashSet<CFDI_InvoiceTransferInformation_GoodsQuantityTransported>();
        }

        public string Code { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }

        public virtual ICollection<SAT_CPorte_TipoPermisoClaveTransporte> SAT_CPorte_TipoPermisoClaveTransporte { get; set; }
        public virtual ICollection<CFDI_InvoiceTransferInformation> CFDI_InvoiceTransferInformation { get; set; }
        public virtual ICollection<CFDI_InvoiceTransferInformation_GoodsQuantityTransported> CFDI_InvoiceTransferInformation_GoodsQuantityTransported { get; set; }
    }
}
