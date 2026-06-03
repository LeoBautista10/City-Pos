using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Cre_Inversionista : CommonCat
    {
        public Cre_Inversionista()
        {
            this.Cre_InversionistaEnConvenio = new HashSet<CreInversionistaEnConvenio>();
            this.Cre_MovimientosCapitalInversionista = new HashSet<CreMovimientosCapitalInversionista>();
        }
        public virtual Company Company { get; set; }
        public virtual ICollection<CreInversionistaEnConvenio> Cre_InversionistaEnConvenio { get; set; }
        public virtual ICollection<CreMovimientosCapitalInversionista> Cre_MovimientosCapitalInversionista { get; set; }

    }
}
