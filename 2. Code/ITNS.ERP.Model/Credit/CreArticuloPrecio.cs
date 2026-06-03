using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreArticuloPrecio : CommonTableTrackingWithId
    {
        public CreArticuloPrecio()
        {
        }

        public string Codigo { get; set; }
        public decimal Precio { get; set; }

        public int ArticuloId_FK { get; set; }
        public virtual CreArticulo Articulo { get; set; }

        public int SocioId_FK { get; set; }
        public virtual Cre_Socio Socio { get; set; }



    }

}
