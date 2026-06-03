using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Cre_Socio : CommonCat
    {
        public Cre_Socio() {
            this.Warehouse = new HashSet<Warehouse>();
            this.Cre_SocioConvenios = new HashSet<Cre_SocioConvenios>();
            this.CreConvenioComisionTransacciones = new HashSet<CreConvenioComisionTransacciones>();
            this.CreArticuloPrecios = new HashSet<CreArticuloPrecio>();
            this.CreConvenioComisionConfig = new HashSet<CreConvenioComisionConfig>();
            this.CreDinamico = new HashSet<Cre_Dinamico>();

        }
        public string Email { get; set; }

        public virtual Company Company { get; set; }

     
        public virtual ICollection<Warehouse> Warehouse { get; set; }
        public virtual ICollection<Cre_SocioConvenios> Cre_SocioConvenios { get; set; }
        public virtual ICollection<CreConvenioComisionTransacciones> CreConvenioComisionTransacciones { get; set; }

        public virtual ICollection<CreArticuloPrecio> CreArticuloPrecios { get; set; }
        public virtual ICollection<CreConvenioComisionConfig> CreConvenioComisionConfig { get; set; }
        public virtual ICollection<Cre_Dinamico> CreDinamico { get; set; }


    }
}
