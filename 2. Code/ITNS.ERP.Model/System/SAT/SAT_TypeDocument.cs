using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class SAT_TypeDocument : CommonTableTrackingWithId
    {
        public SAT_TypeDocument()
        {
            this.CFDI_Invoice = new HashSet<CFDI_Invoice>();
            this.CFDI_Manual = new HashSet<CFDI_Manual>();
            this.SolicitudesFacturacionCredito = new HashSet<CreFacturacionSolicitud>();
        }

        public string Code { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }

        public virtual ICollection<CFDI_Invoice> CFDI_Invoice { get; set; }
        public virtual ICollection<CFDI_Manual> CFDI_Manual { get; set; }
        public virtual ICollection<CreFacturacionSolicitud> SolicitudesFacturacionCredito { get; set; }
    }
}