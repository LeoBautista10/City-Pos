using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class Seguros:CommonTableTrackingWithId
    {
        public Seguros() {
            this.CFDI_InvoiceTransferInformation = new HashSet<CFDI_InvoiceTransferInformation>();
            this.IdentificacionVehicular = new HashSet<IdentificacionVehicular>();
        }

        public int Cat_CompanyId_FK { get; set; }
        public string AseguraCarga { get; set; }
        public string PolizaCarga { get; set; }
        public string AseguraRespCivil { get; set; }
        public string PolizaRespCivil { get; set; }
        public string AseguraMedAmbiente { get; set; }
        public string PolizaMedAmbiente { get; set; }
        
        public decimal? PrimaSeguro { get; set; }
        public bool Active { get; set; }


        public virtual Company Company { get; set; }
        public virtual ICollection<CFDI_InvoiceTransferInformation> CFDI_InvoiceTransferInformation { get; set; }
        public virtual ICollection<IdentificacionVehicular> IdentificacionVehicular { get; set; }
    }
}
