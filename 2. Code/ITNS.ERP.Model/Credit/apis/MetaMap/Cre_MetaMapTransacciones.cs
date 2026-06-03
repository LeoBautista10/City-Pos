using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Cre_MetaMapTransacciones : CommonTableTrackingWithId
    {
        public int Tipo { get; set; }
        public DateTime Fecha { get; set; }
        public string Info { get; set; }
        public int SucursalId_FK { get; set; }
        public int MetaMapReferenciaId_FK { get; set; }
        public virtual Cre_MetaMapReferencia MetaMapReferencia { get; set; }

    }
}
