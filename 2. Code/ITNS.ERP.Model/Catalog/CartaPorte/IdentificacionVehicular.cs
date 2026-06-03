using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class IdentificacionVehicular:CommonTableTrackingWithId
    {
        public IdentificacionVehicular() {
            this.CFDI_InvoiceTransferInformation = new HashSet<CFDI_InvoiceTransferInformation>();
            this.Sale = new HashSet<Sale>();
        }

        //AGREGAR UNA LISTA DE SEGUROS 

        public int Cat_CompanyId_FK { get; set; }
        public int Sys_ConfiguracionVehicularId_FK { get; set; }
        public int Cat_SegurosId_FK { get; set; }
        public string Placa { get; set; }              //placa del vehículo en el que se realiza el traslado de bienes y / o
                                                       //mercancías, se deben registrar solo los caracteres alfanuméricos, sin guiones y espacios
        public string AnioModelo { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }

        public string Code { get; set; }
        public string Name { get; set; }
        public int? Cat_RegionId_FK { get; set; }
        public decimal? Max_Load { get; set; }

        public int? TiposFiguraId_FK { get; set; }//Operadores

        public virtual SAT_CPorte_ConfiguracionVehicular SAT_CPorte_ConfiguracionVehicular { get; set; }
        public virtual Seguros Seguros { get; set; }
        public virtual Company Company { get; set; }
        public virtual Region Region { get; set; }
        public virtual TiposFigura TiposFigura { get; set; }

        public virtual ICollection<CFDI_InvoiceTransferInformation> CFDI_InvoiceTransferInformation { get; set; }
        public virtual ICollection<Model.Sale> Sale { get; set; }
    }
}
