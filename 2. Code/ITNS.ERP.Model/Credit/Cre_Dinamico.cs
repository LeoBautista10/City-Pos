using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit
{
    public class Cre_Dinamico : CommonTableTrackingWithId
    {
        public Cre_Dinamico()
        {
            this.CreDinamicoBeneficios = new HashSet<Cre_DinamicoBeneficios>();
            this.CreDinamicoPuntosRenovacion = new HashSet<Cre_DinamicoPuntosRenovacion>();
            this.CreDinamicoPuntosCreditos = new HashSet<Cre_DinamicoPuntosCreditos>();
        }
        public int Cre_ConvenioId_FK { get; set; }
        public virtual Cre_Convenio Cre_Convenio { get; set; }

        public int Cre_SocioId_FK { get; set; }
        public virtual Cre_Socio Cre_Socio { get; set; }

        public decimal PonderacionCliente { get; set; }
        public decimal PonderacionCredito { get; set; }
        public decimal PonderacionRenovacion { get; set; }
        public int DiasRestraso { get; set; }

        public virtual ICollection<Cre_DinamicoBeneficios> CreDinamicoBeneficios { get; set; }
        public virtual ICollection<Cre_DinamicoPuntosRenovacion> CreDinamicoPuntosRenovacion { get; set; }
        public virtual ICollection<Cre_DinamicoPuntosCreditos> CreDinamicoPuntosCreditos { get; set; }


    }
}
