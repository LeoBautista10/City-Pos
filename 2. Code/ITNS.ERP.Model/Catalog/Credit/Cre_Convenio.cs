using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Cre_Convenio : CommonCat
    {
        public Cre_Convenio() {
           
            this.Cre_InversionistaEnConvenio = new HashSet<CreInversionistaEnConvenio>();
            this.Cre_MovimientosCapitalInversionista = new HashSet<CreMovimientosCapitalInversionista>();
            this.Cre_MovimientosCapitalConvenio = new HashSet<CreMovimientosCapitalConvenio>();
            this.Cre_SocioConvenios = new HashSet<Cre_SocioConvenios>();
            this.Warehouse = new HashSet<Warehouse>();
            this.CreContratosConvenio = new HashSet<CreContratosConvenios>();
            this.CreConvenioComisionConfig = new HashSet<CreConvenioComisionConfig>();
            this.CreConvenioComisionTransacciones = new HashSet<CreConvenioComisionTransacciones>();
            this.CreDinamico = new HashSet<Cre_Dinamico>();

        }
        public virtual Company Company { get; set; }
        public decimal? CapitalTotalConvenio { get; set; }
        public decimal? CapitalDisponibleConvenio { get; set; }
        public decimal? CapitalConvenioFraude { get; set; }
        public decimal? CapitalConvenioEnCreditos { get; set; }
       
        public virtual ICollection<CreInversionistaEnConvenio> Cre_InversionistaEnConvenio { get; set; }
        public virtual ICollection<CreMovimientosCapitalInversionista> Cre_MovimientosCapitalInversionista { get; set; }
        public virtual ICollection<CreMovimientosCapitalConvenio> Cre_MovimientosCapitalConvenio { get; set; }
        public virtual ICollection<Cre_SocioConvenios> Cre_SocioConvenios { get; set; }
        public virtual ICollection<Warehouse> Warehouse { get; set; }
        public virtual ICollection<CreContratosConvenios> CreContratosConvenio { get; set; }
        public virtual ICollection<CreConvenioComisionConfig> CreConvenioComisionConfig { get; set; }
        public virtual ICollection<CreConvenioComisionTransacciones> CreConvenioComisionTransacciones { get; set; }
        public virtual ICollection<Cre_Dinamico> CreDinamico { get; set; }

    }
}
