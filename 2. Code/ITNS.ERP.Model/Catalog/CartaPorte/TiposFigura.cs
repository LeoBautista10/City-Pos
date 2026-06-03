using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class TiposFigura:CommonTableTrackingWithId
    {
        public TiposFigura() {
            this.CFDI_InvoiceTransferInformation = new HashSet<CFDI_InvoiceTransferInformation>();
            this.IdentificacionVehicular = new HashSet<IdentificacionVehicular>();
        }
        public int Cat_CompanyId_FK { get; set; }
        public int Sys_TipoFiguraId_FK { get; set; }
        public string RFCFigura { get; set; }
        public string  NumeroLiciencia { get; set; }
        public string NombreFigura { get; set; }
        public int Cat_CityId_FK { get; set; }
        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string ReferenceStreet { get; set; }
        public string Colony { get; set; }
        public string PostalCode { get; set; }
        public bool Active { get; set; }
        public string FullAddres
        {
            get
            {
                return string.Format("{0} {1} {2}, {3} {4}, {5}", this.Street, this.OutdoorNumber, this.Colony, this.City.Name, this.City.State.Abbreviated, this.PostalCode);
            }
        }
        public virtual Company Company { get; set; }
        public virtual SAT_CPorte_TiposFigura SAT_CPorte_TiposFigura { get; set; }
        public virtual City City { get; set; }

        public virtual ICollection<CFDI_InvoiceTransferInformation> CFDI_InvoiceTransferInformation { get; set; }
        public virtual ICollection<IdentificacionVehicular> IdentificacionVehicular { get; set; }
    }
}
