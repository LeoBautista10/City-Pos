using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreCliente_MetaMap
    {
        public int ClienteId { get; set; }
        public string MetaMapReferencia { get; set; }
        public int MetaMapReferenciaId { get; set; }

        public virtual CreCliente Cliente { get; set; }
        public virtual Cre_MetaMapReferencia MetaMap { get; set; }

    }

}
